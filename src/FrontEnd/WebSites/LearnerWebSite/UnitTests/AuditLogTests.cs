using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using System.Data.Entity.Core;
using System.Data.Entity.Core.Objects;

namespace Tests
{
    [TestClass]
    public class AuditLogTests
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
        public void AuditLog_CheckHierarchyOfLogs()
        {
            // do operation at course level
            db.spAddCourseInstructor("courseAdmin234@test.com", testEntities.Course.CourseID, testEntities.CollegeAdmin.UserId).ToList();

            // college admin
            var acts1 = db.spGetAdminActivity(testEntities.CollegeAdmin.UserId, null, testEntities.College.OfferID, null, null).ToList();
            Assert.IsTrue(acts1.First().ActionType.StartsWith("Add [Course] Instructor"));

            // university admin
            var acts2 = db.spGetAdminActivity(testEntities.UniversityAdmin.UserId, testEntities.University.OrganizationID, null, null, null).ToList();
            Assert.IsTrue(acts2.First().ActionType.StartsWith("Add [Course] Instructor"));

            var acts3 = db.spGetAdminActivity(testEntities.SuperAdminId, null, null, null, null).ToList();
            Assert.IsTrue(acts3.First().ActionType.StartsWith("Add [Course] Instructor"));

        }

    }       
}
