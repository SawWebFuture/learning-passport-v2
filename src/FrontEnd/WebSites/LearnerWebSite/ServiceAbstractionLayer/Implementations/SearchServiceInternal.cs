// ***********************************************************************
// <copyright file="SearchServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.CKBModels;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Microsoft.Learning.Mlx.SeAL;

    /// <summary>
    /// SearchServiceInternal class
    /// </summary>
    public sealed class SearchServiceInternal : ISearchServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of CourseDataProvider
        /// </summary>
        private readonly CourseDataProvider courseDataProvider;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchServiceInternal"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="courseDataProvider">Intance of CourseDataProvider</param>
        /// <param name="secureAccessHelper">Instance of secure access helper</param>
        public SearchServiceInternal(IDataAccessFactory dataAccessFactory, CourseDataProvider courseDataProvider, SecureAccessHelper secureAccessHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.courseDataProvider = courseDataProvider;
            this.secureAccessHelper = secureAccessHelper;
        }

        #region Public

        /// <summary>
        /// Searches the courses and lessons.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Search Results.</returns>
        public SearchResults SearchCoursesAndLessons(string searchTerm, int userId)
        {
            SearchResults searchResults = new SearchResults
            {
                Courses = this.SearchCourses(searchTerm, userId),
                Lessons = this.SearchLessons(searchTerm, userId)
            };
            return searchResults;
        }

        /// <summary>
        /// Searches across the content knowledge base and returns relevant items
        /// </summary>
        /// <param name="search">The provided search term</param>
        /// <param name="userId">The user id</param>
        /// <returns>Response model object containing search results</returns>
        public CKBSearchResponse SearchFromCKBIndex(string search, int userId)
        {
            if (string.IsNullOrWhiteSpace(Commons.ConfigHelper.SearchServiceName))
            {
                return this.TransformSearchResponse(this.SearchCoursesAndLessons(search, userId));
            }

            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            IEnumerable<int> autoEnrolledCourseIds = courseDAO.GetAutoEnrollPublishedCourseIds(),
            adminManagedCourseIds = courseDAO.GetAdminManagedPublishedCourseIds(),
            userCourseIds = dataAccessFactory.GetCourseUserInstance().GetCourseIdsForUser(userId).ToList();

            CKBSearchResults lessonSearchResults = SearchServiceFactory.GetContentKnowledgeBase()
                .SearchDocumentsFromCKBIndex(
                    search,
                    string.Join(",", adminManagedCourseIds.Except(userCourseIds)),
                    new HashSet<int>(autoEnrolledCourseIds.Union(userCourseIds)));

            //// update secure url for thumbnails

            foreach (CKBSearchResult res in lessonSearchResults.Results)
            {
                res.CourseThumbnailUrl = secureAccessHelper.GetBlobSasUri(res.CourseThumbnailUrl);
                res.LessonThumbnailUrl = secureAccessHelper.GetBlobSasUri(res.LessonThumbnailUrl);
            }

            IList<CKBSearchResult> courseSearchResults = lessonSearchResults.Results
                                                                            .GroupBy(x => x.CourseId)
                                                                            .Select(x => new CKBSearchResult
                                                                            {
                                                                                Score = x.Average(y => y.Score),
                                                                                CourseId = x.Key,
                                                                                CourseName = x.FirstOrDefault().CourseName,
                                                                                CourseDescription = x.FirstOrDefault().CourseDescription,
                                                                                CourseThumbnailUrl = x.FirstOrDefault().CourseThumbnailUrl,
                                                                                CategoryId = x.FirstOrDefault().CategoryId,
                                                                                CategoryName = x.FirstOrDefault().CategoryName,
                                                                                IsRegistered = x.FirstOrDefault().IsRegistered,
                                                                                Highlights = x.FirstOrDefault().Highlights
                                                                            })
                                                                            .OrderByDescending(x => x.Score)
                                                                            .ToList();

            return new CKBSearchResponse
            {
                LessonSearchResults = lessonSearchResults,
                CourseSearchResults = new CKBSearchResults
                {
                    TotalResultsCount = courseSearchResults.Count(),
                    Results = courseSearchResults
                }
            };
        }

        /// <summary>
        /// Searches across the content knowledge base and returns relevant suggestions
        /// </summary>
        /// <param name="suggest">The term entered so far</param>
        /// <param name="userId">The user id</param>
        /// <returns>Suggestion response for the provided search term</returns>
        public async Task<CKBSuggestResponse> SuggestFromCKBIndexAsync(string suggest, int userId)
        {
            if (string.IsNullOrWhiteSpace(Commons.ConfigHelper.SearchServiceName))
            {
                return new CKBSuggestResponse();
            }

            ICourse courseDAO = dataAccessFactory.GetCourseInstance();
            IEnumerable<int> autoEnrolledCourseIds = courseDAO.GetAutoEnrollPublishedCourseIds(),
            adminManagedCourseIds = courseDAO.GetAdminManagedPublishedCourseIds(),
            userCourseIds = dataAccessFactory.GetCourseUserInstance().GetCourseIdsForUser(userId).ToList();
            string unsearchableCourseIds = string.Join(",", adminManagedCourseIds.Except(userCourseIds));

            Task<IList<CKBSuggestResult>> lessonSuggestResults = Task.Run(() =>
                SearchServiceFactory.GetContentKnowledgeBase()
                    .SuggestDocumentsFromCKBIndex(
                        suggest,
                        unsearchableCourseIds,
                        new HashSet<int>(autoEnrolledCourseIds.Union(userCourseIds))));

            Task<IList<CKBAutocompleteResult>> autocompleteResults = Task.Run(() =>
                SearchServiceFactory.GetContentKnowledgeBase()
                    .AutocompleteSearchTermFromCKBIndex(
                        suggest,
                        unsearchableCourseIds));

            CKBSuggestResponse suggestResponse = new CKBSuggestResponse
            {
                AutocompleteResults = await autocompleteResults,
                LessonSuggestResults = await lessonSuggestResults
            };

            suggestResponse.CourseSuggestResults = suggestResponse.LessonSuggestResults.GroupBy(x => x.CourseId)
                                                           .Select(x => new CKBSuggestResult
                                                           {
                                                               CourseId = x.Key,
                                                               CourseName = x.FirstOrDefault().CourseName,
                                                               CourseDescription = x.FirstOrDefault().CourseDescription,
                                                               CourseThumbnailUrl = x.FirstOrDefault().CourseThumbnailUrl,
                                                               CategoryId = x.FirstOrDefault().CategoryId,
                                                               CategoryName = x.FirstOrDefault().CategoryName,
                                                               IsRegistered = x.FirstOrDefault().IsRegistered
                                                           })
                                                           .ToList();

            return suggestResponse;
        }

        /// <summary>
        /// Searches the lessons.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of Matched Lesson.</returns>
        internal List<LessonSearchModel> SearchLessons(string searchTerm, int userId)
        {
            ILesson lessonDAO = dataAccessFactory.GetLessonInstance();

            List<spSearchLessons_Result> lessons = lessonDAO.SearchLessons(searchTerm, userId).ToList();
            List<LessonSearchModel> lessonResults = new List<LessonSearchModel>();
            foreach (spSearchLessons_Result lesson in lessons)
            {
                LessonSearchModel matchedLesson = new LessonSearchModel
                {
                    Id = lesson.LessonId,
                    Title = lesson.Title,
                    Description = lesson.Description,
                    CourseId = lesson.CourseId,
                    CourseItemId = lesson.CourseItemId,
                    ThumbnailUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lesson.ThumbnailUrl)),
                    IsRegistered = (lesson.UserId == userId) || (userId > 0 && lesson.CourseRegistrationFlow == (byte)CourseRegistrationFlow.OpenToAll)
                };

                lessonResults.Add(matchedLesson);
            }

            return lessonResults;
        }

        /// <summary>
        /// Searches the courses.
        /// </summary>
        /// <param name="searchTerm">The search term.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of Matched Course.</returns>
        internal List<CourseEntity> SearchCourses(string searchTerm, int userId)
        {
            ICourse courseDAO = dataAccessFactory.GetCourseInstance();

            List<spSearchCourses_Result> courses = courseDAO.SearchCourses(searchTerm, userId).ToList();
            List<CourseEntity> courseResults = new List<CourseEntity>();
            foreach (spSearchCourses_Result course in courses)
            {
                CourseEntity matchedCourse = new CourseEntity
                {
                    ProductId = course.CourseID,
                    CourseName = course.CourseName,
                    CourseDescription = course.Description,
                    CourseImage = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(course.CourseIconFileURL)),
                    IsRegistered = (course.UserId == userId) || (userId > 0 && course.CourseRegistrationFlow == (byte)CourseRegistrationFlow.OpenToAll),
                    ImportContentType = (ImportContentType)course.ImportContentType,
                    ImportContentURL = course.ImportContentURL,
                };

                courseResults.Add(matchedCourse);
            }

            return courseResults;
        }

        /// <summary>
        /// Transforms search response models from old APIs to that of new APIs
        /// </summary>
        /// <param name="searchResults">Old search response model</param>
        /// <returns>New search response model</returns>
        internal CKBSearchResponse TransformSearchResponse(SearchResults searchResults)
        {
            return new CKBSearchResponse
            {
                LessonSearchResults = new CKBSearchResults
                {
                    TotalResultsCount = searchResults.Lessons.Count,
                    Results = searchResults.Lessons.Select(x => new CKBSearchResult
                    {
                        CourseItemId = x.CourseItemId.ToString(),
                        LessonId = x.Id,
                        Title = x.Title,
                        LessonThumbnailUrl = x.ThumbnailUrl,
                        CourseId = x.CourseId.ToString(),
                        IsRegistered = x.IsRegistered
                    })
                    .ToList()
                },
                CourseSearchResults = new CKBSearchResults
                {
                    TotalResultsCount = searchResults.Courses.Count,
                    Results = searchResults.Courses.Select(x => new CKBSearchResult
                    {
                        CourseId = x.ProductId.ToString(),
                        CourseName = x.CourseName,
                        CourseDescription = x.CourseDescription,
                        CourseThumbnailUrl = x.CourseImage,
                        IsRegistered = x.IsRegistered,
                        ImportContentURL = courseDataProvider.AddTrackingParameter(x.ImportContentType, x.ImportContentURL),
                        ImportContentType = x.ImportContentType,
                    })
                    .ToList()
                }
            };
        }
        #endregion
    }
}
