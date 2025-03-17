using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;

namespace Tests
{
    [TestClass]
    public class CollegeAdminSecurityTests
    {
        private TestEntities testEntities;
        private MlxContainer db;
        private int byUserId;
        private int collegeId;
        [TestInitialize]
        public void Init()
        {
            this.testEntities = TestEntities.GetInstance();
            this.db = this.testEntities.Db;
            this.byUserId = this.testEntities.CollegeAdmin.UserId;
            this.collegeId = this.testEntities.College.OfferID;
        }

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void CollegeAdmin_EnsureFailureOnSuperAdminOperation()
        {
            this.db.spAddOrganization("testing failur", "", byUserId);
        }

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void CollegeAdmin_EnsureFailureOnAdminOfInaccessibleOrg()
        {
            this.db.spRemoveOrganizationAdmin("test@test.test", this.testEntities.University.OrganizationID, byUserId);
        }

        //[TestMethod]
        //[ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        //public void AdminInvalidUniversityFailureCase2()
        //{
        //    this.db.spAddOrganizationAdmin("test@test.test", orgId - 1, byUserId).ToList();
        //}

        [TestMethod]
        public void CollegeAdmin_AddRemoveCollegeAdmins()
        {
            this.db.spAddOfferAdmin("collegeadmin2@test.com", collegeId, byUserId).ToList();
            var acts = this.db.spGetAdminActivity(byUserId, null, collegeId, null, null).ToList();
            Assert.IsTrue(acts.First().ActionType.StartsWith("Add [College] Admin"));

            var adminItem = this.db.OfferAdmins.FirstOrDefault(a => a.AdminEmailId == "collegeadmin2@test.com" && a.OfferId == this.collegeId);
            Assert.IsNotNull(adminItem);
            // Remove is tested towards end

            // Remove self
            //this.db.spRemoveOfferAdmin(this.testEntities.CollegeAdmin.EmailAddress, collegeId, byUserId);
            this.db.spRemoveOfferAdmin(this.testEntities.CollegeAdmin.EmailAddress, collegeId, testEntities.SuperAdminId);

            try
            {
                this.db.spRemoveOfferAdmin("test2@test.com", collegeId, byUserId);
                Assert.Fail("Should not able to remove admin as self is not admin");
            }
            catch (EntityCommandExecutionException)
            { }
            // Ensure role type bitmask
            //var user = this.db.MLXUser.First(u => u.UserID == byUserId);
            //Assert.IsTrue( (user.RoleTypeBitMaskList & TestEntities.AdminBitMask) == 0);

            // add self back
            this.db.spAddOfferAdmin(this.testEntities.CollegeAdmin.EmailAddress, collegeId, testEntities.SuperAdminId).ToList();

            try{
                this.db.spRemoveOfferAdmin("collegeadmin2@test.com", collegeId, byUserId);
                Assert.Fail("Should not able to remove admin who is peer with same privilege");
            }
            catch (EntityCommandExecutionException)
            { }
            this.db.spRemoveOfferAdmin("collegeadmin2@test.com", collegeId, testEntities.SuperAdminId);
            var adminItem2 = this.db.OfferAdmins.FirstOrDefault(a => a.AdminEmailId == "collegeadmin2@test.com" && a.OfferId == collegeId);
            Assert.IsNull(adminItem2);
            var acts2 = this.db.spGetAdminActivity(byUserId, null, collegeId, null, null).ToList();
            Assert.IsTrue(acts2.First().ActionType.StartsWith("Remove [College] Admin"));
        }

        [TestMethod]
        public void CollegeAdmin_AddRemoveCourses()
        {
            var newCourseName = "Course Admin Test 1. " + testEntities.UnitTestItemsSuffix;
            ObjectParameter param = new ObjectParameter("courseId", -1);
            db.spCreateMasterCourse(newCourseName, "desc", this.collegeId, TestEntities.UnitTestLogoUrl, byUserId, param);
            var newCourseId = Convert.ToInt32(param.Value);
            Assert.IsTrue(newCourseId >= 0);

            var acts = db.spGetAdminActivity(byUserId, null, null, newCourseId, null).ToList();
            Assert.IsTrue(acts.Count == 1);
            Assert.IsTrue(acts.First().ActionType.StartsWith("Create"));

            var newCourse = db.Course.FirstOrDefault(c => c.CourseName == newCourseName);
            Assert.IsNotNull(newCourse);

            db.spDeleteCourse(newCourseId, byUserId);
            var newCourse2 = db.Course.FirstOrDefault(c => c.CourseName == newCourseName);
            Assert.IsNull(newCourse2);

            // Currently below will fail because no courseid exists means access check fails. Future$ verify if this is expected behavior.
            //var acts2 = db.spGetAdminActivity(byUserId, null, null, newCourseId, null).ToList();
            //Assert.IsTrue(acts2.Count == 2);
        }

        [TestMethod]
        public void CollegeAdmin_StudentEnrollmentTests()
        {
            var courseId = testEntities.Course.CourseID;
            db.spEnrollUser(testEntities.CollegeAdmin.UserId, courseId, "refCode");
            Assert.IsNotNull(db.CourseUsers.FirstOrDefault(c => c.UserId == testEntities.CollegeAdmin.UserId && c.CourseId == courseId));

            db.spRemoveUserEnrollment(courseId, testEntities.CollegeAdmin.UserId, this.byUserId);
            Assert.IsNull(db.CourseUsers.FirstOrDefault(c => c.UserId == testEntities.CollegeAdmin.UserId && c.CourseId == courseId));
        }
    }
}
