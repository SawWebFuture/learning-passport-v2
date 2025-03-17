// ***********************************************************************************
// <copyright file="DbTestsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ************************************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;

    using Moq;
    using Newtonsoft.Json;
    using Course = Microsoft.Learning.Mlx.DataAccess.Entities.Course;
    using KC = Microsoft.Learning.Mlx.DataAccess.Entities.KC;
    using Lesson = Microsoft.Learning.Mlx.DataAccess.Entities.Lesson;
    using Question = Microsoft.Learning.Mlx.DataAccess.Entities.Question;
    using UserStatus = Microsoft.Learning.Mlx.DataAccess.Entities.UserStatus;

    /// <summary>
    /// Helper class for entity Database entity creation. 
    /// Should be used to add helper code required for different DB entities creation.
    /// </summary>
    public class DbTestsHelper
    {
        public static MlxContainer GetDatabaseContext()
        {
            return new MlxContainer(DatabaseFixture.EFConnectionString);
        }

        public static IDataAccessFactory GetDataAccessFactory()
        {
            return new Mock<IDataAccessFactory>().Object;
        }

        public static MLXUser CreateUser(string userName, int roleBitMask)
        {
            using var dbContext = GetDatabaseContext();
            MLXUser user = new MLXUser
            {
                FirstName = "First",
                LastName = "Last",
                OrganizationID = 1,
                EmailAddress = userName,
                RoleTypeBitMaskList = roleBitMask,
                CreatedBy = -1,
                UpdatedBy = -1,
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                ProfilePicUrl = "{ ContentEndpoint }/ userimages / ProfileLaxman_bo7iw0c96wqsr1l2.png",
                CustomProfileFields = "{\"2\":\"Mumbai\",\"3\":\"Red\"}"
            };
            dbContext.MLXUser.Add(user);
            dbContext.SaveChanges();
            return user;
        }

        public static Offer CreateOffer()
        {
            using var dbContext = GetDatabaseContext();
            Offer offer = new Offer
            {
                OfferDesc = "Desc",
                OfferName = "Offer",
                LocalizedOfferNames = string.Empty,
                DefaultLanguageCode = "en-US",
                OrgId = 1,
                CreatedBy = "adminUser",
                UpdatedBy = "adminUser",
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                Uuid = Guid.NewGuid()
            };
            dbContext.Offer.Add(offer);
            dbContext.SaveChanges();
            return offer;
        }

        public static void AddCourseUser(Course course, MLXUser user)
        {
            using var dbContext = GetDatabaseContext();
            if (course.CourseRegistrationFlow != 1)
            {
                CourseUsers cu = new CourseUsers
                {
                    CourseId = course.CourseID,
                    UserId = user.UserID,
                    CreatedDate = DateTime.UtcNow
                };
                dbContext.CourseUsers.Add(cu);
                dbContext.SaveChanges();
            }
        }

        public static Course CreateCourse(byte courseRegistrationFlow, bool isPublished = true, int parentCourseId = 0, int contentLanguage = 1033, Microsoft.Learning.Mlx.Models.CertificateStatus certificateStatus = Microsoft.Learning.Mlx.Models.CertificateStatus.NotApplicable)
        {
            Offer offer = CreateOffer();
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            Product product = new Product
            {
                ProductName = "Product",
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                CreatedBy = -1,
                UpdatedBy = -1,
                ProductTypeID = 3,
                IsActive = true
            };
            dbContext.Product.Add(product);
            dbContext.SaveChanges();

            Course course = new Course
            {
                CourseID = product.ProductID,
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                CreatedBy = -1,
                UpdatedBy = -1,
                CourseStatusID = 6,
                CourseRegistrationFlow = courseRegistrationFlow,
                IsPublished = isPublished,
                OrgId = 1,
                ParentCourseId = parentCourseId,
                ContentLanguage = contentLanguage,
                CertificateStatus = (byte)certificateStatus,
                ImportContentType = 3,
                Uuid = Guid.NewGuid()
            };
            dbContext.Course.Add(course);
            dbContext.SaveChanges();

            if (parentCourseId == 0)
            {
                course.ParentCourseId = course.CourseID;
                dbContext.SaveChanges();
            }

            OfferProduct offerProduct = new OfferProduct
            {
                OfferID = offer.OfferID,
                CourseID = course.CourseID,
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                CreatedBy = -1,
                UpdatedBy = "admin"
            };
            dbContext.OfferProduct.Add(offerProduct);
            dbContext.SaveChanges();

            return course;
        }

        public static Microsoft.Learning.Mlx.DataAccess.Entities.Lesson AddLessonToCourse(Course course, bool isPublished = false)
        {
            using var dbContext = GetDatabaseContext();
            CourseItems courseItem = new CourseItems
            {
                CourseId = course.CourseID,
                DisplayOrder = 2,
                IsPublished = isPublished
            };

            dbContext.CourseItems.Add(courseItem);
            dbContext.SaveChanges();

            Lesson lesson = new Lesson
            {
                CourseItemId = courseItem.CourseItemId,
                Description = "Lesson",
                Title = "Title",
                Url = "https://lessonurl.dummy",
                AuthorId = -1
            };

            dbContext.Lesson.Add(lesson);
            dbContext.SaveChanges();

            var tempCourse = dbContext.Course.FirstOrDefault(c => c.CourseID == course.CourseID);
            tempCourse.NumPublishedLessons++;
            dbContext.SaveChanges();

            return lesson;
        }

        public static Course CreateCourseWithLessonAndQuiz()
        {
            Course course = CreateCourse(1);
            CreateQuiz(course.CourseID, 1);
            AddLessonToCourse(course);
            return course;
        }

        public static OrganizationAdmins AddOrgAdmin(int orgId, MLXUser user)
        {
            using var dbContext = GetDatabaseContext();
            var orgAdmin = new OrganizationAdmins
            {
                OrganizationId = orgId,
                AdminEmailId = user.EmailAddress,
                AddedDate = DateTime.UtcNow,
                AddedBy = user.EmailAddress
            };
            dbContext.OrganizationAdmins.Add(orgAdmin);
            dbContext.SaveChanges();
            return orgAdmin;
        }

        /// <summary>
        /// Test method to populate question without linking to a KC
        /// </summary>
        /// <returns>The question identifier of the newly added entry</returns>
        public static int CreateQuestion(int type = 0)
        {
            var testQuestionData = TestConstants.GetTestQuestion();
            Question newQuestion = new Question
            {
                QuestionContent = testQuestionData.Content,
                AnswerOptions = testQuestionData.AnswerOptions,
                Answer = testQuestionData.Answer,
                AnswerComments = string.Empty,
                AuthorId = -1,
                CreateDatetime = DateTime.UtcNow,
                AdditionalInfo = null
            };

            if (type != 0)
            {
                newQuestion.QuestionTypeId = type;
            }

            using var context = GetDatabaseContext();
            context.Question.Add(newQuestion);
            context.SaveChanges();

            return newQuestion.QuestionId;
        }

        /// <summary>
        /// Test method to populate questions in the specified quiz.
        /// </summary>
        /// <param name="kCId">The quiz identifier.</param>
        /// <returns>List of created question entities.</returns>
        public static Question[] CreateQuestions(int kCId)
        {
            using MlxContainer mlxContainer = GetDatabaseContext();
            Question question1 = new Question
            {
                AuthorId = -1,
                QuestionTypeId = 2,
                IsActive = true,
                CreateDatetime = DateTime.UtcNow,
                QuestionContent = "What is the atomic number of Hydrogen?",
                Answer = "{\"correctAnswers\":[1]}",
                AnswerOptions = "{\"answerOptions\":[\"1\",\"2\",\"3\",\"4\"]}",
                AnswerComments = string.Empty,
                Weightage = 1,
                UsageCount = 2
            };

            Question question2 = new Question
            {
                AuthorId = -1,
                QuestionTypeId = 2,
                IsActive = true,
                CreateDatetime = DateTime.UtcNow,
                QuestionContent = "Which of the following is not a fundamental force?",
                Answer = "{\"correctAnswers\":[2]}",
                AnswerOptions = "{\"answerOptions\":[\"Electromagnetic force\",\"Frictional force\",\"Gravitational force\",\"Weak nuclear force\"]}",
                AnswerComments = string.Empty,
                Weightage = 1,
                UsageCount = 2
            };

            Microsoft.Learning.Mlx.Models.FillBlankQuestionCorrectAnswers fillBlankQuestionCorrectAnswer = PopulateFillBlankQuestionCorrectAnswers();
            Microsoft.Learning.Mlx.Models.AdditionalInfo additionalInfo = PopulateAdditionalInfo();

            Question question3 = new Question
            {
                AuthorId = -1,
                QuestionTypeId = 3,
                IsActive = true,
                CreateDatetime = DateTime.UtcNow,
                QuestionContent = "| is a continent and Paris is the | of France",
                Answer = JsonConvert.SerializeObject(fillBlankQuestionCorrectAnswer),
                AnswerOptions = string.Empty,
                AnswerComments = string.Empty,
                Weightage = 1,
                UsageCount = 2,
                AdditionalInfo = JsonConvert.SerializeObject(additionalInfo)
            };

            Microsoft.Learning.Mlx.Models.TrueFalseQuestionCorrectAnswers trueFalseQuestionCorrectAnswer = new Microsoft.Learning.Mlx.Models.TrueFalseQuestionCorrectAnswers()
            {
                CorrectAnswers = "True"
            };

            Question question4 = new Question
            {
                AuthorId = -1,
                QuestionTypeId = 4,
                IsActive = true,
                CreateDatetime = DateTime.UtcNow,
                QuestionContent = "New Delhi is the capital of India",
                Answer = JsonConvert.SerializeObject(trueFalseQuestionCorrectAnswer),
                AnswerOptions = string.Empty,
                AnswerComments = string.Empty,
                Weightage = 1,
                UsageCount = 2
            };

            mlxContainer.Question.Add(question1);
            mlxContainer.Question.Add(question2);
            mlxContainer.Question.Add(question3);
            mlxContainer.Question.Add(question4);
            mlxContainer.SaveChanges();

            KCQuestion kCQuestion1 = new KCQuestion
            {
                QuestionId = question1.QuestionId,
                KCId = kCId,
                DisplayOrder = 0
            };

            KCQuestion kCQuestion2 = new KCQuestion
            {
                QuestionId = question2.QuestionId,
                KCId = kCId,
                DisplayOrder = 1
            };

            KCQuestion kCQuestion3 = new KCQuestion
            {
                QuestionId = question3.QuestionId,
                KCId = kCId,
                DisplayOrder = 2
            };

            KCQuestion kCQuestion4 = new KCQuestion
            {
                QuestionId = question4.QuestionId,
                KCId = kCId,
                DisplayOrder = 3
            };

            mlxContainer.KCQuestion.Add(kCQuestion1);
            mlxContainer.KCQuestion.Add(kCQuestion2);
            mlxContainer.KCQuestion.Add(kCQuestion3);
            mlxContainer.KCQuestion.Add(kCQuestion4);
            mlxContainer.SaveChanges();

            KC kc = mlxContainer.KC.FirstOrDefault(x => x.KCId == kCId);
            kc.TotalQuestions = mlxContainer.KCQuestion.Where(x => x.KCId == kCId).Count();
            mlxContainer.SaveChanges();

            return new Question[] { question1, question2, question3, question4 };
        }

        /// <summary>
        /// Test method to populate quiz data for the specified course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="quizType">The quiz type.</param>
        /// <returns>The created quiz entity.</returns>
        public static KC CreateQuiz(int courseId, byte quizType)
        {
            using MlxContainer mlxContainer = GetDatabaseContext();
            CourseItems courseItem = new CourseItems
            {
                CourseId = courseId,
                DisplayOrder = 0,
                IsPublished = true
            };

            mlxContainer.CourseItems.Add(courseItem);
            mlxContainer.SaveChanges();

            KC kc = new KC
            {
                AuthorId = -1,
                TotalScore = 100,
                CreateDatetime = DateTime.UtcNow,
                StartDatetime = DateTime.UtcNow,
                EndDatetime = DateTime.UtcNow,
                Title = quizType == 1 ? "Test Exam Quiz" : "Test Practice Quiz",
                CourseItemId = courseItem.CourseItemId,
                QuizType = quizType,
                PassingPercent = 80,
                NumOfAttempts = quizType == 1 ? 2 : int.MaxValue
            };

            mlxContainer.KC.Add(kc);
            mlxContainer.SaveChanges();

            var tempCourse = mlxContainer.Course.FirstOrDefault(c => c.CourseID == courseId);
            tempCourse.NumPublishedKCs++;
            mlxContainer.SaveChanges();

            return kc;
        }

        public static void AddCourseAdmin(Course course, MLXUser user)
        {
            using var context = GetDatabaseContext();
            CourseInstructors cu = new CourseInstructors
            {
                CourseId = course.CourseID,
                InstructorEmailId = user.EmailAddress,
                CreatedDate = DateTime.UtcNow,
                CreatedBy = "dbo"
            };
            context.CourseInstructors.Add(cu);
            context.SaveChanges();
        }

        public static CourseItems CreateCourseItems(int courseId, int displayOrder, bool isPublished)
        {
            using MlxContainer mlxContainer = GetDatabaseContext();

            CourseItems courseItem = new CourseItems
            {
                CourseId = courseId,
                DisplayOrder = displayOrder,
                IsPublished = isPublished
            };
            mlxContainer.CourseItems.Add(courseItem);
            mlxContainer.SaveChanges();

            return courseItem;
        }

        public static Lesson CreateLesson(int courseItemId)
        {
            using MlxContainer mlxContainer = GetDatabaseContext();

            Lesson lesson = new Lesson
            {
                CourseItemId = courseItemId,
                Description = "Lesson",
                Title = "Title",
                Url = "https://lessonurl.dummy",
                AuthorId = -1
            };
            mlxContainer.Lesson.Add(lesson);
            mlxContainer.SaveChanges();

            return lesson;
        }

        public static ActiveMediaJobs CreateActiveMediaJobs(string assetId, Microsoft.Learning.Mlx.Models.ActiveMediaJobType jobType = Microsoft.Learning.Mlx.Models.ActiveMediaJobType.New, int? lessonId = null)
        {
            using MlxContainer mlxContainer = GetDatabaseContext();

            ActiveMediaJobs activeMediaJob = new ActiveMediaJobs
            {
                AssetID = assetId,
                JobId = "jobName",
                LessonId = lessonId,
                ThumbnailTaskProgress = 0,
                EncodingTaskProgress = 0,
                ThumbnailTaskId = string.Empty,
                EncodingTaskId = string.Empty,
                JobType = (byte)jobType,
                EncodingStatus = null,
                ThumbnailStatus = null
            };
            mlxContainer.ActiveMediaJobs.Add(activeMediaJob);
            mlxContainer.SaveChanges();

            return activeMediaJob;
        }

        public static OrganizationConfig CreateOrganizationConfig()
        {
            using (var dbContext = DbTestsHelper.GetDatabaseContext())
            {
                dbContext.OrganizationConfig.Add(TestConstants.GetSampleOrganizationConfig());
                dbContext.SaveChanges();
                return TestConstants.GetSampleOrganizationConfig();
            }
        }

        public static bool CheckIfCourseUserExists(int courseId, int userId)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            return dbContext.CourseUsers.Any(cu => cu.UserId == userId && cu.CourseId == courseId);
        }

        #region Learning Path

        public static LearningPath AddLearningPath(
            string name = "TestLearningPath",
            string description = "Test Learning Path Description",
            string iconFileURL = "{ContentEndpoint}/test-learning-path-icon.png",
            bool orderRestrictionEnabled = false,
            byte certificateStatus = 0,
            int certificateTemplateId = 0,
            int orgId = 1,
            bool enrollmentType = false,
            int createdBy = -1,
            int updatedBy = -1)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();

            var currentTime = DateTime.UtcNow;

            var learningPath = new LearningPath()
            {
                Name = name,
                Description = description,
                IconFileURL = iconFileURL,
                OrderRestrictionEnabled = orderRestrictionEnabled,
                CertificateStatus = certificateStatus,
                CertificateTemplateId = certificateTemplateId,
                OrgId = orgId,
                EnrollmentType = enrollmentType,
                CreateDatetime = currentTime,
                ChangeDatetime = currentTime,
                CreatedBy = createdBy,
                UpdatedBy = updatedBy,
            };

            dbContext.LearningPath.Add(learningPath);
            dbContext.SaveChanges();
            return learningPath;
        }

        public static IList<LearningPathCourseMap> AddLearningPathCourseMap(
            int learningPathID,
            int[] courseIDs,
            int createdBy = -1,
            int updatedBy = -1)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();

            var currentTime = DateTime.UtcNow;

            IList<LearningPathCourseMap> learningPathCourseMaps = new List<LearningPathCourseMap>();

            for (int i = 0; i < courseIDs.Length; i++)
            {
                var learningPathCourseMap = new LearningPathCourseMap()
                {
                    LearningPathID = learningPathID,
                    CourseID = courseIDs[i],
                    DisplayOrder = i + 1,
                    CreateDatetime = currentTime,
                    ChangeDatetime = currentTime,
                    CreatedBy = createdBy,
                    UpdatedBy = updatedBy,
                };

                learningPathCourseMaps.Add(learningPathCourseMap);
                dbContext.LearningPathCourseMap.Add(learningPathCourseMap);
                dbContext.SaveChanges();
            }

            return learningPathCourseMaps;
        }

        public static LearnerModuleProgress AddLearnerModuleProgress(
            int userId,
            int courseId,
            int courseItemId,
            bool? isComplete,
            float score,
            int? videoProgressDuration,
            int userAttempts)
        {
            var currentTime = DateTime.UtcNow;

            DateTime? completedDate = null;
            if (isComplete != null)
            {
                completedDate = currentTime;
            }

            using var dbContext = DbTestsHelper.GetDatabaseContext();

            var lmp = new LearnerModuleProgress()
            {
                UserId = userId,
                CourseId = courseId,
                CourseItemId = courseItemId,
                IsComplete = isComplete,
                Score = score,
                AddedDate = currentTime,
                VideoProgressDuration = videoProgressDuration,
                CompletedDate = completedDate,
                UserAttempts = userAttempts,
            };

            dbContext.LearnerModuleProgress.Add(lmp);
            dbContext.SaveChanges();

            return lmp;
        }

        public static CourseItems AddCourseItem(
            int courseId,
            int displayOrder = 0,
            bool isPublished = true,
            bool isChild = false)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();

            CourseItems courseItem = new CourseItems
            {
                CourseId = courseId,
                DisplayOrder = displayOrder,
                IsPublished = isPublished,
                IsChild = isChild,
            };

            dbContext.CourseItems.Add(courseItem);
            dbContext.SaveChanges();

            return courseItem;
        }

        public static KC AddQuiz(
            int courseItemId,
            byte quizType,
            int authorId = -1,
            int totalScore = 100,
            int totalQuestions = 1,
            string title = "Test Quiz",
            string description = "Test Quiz",
            bool? isExamMode = null,
            bool isShuffleQuestions = false,
            int? maxQuestionsOnShuffle = null,
            bool isCertificationKc = false,
            bool isAnswerCorrectnessHidden = false,
            string messageOnQuizEnd = "Congratulation!",
            int? reminderBeforeDays = null,
            bool isSurvey = false,
            byte passingPercent = 80,
            int numOfAttempts = 1)
        {
            var currentTime = DateTime.UtcNow;

            using var dbContext = DbTestsHelper.GetDatabaseContext();
            KC kc = new KC
            {
                CourseItemId = courseItemId,
                QuizType = quizType,
                AuthorId = authorId,
                TotalScore = totalScore,
                TotalQuestions = totalQuestions,
                Title = title,
                Description = description,
                IsExamMode = isExamMode,
                IsShuffleQuestions = isShuffleQuestions,
                MaxQuestionsOnShuffle = maxQuestionsOnShuffle,
                IsCertificationKc = isCertificationKc,
                IsAnswerCorrectnessHidden = isAnswerCorrectnessHidden,
                MessageOnQuizEnd = messageOnQuizEnd,
                ReminderBeforeDays = reminderBeforeDays,
                IsSurvey = isSurvey,
                PassingPercent = passingPercent,
                NumOfAttempts = numOfAttempts,
                CreateDatetime = currentTime,
                StartDatetime = currentTime,
                EndDatetime = currentTime,
            };

            dbContext.KC.Add(kc);
            dbContext.SaveChanges();
            return kc;
        }

        public static void IncrementPublishedKCs(int courseId)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            var course = dbContext.Course.FirstOrDefault(c => c.CourseID == courseId);
            course.NumPublishedKCs++;
            dbContext.SaveChanges();
        }

        public static Lesson AddLesson(
            int courseItemId,
            int authorId = -1,
            string title = "Test Lesson",
            string description = "Test Lesson",
            string url = "{ContentEndpoint}/test-lesson/url",
            string downloadUrl = "{ContentEndpoint}/test-lesson/downloadUrl",
            string thumbnailUrl = "{ContentEndpoint}/test-lesson/thumbnailUrl",
            int? totalDuration = null,
            string tags = "",
            string videoAsset = "",
            bool isProtected = false,
            string fileType = "",
            string videoTextTracks = "")
        {
            using var dbContext = GetDatabaseContext();

            Lesson lesson = new Lesson
            {
                CourseItemId = courseItemId,
                AuthorId = authorId,
                Title = title,
                Description = description,
                Url = url,
                DownloadUrl = downloadUrl,
                ThumbnailUrl = thumbnailUrl,
                TotalDuration = totalDuration,
                Tags = tags,
                VideoAsset = videoAsset,
                IsProtected = isProtected,
                FileType = fileType,
                VideoTextTracks = videoTextTracks
            };

            dbContext.Lesson.Add(lesson);
            dbContext.SaveChanges();
            return lesson;
        }

        public static void IncrementNumPublishedLessons(int courseId)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            var course = dbContext.Course.FirstOrDefault(c => c.CourseID == courseId);
            course.NumPublishedLessons++;
            dbContext.SaveChanges();
        }

        public static CourseUsers CourseUser(
            int courseId,
            int userId)
        {
            using var dbContext = GetDatabaseContext();

            var courseUser = new CourseUsers
            {
                CourseId = courseId,
                UserId = userId,
                CreatedDate = DateTime.UtcNow,
            };

            dbContext.CourseUsers.Add(courseUser);
            dbContext.SaveChanges();
            return courseUser;
        }

        #endregion
        public static Group CreateGroup(int orgId, string groupName)
        {
            using var dbContext = GetDatabaseContext();

            var newgroup = new Group
            {
                GroupName = groupName,
                Description = $"{groupName} is the group name",
                CreatedBy = -1,
                OrgId = orgId,
                CreateDateTime = DateTime.UtcNow,
                Rules = null,
            };

            dbContext.Group.Add(newgroup);
            dbContext.SaveChanges();

            return newgroup;
        }

        public static LearningPath CreateLearningPath(int orgId, string learningPathName)
        {
            LocalizedData lpName = new LocalizedData
            {
                LanguageCode = "en-US",
                Value = learningPathName
            };

            List<LocalizedData> lpNames = new List<LocalizedData>();
            lpNames.Add(lpName);
            string localizedNames = JsonConvert.SerializeObject(lpNames);

            LocalizedData lpDescription = new LocalizedData
            {
                LanguageCode = "en-US",
                Value = $"{learningPathName} is the learning path name."
            };

            List<LocalizedData> lpDescriptions = new List<LocalizedData>();
            lpDescriptions.Add(lpDescription);
            string localizedDescriptions = JsonConvert.SerializeObject(lpDescriptions);

            LocalizedCertificateTemplateData lpCertificateTemlateID = new LocalizedCertificateTemplateData
            {
                LanguageCode = "en-US",
                CertificateTemplateId = 0
            };

            List<LocalizedCertificateTemplateData> lpCertificateTemlateIDs = new List<LocalizedCertificateTemplateData>();
            lpCertificateTemlateIDs.Add(lpCertificateTemlateID);
            string localizedCertificateTemlateIDs = JsonConvert.SerializeObject(lpCertificateTemlateIDs);

            string defaultLanguageCode = "en-US";

            using var dbContext = GetDatabaseContext();

            LearningPath lp = new LearningPath
            {
                Name = learningPathName,
                LocalizedNames = localizedNames,
                Description = $"{learningPathName} is the learning path name.",
                LocalizedDescriptions = localizedDescriptions,
                DefaultLanguageCode = defaultLanguageCode,
                CertificateStatus = 0,
                CertificateTemplateId = 0,
                LocalizedCertificateTemplateIds = localizedCertificateTemlateIDs,
                OrderRestrictionEnabled = true,
                CreatedBy = -1,
                UpdatedBy = -1,
                ChangeDatetime = DateTime.UtcNow,
                CreateDatetime = DateTime.UtcNow,
                OrgId = orgId,
            };

            dbContext.LearningPath.Add(lp);
            dbContext.SaveChanges();

            return lp;
        }

        public static int AddOrganization(string organizationName)
        {
            using var dbContext = GetDatabaseContext();

            Organization newOrganization = new Organization
            {
                OrganizationName = organizationName,
                OrganizationDesc = $"{organizationName} is the organizationName .",
                CreatedBy = "-1",
                UpdatedBy = "-1",
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
            };

            dbContext.Organization.Add(newOrganization);
            dbContext.SaveChanges();

            return newOrganization.OrganizationID;
        }

        public static LearnerCourseActivity AddLearnerCourseActivity(
            int userId,
            int courseId,
            int score,
            float examScore,
            byte completionStatus = 0)
        {
            using var dbContext = GetDatabaseContext();

            var lca = new LearnerCourseActivity()
            {
                UserID = userId,
                CourseID = courseId,
                Score = score,
                ExamScore = examScore,
                ChangeDatetime = DateTime.UtcNow,
                CreateDatetime = DateTime.UtcNow,
                CompletionStatus = completionStatus,
            };

            dbContext.LearnerCourseActivity.Add(lca);
            dbContext.SaveChanges();

            return lca;
        }

        public static LearningPathUserActivity AddLearningPathUserActivity(
            int userId,
            int learningPathId,
            byte completionStatus)
        {
            using var dbContext = GetDatabaseContext();

            var lpua = new LearningPathUserActivity()
            {
                UserID = userId,
                LearningPathID = learningPathId,
                CompletionStatus = completionStatus,
                ChangeDatetime = DateTime.UtcNow,
                CreateDatetime = DateTime.UtcNow
            };

            dbContext.LearningPathUserActivity.Add(lpua);
            dbContext.SaveChanges();

            return lpua;
        }

        public static GroupMapping CreateGroupMapping(int groupId, string tenantId)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            GroupMapping groupMapping = new GroupMapping
            {
                GroupId = groupId,
                ObjectId = "oId",
                Status = 1,
                TenantId = tenantId
            };

            dbContext.GroupMapping.Add(groupMapping);
            dbContext.SaveChanges();
            return groupMapping;
        }

        public static UserStatus CreateUserStatus(int userId, string tenantId)
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            UserStatus userStatus = new UserStatus
            {
                UserId = userId,
                Status = 1,
                TenantId = tenantId
            };

            dbContext.UserStatus.Add(userStatus);
            dbContext.SaveChanges();
            return userStatus;
        }

        public static FillBlankQuestionCorrectAnswers PopulateFillBlankQuestionCorrectAnswers()
        {
            FillBlankQuestionCorrectAnswers fillBlankQuestionCorrectAnswer = new FillBlankQuestionCorrectAnswers()
            {
                CorrectAnswers = new List<BlankAnswers>()
            };

            BlankAnswers blankAnswers1 = new BlankAnswers();
            blankAnswers1.Answers = new List<string>() { "Asia", "Europe", "Australia", "Antarctica", "North America", "South America" };
            blankAnswers1.BlankId = 1;

            BlankAnswers blankAnswers2 = new BlankAnswers();
            blankAnswers2.Answers = new List<string>() { "capital" };
            blankAnswers2.BlankId = 2;

            fillBlankQuestionCorrectAnswer.CorrectAnswers.Add(blankAnswers1);
            fillBlankQuestionCorrectAnswer.CorrectAnswers.Add(blankAnswers2);

            return fillBlankQuestionCorrectAnswer;
        }

        public static AdditionalInfo PopulateAdditionalInfo()
        {
            AdditionalInfo additionalInfo = new AdditionalInfo();
            additionalInfo.FillBlankInfo = new List<BlankInfo>();
            BlankInfo blankInfo1 = new BlankInfo()
            {
                BlankId = 1,
                MatchCriterion = 1,
                BlankType = 0
            };

            BlankInfo blankInfo2 = new BlankInfo()
            {
                BlankId = 1,
                MatchCriterion = 0,
                BlankType = 0
            };

            additionalInfo.FillBlankInfo.Add(blankInfo1);
            additionalInfo.FillBlankInfo.Add(blankInfo2);
            return additionalInfo;
        }

        #region Edge Device Identity
        public static EdgeDevice CreateEdgeDevice(string deviceName, string devicePrefix)
        {
            using var dbContext = GetDatabaseContext();
            EdgeDevice edgeDevice = new EdgeDevice
            {
                DeviceName = deviceName,
                DevicePrefix = devicePrefix,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            dbContext.EdgeDevice.Add(edgeDevice);
            dbContext.SaveChanges();
            return edgeDevice;
        }
        #endregion
    }
}
