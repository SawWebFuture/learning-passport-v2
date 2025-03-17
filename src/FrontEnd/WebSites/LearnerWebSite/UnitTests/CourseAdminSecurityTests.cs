using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;

namespace Tests
{
    [TestClass]
    public class CourseAdminSecurityTests
    {
        private TestEntities testEntities;
        private MlxContainer db;
        private int byUserId;
        private int courseId;
        private int offerId;
        [TestInitialize]
        public void Init()
        {
            this.testEntities = TestEntities.GetInstance();
            this.db = this.testEntities.Db;
            this.byUserId = this.testEntities.CourseAdmin.UserId;
            this.courseId = this.testEntities.Course.CourseID;
            this.offerId = this.testEntities.College.OfferID;
        }

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void CourseAdmin_EnsureFailureOnSuperAdminOperation()
        {
            this.db.spRemoveSuperAdmin("test@test.test", byUserId);
        }

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void CourseAdmin_EnsureFailureOnAdminOfInaccessibleOrg()
        {
            this.db.spAddOrganizationAdmin("test@test.test", this.testEntities.University.OrganizationID, byUserId).ToList();
        }

        //[TestMethod]
        //[ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        //public void AdminInvalidUniversityFailureCase2()
        //{
        //    this.db.spAddOrganizationAdmin("test@test.test", orgId - 1, byUserId).ToList();
        //}

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void CourseAdmin_AddRemoveCourseAdminsFailureCase()
        {
            this.db.spAddCourseInstructor("courseadmin2@test.com", courseId, byUserId).ToList();
            var acts = this.db.spGetAdminActivity(byUserId, null, null, courseId, null).ToList();
            Assert.IsTrue(acts.First().ActionType.StartsWith("Add [Course] Instructor"));

            var adminItem = this.db.CourseInstructors.FirstOrDefault(a => a.InstructorEmailId == "courseadmin2@test.com" && a.CourseId == courseId);
            Assert.IsNotNull(adminItem);
            // Remove is tested towards end

            // Remove self
            this.db.spRemoveCourseInstructor(this.testEntities.CourseAdmin.EmailAddress, courseId, byUserId);

            try
            {
                this.db.spRemoveCourseInstructor("test2@test.com", courseId, byUserId);
                Assert.Fail("Should not able to remove admin as self is not admin");
            }
            catch (EntityCommandExecutionException)
            { }
            // Ensure role type bitmask
            //var user = this.db.MLXUser.First(u => u.UserID == byUserId);
            //Assert.IsTrue( (user.RoleTypeBitMaskList & TestEntities.AdminBitMask) == 0);

            // add self back
            this.db.spAddCourseInstructor(this.testEntities.CourseAdmin.EmailAddress, courseId, testEntities.SuperAdminId).ToList();

            try
            {
                this.db.spRemoveCourseInstructor("courseadmin2@test.com", courseId, byUserId);
                Assert.Fail("Should not able to remove admin who is a peer with same privilege");
            }
            catch (EntityCommandExecutionException)
            { }

            this.db.spRemoveCourseInstructor("courseadmin2@test.com", courseId, testEntities.SuperAdminId);
            var adminItem2 = this.db.CourseInstructors.FirstOrDefault(a => a.InstructorEmailId == "courseadmin2@test.com" && a.CourseId == courseId);
            Assert.IsNull(adminItem2);
            var acts2 = this.db.spGetAdminActivity(byUserId, null, null, courseId, null).ToList();
            Assert.IsTrue(acts2.First().ActionType.StartsWith("Remove [Course] Instructor"));
        }

        [TestMethod]
        public void CourseAdmin_AddRemoveCourse()
        {
            this.db.spAddCourseInstructor("courseadmin2@test.com", courseId, byUserId).ToList();
            var acts = this.db.spGetAdminActivity(byUserId, null, null, courseId, null).ToList();
            Assert.IsTrue(acts.First().ActionType.StartsWith("Add [Course] Instructor"));

            var adminItem = this.db.CourseInstructors.FirstOrDefault(a => a.InstructorEmailId == "courseadmin2@test.com" && a.CourseId == courseId);
            Assert.IsNotNull(adminItem);
            // Remove is tested towards end

            // Remove self
            var adminUserId = testEntities.CollegeAdmin.UserId;
            //this.db.spRemoveCourseInstructor(this.testEntities.CourseAdmin.EmailAddress, courseId, adminUserId);
            this.db.spRemoveCourseInstructor(this.testEntities.CourseAdmin.EmailAddress, courseId, testEntities.SuperAdminId);

            // Ensure role type bitmask
            //var user = this.db.MLXUser.First(u => u.UserID == byUserId);
            //Assert.IsTrue( (user.RoleTypeBitMaskList & TestEntities.AdminBitMask) == 0);

            // add self back
            this.db.spAddCourseInstructor(this.testEntities.CourseAdmin.EmailAddress, courseId, testEntities.SuperAdminId).ToList();


            this.db.spRemoveCourseInstructor("courseadmin2@test.com", courseId, testEntities.SuperAdminId);
            var adminItem2 = this.db.CourseInstructors.FirstOrDefault(a => a.InstructorEmailId == "courseadmin2@test.com" && a.CourseId == courseId);
            Assert.IsNull(adminItem2);
            var acts2 = this.db.spGetAdminActivity(byUserId, null, null, courseId, null).ToList();
            Assert.IsTrue(acts2.First().ActionType.StartsWith("Remove [Course] Instructor"));
        }

        [TestMethod]
        [ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        public void CourseAdmin_EnsureFailureOfCreateCourse()
        {
            var newCourseName = "Course Admin Test 1. " + testEntities.UnitTestItemsSuffix;
            ObjectParameter param = new ObjectParameter("courseId", -1);
            db.spCreateMasterCourse(newCourseName, "desc", this.testEntities.College.OfferID, TestEntities.UnitTestLogoUrl, byUserId, param);
        }

        // TODO: Find out expected behavior here.
        //[TestMethod]
        //[ExpectedException(typeof(System.Data.Entity.Core.EntityCommandExecutionException))]
        //public void CourseAdmin_EnsureFailureOfDeleteCourse()
        //{
        //    db.spDeleteCourse(testEntities.Course.CourseID, byUserId);
        //}


        [TestMethod]
        public void CourseAdmin_StudentEnrollmentTests()
        {
            db.spEnrollUser(testEntities.CourseAdmin.UserId, this.courseId, "refCode");
            Assert.IsNotNull(db.CourseUsers.FirstOrDefault(c => c.UserId == testEntities.CourseAdmin.UserId && c.CourseId == this.courseId));

            db.spRemoveUserEnrollment(this.courseId, testEntities.CourseAdmin.UserId, this.byUserId);
            Assert.IsNull(db.CourseUsers.FirstOrDefault(c => c.UserId == testEntities.CourseAdmin.UserId && c.CourseId == this.courseId));
        }
    }
}
