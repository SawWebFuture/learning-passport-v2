// <copyright file="SqlGroupTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Moq;
    using Xunit;

    [Collection("DatabaseTests")]
    public class SqlGroupTest : IDisposable
    {
        private readonly Mock<IDataAccessFactory> mockDataAccessFactory;
        
        private readonly IOrganizationAdmin organizationAdmin;
 
        private readonly DatabaseFixture Fixture;

        private readonly IGroup sqlGroup;

        public SqlGroupTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            mockDataAccessFactory = new Mock<IDataAccessFactory>();
            organizationAdmin = new SqlOrganizationAdmin(DbTestsHelper.GetDatabaseContext());
            this.sqlGroup = new SqlGroup(new Mock<ILogger<DataAccessFactory>>().Object, DbTestsHelper.GetDatabaseContext(), mockDataAccessFactory.Object, null);
        }

        [Fact]
        public void EditGroupDetails_Success()
        {
            // Prepare Data
            string updatedGroupName = "Updated Group Name";
            string updatedGroupDescription = "Updated Group Description";
            Group group = DbTestsHelper.CreateGroup(1, "Another New group");
            int orgId = DbTestsHelper.AddOrganization("New Organization for changing group org");
            MLXUser user = Fixture.User;
            DbTestsHelper.AddOrgAdmin(orgId, user);

            // Mock
            mockDataAccessFactory.Setup(mock => mock.GetOrgAdminInstance(DatabaseType.MSSQL)).Returns(organizationAdmin);

            // DB Call
            this.sqlGroup.EditGroupDetails(updatedGroupName, updatedGroupDescription, group.GroupID, orgId);
            using var context = DbTestsHelper.GetDatabaseContext();
            Group updateGroup = context.Group.FirstOrDefault(g => g.GroupID == group.GroupID);
            IEnumerable<int> existinGroupAdminContactList = context.GroupAdmin.Where(ga => ga.GroupId == group.GroupID).Select(ga => ga.AdminId);

            // Assert
            Assert.Equal(updatedGroupName, updateGroup.GroupName);
            Assert.Equal(updatedGroupDescription, updateGroup.Description);
            Assert.Equal(orgId, updateGroup.OrgId);
            Assert.Contains(user.UserID, existinGroupAdminContactList);
        }

        public void Dispose()
        {
            using var context = DbTestsHelper.GetDatabaseContext();
            context.SaveChanges();
        }
    }
}
