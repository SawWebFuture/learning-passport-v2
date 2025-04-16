//-------------------------------------------------------------------------------------
// <copyright file="OfflineContentSyncJsonHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models.BulkContent;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;

    /// <summary>
    /// Helper for generating offline content sync JSON
    /// </summary>
    public class OfflineContentSyncJsonHelper
    {
        /// <summary>
        /// Instance of data access factory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of CourseData class.
        /// </summary>
        private readonly CourseDataProvider courseDataProvider;

        /// <summary>
        /// Instance of SecureAccessHelper.
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of CloudStorageHelper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineContentSyncJsonHelper"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Data access factory instance.</param>
        /// <param name="courseDataProvider">Instance of CouseDataProvider</param>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper.</param>
        /// <param name="secureAccessHelper">Instance of SecureAccessHelper</param>
        public OfflineContentSyncJsonHelper(
            IDataAccessFactory dataAccessFactory,
            CourseDataProvider courseDataProvider,
            CloudStorageHelper cloudStorageHelper,
            SecureAccessHelper secureAccessHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.courseDataProvider = courseDataProvider;
            this.cloudStorageHelper = cloudStorageHelper;
            this.secureAccessHelper = secureAccessHelper;
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// Uploads all course specific data in a JSON file to the blob storage
        /// </summary>
        /// <param name="course">Course object</param>
        public async Task UploadCourseDataToBlobAsync(CourseDTO course)
        {
            List<CourseContentItem> lessons = await this.courseDataProvider.GetCourseLessonsAsync(course.CourseID, true, -1, string.Empty, !ConfigHelper.HubDevice, false);
            UpdateSASURLs(lessons);

            if (course != null)
            {
                course = await UpdateParentUUIdInfoAsync(course);
            }

            CourseBulk courseBulk = new CourseBulk(course, true)
            {
                Lessons = lessons.Select(x => new LessonBulk(x, true)).ToList(),
                Quizzes = (await this.courseDataProvider.GetCourseQuizzesAsync(true, -1, course.CourseID)).Select(y => new KCBulk(y, true)).ToList()
            };

            // Update course image
            courseBulk.ImgUrl = secureAccessHelper.GetBlobSasUri(courseBulk.ImgUrl, true);

            courseBulk.Quizzes = ExtractQuizImagesUrl(courseBulk.Quizzes);
            CategoryBulk categoryBulk = new CategoryBulk()
            {
                CategoryName = Constants.BulkDownloadCategoryName,
                Courses = new List<CourseBulk>() { courseBulk }
            };

            string jsonFileContent = JsonConvert.SerializeObject(categoryBulk);

            await this.cloudStorageHelper.CreateContainerAsync(Constants.ContentSyncStorageContainer);
            var container = this.cloudStorageHelper.GetContainerReference(Constants.ContentSyncStorageContainer);

            var blob = container.GetBlockBlobReference(course.Uuid + Constants.JsonFileExtension);
            await blob.UploadTextAsync(jsonFileContent);
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// Updates SAS URLs for the list of lessons
        /// </summary>
        /// <param name="lessonList">list of lessons</param>
        private List<CourseContentItem> UpdateSASURLs(List<CourseContentItem> lessonList)
        {
            if (lessonList == null)
            {
                return null;
            }

            // protecting all content except external url content
            List<CourseContentItem> lessonItems = lessonList.Where(x => !((LessonResult)x.Data).LessonType.Equals(LessonType.ExternalLink.ToString())).ToList();
            foreach (CourseContentItem item in lessonItems)
            {
                LessonResult lessonResult = (LessonResult)item.Data;

                // check if it is a audio or video asset processed by ffmpeg to know if we have to create a SAS for the media storage account
                bool isMediaLesson = lessonResult.LessonType.Equals(LessonType.Video.ToString()) || lessonResult.LessonType.Equals(LessonType.Audio.ToString());
                if (isMediaLesson)
                {
                    lessonResult.DownloadUrl = secureAccessHelper.GetMediaBlobSasUri(lessonResult.DownloadUrl, true);
                    lessonResult.ThumbnailUrl = secureAccessHelper.GetMediaBlobSasUri(lessonResult.ThumbnailUrl, true);
                }
                else
                {
                    lessonResult.DownloadUrl = secureAccessHelper.GetBlobSasUri(lessonResult.DownloadUrl, true);
                    lessonResult.ThumbnailUrl = secureAccessHelper.GetBlobSasUri(lessonResult.ThumbnailUrl, true);
                }
            }

            return lessonList;
        }

        /// <summary>
        /// Update quiz content by adding SAS URL for each question/assesment image
        /// </summary>
        /// <param name="quizzes">List of KC bulk object</param>
        private List<KCBulk> ExtractQuizImagesUrl(List<KCBulk> quizzes)
        {
            quizzes.ForEach(q =>
            {
                q.Questions.ForEach(question =>
                {
                    MatchCollection questionimages = Regex.Matches(question.Content.ToString(), Constants.HtmlQuestionImageRegexPattern);
                    MatchCollection optionsimages = Regex.Matches(question.AnswerOptions.ToString(), Constants.HtmlQuestionOptionsImageRegexPattern);

                    List<string> ImagesSasUrls = new List<string>();
                    List<string> assesmentImages = new List<string>();

                    foreach (Match image in optionsimages)
                    {
                        assesmentImages.Add(image.Value);
                    }

                    foreach (Match image in questionimages)
                    {
                        assesmentImages.Add(image.Groups[Constants.HtmlQuestionImageRegexPatternKey].Value);
                    }

                    foreach (var image in assesmentImages)
                    {
                        string imagePath = image;
                        if (imagePath.StartsWith(Constants.ManifestBlobStorageApiUrl))
                        {
                            imagePath = imagePath.Substring(Constants.ManifestBlobStorageApiUrl.Length);
                        }
                        else
                        {
                            int urlIndex = imagePath.IndexOf(Constants.AssessmentImageContainerPath);
                            if (urlIndex != -1)
                            {
                                imagePath = imagePath.Substring(urlIndex);
                            }
                        }

                        string ImageSas = secureAccessHelper.GetBlobSasUri(ConfigHelper.ContentEndpoint + imagePath, true);

                        ImagesSasUrls.Add(ImageSas);
                    }

                    question.AssessmentImages = ImagesSasUrls;
                });
            });

            return quizzes;
        }

        /// <summary>
        /// Update parent UUID info for the course
        /// </summary>
        /// <param name="course">Courses DTO object</param>
        private async Task<CourseDTO> UpdateParentUUIdInfoAsync(CourseDTO course)
        {
            ICourse courseDao = this.dataAccessFactory.GetCourseInstance();
            if (course.CourseID != course.ParentCourseId)
            {
                CourseDTO parentcourseData = await courseDao.GetAsync(course.ParentCourseId);
                if (parentcourseData != null)
                {
                    course.ParentCourseUUId = parentcourseData.Uuid;
                }
            }

            return course;
        }
        #endregion
    }
}