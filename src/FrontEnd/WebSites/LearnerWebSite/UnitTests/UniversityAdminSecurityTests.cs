using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using System.Data.Entity.Core;

namespace Tests
{
    [TestClass]
    public class UniversityAdminSecurityTests
    {
        private TestEntities testEntities;
        private MlxContainer db;
        private int byUserId;
        private int orgId;
        [TestInitialize]
        public void Init()
        {
            this.testEntities = TestEntities.GetInstance();
            this.db = this.testEntities.Db;
            this.byUserId = this.testEntities.UniversityAdmin.UserId;
            this.orgId = this.testEntities.University.OrganizationID;
        }

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void EnsureFailureOnSuperAdminAdd()
        {
            this.db.spAddSuperAdmin("test@test.test", byUserId).ToList();
        }

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void EnsureFailureOnAdminOfInaccessibleOrg()
        {
            this.db.spAddOrganizationAdmin("test@test.test", orgId + 1, byUserId).ToList();
        }

        //[TestMethod]
        //[ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        //public void AdminInvalidUniversityFailureCase2()
        //{
        //    this.db.spAddOrganizationAdmin("test@test.test", orgId - 1, byUserId).ToList();
        //}

        [TestMethod]
        public void AddRemoveAdmins()
        {
            this.db.spAddOrganizationAdmin("test2@test.com", orgId, byUserId).ToList();
            var acts = this.db.spGetAdminActivity(byUserId, orgId, null, null, null).ToList();
            Assert.IsTrue(acts.First().ActionType.StartsWith("Add"));

            var adminItem = this.db.OrganizationAdmins.First(a => a.AdminEmailId == "test2@test.com" && a.OrganizationId == orgId);
            Assert.IsNotNull(adminItem);

            // Remove self
            //this.db.spRemoveOrganizationAdmin(this.testEntities.UniversityAdmin.EmailAddress, orgId, byUserId);
            this.db.spRemoveOrganizationAdmin(this.testEntities.UniversityAdmin.EmailAddress, orgId, testEntities.SuperAdminId);

            try
            {
                this.db.spRemoveOrganizationAdmin("test2@test.com", orgId, byUserId);
                Assert.Fail("Should not able to remove admin as self is not admin");
            }
            catch (EntityCommandExecutionException)
            { }
            // Ensure role type bitmask
            //var user = this.db.MLXUser.First(u => u.UserID == byUserId);
            //Assert.IsTrue( (user.RoleTypeBitMaskList & TestEntities.AdminBitMask) == 0);

            // add self back
            this.db.spAddOrganizationAdmin(this.testEntities.UniversityAdmin.EmailAddress, orgId, testEntities.SuperAdminId).ToList();

            try { 
                this.db.spRemoveOrganizationAdmin("test2@test.com", orgId, byUserId);
                Assert.Fail("Should not able to remove admin who is a peer with same privilege");
            }
            catch (EntityCommandExecutionException)
            { }

            this.db.spRemoveOrganizationAdmin("test2@test.com", orgId, testEntities.SuperAdminId);
            var adminItem2 = this.db.OrganizationAdmins.FirstOrDefault(a => a.AdminEmailId == "test2@test.com" && a.OrganizationId == orgId);
            Assert.IsNull(adminItem2);
        }

        [TestMethod]
        public void AddRemoveDomains()
        {
            this.db.spAddOrganizationDomain("test.com", orgId, byUserId);
            var item = this.db.OrganizationDomains.First(o => o.EmailDomain == "test.com" && o.OrganizationId == orgId);
            Assert.IsNotNull(item);

            var actItem = this.db.spGetAdminActivity(byUserId, orgId, null, null, null).First();
            Assert.IsTrue(actItem.ActionType == "Add [University] Email Domain");

            this.db.spRemoveOrganizationDomain("test.com", orgId, byUserId);
            var item2 = this.db.OrganizationDomains.FirstOrDefault(o => o.EmailDomain == "test.com" && o.OrganizationId == orgId);
            Assert.IsNull(item2);

            var actItem2 = this.db.spGetAdminActivity(byUserId, orgId, null, null, null).First();
            Assert.IsTrue(actItem2.ActionType == "Remove [University] Email Domain");

        }
    }
}
