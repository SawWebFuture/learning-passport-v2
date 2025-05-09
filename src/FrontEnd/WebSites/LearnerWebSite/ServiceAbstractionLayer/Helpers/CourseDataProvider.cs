// ***********************************************************************
// <copyright file="CourseDataProvider.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;

    /// <summary>
    /// Class CourseDataProvider.
    /// </summary>
    public class CourseDataProvider
    {
        private readonly SecureAccessHelper secureAccessHelper;
        private readonly IDataAccessFactory dataAccessFactory;
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseDataProvider"/> class.
        /// </summary>
        /// <param name="secureAccessHelper">Injected instance of SecureAccessHelper.</param>
        /// <param name="dataAccessFactory">Injected instance of IDataAccessFactory.</param>
        /// <param name="cloudStorageHelper">CloudStorageHelper injected in ctor.</param>
        public CourseDataProvider(
            SecureAccessHelper secureAccessHelper,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorageHelper)
        {
            this.secureAccessHelper = secureAccessHelper;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
        }

        /// <summary>
        /// Gets the course lessons.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="isPublished">if set to <c>true</c> [is published].</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <param name="actualMediaDownloadUrl">Flag indicating whether to include actual media's download URL or not</param>
        /// <param name="sasUrlRequired">Flag indicating whether need to append sasToken</param>
        /// <param name="ignoreCacheForSummaryGeneration">Check to ignore cache for summary generation flow</param>
        /// <returns>Course Content Item.</returns>
        public virtual async Task<List<CourseContentItem>> GetCourseLessonsAsync(int courseId, bool isPublished, int userId, string requestBaseUrl, bool actualMediaDownloadUrl = false, bool sasUrlRequired = true, bool ignoreCacheForSummaryGeneration = false)
        {
            CourseDTO courseDetails = await this.dataAccessFactory.GetCourseInstance().GetAsync(courseId, ignoreCacheForSummaryGeneration);
            List<CourseContentItem> lessonList = new List<CourseContentItem>();
            var lmpEntries = await this.dataAccessFactory.GetLearnerModuleProgressInstance().GetCourseProgressForUserAsync(userId, courseId);

            foreach (CourseItemsDTO ci in courseDetails.CourseItems)
            {
                LessonDTO lesson = ci.Lesson.FirstOrDefault();

                if ((!isPublished || ci.IsPublished == true) && lesson != null)
                {
                    string downloadUrl;
                    if (actualMediaDownloadUrl && (lesson.LessonType == (int)LessonType.Video || lesson.LessonType == (int)LessonType.Audio))
                    {
                        downloadUrl = this.GetMediaAssetUrl(lesson.VideoAsset);
                    }
                    else
                    {
                        downloadUrl = lesson.DownloadUrl;
                    }

                    downloadUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(downloadUrl);

                    var summarizableLessonTypes = new HashSet<LessonType>();
                    if (ConfigHelper.IsContentSummarizationEnabled)
                    {
                        summarizableLessonTypes.UnionWith(SAL.Constants.MediaLessonTypes);
                        summarizableLessonTypes.UnionWith(SAL.Constants.DocumentLessonTypes);
                    }

                    CourseContentItem courseContentItem = new CourseContentItem
                    {
                        CourseItemId = ci.CourseItemId,
                        ItemType = Constants.LessonItemType,
                        DisplayOrder = ci.DisplayOrder,
                        IsPublished = ci.IsPublished,
                        Uuid = ci.Uuid?.ToString(),
                        Data = new LessonResult
                        {
                            Id = lesson.LessonId,
                            Title = lesson.Title,
                            Description = lesson.Description,
                            Url = ContentDeliveryHelper.GetAbsoluteContentUrl(lesson.Url),
                            PlaybackUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(lesson.PlaybackUrl),
                            DownloadUrl = downloadUrl,
                            ThumbnailUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(lesson.ThumbnailUrl),
                            TotalDuration = lesson.TotalDuration,
                            Tags = lesson.Tags,
                            VideoTextTracks = ContentDeliveryHelper.GetAbsoluteContentUrl(lesson.VideoTextTracks),
                            Uuid = lesson.Uuid?.ToString(),
                            LessonType = ((LessonType)lesson.LessonType).ToString(),
                            SummaryGenerationStatus = summarizableLessonTypes.Contains((LessonType)lesson.LessonType) ? ((SummaryGenerationStatus)lesson.SummaryGenerationStatus).ToString() : null,
                            FileExtension = lesson.FileExtension,
                            HierarchialLessonItems = string.IsNullOrWhiteSpace(lesson.Metadata) ? new List<HierarchicalLessonItem>() : UpdateContentURLsForHierarchicalLessonItems(JsonConvert.DeserializeObject<List<HierarchicalLessonItem>>(lesson.Metadata), requestBaseUrl)
                        },
                        ////Check LearnerModuleProgress table to check if this lesson of given couseId is completed by give userId
                        CompletionPercentage = lmpEntries.Find(x => x.CourseItemId == ci.CourseItemId)?.IsComplete == true ? 100 : 0,
                        ////Video Progress Duration for beginning from the last left point                    
                        VideoProgressDuration = lmpEntries.Find(x => x.CourseItemId == ci.CourseItemId)?.VideoProgressDuration ?? 0,
                        Metadata = lmpEntries.Find(x => x.CourseItemId == ci.CourseItemId)?.Metadata
                    };

                    lessonList.Add(courseContentItem);
                }
            }

            if (sasUrlRequired)
            {
                lessonList = UpdateSASURLs(lessonList, requestBaseUrl);
            }
                
            return lessonList;
        }

        /// <summary>
        /// Gets the course quizzes.
        /// </summary>
        /// <param name="isPublished">if set to <c>true</c> [is published].</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List Course ContentItem .</returns>
        public async virtual Task<List<CourseContentItem>> GetCourseQuizzesAsync(bool isPublished, int userId, int courseId)
        {
                var course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);
                var quizList = isPublished
                                ? course.CourseItems
                                    .Where(ci => ci.KC.Any() && ci.IsPublished)
                                    .Select(ci => ci.KC.FirstOrDefault())
                                    .ToList()
                                : course.CourseItems
                                    .Where(ci => ci.KC.Any())
                                    .Select(ci => ci.KC.FirstOrDefault())
                                    .ToList();

                List<CourseContentItem> quizItems = new List<CourseContentItem>();
                List<int> quizIds = quizList.Select(q => q.KCId).ToList();

                foreach (int quizId in quizIds)
                {
                    var quiz = quizList.Where(kc => kc.KCId == quizId).FirstOrDefault();

                    CourseItemsDTO ci = course.CourseItems
                                       .FirstOrDefault(ci => ci.KC.Where(kcid => kcid.KCId == quizId).FirstOrDefault() != null);

                    List<QuestionDTO> questionsDetails = ci.KC
                                                            .FirstOrDefault(x => x != null)
                                                            .KCQuestion
                                                            .Select(y => y.Question)
                                                            .ToList();

                    ILearnerModuleProgress lmp = dataAccessFactory.GetLearnerModuleProgressInstance();
                    LearnerAttemptDetails lad = await lmp.GetLearnerAttemptDetailsAsync(course.CourseID, userId, ci.CourseItemId);

                    List<QuestionResult> questionList = new List<QuestionResult>();
                    List<string> retVal = new List<string>();

                    foreach (var question in questionsDetails)
                    {
                        questionList.Add(new QuestionResult
                        {
                            Id = question.QuestionId,
                            QuestionContent = ContentDeliveryHelper.GetAbsoluteContentUrl(question.QuestionContent, Constants.ManifestBlobStorageApiUrl),
                            Answer = question.Answer,
                            AnswerOptions = ContentDeliveryHelper.GetAbsoluteContentUrl(question.AnswerOptions, Constants.ManifestBlobStorageApiUrl),
                            UserAnswer = "Dummy",
                            UserAnswerExplanation = question.AnswerComments,
                            IsShuffleAnswers = question.IsShuffleAnswers,
                            IsCorrect = false,
                            QuestionTypeId = question.QuestionTypeId,
                            Uuid = question.Uuid?.ToString(),
                            AdditionalInfo = question.AdditionalInfo
                        });

                        retVal.Add(question.QuestionId.ToString(CultureInfo.InvariantCulture));
                    }

                    string questionIds = string.Join(",", retVal);

                    quizItems.Add(new CourseContentItem
                    {
                        CourseItemId = quiz.CourseItemId,
                        Uuid = ci.Uuid?.ToString(),
                        ItemType = Constants.QuizItemType,
                        DisplayOrder = ci.DisplayOrder,
                        IsPublished = ci.IsPublished,
                        Data = new Quiz
                        {
                            QuizData = new QuizResult
                            {
                                Id = quiz.KCId.ToString(CultureInfo.InvariantCulture),
                                Title = quiz.Title,
                                Description = quiz.Description,
                                ThumbnailUrl = string.Empty,
                                TotalScore = quiz.TotalScore.ToString(),
                                StartTime = quiz.StartDatetime.ToString(CultureInfo.InvariantCulture),
                                EndTime = quiz.EndDatetime.ToString(CultureInfo.InvariantCulture),
                                IsCertificationKc = quiz.IsCertificationKc,
                                QuestionIds = questionIds,
                                IsShuffleQuestions = quiz.IsShuffleQuestions,
                                MaxQuestionsOnShuffle = quiz.MaxQuestionsOnShuffle ?? 0,
                                NumOfAttempts = quiz.NumOfAttempts,
                                NumOfUserAttempts = lad != null ? lad.UserAttempts : 0,
                                IsAnswerCorrectnessHidden = quiz.QuizType == 1 ? quiz.IsAnswerCorrectnessHidden : false,
                                MessageOnQuizEnd = quiz.MessageOnQuizEnd,
                                ReminderBeforeDays = quiz.ReminderBeforeDays ?? 0,
                                IsSurvey = quiz.IsSurvey,
                                QuizType = ((QuizType)quiz.QuizType).ToString(),
                                PassingPercent = quiz.PassingPercent,
                                Score = lad != null ? lad.Score : 0,
                                Uuid = quiz.Uuid?.ToString()
                            },
                            Questions = questionList
                        },
                        ////Check LearnerModuleProgress table to check if this quiz of given couseId is completed by give userId
                        CompletionPercentage = userId != 0 ? //// This could be called by a service as well as a user
                                                    (lad != null && lad.IsCompleted == true ?
                                                        100 : 0) : 0,
                        VideoProgressDuration = 0
                    });
                }

                return quizItems;
            }

        /// <summary>
        /// Gets the course quizzes for publishing.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List Course QuizContentList .</returns>
        public virtual async Task<List<QuizContent>> GetCourseQuizzesContentForPublishingAsync(int courseId)
        {
            return await this.dataAccessFactory.GetKCInstance().GetCourseQuizzesContentForPublishingAsync(courseId);
        }

        /// <summary>
        /// Adds the tracking parameter to MS Learn courses
        /// </summary>
        /// <param name="contentType">The content type of the course</param>
        /// <param name="contentUrl">The Url of the external course</param>
        /// <returns>The appended Url with the tracking paramter for MsLearn courses</returns>
        public string AddTrackingParameter(ImportContentType contentType, string contentUrl)
        {
            if (contentType == ImportContentType.MsLearn)
            {
                /*
                 *  Remove the locale and add the tracking parameter in the end
                    * input Content URL sample : "https://docs.microsoft.com/en-US/training/modules/narrator-and-voice-input/"
                    * output Content URL Sample : "https://docs.microsoft.com/training/modules/narrator-and-voice-input/?wt.mc_id=mct_inproduct_content_learner"
                */

                Uri contentUri = new Uri(contentUrl);

                // This goes with assumption that the second segment is the locale.
                // TODO: Move to a better system
                string localeSegment = contentUri.Segments[1];

                // Safety check: locales will always contains hyphen
                if (localeSegment.Contains("-"))
                {
                    int localeSegmentStartIndex = contentUrl.IndexOf(localeSegment);
                    return string.Concat(contentUrl.Remove(localeSegmentStartIndex, localeSegment.Length), Constants.MsLearnTrackingParameter);
                }
            }

            return contentUrl;
        }

        /// <summary>
        /// Update Content URLs in hierarchical lesson items
        /// </summary>
        /// <param name="lessonItems">list of lessons</param>
        /// <param name="requestBaseUrl">The request base URL</param>
        /// <returns>updated list of lessons</returns>
        private List<HierarchicalLessonItem> UpdateContentURLsForHierarchicalLessonItems(List<HierarchicalLessonItem> lessonItems, string requestBaseUrl)
        {
            if (lessonItems == null || lessonItems.Count == 0)
            {
                return lessonItems;
            }

            List<HierarchicalLessonItem> updatedLessons = new List<HierarchicalLessonItem>();
            foreach (HierarchicalLessonItem lesson in lessonItems)
            {
                updatedLessons.Add(new HierarchicalLessonItem()
                {
                    Identifier = lesson.Identifier,
                    Title = lesson.Title,
                    Url = string.IsNullOrWhiteSpace(lesson.Url) ? string.Empty : string.Format(ManifestBlobStorageHelper.GetManifestBlobApiPath(lesson.Url), requestBaseUrl),
                    ChildItems = (lesson.ChildItems == null || lesson.ChildItems.Count == 0) ?
                                    new List<HierarchicalLessonItem>() :
                                    UpdateContentURLsForHierarchicalLessonItems(lesson.ChildItems, requestBaseUrl)
                });
            }

            return updatedLessons;
        }

        /// <summary>
        /// Update SAS URLs in lessons
        /// </summary>
        /// <param name="lessonList">list of lessons</param>
        /// <param name="requestBaseUrl">Request Base URl for blob storage API </param>
        /// <returns>updated list of lessons</returns>
        private List<CourseContentItem> UpdateSASURLs(List<CourseContentItem> lessonList, string requestBaseUrl)
        {
            if (lessonList == null)
            {
                return null;
            }

            //// protecting all content except external url content
            List<CourseContentItem> lessonItems = lessonList.Where(x => !((LessonResult)x.Data).LessonType.Equals(LessonType.ExternalLink.ToString())).ToList();
            foreach (CourseContentItem item in lessonItems)
            {
                LessonResult lessonResult = (LessonResult)item.Data;
                string sasUri = secureAccessHelper.GetBlobSasUri(lessonResult.DownloadUrl);
                lessonResult.DownloadUrl = sasUri;
                lessonResult.ThumbnailUrl = secureAccessHelper.GetBlobSasUri(lessonResult.ThumbnailUrl);

                if (ConfigHelper.HubDevice && (lessonResult.LessonType.Equals(LessonType.Video.ToString()) || lessonResult.LessonType.Equals(LessonType.Audio.ToString())))
                {
                    lessonResult.PlaybackUrl = sasUri;
                }

                string accessUrl = lessonResult.Url;
                if (Constants.SupportedManifestBlobContentExtension.Contains(System.IO.Path.GetExtension(accessUrl).ToLower(CultureInfo.InvariantCulture)))
                {
                    lessonResult.Url = string.Format(ManifestBlobStorageHelper.GetManifestBlobApiPath(accessUrl), requestBaseUrl);
                }
                else
                {
                    if (accessUrl == lessonResult.DownloadUrl)
                    {
                        lessonResult.Url = sasUri;
                    }
                    else
                    {
                        bool isMigratedAsset = string.IsNullOrWhiteSpace(lessonResult.PlaybackUrl) == false && (lessonResult.LessonType.Equals(LessonType.Video.ToString()) || lessonResult.LessonType.Equals(LessonType.Audio.ToString()));
                        lessonResult.Url = isMigratedAsset ? secureAccessHelper.GetMediaBlobSasUri(accessUrl) : secureAccessHelper.GetBlobSasUri(accessUrl);
                    }
                }

                if (!string.IsNullOrWhiteSpace(lessonResult.VideoTextTracks))
                {
                    VideoTextTracks videoTextTracks = JsonConvert.DeserializeObject<VideoTextTracks>(lessonResult.VideoTextTracks);
                    if (videoTextTracks != null && videoTextTracks.TextTracks != null && videoTextTracks.TextTracks.Count > 0)
                    {
                        foreach (TextTrack videoTextTrack in videoTextTracks.TextTracks)
                        {
                            videoTextTrack.Source = secureAccessHelper.GetBlobSasUri(videoTextTrack.Source);
                        }
                    }

                    lessonResult.VideoTextTracks = JsonConvert.SerializeObject(videoTextTracks);
                }
            }

            return lessonList;
        }

        /// <summary>
        /// Gets the media asset's URL from the blob storage
        /// </summary>
        /// <param name="mediaAssetSerialized">Serialized media asset object</param>
        /// <returns>Media Asset's download URL</returns>
        private string GetMediaAssetUrl(string mediaAssetSerialized)
        {
            string actualMediaAssetUrl = string.Empty;
            MediaAsset mediaAsset = JsonConvert.DeserializeObject<MediaAsset>(mediaAssetSerialized);

            foreach (var cloudBlockBlob in this.cloudStorageHelper.ListContainerBlobs(mediaAsset.InputMediaAssetName).Cast<CloudBlockBlob>())
            {
                string fileExtension = Path.GetExtension(cloudBlockBlob.Name);
                if (Constants.SupportedUploadContentVideoFileExtensions.Contains(fileExtension)
                    || Constants.SupportedUploadContentAudioFileExtensions.Contains(fileExtension))
                {
                    // Return download url of the media asset file
                    actualMediaAssetUrl = cloudBlockBlob.Uri.ToString();
                    break;
                }
            }

            return actualMediaAssetUrl;
        }
    }
}