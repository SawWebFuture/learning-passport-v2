//-------------------------------------------------------------------------------------
// <copyright file="DBHelper.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper
{
    using System;
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using Entities;
    using Microsoft.Learning.Mlx.DataAccess;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using static Microsoft.Learning.Mlx.Commons.Constants;

    /// <summary>
    /// Methods specific to the SQL Database
    /// </summary>
    public class DBHelper : IDBHelper
    {
        /// <summary>
        /// Database connection string
        /// </summary>
        private string connectionString = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="DBHelper"/> class
        /// </summary>
        /// <param name="connectionString">Database connection string</param>
        public DBHelper(string connectionString)
        {
            this.connectionString = connectionString;
        }

        /// <summary>
        /// Create user entry in the MLXUser table
        /// </summary>
        /// <param name="emailAddress">Email address</param>
        /// <param name="createDateTime">Create date time</param>
        /// <param name="changeDateTime">Change date time</param>
        /// <param name="createdBy">Created by</param>
        /// <param name="isActive">Is Active</param>
        /// <param name="organizationID">Organization ID</param>
        /// <param name="roleTypeBitMaskList">Role type bit mask list</param>
        /// <param name="points">User points</param>
        /// <param name="isReferrer">Is Referrer</param>
        /// <param name="isMsp">Is MSP</param>
        /// <param name="firstName">First name</param>
        /// <param name="lastName">Last name</param>
        /// <returns>Output mlxUser</returns>
        public MLXUser AddUser(string emailAddress, DateTime? createDateTime = default(DateTime?), DateTime? changeDateTime = default(DateTime?), int createdBy = -1, int isActive = 1, int organizationID = 1, int roleTypeBitMaskList = 1, int points = 0, int isReferrer = 0, int isMsp = 0, string firstName = "", string lastName = "")
        {
            MLXUser user = new MLXUser();
            if (!createDateTime.HasValue)
            {
                createDateTime = DateTime.UtcNow;
            }

            if (!changeDateTime.HasValue)
            {
                changeDateTime = DateTime.UtcNow;
            }

            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();

                string queryToSelectUser = @"SELECT UserID, EmailAddress FROM MSLCatalog.MLXUser where EmailAddress = @EmailAddress";
                using (SqlCommand sqlCommand = new SqlCommand(queryToSelectUser, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@EmailAddress", emailAddress);
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        if (rdr.HasRows)
                        {
                            while (rdr.Read())
                            {
                                user.UserID = (int)rdr["UserID"];
                                user.EmailAddress = rdr.GetString(1);
                            }

                            return user;
                        }
                    }
                }

                string query = @"INSERT INTO MSLCatalog.MLXUser (CreateDateTime, ChangeDateTime, CreatedBy, EmailAddress, IsActive, OrganizationID, RoleTypeBitMaskList, Points, IsReferrer, IsMsp, FirstName, LastName)" +
                   " OUTPUT INSERTED.UserID, INSERTED.EmailAddress" +
                   " VALUES (@CreateDateTime, @ChangeDateTime, @CreatedBy, @EmailAddress, @IsActive, @OrganizationID, @RoleTypeBitMaskList, @Points, @IsReferrer, @IsMsp, @FirstName, @LastName)";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", createDateTime);
                    sqlCommand.Parameters.AddWithValue("@ChangeDateTime", changeDateTime);
                    sqlCommand.Parameters.AddWithValue("@CreatedBy", createdBy);
                    sqlCommand.Parameters.AddWithValue("@EmailAddress", emailAddress);
                    sqlCommand.Parameters.AddWithValue("@IsActive", isActive);
                    sqlCommand.Parameters.AddWithValue("@OrganizationID", organizationID);
                    sqlCommand.Parameters.AddWithValue("@RoleTypeBitMaskList", roleTypeBitMaskList);
                    sqlCommand.Parameters.AddWithValue("@Points", points);
                    sqlCommand.Parameters.AddWithValue("@IsReferrer", isReferrer);
                    sqlCommand.Parameters.AddWithValue("@IsMsp", isMsp);
                    sqlCommand.Parameters.AddWithValue("@FirstName", firstName);
                    sqlCommand.Parameters.AddWithValue("@LastName", lastName);

                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            user.UserID = (int)rdr["UserID"];
                            user.EmailAddress = rdr.GetString(1);
                        }
                    }
                }
            }

            return user;
        }

        /// <summary>
        /// Adds the users.
        /// </summary>
        /// <param name="listOfUserEmailAddress">The list of user email address.</param>
        /// <returns>List of users</returns>
        public List<MLXUser> AddUsers(List<string> listOfUserEmailAddress)
        {
            List<MLXUser> result = new List<MLXUser>();
            foreach (var emailAddress in listOfUserEmailAddress)
            {
                result.Add(this.AddUser(emailAddress));
            }

            return result;
        }

        /// <summary>
        /// Delete user entry from MLXUser table
        /// </summary>
        /// <param name="emailAddress">Email Address</param>
        /// <returns>Delete user id</returns>
        public int DeleteUser(string emailAddress)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"SELECT UserId FROM MSLCatalog.MLXUser Where EmailAddress = @EmailAddress;";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@EmailAddress", emailAddress);
                    var userId = sqlCommand.ExecuteScalar();
                    return userId == null ? -1 : this.DeleteUser(Convert.ToInt32(userId));
                }
            }
        }

        /// <summary>
        /// Delete user entry from MLXUser table
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>Deleted user id</returns>
        public int DeleteUser(int userId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"DELETE FROM MSLCatalog.MLXUser WHERE UserId = @UserId";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@UserId", userId);
                    sqlCommand.ExecuteNonQuery();
                }
            }

            return userId;
        }

        /// <summary>
        /// Deletes the users.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>List of deleted users id</returns>
        public List<int> DeleteUsers(List<int> userIds)
        {
            List<int> deletedIds = new List<int>();
            foreach (int userId in userIds)
            {
                deletedIds.Add(this.DeleteUser(userId));
            }

            return deletedIds;
        }

        /// <summary>
        /// Adds the lesson to course.
        /// </summary>
        /// <param name="lessonName">Lesson name</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Returns Lesson</returns>
        public Lesson AddLessonToCourse(string lessonName, int courseId)
        {
            CourseItems courseItem = this.AddCourseItem(courseId);

            return this.AddLesson(lessonName, courseItem.CourseItemId);
        }

        /// <summary>
        /// Adds the lessons.
        /// </summary>
        /// <param name="lessonNames">The lesson names.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>List of lessons</returns>
        public List<Lesson> AddLessonsToCourse(List<string> lessonNames, int courseId)
        {
            List<Lesson> lessonListResponse = new List<Lesson>();
            foreach (string name in lessonNames)
            {
                CourseItems courseItem = this.AddCourseItem(courseId);

                lessonListResponse.Add(this.AddLesson(name, courseItem.CourseItemId));
            }

            return lessonListResponse;
        }

        /// <summary>
        /// Gets all lessons.
        /// </summary>
        /// <returns>List of lessons</returns>
        public List<Lesson> GetAllLessons()
        {
            List<Lesson> lessonListResponse = new List<Lesson>();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string queryToSelectUser = @"SELECT LessonId, Title FROM MSLCatalog.Lesson";
                using (SqlCommand sqlCommand = new SqlCommand(queryToSelectUser, sqlConnection))
                {
                    sqlConnection.Open();
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Lesson lesson = new Lesson();
                            lesson.LessonId = (int)rdr["LessonId"];
                            lesson.Title = rdr.GetString(1);
                            lessonListResponse.Add(lesson);
                        }
                    }
                }
            }

            return lessonListResponse;
        }

        /// <summary>
        /// Gets all quiz.
        /// </summary>
        /// <returns>List of quiz</returns>
        public List<KC> GetAllQuizzes()
        {
            List<KC> quizListResponse = new List<KC>();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string queryToSelectUser = @"SELECT KCId, TotalQuestions FROM MSLCatalog.KC";
                using (SqlCommand sqlCommand = new SqlCommand(queryToSelectUser, sqlConnection))
                {
                    sqlConnection.Open();
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            KC quiz = new KC();
                            quiz.KCId = (int)rdr["KCId"];
                            quiz.TotalQuestions = (int)rdr["TotalQuestions"];
                            quizListResponse.Add(quiz);
                        }
                    }
                }
            }

            return quizListResponse;
        }

        /// <summary>
        /// Gets all offers.
        /// </summary>
        /// <returns>List of offers</returns>
        public List<Offer> GetAllOffers()
        {
            List<Offer> offerListResponse = new List<Offer>();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string queryToSelectUser = @"SELECT OfferID, OfferName FROM MSLCatalog.Offer";
                using (SqlCommand sqlCommand = new SqlCommand(queryToSelectUser, sqlConnection))
                {
                    sqlConnection.Open();
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Offer offer = new Offer();
                            offer.OfferID = (int)rdr["OfferID"];
                            offer.OfferName = rdr.GetString(1);
                            offerListResponse.Add(offer);
                        }
                    }
                }
            }

            return offerListResponse;
        }

        /// <summary>
        /// Gets all courses.
        /// </summary>
        /// <returns>List of courses</returns>
        public List<Course> GetAllCourses()
        {
            List<Course> courseListResponse = new List<Course>();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string queryToSelectUser = @"SELECT CourseID, CourseRegistrationFlow FROM MSLCatalog.Course";
                using (SqlCommand sqlCommand = new SqlCommand(queryToSelectUser, sqlConnection))
                {
                    sqlConnection.Open();
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Course course = new Course();
                            course.CourseID = (int)rdr["CourseID"];
                            course.CourseRegistrationFlow = (byte)rdr["CourseRegistrationFlow"];
                            courseListResponse.Add(course);
                        }
                    }
                }
            }

            return courseListResponse;
        }

        /// <summary>
        /// Gets all users.
        /// </summary>
        /// <returns>List of users</returns>
        public List<MLXUser> GetAllUsers()
        {
            List<MLXUser> userListResponse = new List<MLXUser>();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string queryToSelectUser = @"SELECT UserID, EmailAddress FROM MSLCatalog.MLXUser";
                using (SqlCommand sqlCommand = new SqlCommand(queryToSelectUser, sqlConnection))
                {
                    sqlConnection.Open();
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            MLXUser user = new MLXUser();
                            user.UserID = (int)rdr["UserID"];
                            user.EmailAddress = rdr.GetString(1);
                            userListResponse.Add(user);
                        }
                    }
                }
            }

            return userListResponse;
        }

        /// <summary>
        /// Update course item publish status
        /// </summary>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <param name="publishStatus">Publish status, 1 -> published, 0 -> unpublished</param>
        /// <returns>True if query executed successfully, false otherwise</returns>
        public bool UpdateCourseItemPublishStatus(int courseItemId, int publishStatus)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"UPDATE MSLCatalog.CourseItems SET IsPublished = @publishStatus WHERE CourseItemId = @courseItemId";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@publishStatus", publishStatus);
                    sqlCommand.Parameters.AddWithValue("@courseItemId", courseItemId);
                    return sqlCommand.ExecuteNonQuery() > 0;
                }
            }
        }

        /// <summary>
        /// Update course publish status
        /// </summary>
        /// <param name="courseID">Course ID</param>
        /// <param name="publishStatus">Publish status, 1 -> published, 0 -> unpublished</param>
        /// <returns>True if query executed successfully, false otherwise</returns>
        public bool UpdateCoursePublishStatus(int courseID, int publishStatus)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"UPDATE MSLCatalog.CourseItems SET IsPublished = @publishStatus WHERE CourseID = @courseID";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@publishStatus", publishStatus);
                    sqlCommand.Parameters.AddWithValue("@courseID", courseID);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return false;
                    }
                }

                string courseQuery = @"UPDATE MSLCatalog.Course SET IsPublished = @publishStatus WHERE CourseID = @courseID";
                using (SqlCommand sqlCommand = new SqlCommand(courseQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@publishStatus", publishStatus);
                    sqlCommand.Parameters.AddWithValue("@courseID", courseID);

                    return sqlCommand.ExecuteNonQuery() > 0;
                }
            }
        }

        #region Organization helper methods

        /// <summary>
        /// Add organizations
        /// </summary>
        /// <param name="organizationEntities">List of organization entities</param>
        /// <returns>List of organization entities with created ids</returns>
        public List<OrganizationEntity> AddOrganizations(List<OrganizationEntity> organizationEntities)
        {
            List<OrganizationEntity> createdOrganizations = new List<OrganizationEntity>();

            foreach (OrganizationEntity organizationEntity in organizationEntities)
            {
                var res = this.AddOrganization(organizationEntity.OrganizationName, organizationEntity.IconUrl);
                if (res != null)
                {
                    createdOrganizations.Add(res);
                }
            }

            return createdOrganizations;
        }

        /// <summary>
        /// Add an organization
        /// </summary>
        /// <param name="organizationName">Organization name</param>
        /// <param name="iconUrl">Icon Url</param>
        /// <returns>Created organization</returns>
        public OrganizationEntity AddOrganization(string organizationName, string iconUrl)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();

                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.InsertOrganizationQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OrganizationName", organizationName);
                    sqlCommand.Parameters.AddWithValue("@Logo", iconUrl);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@ChangeDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@CreatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", DefaultUserId);

                    var result = sqlCommand.ExecuteScalar();

                    if (result != null)
                    {
                        return new OrganizationEntity()
                        {
                            OrganizationId = Convert.ToInt32(result),
                            OrganizationName = organizationName,
                            IconUrl = iconUrl
                        };
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        /// <summary>
        /// Delete organizations
        /// </summary>
        /// <param name="organizationIds">List of organization Ids to be deleted</param>
        /// <returns>List of Ids deleted</returns>
        public List<int> DeleteOrganizations(List<int> organizationIds)
        {
            List<int> deletedOrganizations = new List<int>();
            bool result;

            foreach (int organizationId in organizationIds)
            {
                result = this.DeleteOrganization(organizationId);
                if (result)
                {
                    deletedOrganizations.Add(organizationId);
                }
            }

            return deletedOrganizations;
        }

        /// <summary>
        /// Delete organizations
        /// </summary>
        /// <param name="organizationId">List of organization Ids to be deleted</param>
        /// <returns>Boolean value containing the operation status</returns>
        public bool DeleteOrganization(int organizationId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();

                //// Get all offers under this organization
                List<int> offerIdsUnderOrganization = new List<int>();
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.GetOffersUnderOrganization, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OrganizationID", organizationId);
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            offerIdsUnderOrganization.Add((int)rdr["OfferId"]);
                        }
                    }
                }

                //// Delete all offers in this organization
                this.DeleteOffers(offerIdsUnderOrganization);

                //// Delete organization
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteOrganizationQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OrganizationID", organizationId);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        #endregion

        #region Offer helper methods

        /// <summary>
        /// Add offers (L2). 
        /// </summary>
        /// <param name="offerEntities">List of offer entities</param>
        /// <returns>List of offer entities with created ids</returns>
        public List<OfferEntity> AddOffers(List<OfferEntity> offerEntities)
        {
            List<OfferEntity> createdOffers = new List<OfferEntity>();

            foreach (OfferEntity offerEntity in offerEntities)
            {
                var res = this.AddOffer(offerEntity.OrganizationId, offerEntity.OfferName, offerEntity.LogoUrl);
                if (res != null)
                {
                    createdOffers.Add(res);
                }
            }

            return createdOffers;
        }

        /// <summary>
        /// Add a single offer to an organization
        /// </summary>
        /// <param name="organizationId">Organization Id</param>
        /// <param name="offerName">Offer Name</param>
        /// <param name="logoUrl">Logo Url</param>
        /// <returns>Created offer entity</returns>
        public OfferEntity AddOffer(int organizationId, string offerName, string logoUrl)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();
                int offerIdCreated = -1;

                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.InsertOfferQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OfferName", offerName);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@ChangeDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@CreatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@Logo", logoUrl);

                    var response = sqlCommand.ExecuteScalar();

                    if (response != null)
                    {
                        offerIdCreated = Convert.ToInt32(response);
                    }
                    else
                    {
                        return null;
                    }
                }

                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.InsertOfferToOrganizationMappingQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@SubscriptionName", offerName);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@ChangeDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@CreatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@OrganizationID", organizationId);
                    sqlCommand.Parameters.AddWithValue("@OfferID", offerIdCreated);

                    int noOfRowsChanged = sqlCommand.ExecuteNonQuery();
                    if (noOfRowsChanged == 0)
                    {
                        return null;
                    }
                }

                return new OfferEntity()
                {
                    OfferId = offerIdCreated,
                    OfferName = offerName,
                    OrganizationId = organizationId,
                    LogoUrl = logoUrl
                };
            }
        }

        /// <summary>
        /// Delete offers (L2s)
        /// </summary>
        /// <param name="offerIds">List of offer Ids to be deleted</param>
        /// <returns>List of offer Ids deleted</returns>
        public List<int> DeleteOffers(List<int> offerIds)
        {
            List<int> offerIdsDeleted = new List<int>();
            bool result;

            foreach (int offerId in offerIds)
            {
                result = this.DeleteOffer(offerId);
                if (result)
                {
                    offerIdsDeleted.Add(offerId);
                }
            }

            return offerIdsDeleted;
        }

        /// <summary>
        /// Delete offer (L3)
        /// </summary>
        /// <param name="offerId">Offer Id</param>
        /// <returns>Boolean value defining the operation result</returns>
        public bool DeleteOffer(int offerId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();

                //// Remove offer to organization mapping
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteSingleOfferToOrganizationMapping, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OfferID", offerId);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return false;
                    }
                }

                //// Get all products under this offer
                List<int> productIdsUnderOffer = new List<int>();
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.GetProductsUnderOffer, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OfferID", offerId);

                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            productIdsUnderOffer.Add((int)rdr["ProductID"]);
                        }
                    }
                }

                //// Delete all products/courses in this offer
                this.DeleteCourses(productIdsUnderOffer);

                //// Delete offer
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteOfferQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OfferID", offerId);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        #endregion

        #region Course helper methods

        /// <summary>
        /// Add courses (L3)
        /// </summary>
        /// <param name="courseEntities">List of course entities</param>
        /// <returns>List of course entities with created ids</returns>
        public List<CourseEntity> AddCourses(List<CourseEntity> courseEntities)
        {
            List<CourseEntity> createdCourses = new List<CourseEntity>();

            foreach (CourseEntity courseEntity in courseEntities)
            {
                var res = this.AddCourse(courseEntity.CourseName, courseEntity.CourseDescription, courseEntity.IconUrl, courseEntity.OfferId, courseEntity.CourseRegistrationFlow);

                if (res != null)
                {
                    createdCourses.Add(res);
                }
            }

            return createdCourses;
        }

        /// <summary>
        /// Add a single course to an offer
        /// </summary>
        /// <param name="courseName">Course Name</param>
        /// <param name="courseDescription">Course Description</param>
        /// <param name="iconUrl">Icon Url</param>
        /// <param name="offerId">Offer Id</param>
        /// <param name="courseRegistrationFlow">Course Registration Flow</param>
        /// <returns>Course created</returns>
        public CourseEntity AddCourse(string courseName, string courseDescription, string iconUrl, int offerId, Microsoft.Learning.Mlx.Models.CourseRegistrationFlow courseRegistrationFlow)
        {
            int noOfRowsChanged = -1;
            int createdProductId = -1;

            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();

                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.InsertProductQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@ProductName", courseName);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@ChangeDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@CreatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@ProductDesc", courseDescription);
                    sqlCommand.Parameters.AddWithValue("@CourseImage", iconUrl);
                    sqlCommand.Parameters.AddWithValue("@ProductTypeID", (int)ProductType.Course);

                    var response = sqlCommand.ExecuteScalar();

                    if (response != null)
                    {
                        createdProductId = Convert.ToInt32(response);
                    }
                    else
                    {
                        return null;
                    }
                }

                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.InsertOfferProductQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OfferID", offerId);
                    sqlCommand.Parameters.AddWithValue("@ProductID", createdProductId);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@ChangeDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@CreatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", DefaultUserId);

                    noOfRowsChanged = sqlCommand.ExecuteNonQuery();
                    if (noOfRowsChanged == 0)
                    {
                        return null;
                    }
                }

                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.InsertCourseQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseID", createdProductId);
                    sqlCommand.Parameters.AddWithValue("@CourseName", courseName);
                    sqlCommand.Parameters.AddWithValue("@Description", courseDescription);
                    sqlCommand.Parameters.AddWithValue("@CourseRegistrationFlow", (byte)courseRegistrationFlow);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@ChangeDateTime", DateTime.UtcNow);
                    sqlCommand.Parameters.AddWithValue("@CreatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@UpdatedBy", DefaultUserId);
                    sqlCommand.Parameters.AddWithValue("@CourseIconFileURL", iconUrl);

                    noOfRowsChanged = sqlCommand.ExecuteNonQuery();
                    if (noOfRowsChanged == 0)
                    {
                        return null;
                    }
                }
            }

            return new CourseEntity()
            {
                CourseId = createdProductId,
                CourseName = courseName,
                CourseDescription = courseDescription,
                CourseRegistrationFlow = courseRegistrationFlow,
                OfferId = offerId,
                IconUrl = iconUrl
            };
        }

        /// <summary>
        /// Delete courses
        /// </summary>
        /// <param name="courseIds">List of course Ids to be deleted</param>
        /// <returns>Ids of the courses deleted</returns>
        public List<int> DeleteCourses(List<int> courseIds)
        {
            List<int> courseIdsDeleted = new List<int>();
            bool result;

            foreach (int courseId in courseIds)
            {
                result = this.DeleteCourse(courseId);
                if (result)
                {
                    courseIdsDeleted.Add(courseId);
                }
            }

            return courseIdsDeleted;
        }

        /// <summary>
        /// Delete courses
        /// </summary>
        /// <param name="courseId">Course Id to be deleted</param>
        /// <returns>Boolean value containing the operation status</returns>
        public bool DeleteCourse(int courseId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();

                //// Remove all Offer-Product mappings
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteSingleProductOfferMapping, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@ProductID", courseId);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return false;
                    }
                }

                //// Delete Course
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteCourseQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseID", courseId);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return false;
                    }
                }

                //// Delete product
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteProductQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@ProductID", courseId);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        #endregion

        #region User-course mapping helper methods

        /// <summary>
        /// Add users to a course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userIds">List of User Ids</param>
        /// <returns>Id of users successfully added</returns>
        public List<int> AddUsersToCourse(int courseId, List<int> userIds)
        {
            List<int> userIdsAdded = new List<int>();
            bool result;

            foreach (int userId in userIds)
            {
                result = this.AddUserToCourse(courseId, userId);
                if (result)
                {
                    userIdsAdded.Add(userId);
                }
            }

            return userIdsAdded;
        }

        /// <summary>
        /// Add a single user to a course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">User Id</param>
        /// <returns>Boolean value containing the operation success status</returns>
        public bool AddUserToCourse(int courseId, int userId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.SelectCourseUserMappingQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseId", courseId);
                    sqlCommand.Parameters.AddWithValue("@UserId", userId);

                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        if (!rdr.HasRows)
                        {
                            rdr.Close();
                            using (SqlCommand sqlCommand2 = new SqlCommand(DatabaseQueries.InsertUserToCourseQuery, sqlConnection))
                            {
                                sqlCommand2.Parameters.AddWithValue("@CourseId", courseId);
                                sqlCommand2.Parameters.AddWithValue("@UserId", userId);
                                sqlCommand2.Parameters.AddWithValue("@CreatedDate", DateTime.UtcNow);
                                sqlCommand2.Parameters.AddWithValue("@CreatedBy", DefaultUserId);

                                int result2 = sqlCommand2.ExecuteNonQuery();
                                if (result2 == 0)
                                {
                                    return false;
                                }
                            }
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Remove users from course
        /// </summary>
        /// <param name="courseid">Course Id</param>
        /// <param name="userIds">List of user Ids to be removed</param>
        /// <returns>List of user Ids deleted successfully</returns>
        public List<int> RemoveUsersFromCourse(int courseid, List<int> userIds)
        {
            List<int> userIdsRemoved = new List<int>();
            bool result;

            foreach (int userId in userIds)
            {
                result = this.RemoveUserFromCourse(courseid, userId);
                if (result)
                {
                    userIdsRemoved.Add(userId);
                }
            }

            return userIdsRemoved;
        }

        /// <summary>
        /// Remove user from course
        /// </summary>
        /// <param name="courseId">Course Id</param>
        /// <param name="userId">List of user Ids to be removed</param>
        /// <returns>Boolean value containing operation success status</returns>
        public bool RemoveUserFromCourse(int courseId, int userId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteCourseUserMappingQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseId", courseId);
                    sqlCommand.Parameters.AddWithValue("@UserId", userId);

                    int result = sqlCommand.ExecuteNonQuery();
                    if (result == 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        #endregion

        /// <summary>
        /// Add question to question bank
        /// </summary>
        /// <param name="questionContent">Question content</param>
        /// <param name="answer">Answer to question</param>
        /// <param name="answerOptions">Answer options</param>
        /// <param name="questionTypeId">Question type</param>
        /// <param name="isActive">Is active</param>
        /// <param name="isPrivate">Is private</param>
        /// <param name="createDateTime">Create date time</param>
        /// <param name="answerComments">Answer comments</param>
        /// <param name="usageCount">Usage count</param>
        /// <param name="isShuffleAnswers">Is shuffle answers</param>
        /// <param name="weightage">Weightage given to question</param>
        /// <returns>Question ID if successful, -1 otherwise</returns>
        public int AddQuestion(string questionContent, string answer, string answerOptions, int questionTypeId = 2, int isActive = 1, int isPrivate = 0, DateTime? createDateTime = default(DateTime?), string answerComments = "", int usageCount = 0, int isShuffleAnswers = 0, int weightage = 1)
        {
            MLXUser user = this.AddUser("1048523706");
            createDateTime = DateTime.UtcNow;
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"INSERT INTO MSLCatalog.Question (AuthorId, QuestionTypeId, IsActive, IsPrivate, CreateDateTime, QuestionContent, Answer, AnswerOptions, AnswerComments, UsageCount, IsShuffleAnswers, Weightage)" +
                    " OUTPUT INSERTED.QuestionId" +
                    " VALUES (@AuthorId, @QuestionTypeId, @IsActive, @IsPrivate, @CreateDateTime, @QuestionContent, @Answer, @AnswerOptions, @AnswerComments, @UsageCount, @IsShuffleAnswers, @Weightage);";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@AuthorId", user.UserID);
                    sqlCommand.Parameters.AddWithValue("@QuestionTypeId", questionTypeId);
                    sqlCommand.Parameters.AddWithValue("@IsActive", isActive);
                    sqlCommand.Parameters.AddWithValue("@IsPrivate", isPrivate);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", createDateTime);
                    sqlCommand.Parameters.AddWithValue("@QuestionContent", questionContent);
                    sqlCommand.Parameters.AddWithValue("@Answer", answer);
                    sqlCommand.Parameters.AddWithValue("@AnswerOptions", answerOptions);
                    sqlCommand.Parameters.AddWithValue("@AnswerComments", answerComments);
                    sqlCommand.Parameters.AddWithValue("@UsageCount", usageCount);
                    sqlCommand.Parameters.AddWithValue("@IsShuffleAnswers", isShuffleAnswers);
                    sqlCommand.Parameters.AddWithValue("@Weightage", weightage);

                    var result = sqlCommand.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        /// <summary>
        /// Add question to quiz
        /// </summary>
        /// <param name="quizId">Quiz ID</param>
        /// <param name="questionId">Question ID</param>
        /// <param name="displayOrder">Display order</param>
        /// <returns>Quiz question ID if successful, -1 otherwise</returns>
        public int AddQuestionToKC(int quizId, int questionId, int displayOrder = 1)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"INSERT INTO MSLCatalog.KcQuestion (KcId, QuestionId, DisplayOrder)" +
                    " OUTPUT INSERTED.KcQuestionId" +
                    " VALUES (@KcId, @QuestionId, @DisplayOrder);";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@KcId", quizId);
                    sqlCommand.Parameters.AddWithValue("@QuestionId", questionId);
                    sqlCommand.Parameters.AddWithValue("@DisplayOrder", displayOrder);

                    var result = sqlCommand.ExecuteScalar();
                    return result != null
                        && this.UpdateQuestionUsageCount(questionId) != -1
                        && this.UpdateKcTotalQuestions(quizId) != -1
                        ? Convert.ToInt32(result) : -1;
                }
            }
        }

        /// <summary>
        /// Add quiz to course
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="courseId">Course ID</param>
        /// <param name="totalScore">The total score.</param>
        /// <param name="totalQuestions">The total questions.</param>
        /// <param name="createDateTime">The create date time.</param>
        /// <param name="startDateTime">The start date time.</param>
        /// <param name="endDateTime">The end date time.</param>
        /// <param name="isShuffleQuestions">The is shuffle questions.</param>
        /// <param name="isCertificationKc">The is certification quiz.</param>
        /// <param name="canRetakeQuiz">The can retake quiz.</param>
        /// <param name="isAnswerCorrectnessHidden">The is answer correctness hidden.</param>
        /// <param name="isSurvey">The is survey.</param>
        /// <returns>Quiz object</returns>
        public KC AddKcToCourse(string title, int courseId, int totalScore = 100, int totalQuestions = 0, DateTime? createDateTime = default(DateTime?), DateTime? startDateTime = default(DateTime?), DateTime? endDateTime = default(DateTime?), int isShuffleQuestions = 0, int isCertificationKc = 0, int canRetakeQuiz = 0, int isAnswerCorrectnessHidden = 0, int isSurvey = 0)
        {
            CourseItems courseItem = this.AddCourseItem(courseId);

            int quizId = this.AddKC(title, courseItem.CourseItemId, totalScore, totalQuestions, createDateTime, startDateTime, endDateTime, isShuffleQuestions, isCertificationKc, canRetakeQuiz, isAnswerCorrectnessHidden, isSurvey);

            KC quiz = new KC();
            quiz.KCId = quizId;
            quiz.Title = title;
            quiz.CourseItemId = courseItem.CourseItemId;
            return quiz;
        }

        /// <summary>
        /// Add quizzes to course
        /// </summary>
        /// <param name="quizTitles">The quiz titles.</param>
        /// <param name="courseId">Course ID</param>
        /// <returns>List of KC</returns>
        public List<KC> AddKcsToCourse(List<string> quizTitles, int courseId)
        {
            List<KC> quizList = new List<KC>();

            foreach (string title in quizTitles)
            {
                CourseItems courseItem = this.AddCourseItem(courseId);
                KC quiz = new KC();
                quiz.KCId = this.AddKC(title, courseItem.CourseItemId);
                quiz.Title = title;
                quiz.CourseItemId = courseItem.CourseItemId;
                quizList.Add(quiz);
            }

            return quizList;
        }

        /// <summary>
        /// Get learner answers
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="moduleId">Module Id</param>
        /// <returns>List of learner answers</returns>
        public List<LearnerKcAnswersEntity> GetLearnerAnswers(int userId, int moduleId)
        {
            List<LearnerKcAnswersEntity> learnerKcAnswersEntity = new List<LearnerKcAnswersEntity>();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"SELECT CourseId, QuestionId, IsCorrect, Answer, CorrectAnswer" +
                    " FROM MSLCatalog.LearnerKCAnswers WHERE UserId = @UserId AND ModuleId = @ModuleId;";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@UserId", userId);
                    sqlCommand.Parameters.AddWithValue("@ModuleId", moduleId);

                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LearnerKcAnswersEntity entity = new LearnerKcAnswersEntity();
                            entity.CourseId = (int)reader["CourseId"];
                            entity.QuestionId = (int)reader["QuestionId"];
                            entity.IsCorrect = (bool)reader["IsCorrect"];
                            entity.Answer = reader["Answer"].ToString();
                            entity.CorrectAnswer = reader["CorrectAnswer"].ToString();

                            learnerKcAnswersEntity.Add(entity);
                        }
                    }
                }
            }

            return learnerKcAnswersEntity;
        }

        /// <summary>
        /// Get learner progress
        /// </summary>
        /// <param name="userId">User Id</param>
        /// <param name="courseId">Course Id</param>
        /// <param name="moduleId">Module Id</param>
        /// <returns>List of learner progress entity</returns>
        public List<LearnerModuleProgressEntity> GetLearnerProgress(int userId, int courseId, int moduleId)
        {
            List<LearnerModuleProgressEntity> learnerProgress = new List<LearnerModuleProgressEntity>();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"SELECT IsComplete, Score, CompletedDate" +
                    " FROM MSLCatalog.LearnerModuleProgress WHERE UserId = @UserId AND CourseId = @CourseId AND ModuleId = @ModuleId;";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@UserId", userId);
                    sqlCommand.Parameters.AddWithValue("@CourseId", courseId);
                    sqlCommand.Parameters.AddWithValue("@ModuleId", moduleId);

                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LearnerModuleProgressEntity progress = new LearnerModuleProgressEntity();
                            progress.IsComplete = (bool)reader["IsComplete"];
                            var score = reader["Score"];
                            progress.Score = score != null ? (float)score : 0;
                            progress.CompletedDate = (DateTime)reader["CompletedDate"];

                            learnerProgress.Add(progress);
                        }
                    }
                }
            }

            return learnerProgress;
        }

        /// <summary>
        /// Deletes the course item.
        /// </summary>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <returns>
        /// Deleted course item id
        /// </returns>
        public int DeleteCourseItem(int courseItemId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();

                //// Delete course items
                using (SqlCommand sqlCommand = new SqlCommand(DatabaseQueries.DeleteCourseItemsQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseItemId", courseItemId);

                    if (!(sqlCommand.ExecuteNonQuery() > 0))
                    {
                        return -1;
                    }
                }
            }

            return courseItemId;
        }

        /// <summary>
        /// Deletes the course items.
        /// </summary>
        /// <param name="courseItemIds">The course item ids.</param>
        /// <returns>
        /// Deleted course item ids
        /// </returns>
        public List<int> DeleteCourseItems(List<int> courseItemIds)
        {
            List<int> result = new List<int>();
            foreach (int courseItemId in courseItemIds)
            {
                result.Add(this.DeleteCourseItem(courseItemId));
            }

            return result;
        }

        /// <summary>
        /// Add a lesson.
        /// </summary>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <returns>Lesson object</returns>
        private Lesson AddLesson(string lessonName, int courseItemId)
        {
            MLXUser user = this.AddUser("1048523706");
            Lesson lesson = new Lesson();
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"INSERT INTO MSLCatalog.Lesson (AuthorId,Title, Description, Url, AuxPptUrl, AuxVideoUrl, AuxWordUrl, AuxZipUrl, AuxPdfUrl, TotalDuration, Tags, DownloadUrl, ThumbnailUrl,ThumbnailStatus,EncodingStatus,VideoAsset,isProtected,FileType,CourseItemId)" +
                    " OUTPUT INSERTED.LessonId , INSERTED.Title" +
                    " VALUES (@AuthorId,@Title, @Description, @Url, @AuxPptUrl, @AuxVideoUrl, @AuxWordUrl, @AuxZipUrl, @AuxPdfUrl, @TotalDuration, @Tags, @DownloadUrl, @ThumbnailUrl,@ThumbnailStatus,@EncodingStatus,@VideoAsset,@isProtected,@FileType,@CourseItemId)";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@AuthorId", user.UserID);
                    sqlCommand.Parameters.AddWithValue("@Title", lessonName);
                    sqlCommand.Parameters.AddWithValue("@Description", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@Url", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@AuxPptUrl", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@AuxVideoUrl", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@AuxWordUrl", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@AuxZipUrl", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@AuxPdfUrl", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@TotalDuration", 0);
                    sqlCommand.Parameters.AddWithValue("@Tags", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@DownloadUrl", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@ThumbnailUrl", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@ThumbnailStatus", 0);
                    sqlCommand.Parameters.AddWithValue("@EncodingStatus", 0);
                    sqlCommand.Parameters.AddWithValue("@VideoAsset", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@isProtected", false);
                    sqlCommand.Parameters.AddWithValue("@FileType", string.Empty);
                    sqlCommand.Parameters.AddWithValue("@CourseItemId", courseItemId);
                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            lesson.LessonId = (int)rdr["LessonId"];
                            lesson.Title = rdr["Title"].ToString();
                            lesson.CourseItemId = courseItemId;
                        }
                    }
                }
            }

            return lesson;
        }

        /// <summary>
        /// Add Quiz
        /// </summary>
        /// <param name="title">Quiz title</param>
        /// <param name="courseItemId">The course item identifier.</param>
        /// <param name="totalScore">Total score</param>
        /// <param name="totalQuestions">Total questions</param>
        /// <param name="createDateTime">Create date time</param>
        /// <param name="startDateTime">Start date time</param>
        /// <param name="endDateTime">End date time</param>
        /// <param name="isShuffleQuestions">Is shuffle questions</param>
        /// <param name="isCertificationKc">Is certification quiz</param>
        /// <param name="canRetakeQuiz">Can retake quiz</param>
        /// <param name="isAnswerCorrectnessHidden">Answer correctness hidden</param>
        /// <param name="isSurvey">Is survey</param>
        /// <returns>Quiz ID if successful, -1 otherwise</returns>
        private int AddKC(string title, int courseItemId, int totalScore = 100, int totalQuestions = 0, DateTime? createDateTime = default(DateTime?), DateTime? startDateTime = default(DateTime?), DateTime? endDateTime = default(DateTime?), int isShuffleQuestions = 0, int isCertificationKc = 0, int canRetakeQuiz = 0, int isAnswerCorrectnessHidden = 0, int isSurvey = 0)
        {
            MLXUser user = this.AddUser("1048523706");

            createDateTime = DateTime.UtcNow;
            startDateTime = DateTime.UtcNow;
            endDateTime = DateTime.UtcNow;

            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"INSERT INTO MSLCatalog.KC (AuthorId, TotalScore, TotalQuestions, CreateDateTime, StartDateTime, EndDateTime, Title, IsShuffleQuestions, IsCertificationKc, CanRetakeQuiz, IsAnswerCorrectnessHidden, IsSurvey, CourseItemId)" +
                    " OUTPUT INSERTED.KcId" +
                    " VALUES (@AuthorId, @TotalScore, @TotalQuestions, @CreateDateTime, @StartDateTime, @EndDateTime, @Title, @IsShuffleQuestions, @IsCertificationKc, @CanRetakeQuiz, @IsAnswerCorrectnessHidden, @IsSurvey, @CourseItemId);";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@AuthorId", user.UserID);
                    sqlCommand.Parameters.AddWithValue("@TotalScore", totalScore);
                    sqlCommand.Parameters.AddWithValue("@TotalQuestions", totalQuestions);
                    sqlCommand.Parameters.AddWithValue("@CreateDateTime", createDateTime);
                    sqlCommand.Parameters.AddWithValue("@StartDateTime", startDateTime);
                    sqlCommand.Parameters.AddWithValue("@EndDateTime", endDateTime);
                    sqlCommand.Parameters.AddWithValue("@Title", title);
                    sqlCommand.Parameters.AddWithValue("@IsShuffleQuestions", isShuffleQuestions);
                    sqlCommand.Parameters.AddWithValue("@IsCertificationKc", isCertificationKc);
                    sqlCommand.Parameters.AddWithValue("@CanRetakeQuiz", canRetakeQuiz);
                    sqlCommand.Parameters.AddWithValue("@IsAnswerCorrectnessHidden", isAnswerCorrectnessHidden);
                    sqlCommand.Parameters.AddWithValue("@IsSurvey", isSurvey);
                    sqlCommand.Parameters.AddWithValue("@CourseItemId", courseItemId);

                    var result = sqlCommand.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        /// <summary>
        /// Adds the course item.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>Course Item </returns>
        private CourseItems AddCourseItem(int courseId)
        {
            CourseItems courseItem = new CourseItems();
            var result = 0;
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                sqlConnection.Open();
                string query2 = @"SELECT IsNull(MAX(DisplayOrder), 0)  FROM MSLCatalog.CourseItems where CourseId = @CourseId ";
                using (SqlCommand sqlCommand = new SqlCommand(query2, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseId", courseId);
                    result = Convert.ToInt32(sqlCommand.ExecuteScalar());
                }

                string query = @"INSERT INTO MSLCatalog.CourseItems (CourseId, DisplayOrder, IsPublished, IsChild)" +
                    " OUTPUT INSERTED.CourseItemId,INSERTED.CourseId,INSERTED.DisplayOrder,INSERTED.IsPublished,INSERTED.IsChild" +
                    " VALUES (@CourseId, @DisplayOrder, @IsPublished, @IsChild)";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseId", courseId);
                    sqlCommand.Parameters.AddWithValue("@DisplayOrder", result + 1);
                    sqlCommand.Parameters.AddWithValue("@IsPublished", 0);
                    sqlCommand.Parameters.AddWithValue("@IsChild", 0);

                    using (var rdr = sqlCommand.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            courseItem.CourseItemId = (int)rdr["CourseItemId"];
                            courseItem.CourseId = (int)rdr["CourseId"];
                            courseItem.DisplayOrder = (int)rdr["DisplayOrder"];
                            courseItem.IsPublished = (bool)rdr["IsPublished"];
                            courseItem.IsChild = (bool)rdr["IsChild"];
                        }
                    }
                }
            }

            return courseItem;
        }

        /// <summary>
        /// Increment question usage count
        /// </summary>
        /// <param name="questionId">Question ID</param>
        /// <returns>Question ID if successful, -1 otherwise</returns>
        private int UpdateQuestionUsageCount(int questionId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"UPDATE MSLCatalog.Question SET UsageCount = UsageCount + 1 WHERE QuestionId = @QuestionId;";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@QuestionId", questionId);

                    return sqlCommand.ExecuteNonQuery() > 0 ? questionId : -1;
                }
            }
        }

        /// <summary>
        /// Increment total questions in quiz by 1
        /// </summary>
        /// <param name="quizId">Quiz ID</param>
        /// <returns>Quiz ID if successful, -1 otherwise</returns>
        private int UpdateKcTotalQuestions(int quizId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(this.connectionString))
            {
                string query = @"UPDATE MSLCatalog.Kc SET TotalQuestions = TotalQuestions + 1 WHERE KcId = @KcId;";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@KcId", quizId);

                    return sqlCommand.ExecuteNonQuery() > 0 ? quizId : -1;
                }
            }
        }
    }
}