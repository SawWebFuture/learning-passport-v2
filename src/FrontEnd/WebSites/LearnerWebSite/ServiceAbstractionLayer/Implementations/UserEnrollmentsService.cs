// <copyright file="UserEnrollmentsService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;    
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Business logic for user course enrollments
    /// </summary>
    public class UserEnrollmentsService : IUserEnrollmentsService
    {
        /// <summary>
        /// Readonly instance of <see cref="IDataAccessFactory"/> from services container
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserEnrollmentsService"/>
        /// </summary>
        public UserEnrollmentsService(
            IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc />
        public async Task RemoveUserCourseEnrollmentAsync(
            int courseId,
            int userId,
            int currentContextUserId)
        {
            var courseDataObj = this.dataAccessFactory.GetCourseInstance();
            var course = await courseDataObj.GetAsync(courseId);

            // De-enrollment for auto-enrollment is an invalid operation
            if ((int)course.CourseRegistrationFlow == (int)CourseRegistrationFlow.OpenToAll)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorRemoveCourseEnrollmentAutoEnroll);
            }

            // check if the user enrollment is via group
            // if so, then block de-enrollment. The course should be de-enrolled
            // only when the user is de-assigned from the group
            var isUserEnrolledToCourseViaGroup = await courseDataObj.CheckUserCourseEnrollmentViaGroupAsync(courseId, userId);
            if (isUserEnrolledToCourseViaGroup)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorRemoveCourseEnrollmentGroupEnroll);
            }

            var userCourseEnrollmentDataObj = this.dataAccessFactory.GetCourseUserInstance();
            userCourseEnrollmentDataObj.RemoveUserFromCourse(courseId, userId, currentContextUserId);
        }

        /// <inheritdoc />
        public async Task RemoveUserLearningPathEnrollmentAsync(
            int learningPathId,
            int userId,
            int currentContextUserId)
        {            
            var learningPathDataObj = this.dataAccessFactory.GetLearningPathInstance(dataAccessFactory);
            var learningPath = await learningPathDataObj.GetLearningPathByIdAsync(learningPathId);

            // check if the user enrollment is via group
            // if so, then block de-enrollment. The learning path should be de-enrolled
            // only when the user is de-assigned from the group
            var learningPathUserDataObj = this.dataAccessFactory.GetLearningPathGroupInstance(dataAccessFactory);
            var isUserEnrolledToLearningPathViaGroup = await learningPathUserDataObj.CheckUserLearningPathEnrollmentViaGroupAsync(learningPathId, userId);
            if (isUserEnrolledToLearningPathViaGroup)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorRemoveLearningPathEnrollmentGroupEnroll);
            }

            var userLearningPathEnrollmentDataObj = this.dataAccessFactory.GetLearningPathUserInstance();
            userLearningPathEnrollmentDataObj.RemoveLearningPathUsers(learningPathId, new List<int> { userId });
        }

        /// <inheritdoc />
        public async Task SelfEnrollmentToCourseAsync(int userId, int courseId)
        {
            var courseDataObj = dataAccessFactory.GetCourseInstance();
            var course = await courseDataObj.GetAsync(courseId);

            // if the registration flow for the course is not self-enroll
            // block registration
            if (!course.CourseRegistrationFlow.Equals((int)CourseRegistrationFlow.SelfSignup))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorSelfEnrollWrongCourseRegistrationFlow);
            }

            await this.dataAccessFactory.GetCourseUserInstance().AssignCourseToUsersAsync(courseId, new List<int> { userId });
        }

        /// <inheritdoc />
        public async Task<bool> IsAuthorizedForLearningPathOperationsAsync(int learningPathId, int currentContextUserId)
        {
            // if user is learning path admin,
            // the learning path admin mapping store will definitely have (learningPathId, userId) entry
            // hence role check is not required here. This is a policy based check.            
            var learningPathAdminDataObj = this.dataAccessFactory.GetLearningPathAdminInstance(dataAccessFactory);
            return await learningPathAdminDataObj.IsLearningPathAdminAsync(learningPathId, currentContextUserId);
        }
    }
}
