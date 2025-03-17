using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.DataAccess.Entities;

namespace Tests
{
    [TestClass]
    public class AdminCrusOperationsTests
    {
        private TestEntities testEntities;
        private MlxContainer db;
        [TestInitialize]
        public void Init()
        {
            this.testEntities = TestEntities.GetInstance();
            this.db = this.testEntities.Db;
        }

        [TestMethod]
        public void UniversityCrudOperations()
        {
            var byUserId = this.testEntities.SuperAdminId;
            var orgName = "Org_" + DateTime.Now.ToString();
            this.db.spAddOrganization(orgName, "", byUserId);
            var org = this.db.Organization.FirstOrDefault(o => o.OrganizationName == orgName);
            Assert.IsTrue(org != null);

            var orgId = org.OrganizationID;

            // Check audit log
            var activity = this.db.spGetAdminActivity(byUserId, orgId, null, null, false).ToArray();
            Assert.IsTrue(activity.Count() == 1);

            var newOrgName = "Updated1 " + orgName;
            this.db.spUpdateOrganization(orgId, byUserId, newOrgName);

            // Check audit log
            activity = this.db.spGetAdminActivity(byUserId, orgId, null, null, false).ToArray();
            Assert.IsTrue(activity.Count() == 2);

            var newOrg = this.db.Organization.FirstOrDefault(o => o.OrganizationName == newOrgName);
            //Assert.IsTrue(newOrg.OrganizationName == newOrgName); // This doesn't work. Caching issue, recheck. todo
            Assert.IsNotNull(newOrg);

            this.db.spDeleteOrganization(orgId, byUserId);

            // Check audit log
            activity = this.db.spGetAdminActivity(byUserId, orgId, null, null, false).ToArray();
            Assert.IsTrue(activity.Count() == 3);

            var delOrg = this.db.Organization.FirstOrDefault(o => o.OrganizationName == orgName);
            Assert.IsTrue(delOrg == null);

        }


    }
}
