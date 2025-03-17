// <copyright file="UserEnrollmentsServiceTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL
{
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Implementations;

    using Moq;
    using Xunit;

    /// <summary>
    /// Unit test suite for <see cref="UserEnrollmentsService"/>
    /// </summary>
    public class UserEnrollmentsServiceTests
    {
        private readonly Mock<ICourse> mockCourseDataObj;
        private readonly Mock<ICourseUser> userCourseEnrollmentDataObj;
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;

        private readonly UserEnrollmentsService userCourseEnrollmentsService;

        public UserEnrollmentsServiceTests()
        {
            this.mockDataAccessFactory = new Mock<IDataAccessFactory>();
            this.mockCourseDataObj = new Mock<ICourse>();
            this.userCourseEnrollmentDataObj = new Mock<ICourseUser>();
            this.userCourseEnrollmentsService = new UserEnrollmentsService(mockDataAccessFactory.Object);
        }

        [Fact]
        public async Task RemoveUserCourseEnrollmentAsync_CourseEnrolledViaGroup_ThrowsExceptionAsync()
        {
            var mockCourseId = 1;
            var mockUserId = 1;

            mockCourseDataObj.Setup(c => c.GetAsync(mockCourseId, It.IsAny<bool>())).ReturnsAsync(
                new CourseDTO { CourseID = mockCourseId, ParentCourseId = mockCourseId, CourseRegistrationFlow = (byte)CourseRegistrationFlow.SelfSignup });

            mockCourseDataObj.Setup(c => c.CheckUserCourseEnrollmentViaGroupAsync(mockCourseId, mockUserId)).ReturnsAsync(true);
            mockDataAccessFactory.Setup(d => d.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDataObj.Object);

            var ex = await Assert.ThrowsAsync<HttpException>(() => userCourseEnrollmentsService.RemoveUserCourseEnrollmentAsync(mockCourseId, mockUserId, 1));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorCode.InvalidRequest.ToString(), ex.Code);
            Assert.Equal("The operation could not be completed as the user is enrolled to the course via group", ex.Message);
        }

        [Fact]
        public async Task RemoveUserCourseEnrollmentAsync_AutoEnrollCourse_InvalidOperation_ThrowsExceptionAsync()
        {
            var mockCourseId = 1;
            var mockUserId = 1;

            mockCourseDataObj.Setup(c => c.GetAsync(mockCourseId, It.IsAny<bool>())).ReturnsAsync(
                new CourseDTO { CourseID = mockCourseId, ParentCourseId = mockCourseId, CourseRegistrationFlow = (byte)CourseRegistrationFlow.OpenToAll });

            mockCourseDataObj.Setup(c => c.CheckUserCourseEnrollmentViaGroupAsync(mockCourseId, mockUserId)).ReturnsAsync(false);
            userCourseEnrollmentDataObj.Setup(c => c.RemoveUserFromCourse(mockCourseId, mockUserId, It.IsAny<int>())).Returns(100);

            mockDataAccessFactory.Setup(d => d.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDataObj.Object);
            mockDataAccessFactory.Setup(d => d.GetCourseUserInstance(It.IsAny<int?>(), DatabaseType.MSSQL)).Returns(userCourseEnrollmentDataObj.Object);

            var ex = await Assert.ThrowsAsync<HttpException>(() => userCourseEnrollmentsService.RemoveUserCourseEnrollmentAsync(mockCourseId, mockUserId, 1));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorCode.InvalidRequest.ToString(), ex.Code);
            Assert.Equal("Course enrollment removal for auto-enrolled courses is an invalid operation", ex.Message);
        }

        [Theory]
        [InlineData(CourseRegistrationFlow.AdminManaged)]
        [InlineData(CourseRegistrationFlow.OpenToAll)]
        public async Task SelfEnrollToCourse_CourseRegistrationFlowNotSelfEnroll_ThrowsExceptionAsync(CourseRegistrationFlow courseRegistrationFlow)
        {
            var mockCourseId = 1;
            var mockUserId = 1;

            mockCourseDataObj.Setup(c => c.GetAsync(mockCourseId, It.IsAny<bool>())).ReturnsAsync(new CourseDTO { CourseID = mockCourseId, CourseRegistrationFlow = (byte)courseRegistrationFlow });
            mockDataAccessFactory.Setup(d => d.GetCourseInstance(It.IsAny<int?>())).Returns(mockCourseDataObj.Object);
            
            var ex = await Assert.ThrowsAsync<HttpException>(() => userCourseEnrollmentsService.SelfEnrollmentToCourseAsync(mockUserId, mockCourseId));

            Assert.Equal(HttpStatusCode.BadRequest, ex.HttpStatus);
            Assert.Equal(ErrorCode.InvalidRequest.ToString(), ex.Code);
            Assert.Equal("The operation failed as the course's registration flow is not set to self enroll", ex.Message);
        }

        [Fact]
        public async Task IsAuthorizedForLearningPathOperations_ContextUserLearningPathAdmin_ReturnsTrueAsync()
        {
            var mockLearningPathId = 1;
            var mockUserId = 1;

            var mockLearningPathAdminDataObj = new Mock<ILearningPathAdmin>();
            mockLearningPathAdminDataObj.Setup(_ => _.IsLearningPathAdminAsync(mockLearningPathId, mockUserId)).ReturnsAsync(true);

            mockDataAccessFactory.Setup(_ => _.GetLearningPathAdminInstance(mockDataAccessFactory.Object, DatabaseType.MSSQL)).Returns(mockLearningPathAdminDataObj.Object);

            var result = await userCourseEnrollmentsService.IsAuthorizedForLearningPathOperationsAsync(mockLearningPathId, mockUserId);
            Assert.True(result);
        }

        [Fact]
        public async Task IsAuthorizedForLearningPathOperations_ContextUserLearningPathAdmin_NoAccessToSpecifiedLearningPath_ReturnsFalseAsync()
        {
            var mockLearningPathId = 1;
            var mockUserId = 1;

            var mockLearningPathAdminDataObj = new Mock<ILearningPathAdmin>();
            mockLearningPathAdminDataObj.Setup(_ => _.IsLearningPathAdminAsync(mockLearningPathId, mockUserId)).ReturnsAsync(false);

            mockDataAccessFactory.Setup(_ => _.GetLearningPathAdminInstance(mockDataAccessFactory.Object, DatabaseType.MSSQL)).Returns(mockLearningPathAdminDataObj.Object);

            var result = await userCourseEnrollmentsService.IsAuthorizedForLearningPathOperationsAsync(mockLearningPathId, mockUserId);
            Assert.False(result);
        }
    }
}
