// <copyright file="GroupControllerTests.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace MlxLearningWebSite.Tests.API
{
    using System.Collections.Generic;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.FrontEnd.API;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    using Moq;

    using Xunit;

    /// <summary>
    /// Unit tests for <see cref="GroupController"/> class.
    /// </summary>
    public class GroupControllerTests
    {
        private readonly GroupController groupController;

        private readonly Mock<IGroupServiceInternal> mockGroupService;

        private readonly Mock<IOrganizationServiceInternal> mockOrganizationServiceInternal;

        private readonly Mock<AuthorizationManager> mockAccessCheck;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupControllerTests"/> class.
        /// </summary>
        public GroupControllerTests()
        {
            mockGroupService = new Mock<IGroupServiceInternal>();
            mockOrganizationServiceInternal = new Mock<IOrganizationServiceInternal>();
            var mockDataAccessFactory = new Mock<IDataAccessFactory>();
            mockAccessCheck = new Mock<AuthorizationManager>(mockDataAccessFactory.Object);
            groupController = new GroupController(
                new Mock<ILogger<GroupController>>().Object,
                mockGroupService.Object,
                mockOrganizationServiceInternal.Object,
                null,
                null,
                mockAccessCheck.Object)
            {
                ControllerContext = new ControllerContext()
            };
            groupController.ControllerContext.HttpContext = new DefaultHttpContext();
        }

        [Fact]
        public async Task UpdateGroupRules_ReturnForbidden_UserIsGroupAdminAsync()
        {
            var mockRulesObject = new Mock<UpdateRulesObject>();
            mockRulesObject.Object.Scenario = "CREATE_GROUP";
            mockGroupService.Setup(m => m.CanCreateOrEditSmartGroup()).Returns(false);
            var result = await groupController.UpdateGroupRulesAsync(It.IsAny<int>(), mockRulesObject.Object);

            Assert.IsType<ForbidResult>(result);
            mockGroupService.Verify(m => m.UpdateGroupRulesAsync(It.IsAny<int>(), mockRulesObject.Object.RulesObject, false), Times.Never);
        }

        [Fact]
        public async Task UpdateGroupRules_ReturnNoContent_UserIsSuperAdminAsync()
        {
            var mockRulesObject = new Mock<UpdateRulesObject>();
            mockRulesObject.Object.Scenario = "CREATE_GROUP";
            mockGroupService.Setup(m => m.CanCreateOrEditSmartGroup()).Returns(true);
            var result = await groupController.UpdateGroupRulesAsync(It.IsAny<int>(), mockRulesObject.Object);

            Assert.IsType<NoContentResult>(result);
            mockGroupService.Verify(m => m.UpdateGroupRulesAsync(It.IsAny<int>(), mockRulesObject.Object.RulesObject, false), Times.Once);
        }

        [Fact]
        public async Task GetGroupCategoriesAndCoursesAsync_InvalidGroupIdAsync()
        {
            int groupId = -1;

            mockGroupService.Setup(mock => mock.FindGroupById(groupId)).Throws(
                new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Group validation failed."));

            var mockGroupController = new Mock<GroupController>(mockGroupService.Object, null, null, null);

            // Assert
            await Assert.ThrowsAsync<HttpException>(() => groupController.GetGroupCategoriesAndCoursesAsync(groupId));
            mockGroupService.Verify(mock => mock.GetGroupCategoriesAndCoursesAsync(TestConstants.GetDefaultOrganization(), It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetCategoriesAndCourses_SuccessAsync()
        {
            var groupId = 1;
            var mockGroup = new GroupInfo { GroupId = groupId, OrganizationId = TestConstants.DefaultOrganizationId };
            var org = TestConstants.GetDefaultOrganization();
            var orgId = TestConstants.DefaultOrganizationId;

            var homeModel = TestConstants.PrepareHomeModel();
            var categoryCourseInfo = TestConstants.GetCategoryCourseInfo();
            var restrictCourse = true;

            mockGroupService.Setup(gs => gs.FindGroupById(groupId)).Returns(mockGroup);
            mockOrganizationServiceInternal.Setup(os => os.FindOrganizationById(orgId)).Returns(org);

            mockGroupService.Setup(gs => gs.FindGroupById(groupId)).Returns(mockGroup);
            mockGroupService.Setup(gs => gs.GetGroupCategoriesAndCoursesAsync(org, groupId, It.IsAny<string>())).ReturnsAsync(homeModel);
            mockGroupService.Setup(gs => gs.PrepareCategoryCourseInfoResponse(homeModel, restrictCourse)).Returns(categoryCourseInfo);
            mockAccessCheck.Setup(m => m.CanPerformOrganizationAdminOperationsAsync(org.Id, It.IsAny<string>(), It.IsAny<HashSet<string>>())).ReturnsAsync(true);

            var resp = (OkObjectResult)await groupController.GetCategoriesAndCoursesV2Async(groupId, restrictCourse);

            // ObjectResult
            // Assert
            Assert.Equal(((int)HttpStatusCode.OK).ToString(), resp.StatusCode.ToString());
            Assert.Equal(resp.Value, categoryCourseInfo);

            mockGroupService.Verify(mock => mock.GetGroupCategoriesAndCoursesAsync(It.IsAny<OrganizationDTO>(), It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }
    }
}
