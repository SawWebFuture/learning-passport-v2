// ***********************************************************************************
// <copyright file="SqlCourseUserTest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Infrastructure;
    using System.Data.SqlClient;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Xunit;

    [Collection("DatabaseTests")]
    public class SqlCourseUserTest : IDisposable
    {
        private readonly DatabaseFixture Fixture;

        private readonly ICourseUser sqlCourseUser;

        public SqlCourseUserTest(DatabaseFixture fixture)
        {
            this.Fixture = fixture;
            sqlCourseUser = new SqlCourseUser(DbTestsHelper.GetDatabaseContext(), 15);
        }

        [Fact]
        public void CheckIfCourseUsersExists_ShouldReturnTrue_CourseUserExists()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.AddCourseUser(course, Fixture.User);
            var result = sqlCourseUser.CheckIfCourseUsersExists(Fixture.User.UserID, course.CourseID);
            Assert.True(result);
        }

        [Fact]
        public void CheckIfCourseUsersExists_ShouldReturnFalse_CourseUserDoesntExist()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            DbTestsHelper.AddCourseUser(course, Fixture.User);
            var result = sqlCourseUser.CheckIfCourseUsersExists(Fixture.User.UserID + 100, course.CourseID);
            Assert.False(result);
        }

        [Fact]
        public void AddCourseUsers_ShouldAdd_BothCourseAndUserExists()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            var user = DbTestsHelper.CreateUser("TestCourseUser3", 1);
            List<CourseUsers> courseUserList = new List<CourseUsers>()
            {
                {
                    new CourseUsers()
                    {
                        CourseId = course.CourseID,
                        UserId = user.UserID,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
            Assert.False(DbTestsHelper.CheckIfCourseUserExists(course.CourseID, user.UserID));
            sqlCourseUser.AddCourseUsers(courseUserList);
            Assert.True(DbTestsHelper.CheckIfCourseUserExists(course.CourseID, user.UserID));
        }

        [Fact]
        public void AddCourseUsers_ShouldNotAdd_UserDoesntExist()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            MLXUser user = DbTestsHelper.CreateUser("TestCourseUser4", 1);
            List<CourseUsers> courseUserList = new List<CourseUsers>()
            {
                {
                    new CourseUsers()
                    {
                        CourseId = course.CourseID,
                        UserId = user.UserID + 100,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
            Assert.False(DbTestsHelper.CheckIfCourseUserExists(course.CourseID, user.UserID + 100));
            var ex = Assert.Throws<DbUpdateException>(() => sqlCourseUser.AddCourseUsers(courseUserList));
            Assert.NotNull(ex);
        }

        [Fact]
        public void AddCourseUsers_ShouldNotAdd_CourseDoesntExist()
        {
            Course course = DbTestsHelper.CreateCourse(2, true);
            MLXUser user = DbTestsHelper.CreateUser("TestCourseUser5", 1);
            List<CourseUsers> courseUserList = new List<CourseUsers>()
            {
                {
                    new CourseUsers()
                    {
                        CourseId = course.CourseID + 100,
                        UserId = user.UserID,
                        CreatedDate = DateTime.UtcNow
                    }
                }
            };
            Assert.False(DbTestsHelper.CheckIfCourseUserExists(course.CourseID + 100, user.UserID));
            var ex = Assert.Throws<DbUpdateException>(() => sqlCourseUser.AddCourseUsers(courseUserList));
            Assert.NotNull(ex);
        }

        /// <summary>
        /// Cleanup all tables post the run.
        /// [TODO]:: find a better way to do this.
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseUsers");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.MLXUser where UserID > 4");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.AuditLog");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Lesson");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.KC");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseItems");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseInstructors");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OrganizationAdmins");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.CourseUsers");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.OfferProduct");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Offer");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Course");
            dbContext.Database.ExecuteSqlCommand("DELETE FROM MSLCatalog.Product");
            dbContext.SaveChanges();
        }
    }
}
