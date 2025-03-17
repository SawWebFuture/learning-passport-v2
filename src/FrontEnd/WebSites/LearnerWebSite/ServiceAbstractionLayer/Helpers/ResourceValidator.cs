// ***********************************************************************
// <copyright file="ResourceValidator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class ResourceValidator.
    /// </summary>
    public class ResourceValidator
    {
        /// <summary>
        /// List of valid Content provider Ids
        /// </summary>
        private static readonly List<int> ValidContentProviderIds = ((int[])Enum.GetValues(typeof(ContentProvider))).ToList<int>();

        /// <summary>
        /// Instance of ILogger
        /// </summary>
        private readonly ILogger<ResourceValidator> logger;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceValidator"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public ResourceValidator(ILogger<ResourceValidator> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Check, whether any organization exists with a specific identifier or not.
        /// </summary>
        /// <param name="orgId">Organization identifier.</param>
        /// <returns>Flag indicating whether the organization exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual bool DoesExistOrganization(int orgId)
        {
            try 
            { 
                return dataAccessFactory.GetOrganizationInstance().GetOrganizationById(orgId) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any organization exists with a specific name or not.
        /// </summary>
        /// <param name="orgName">Organization name.</param>
        /// <returns>Flag indicating whether the organization exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual bool DoesExistOrganization(string orgName)
        {
            try
            {
                return dataAccessFactory.GetOrganizationInstance().GetOrganizationByName(orgName) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any learning path exists with a specific identifier or not.
        /// </summary>
        /// <param name="learningPathId">Learning path identifier.</param>
        /// <returns>Flag indicating whether the learning path exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual bool DoesExistLearningPath(int learningPathId)
        {
            try
            {
                return dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory).DoesExistLearningPath(learningPathId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any category exists with a specific identifier or not.
        /// </summary>
        /// <param name="categoryId">Category identifier.</param>
        /// <returns>Flag indicating whether the category exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> DoesExistCategoryAsync(int categoryId)
        {
            try
            {
                return await dataAccessFactory.GetCategoryInstance().GetAsync(categoryId) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any course exists with a specific identifier or not.
        /// </summary>
        /// <param name="courseId">Course identifier.</param>
        /// <returns>Flag indicating whether the course exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> DoesExistCourseAsync(int courseId)
        {
            try
            {
                return await dataAccessFactory.GetCourseInstance().GetAsync(courseId) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any group exists with a specific identifier or not.
        /// </summary>
        /// <param name="groupId">Group identifier.</param>
        /// <returns>Flag indicating whether the group exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> DoesExistGroupAsync(int groupId)
        {
            try
            {
                return await dataAccessFactory.GetGroupInstance().IsValidGroupAsync(groupId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any tenant exists with a specific identifier or not.
        /// </summary>
        /// <param name="tenantId">Tenant identifier.</param>
        /// <returns>Flag indicating whether the tenant exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> DoesExistTenantAsync(string tenantId)
        {
            try
            {
                return (await dataAccessFactory.GetOrganizationInstance().GetTenantByIdAsync(tenantId)) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any user exists with a specific identifier or not.
        /// </summary>
        /// <param name="userId">User identifier.</param>
        /// <returns>Flag indicating whether the user exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual bool DoesExistUser(int userId)
        {
            try
            {
                return dataAccessFactory.GetUserInstance().Get(userId) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any user exists with a specific contact or not.
        /// </summary>
        /// <param name="userContact">User contact.</param>
        /// <returns>Flag indicating whether the user exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> DoesExistUserAsync(string userContact)
        {
            try
            {
                return await dataAccessFactory.GetUserInstance().GetUserBasedOnContactAsync(userContact) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any user registered on the device with a specific contact or not.
        /// </summary>
        /// <param name="userContact">User contact.</param>
        /// <returns>Flag indicating whether the user is registered or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual bool IsUserRegisteredOnDevice(string userContact)
        {
            try
            {
                ServiceHelper.ValidateIdentityFormat(logger, userContact);
                return dataAccessFactory.GetUserInstance().IsUserRegisteredOnDevice(userContact);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any content provider exists with a specific identifier or not.
        /// </summary>
        /// <param name="contentProviderId">Content Provider Identifier.</param>
        /// <returns>Flag indicating whether the content provider exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual bool DoesExistContentProvider(int contentProviderId)
        {
            return ValidContentProviderIds.Contains(contentProviderId);
        }

        /// <summary>
        /// Check, whether any quiz exists with a specific identifier or not.
        /// </summary>
        /// <param name="quizId">Quiz Identifier</param>
        /// <returns>Flag indicating whether the quiz exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> DoesExistQuizAsync(int quizId)
        {
            try
            {
                return await dataAccessFactory.GetKCInstance().IsValidQuizAsync(quizId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any lesson exists with a specific identifier or not.
        /// </summary>
        /// <param name="lessonId">Lesson Identifier</param>
        /// <returns>Flag indicating whether the lesson exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> DoesExistLessonAsync(int lessonId)
        {
            try
            {
                return (await dataAccessFactory.GetLessonInstance().GetAsync(lessonId)) != default;
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Check, whether any certificate template exists with a specific identifier or not.
        /// </summary>
        /// <param name="templateId">Certificate Template Identifier</param>
        /// <returns>Flag indicating whether the certificate template exists or not.</returns>
        [ExcludeFromCodeCoverage]
        public virtual bool DoesExistCertificateTemplate(int templateId)
        {
            try
            {
                return dataAccessFactory.GetCertificateTemplateInstance().IsValidTemplate(templateId);
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks the valid lessons for a course
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="lessonIds">The lesson identifiers</param>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> AreValidLessonsAsync(int courseId, List<int> lessonIds)
        {
            try
            {
                CourseDTO course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);
                List<int> courseLessonIds = course.CourseItems.SelectMany(l => l.Lesson.Select(lesson => lesson.LessonId)).ToList();
                IEnumerable<int> extraLessonIds = lessonIds.Except(courseLessonIds);
                return !extraLessonIds.Any();
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks the valid questions for a assessment
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="assessmentIds">The assessment identifiers</param>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> AreValidAssessmentsAsync(int courseId, List<int> assessmentIds)
        {
            try
            {
                CourseDTO course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);
                List<int> courseAssessmentIds = course.CourseItems.SelectMany(l => l.KC.Select(kc => kc.KCId)).ToList();
                IEnumerable<int> extraAssessmentIds = assessmentIds.Except(courseAssessmentIds);
                return !extraAssessmentIds.Any();
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }

        /// <summary>
        /// Checks the valid questions for a quiz
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="quizId">The quiz identifier.</param>
        /// <param name="questionIds">The question identifiers.</param>
        [ExcludeFromCodeCoverage]
        public virtual async Task<bool> AreValidQuestionsAsync(int courseId, int quizId, List<int> questionIds)
        {
            try
            {
                CourseDTO course = await dataAccessFactory.GetCourseInstance().GetAsync(courseId);

                // Check if all question ids are present and if extra quiz ids are present
                List<int> quizQuestionIds = course.CourseItems.SelectMany(l => l.KC.Where(kc => kc.KCId == quizId).SelectMany(kc => kc.KCQuestion.Select(kcq => kcq.QuestionId)).ToList()).ToList();
                IEnumerable<int> extraQuestionIds = questionIds.Except(quizQuestionIds);
                IEnumerable<int> missingQuestionIds = quizQuestionIds.Except(questionIds);
                return !missingQuestionIds.Any() && !extraQuestionIds.Any();
            }
            catch (Exception ex)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError,
                    innerException: ex);
            }
        }
    }
}
