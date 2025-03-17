using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using System.Data.Entity.Core.Objects;

namespace Tests
{
    public class TestEntities
    {
        private TestEntities()
        {
        }
        public MLXUser SuperAdmin { get; private set; }

        public int SuperAdminId { get; private set; }

        public spEnsureUserAdded_Result UniversityAdmin { get; private set; }
        public spEnsureUserAdded_Result CollegeAdmin { get; private set; }
        public spEnsureUserAdded_Result SubCollegeAdmin { get; private set; }
        public spEnsureUserAdded_Result CourseAdmin { get; private set; }
        public spEnsureUserAdded_Result Student { get; private set; }

        public Organization University { get; private set; }
        public Offer College { get; private set; }
        public Offer SubCollege { get; private set; }
        public Course Course { get; private set; }

        public MlxContainer Db { get; private set; }

        public string UnitTestItemsSuffix { get; private set; }

        public const string UnitTestLogoUrl = "http://tse1.mm.bing.net/th?id=OIP.M126a1755aec40030d1118ddbb667b7cfH0&pid=15.1";

        //1 AuthenticatedAnon, 2 Learner, 4 Instructor, 8 ContentAuthor, 16 ReportsAdministrator, 32 Admin, 64 Super Admin
        public const int InstructorBitmask = 4;
        public const int AdminBitMask = 32;
        public const int SuperAdminBitMask = 64;

        public void Init()
        {
            this.UnitTestItemsSuffix = " UT " + DateTime.Now.ToString();
            this.Db = new MlxContainer();

            // Create Super Admin
            var wasInserted = new ObjectParameter("wasInserted", false);

            var result = Db.spEnsureUserAdded("0", "", "superadmin@test.com", "SuperAdmin", "Tester", "", wasInserted);
            this.SuperAdminId = result.First().UserId;
            this.SuperAdmin = Db.MLXUser.First(u => u.UserID == this.SuperAdminId);

            if ((this.SuperAdmin.RoleTypeBitMaskList & 64) != 64)
            {
                this.SuperAdmin.RoleTypeBitMaskList = 119;
                Db.SaveChanges();
            }

            // Create University
            var universityName = "University" + UnitTestItemsSuffix;
            Db.spAddOrganization(universityName, UnitTestLogoUrl, this.SuperAdminId);
            this.University = Db.Organization.First(o => o.OrganizationName == universityName);

            // Create University Admin
            var orgAdminResult = Db.spEnsureUserAdded("0", "", "orgadmin@test.com", "UniversityAdmin", "Tester", "", wasInserted);
            this.UniversityAdmin = orgAdminResult.ToList().First();
            Db.spAddOrganizationAdmin("orgadmin@test.com", this.University.OrganizationID, this.SuperAdminId).ToList();
            var admin = Db.MLXUser.First(u => u.EmailAddress == "orgadmin@test.com");
            Assert.IsTrue((admin.RoleTypeBitMaskList & TestEntities.AdminBitMask) == TestEntities.AdminBitMask);

            // Create College
            var collegeName = "College1 for " + universityName;
            Db.spAddCollegeToOrganization(this.University.OrganizationID, -1, collegeName, this.UniversityAdmin.UserId, UnitTestLogoUrl);
            this.College = Db.Offer.First(o => o.OfferName == collegeName);

            // Create College Admin
            var collegeAdminResult = Db.spEnsureUserAdded("0", "", "offeradmin@test.com", "CollegeAdmin", "Tester", "", wasInserted);
            this.CollegeAdmin = collegeAdminResult.First();
            Db.spAddOfferAdmin("offeradmin@test.com", this.College.OfferID, this.UniversityAdmin.UserId).ToList();

            // Create SubCollege
            var subCollegeName = "SubCollege1 for " + collegeName;
            Db.spAddCollegeToOrganization(this.University.OrganizationID, this.College.OfferID, subCollegeName, this.CollegeAdmin.UserId, UnitTestLogoUrl);
            this.SubCollege = Db.Offer.First(o => o.OfferName == subCollegeName);

            // Create SubCollege Admin
            var subCollegeAdminResult = Db.spEnsureUserAdded("0", "", "subofferadmin@test.com", "SubCollegeAdmin", "Tester", "", wasInserted);
            this.SubCollegeAdmin = subCollegeAdminResult.First();
            Db.spAddOfferAdmin("subofferadmin@test.com", this.SubCollege.OfferID, this.CollegeAdmin.UserId).ToList();

            // Create Course
            var courseName = "Course For " + collegeName;
            var courseIdParam = new ObjectParameter("courseId", 0);
            Db.spCreateMasterCourse(courseName, courseName, this.College.OfferID, UnitTestLogoUrl, this.CollegeAdmin.UserId, courseIdParam);
            var courseId =Convert.ToInt32(courseIdParam.Value) ; 
            Assert.IsTrue(courseId != 0);
            this.Course = Db.Course.First(p => p.CourseID == courseId);

            // Create course admin
            var courseAdminResult = Db.spEnsureUserAdded("0", "", "courseadmin@test.com", "CourseAdmin", "Tester", "", wasInserted);
            this.CourseAdmin = courseAdminResult.First();
            Db.spAddCourseInstructor("courseadmin@test.com", this.Course.CourseID, this.CollegeAdmin.UserId).ToList();

            // Create Student
            var userAddResult = Db.spEnsureUserAdded("0", "", "nonadmin@test.com", "User", "Tester", "", wasInserted);
            this.Student = userAddResult.First();

            // Register user to course
            Db.spEnrollUser(this.Student.UserId, this.Course.CourseID, "");
        }

        private static TestEntities s_instance;
        public static TestEntities GetInstance()
        {
            if (s_instance == null)
            {
                s_instance = new TestEntities();
                s_instance.Init();
            }
            return s_instance;
        }
    }
}
;