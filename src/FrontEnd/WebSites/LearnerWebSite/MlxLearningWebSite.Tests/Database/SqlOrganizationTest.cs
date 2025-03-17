// <copyright file="SqlOrganizationTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Xunit;

    [Collection("DatabaseTests")]
    public class SqlOrganizationTest : IDisposable
    {
        private readonly SqlOrganization sqlOrganization;

        public SqlOrganizationTest()
        {
            this.sqlOrganization = new SqlOrganization(DbTestsHelper.GetDatabaseContext());
        }

        [Fact]
        public void AddOrgTenantMapping_Success()
        {
            int userId = 1;
            string tenantId = "72f988bf-86f1-41af-91ab-2d7cd011db41";
            string orgName = "Org1";
            string orgDesc = "Org Description";
            int orgId = sqlOrganization.AddOrgTenantMapping(userId, tenantId, orgName, orgDesc);
            Assert.True(orgId > 0);
        }

        [Fact]
        public void AddOrgTenantMapping_Failure_WhenTenantExists()
        {
            int userId = 1;
            string tenantId = "72f988bf-86f1-41af-91ab-2d7cd011db42";
            string org1 = "Org2";
            string org2 = "Org3";

            // Create a valid Org and Tenanat Mapping
            sqlOrganization.AddOrgTenantMapping(userId, tenantId, org1, "Org2 Desc");

            // Trying to create a new mapping with an existing tenantId
            SangamException ex = Assert.Throws<SangamException>(() => sqlOrganization.AddOrgTenantMapping(userId, tenantId, org2, "Org3 Desc"));
            Assert.Equal(string.Format(ErrorResource.ErrorUniqueTenantIdViolation, org1), ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorUniqueTenantIdViolation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Conflict, ex.HttpStatusCode);
        }

        [Fact]
        public void AddOrgTenantMapping_Failute_WhenOrgExists()
        {
            int userId = 1;
            string tenantId1 = "72f988bf-86f1-41af-91ab-2d7cd011db43";
            string tenantId2 = "72f988bf-86f1-41af-91ab-2d7cd011db44";
            string orgName = "OrgName";

            // Create a valid Org and Tenanat Mapping
            sqlOrganization.AddOrgTenantMapping(userId, tenantId1, orgName, "Org Desc");

            // Trying to create a new mapping with an existing org
            SangamException ex = Assert.Throws<SangamException>(() => sqlOrganization.AddOrgTenantMapping(userId, tenantId2, orgName, "Org Desc"));
            Assert.Equal(ErrorResource.ErrorUniqueOrganizationNameViolation, ex.Message);
            Assert.Equal(ErrorResourceCode.ErrorUniqueOrganizationNameViolation, ex.ErrorCode);
            Assert.Equal(HttpStatusCode.Conflict, ex.HttpStatusCode);
        }

        public void Dispose()
        {
        }
    }
}
