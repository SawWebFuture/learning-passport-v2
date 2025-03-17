// <copyright file="SmartGroupOperationHelperTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Text;

    using FluentAssertions;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Moq;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using Xunit;

    public class SmartGroupOperationHelperTest
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        private readonly SmartGroupOperationHelper smartGroupOperationHelper;

        public SmartGroupOperationHelperTest()
        {
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            smartGroupOperationHelper = new SmartGroupOperationHelper(new Mock<ILogger<SmartGroupOperationHelper>>().Object, mockDataAccessFactory.Object);
        }

        [Fact]
        public void UpdateUserToSmartGroups_User_Addition_Valid_Invoke()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockGroupDAO = new Mock<IGroup>();
            var mockSmartGroupsInOrgList = new Mock<List<GroupInfo>>();
            var eligibleSmartGroups = new List<int> { TestConstants.TestGroupId };
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockUserDAO.Setup(m => m.FilterSmartGroupsForUser(mockSmartGroupsInOrgList.Object, It.IsAny<string>())).Returns(eligibleSmartGroups);
            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(It.IsAny<int>())).Returns(mockSmartGroupsInOrgList.Object);

            List<GroupInfo> smartGroups = new List<GroupInfo>()
            {
                new GroupInfo()
                {
                    GroupId = 1,
                    Rules = TestConstants.TestSmartGroupRule
                }
            };

            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(1)).Returns(smartGroups);
            var learner = TestConstants.TestLearner;
            learner.CustomProfileFields = TestConstants.TestUserCustomProfileFieldValue;
            learner.OrganizationID = TestConstants.TestOrganizationId;

            smartGroupOperationHelper.UpdateUserToSmartGroups(learner, 1);
            mockGroupDAO.Verify(m => m.ImportUserIntoGroups(1, "1", 1), Times.Once);
        }

        [Fact]
        public void UpdateUserToSmartGroups_User_Addition_NoGroupForOrg_Success()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockGroupDAO = new Mock<IGroup>();
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);

            smartGroupOperationHelper.UpdateUserToSmartGroups(TestConstants.TestLearner, 1);
            mockGroupDAO.Verify(m => m.ImportUserIntoGroups(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void UpdateUserToSmartGroups_User_Deletion_Valid_Invoke()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockGroupDAO = new Mock<IGroup>();
            var mockLPGroupDAO = new Mock<ILearningPathGroup>();
            var mockLPUserDAO = new Mock<ILearningPathUser>();
            var mockCourseUserDAO = new Mock<ICourseUser>();
            var mockSmartGroupsInOrgList = new Mock<List<GroupInfo>>();
            var eligibleSmartGroups = new List<int> { TestConstants.TestGroupId };

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);
            List<GroupInfo> smartGroups = new List<GroupInfo>()
            {
                new GroupInfo()
                {
                    GroupId = 1,
                    Rules = JsonConvert.SerializeObject(new RulesObject())
                },
                new GroupInfo()
                {
                    GroupId = 2,
                    Rules = JsonConvert.SerializeObject(new RulesObject())
                }
            };

            Dictionary<int, List<int>> contentDictionary = new Dictionary<int, List<int>>()
            {
                { 1, new List<int>() { 1, 2} },
                { 2, new List<int>() { 3, 4} }
            };
            var learner = TestConstants.TestLearner;
            learner.CustomProfileFields = TestConstants.TestUserCustomProfileFieldValue;
            learner.OrganizationID = TestConstants.TestOrganizationId;
            mockGroupDAO.Setup(m => m.GetSmartGroupsForUser(learner.UserID)).Returns(smartGroups);
            mockGroupDAO.Setup(m => m.GetNonAutoEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>())).Returns(contentDictionary);
            mockLPGroupDAO.Setup(m => m.GetAssignedLearningPathsByGroup(It.IsAny<HashSet<int>>())).Returns(contentDictionary);
            mockUserDAO.Setup(m => m.FilterSmartGroupsForUser(mockSmartGroupsInOrgList.Object, It.IsAny<string>())).Returns(eligibleSmartGroups);
            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(It.IsAny<int>())).Returns(mockSmartGroupsInOrgList.Object);
            mockGroupDAO.Setup(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>() { 1, 2, 3, 4 });
            mockGroupDAO.Setup(mock => mock.GetGroupsForUser(It.IsAny<int>())).Returns(new List<GroupInfo>()
            {
                new GroupInfo()
                {
                    GroupId = 1,
                    GroupName = "testgroup1",
                    GroupDescription = "testgroup1",
                    GroupType = GroupType.Default.ToString()
                },
                new GroupInfo()
                {
                    GroupId = 2,
                    GroupName = "testgroup2",
                    GroupDescription = "testgroup2",
                    Rules = "...",
                    GroupType = GroupType.Default.ToString()
                }
            });
            HashSet<int> groupIdToBeTested = new HashSet<int>
            {
                2
            };
            smartGroupOperationHelper.UpdateUserToSmartGroups(learner, 1);
            mockGroupDAO.Verify(m => m.DeleteUserFromGroups(groupIdToBeTested, 1), Times.Once);
            mockLPUserDAO.Verify(m => m.RemoveLearningPathsUser(It.IsAny<int>(), It.IsAny<HashSet<int>>()), Times.Once);
        }

        [Fact]
        public void UpdateUserToSmartGroups_User_Deletion_NoGroupForOrg_Success()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockGroupDAO = new Mock<IGroup>();
            var mockLPGroupDAO = new Mock<ILearningPathGroup>();
            var mockLPUserDAO = new Mock<ILearningPathUser>();
            var mockCourseUserDAO = new Mock<ICourseUser>();
            var mockSmartGroupsInOrgList = new Mock<List<GroupInfo>>();
            var eligibleSmartGroups = new List<int> { TestConstants.TestGroupId };

            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPGroupDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);

            mockUserDAO.Setup(m => m.FilterSmartGroupsForUser(mockSmartGroupsInOrgList.Object, It.IsAny<string>())).Returns(eligibleSmartGroups);
            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(It.IsAny<int>())).Returns(mockSmartGroupsInOrgList.Object);
            mockGroupDAO.Setup(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>() { 1, 2, 3, 4 });
            mockGroupDAO.Setup(mock => mock.GetGroupsForUser(It.IsAny<int>())).Returns(new List<GroupInfo>()
            {
                new GroupInfo()
                {
                    GroupId = 1,
                    GroupName = "testgroup1",
                    GroupDescription = "testgroup1",
                    GroupType = GroupType.Default.ToString()
                },
                new GroupInfo()
                {
                    GroupId = 2,
                    GroupName = "testgroup2",
                    GroupDescription = "testgroup2",
                    GroupType = GroupType.Default.ToString()
                }
            });

            smartGroupOperationHelper.UpdateUserToSmartGroups(TestConstants.TestLearner, 1);
            mockGroupDAO.Verify(m => m.DeleteUserFromGroups(It.IsAny<HashSet<int>>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void UpdateSmartGroupToUsers_Edit_Rule_For_Existing_User()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockGroupDAO = new Mock<IGroup>();
            var mockSmartGroupsInOrgList = new Mock<List<GroupInfo>>();
            var eligibleSmartGroups = new List<int> { TestConstants.TestGroupId };
            var mockLPGroupDAO = new Mock<ILearningPathGroup>();
            var mockLearningPathUserDAO = new Mock<ILearningPathUser>();
            var mockLearningPathCourse = new Mock<ILearningPathCourse>();
            var mockCourseUserDAO = new Mock<ICourseUser>();
            Dictionary<int, List<int>> contentDictionary = new Dictionary<int, List<int>>()
            {
                { 1, new List<int>() { 1, 2} },
                { 2, new List<int>() { 3, 4} }
            };
            mockDataAccessFactory.Setup(mock => mock.GetCourseUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockCourseUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockDataAccessFactory.Setup(m => m.GetLearningPathGroupInstance(It.IsAny<IDataAccessFactory>(), It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLPGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetLearningPathUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockLearningPathUserDAO.Object);
            mockUserDAO.Setup(m => m.FilterSmartGroupsForUser(mockSmartGroupsInOrgList.Object, It.IsAny<string>())).Returns(eligibleSmartGroups);
            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(It.IsAny<int>())).Returns(mockSmartGroupsInOrgList.Object);
            mockGroupDAO.Setup(mock => mock.GetAdminEnrollSelfEnrollCoursesAssignedToGroups(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>() { 1, 2, 3, 4 });
            mockLPGroupDAO.Setup(m => m.GetAssignedLearningPathsByGroup(It.IsAny<HashSet<int>>())).Returns(contentDictionary);
            mockLearningPathUserDAO.Setup(mock => mock.GetUserLearningPaths(It.IsAny<int>())).Returns(new HashSet<int>());
            mockLearningPathCourse.Setup(mock => mock.GetLearningPathCourses(It.IsAny<HashSet<int>>())).Returns(new HashSet<int>());

            List<GroupInfo> smartGroups = new List<GroupInfo>()
            {
                new GroupInfo()
                {
                    GroupId = 1,
                    Rules = TestConstants.TestSmartGroupRule
                }
            };

            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(1)).Returns(smartGroups);
            List<int> sampleUserIds = new List<int>();
            for (int i = 1; i <= 5000; i++)
            {
                sampleUserIds.Add(i);
            }

            mockGroupDAO.Setup(mock => mock.GetUsersBatchInGroup(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(sampleUserIds);
            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(25000); 

            List<ExtendedGroupUser> groupUsers = new List<ExtendedGroupUser>()
            {
                new ExtendedGroupUser
                {
                    Id = 1,
                    Name = string.Empty,
                    ContactInfo = string.Empty,
                    Status = string.Empty,
                    CustomProfileFields = string.Empty,
                    CustomProfile = new JObject(),
                    CustomProfileKeys = new List<string>(),
                }
            };
            mockUserDAO.Setup(mock => mock.GetOrderedUsers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(groupUsers);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                Content = JsonConvert.SerializeObject(new SmartGroupUserAdditionDeletionMessage
                {
                    CreatorId = 1,
                    RulesJsonString = "...",
                    GroupId = 1,
                    OrgId = 1,
                    FirstRowIndex = 1,
                    PageSize = 1000,
                    UserAdditionScenario = "EDIT_RULES"
                })
            };

            mockUserDAO.Setup(mock => mock.RuleBasedUserFiltration(It.IsAny<List<ExtendedGroupUser>>(), It.IsAny<string>())).Returns(groupUsers);
            smartGroupOperationHelper.UpdateSmartGroupToUsers(JsonConvert.DeserializeObject<SmartGroupUserAdditionDeletionMessage>(queueMessage.Content), It.IsAny<int>());
            mockGroupDAO.Verify(m => m.AddUsersToGroup(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public void UpdateSmartGroupToUsers_Edit_Rule_For_New_User()
        {
            var mockUserDAO = new Mock<IUser>();
            var mockGroupDAO = new Mock<IGroup>();
            var mockSmartGroupsInOrgList = new Mock<List<GroupInfo>>();
            var eligibleSmartGroups = new List<int> { TestConstants.TestGroupId };
            mockDataAccessFactory.Setup(m => m.GetGroupInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockGroupDAO.Object);
            mockDataAccessFactory.Setup(mock => mock.GetUserInstance(It.IsAny<int?>(), It.IsAny<DatabaseType>())).Returns(mockUserDAO.Object);
            mockUserDAO.Setup(m => m.FilterSmartGroupsForUser(mockSmartGroupsInOrgList.Object, It.IsAny<string>())).Returns(eligibleSmartGroups);
            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(It.IsAny<int>())).Returns(mockSmartGroupsInOrgList.Object);

            List<GroupInfo> smartGroups = new List<GroupInfo>()
            {
                new GroupInfo()
                {
                    GroupId = 1,
                    Rules = TestConstants.TestSmartGroupRule
                }
            };

            mockGroupDAO.Setup(m => m.GetAllRuleBasedGroups(1)).Returns(smartGroups);
            mockGroupDAO.Setup(mock => mock.GetUsersBatchInGroup(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(new List<int>());
            mockGroupDAO.Setup(mock => mock.GetTotalUsersInGroup(It.IsAny<int>())).Returns(25000);
            List<ExtendedGroupUser> groupUsers = new List<ExtendedGroupUser>()
            {
                new ExtendedGroupUser
                {
                    Id = 1,
                    Name = string.Empty,
                    ContactInfo = string.Empty,
                    Status = string.Empty,
                    CustomProfileFields = string.Empty,
                    CustomProfile = new JObject(),
                    CustomProfileKeys = new List<string>(),
                }
            };
            mockUserDAO.Setup(mock => mock.GetOrderedUsers(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(groupUsers);

            AsyncTaskExecutorMessage queueMessage = new AsyncTaskExecutorMessage
            {
                AsyncTaskActionType = AsyncTaskActionType.SmartGroupUserUpdation,
                Content = JsonConvert.SerializeObject(new SmartGroupUserAdditionDeletionMessage
                {
                    CreatorId = 1,
                    RulesJsonString = "...",
                    GroupId = 1,
                    OrgId = 1,
                    FirstRowIndex = 1,
                    PageSize = 1000,
                    UserAdditionScenario = "EDIT_RULES"
                })
            };

            mockUserDAO.Setup(mock => mock.RuleBasedUserFiltration(It.IsAny<List<ExtendedGroupUser>>(), It.IsAny<string>())).Returns(groupUsers);
            smartGroupOperationHelper.UpdateSmartGroupToUsers(JsonConvert.DeserializeObject<SmartGroupUserAdditionDeletionMessage>(queueMessage.Content), It.IsAny<int>());
            mockGroupDAO.Verify(m => m.AddUsersToGroup(1, "1", 1), Times.Once);
        }
    }
}
