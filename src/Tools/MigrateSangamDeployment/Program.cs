// ***********************************************************************
// <copyright file="Program.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>For migrating the content of one Sangam deployment to another Sangam deployment</summary>
// ***********************************************************************

namespace MigrateSangamDeployment
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Web;
    using Microsoft.WindowsAzure.MediaServices.Client;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Auth;
    using Microsoft.WindowsAzure.Storage.Blob;

    /// <summary>
    /// Program class
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Source database connection string
        /// </summary>
        private static readonly string SourceDatabase = ConfigurationManager.ConnectionStrings["sourceDatabaseConnectionString"].ConnectionString;

        /// <summary>
        /// Source storage connection string
        /// </summary>
        private static readonly string SourceStorage = ConfigurationManager.ConnectionStrings["sourceStorageConnectionString"].ConnectionString;

        /// <summary>
        /// Destination database connection string
        /// </summary>
        private static readonly string DestinationDatabase = ConfigurationManager.ConnectionStrings["destinationDatabaseConnectionString"].ConnectionString;

        /// <summary>
        /// Destination storage connection string
        /// </summary>
        private static readonly string DestinationStorage = ConfigurationManager.ConnectionStrings["destinationStorageConnectionString"].ConnectionString;

        /// <summary>
        /// Destination AD Tenant Name
        /// </summary>
        private static readonly string TenantName = ConfigurationManager.AppSettings["ADTenantName"];

        /// <summary>
        /// Destination AMS Client ID
        /// </summary>
        private static readonly string AMSClientID = ConfigurationManager.AppSettings["AMSClientID"];

        /// <summary>
        /// Destination AD Certificate Thumbprint
        /// </summary>
        private static readonly string ADCertificateThumbprint = ConfigurationManager.AppSettings["ADCertificateThumbprint"];

        /// <summary>
        /// Destination AD application certificate key
        /// </summary>
        private static readonly string CertificateKey = ConfigurationManager.AppSettings["CertificateKey"];

        /// <summary>
        /// Destination AMS account Rest endpoint
        /// </summary>
        private static readonly string RestEndpoint = ConfigurationManager.AppSettings["MediaServicesRestEndpoint"];

        /// <summary>
        /// CloudMediaContext object
        /// </summary>
        private static CloudMediaContext context = null;

        /// <summary>
        /// http prefix
        /// </summary>
        private static string httpPrefix = "http://";

        /// <summary>
        /// https prefix
        /// </summary>
        private static string httpsPrefix = "https://";

        /// <summary>
        /// Container with the non-video content
        /// </summary>
        private static string contentMigrationContainerName = "videos";

        /// <summary>
        /// Container with the offer and course icons
        /// </summary>
        private static string iconsContainerName = "images";

        /// <summary>
        /// Main method
        /// </summary>
        /// <param name="args">Arguments array</param>
        public static void Main(string[] args)
        {
            LoadADAuthenticationCertificate();
            context = GetMediaContext();

            Console.WriteLine("Provide CSV file path of course list (press Enter otherwise): ");
            string customCourseListing = Console.ReadLine();
            string coursesJson = string.Empty;
            if (!string.IsNullOrEmpty(customCourseListing))
            {
                coursesJson = CreateCustomString(ReadCoursesCSV(customCourseListing));
            }

            Dictionary<int, int> offerMapping = MigrateOffers(coursesJson);
            Dictionary<int, int> courseMapping = MigrateCourses(offerMapping, coursesJson);
            MigrateLessons(courseMapping, coursesJson);
            Dictionary<int, int> questionMapping = MigrateQuestion();
            Dictionary<int, int> quizMapping = MigrateQuiz(courseMapping, coursesJson);
            MigrateQuizQuestions(quizMapping, questionMapping, coursesJson);
        }

        /// <summary>
        /// Migrate existing offer IDs to another deployment
        /// </summary>
        /// <param name="coursesJson">Custom courses string</param>
        /// <returns>Mapping of old and new offer IDs</returns>
        public static Dictionary<int, int> MigrateOffers(string coursesJson)
        {
            Dictionary<int, int> offerMapping = new Dictionary<int, int>();
            List<Offer> offers = new List<Offer>();
            using (SqlConnection sqlConnection = new SqlConnection(SourceDatabase))
            {
                string query = !string.IsNullOrEmpty(coursesJson) ? @"SELECT DISTINCT Offer.OfferID, OfferName, Offer.Logo FROM MSLCatalog.Offer Offer INNER JOIN MSLCatalog.OfferProduct OP ON Offer.OfferId = OP.OfferId INNER JOIN MSLCatalog.Product P ON OP.ProductId = P.ProductId AND P.ProductName IN " + coursesJson + ";" : @"SELECT OfferID, OfferName, Logo FROM MSLCatalog.Offer;";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            offers.Add(new Offer
                            {
                                OfferID = (int)reader["OfferID"],
                                OfferName = reader["OfferName"].ToString(),
                                OfferLogo = reader["Logo"].ToString()
                            });
                        }
                    }
                }
            }

            string sourceImagesContainerSASUri = GetContainerSasUri(GetContainerReference(SourceStorage, iconsContainerName), SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.List);
            CloudBlobContainer sourceImagesContainer = new CloudBlobContainer(new Uri(sourceImagesContainerSASUri));

            string destinationImagesContainerSASUri = GetContainerSasUri(GetContainerReference(DestinationStorage, iconsContainerName), SharedAccessBlobPermissions.Write | SharedAccessBlobPermissions.Delete);
            CloudBlobContainer destinationImagesContainer = new CloudBlobContainer(new Uri(destinationImagesContainerSASUri));

            using (SqlConnection connection = new SqlConnection(DestinationDatabase))
            {
                string query = @"INSERT INTO MSLCatalog.Offer (OfferName, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, Logo) OUTPUT INSERTED.OfferID VALUES (@OfferName, getdate(), getdate(), -1, -1, @Logo);";
                connection.Open();
                foreach (Offer offer in offers)
                {
                    int offerId = -1;

                    string offerLogo = CleanUrl(offer.OfferLogo);
                    int lastIndex = offerLogo.LastIndexOf('/');
                    int secondLastIndex = offerLogo.LastIndexOf('/', lastIndex - 1);
                    offerLogo = offerLogo.Substring(secondLastIndex + 1);
                    if (!string.IsNullOrEmpty(offerLogo))
                    {
                        CloudBlockBlob sourceIconBlob = sourceImagesContainer.GetBlockBlobReference(offerLogo);
                        if (sourceIconBlob.Exists())
                        {
                            CloudBlockBlob destinationIconBlob = destinationImagesContainer.GetBlockBlobReference(offerLogo);
                            destinationIconBlob.StartCopy(sourceIconBlob);
                            offer.OfferLogo = destinationIconBlob.Uri.ToString();
                        }
                    }

                    using (SqlCommand sqlCommand = new SqlCommand(query, connection))
                    {
                        sqlCommand.Parameters.AddWithValue("@OfferName", offer.OfferName);
                        sqlCommand.Parameters.AddWithValue("@Logo", offer.OfferLogo);
                        offerId = (int)sqlCommand.ExecuteScalar();
                        offerMapping.Add(offer.OfferID, offerId);
                    }

                    string insertSubscriptionQuery = @"INSERT INTO MSLCatalog.Subscription (SubscriptionName, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, OrganizationID, OfferID) VALUES (@SubscriptionName, getdate(), getdate(), -1, -1, @OrganizationID, @OfferID);";
                    using (SqlCommand sqlCommand = new SqlCommand(insertSubscriptionQuery, connection))
                    {
                        sqlCommand.Parameters.AddWithValue("@SubscriptionName", offer.OfferName);
                        sqlCommand.Parameters.AddWithValue("@OrganizationID", 2);
                        sqlCommand.Parameters.AddWithValue("@OfferID", offerId);
                        sqlCommand.ExecuteNonQuery();
                    }
                }
            }

            return offerMapping;
        }

        /// <summary>
        /// Migrate the course IDs and create the mapping between the old and newly created course IDs
        /// </summary>
        /// <param name="offerMapping">Mapping between the offer IDs</param>
        /// <param name="coursesJson">Custom courses string</param>
        /// <returns>Mapping of old and new course IDs</returns>
        public static Dictionary<int, int> MigrateCourses(Dictionary<int, int> offerMapping, string coursesJson)
        {
            Dictionary<int, int> courseMapping = new Dictionary<int, int>();
            Dictionary<int, int> offerProductMapping = new Dictionary<int, int>();
            List<Product> products = new List<Product>();
            List<OfferProduct> offerProduct = new List<OfferProduct>();
            List<Product> courses = new List<Product>();

            using (SqlConnection sqlConnection = new SqlConnection(SourceDatabase))
            {
                string query = @"SELECT ProductID, ProductName, ProductDesc, ProductTypeID, CourseImage, IsActive FROM MSLCatalog.Product";
                query += !string.IsNullOrEmpty(coursesJson) ? " WHERE ProductName IN " + coursesJson + ";" : ";";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            products.Add(new Product
                            {
                                Id = (int)reader["ProductID"],
                                Name = reader["ProductName"].ToString(),
                                Description = reader["ProductDesc"].ToString(),
                                ProductTypeID = Convert.ToInt16(reader["ProductTypeID"]),
                                IconFileURL = reader["CourseImage"].ToString(),
                                IsActive = (bool)reader["IsActive"]
                            });
                        }
                    }
                }

                string offerProductQuery = !string.IsNullOrEmpty(coursesJson) ? @"SELECT OfferID, P.ProductID FROM MSLCatalog.OfferProduct OP INNER JOIN MSLCatalog.Product P ON OP.ProductId = P.ProductId AND P.ProductName IN " + coursesJson + ";" : @"SELECT OfferID, ProductID FROM MSLCatalog.OfferProduct;";
                using (SqlCommand sqlCommand = new SqlCommand(offerProductQuery, sqlConnection))
                {
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            offerProduct.Add(new OfferProduct
                            {
                                OfferID = (int)reader["OfferID"],
                                ProductID = (int)reader["ProductID"]
                            });
                        }
                    }
                }

                string courseQuery = @"SELECT CourseID, CourseStatusID, CourseIconFileURL, Description, CourseName, CourseRegistrationFlow, CertificateStatus, IsPublished FROM MSLCatalog.Course";
                courseQuery += !string.IsNullOrEmpty(coursesJson) ? " WHERE CourseName IN " + coursesJson : ";";
                using (SqlCommand sqlCommand = new SqlCommand(courseQuery, sqlConnection))
                {
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            courses.Add(new Product
                            {
                                Id = (int)reader["CourseID"],
                                CourseStatusID = Convert.ToInt16(reader["CourseStatusID"]),
                                IconFileURL = reader["CourseIconFileURL"].ToString(),
                                Description = reader["Description"].ToString(),
                                Name = reader["CourseName"].ToString(),
                                CourseRegistrationFlow = (byte)reader["CourseRegistrationFlow"],
                                CourseCertificateStatus = (byte)reader["CertificateStatus"],
                                IsActive = (bool)reader["IsPublished"]
                            });
                        }
                    }
                }
            }

            string sourceImagesContainerSASUri = GetContainerSasUri(GetContainerReference(SourceStorage, iconsContainerName), SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.List);
            CloudBlobContainer sourceImagesContainer = new CloudBlobContainer(new Uri(sourceImagesContainerSASUri));

            string destinationImagesContainerSASUri = GetContainerSasUri(GetContainerReference(DestinationStorage, iconsContainerName), SharedAccessBlobPermissions.Write | SharedAccessBlobPermissions.Delete);
            CloudBlobContainer destinationImagesContainer = new CloudBlobContainer(new Uri(destinationImagesContainerSASUri));

            using (SqlConnection connection = new SqlConnection(DestinationDatabase))
            {
                string query = @"INSERT INTO MSLCatalog.Product (ProductName, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, ProductDesc, ProductTypeID, CourseImage, IsActive) OUTPUT INSERTED.ProductID VALUES (@ProductName, getdate(), getdate(), -1, -1, @ProductDesc, @ProductTypeID, @CourseImage, @IsActive);";
                connection.Open();
                foreach (Product product in products)
                {
                    int productId = -1;

                    string productLogo = CleanUrl(product.IconFileURL);
                    int lastIndex = productLogo.LastIndexOf('/');
                    int secondLastIndex = productLogo.LastIndexOf('/', lastIndex - 1);
                    productLogo = productLogo.Substring(secondLastIndex + 1);
                    if (!string.IsNullOrEmpty(productLogo))
                    {
                        CloudBlockBlob sourceIconBlob = sourceImagesContainer.GetBlockBlobReference(productLogo);
                        if (sourceIconBlob.Exists())
                        {
                            CloudBlockBlob destinationIconBlob = destinationImagesContainer.GetBlockBlobReference(productLogo);
                            destinationIconBlob.StartCopy(sourceIconBlob);
                            product.IconFileURL = destinationIconBlob.Uri.ToString();
                        }
                    }

                    using (SqlCommand sqlCommand = new SqlCommand(query, connection))
                    {
                        sqlCommand.Parameters.AddWithValue("@ProductName", product.Name);
                        sqlCommand.Parameters.AddWithValue("@ProductDesc", product.Description);
                        sqlCommand.Parameters.AddWithValue("@ProductTypeID", product.ProductTypeID);
                        sqlCommand.Parameters.AddWithValue("@CourseImage", product.IconFileURL);
                        sqlCommand.Parameters.AddWithValue("@IsActive", product.IsActive);
                        productId = (int)sqlCommand.ExecuteScalar();
                        courseMapping.Add(product.Id, productId);
                    }
                }

                string insertOPQuery = @"INSERT INTO MSLCatalog.OfferProduct (OfferID, ProductID, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy) VALUES (@OfferID, @ProductID, getDate(), getDate(), -1, -1);";
                foreach (OfferProduct op in offerProduct)
                {
                    using (SqlCommand sqlCommand = new SqlCommand(insertOPQuery, connection))
                    {
                        sqlCommand.Parameters.AddWithValue("@OfferID", offerMapping[op.OfferID]);
                        sqlCommand.Parameters.AddWithValue("@ProductID", courseMapping[op.ProductID]);
                        sqlCommand.ExecuteNonQuery();
                    }
                }

                string insertCourseQuery = @"INSERT INTO MSLCatalog.Course (CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, CourseStatusID, CourseID, Description, CourseName, CourseRegistrationFlow, CertificateStatus, IsPublished, NumPublishedLessons, NumPublishedKCs, NumCourseEnrollments, NumCourseCompletions, CourseIconFileURL) VALUES (getdate(), getdate(), -1, -1, @CourseStatusID, @CourseID, @Description, @CourseName, @CourseRegistrationFlow, @CertificateStatus, @IsPublished, 0, 0, 0, 0, @CourseIconFileURL);";
                foreach (Product course in courses)
                {
                    string courseIcon = CleanUrl(course.IconFileURL);
                    courseIcon = courseIcon.Substring(courseIcon.LastIndexOf('/', courseIcon.LastIndexOf('/') - 1) + 1);
                    if (!string.IsNullOrEmpty(courseIcon))
                    {
                        CloudBlockBlob courseIconBlob = destinationImagesContainer.GetBlockBlobReference(courseIcon);
                        course.IconFileURL = courseIconBlob.Uri.ToString();
                    }

                    using (SqlCommand sqlCommand = new SqlCommand(insertCourseQuery, connection))
                    {
                        sqlCommand.Parameters.AddWithValue("@CourseStatusID", course.CourseStatusID);
                        sqlCommand.Parameters.AddWithValue("@CourseID", courseMapping[course.Id]);
                        sqlCommand.Parameters.AddWithValue("@Description", course.Description);
                        sqlCommand.Parameters.AddWithValue("@CourseName", course.Name);
                        sqlCommand.Parameters.AddWithValue("@CourseRegistrationFlow", course.CourseRegistrationFlow);
                        sqlCommand.Parameters.AddWithValue("@CertificateStatus", course.CourseCertificateStatus);
                        sqlCommand.Parameters.AddWithValue("@IsPublished", course.IsActive);
                        sqlCommand.Parameters.AddWithValue("@CourseIconFileURL", course.IconFileURL);
                        sqlCommand.ExecuteNonQuery();
                    }
                }

                string insertCourseInstructorQuery = @"INSERT INTO MSLCatalog.CourseInstructors (CourseID, InstructorEmailId, CreatedDate, CreatedBy) VALUES (@CourseID, 'projectsangamsuperadmn@outlook.com', getdate(), -1);";
                foreach (KeyValuePair<int, int> courseMappingKeyValuePair in courseMapping)
                {
                    using (SqlCommand sqlCommand = new SqlCommand(insertCourseInstructorQuery, connection))
                    {
                        sqlCommand.Parameters.AddWithValue("@CourseID", courseMappingKeyValuePair.Value);
                        sqlCommand.ExecuteNonQuery();
                    }
                }
            }

            return courseMapping;
        }

        /// <summary>
        /// Migrate the lessons 
        /// </summary>
        /// <param name="courseMapping">Course mapping</param>
        /// <param name="coursesJson">Custom courses list</param>
        public static void MigrateLessons(Dictionary<int, int> courseMapping, string coursesJson)
        {
            List<Lesson> lessons = new List<Lesson>();
            using (SqlConnection connection = new SqlConnection(SourceDatabase))
            {
                string lessonQuery = !string.IsNullOrEmpty(coursesJson) ? @"SELECT LessonID, Title, Lesson.Description, Url, DownloadUrl, ThumbnailUrl, IsProtected, FileType, CI.CourseItemID, CI.CourseID, CI.DisplayOrder, CI.IsPublished " +
                    "FROM MSLCatalog.Course Course INNER JOIN MSLCatalog.CourseItems CI ON Course.CourseId = CI.CourseId INNER JOIN MSLCatalog.Lesson Lesson ON CI.CourseItemId = Lesson.CourseItemId AND Course.CourseName IN " + coursesJson + ";"
                    : "SELECT LessonID, Title, Lesson.Description, Url, DownloadUrl, ThumbnailUrl, IsProtected, FileType, CI.CourseItemID, CI.CourseID, CI.DisplayOrder, CI.IsPublished FROM MSLCatalog.Lesson Lesson INNER JOIN MSLCatalog.CourseItems CI ON Lesson.CourseItemId = CI.CourseItemId;";
                using (SqlCommand sqlCommand = new SqlCommand(lessonQuery, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lessons.Add(new Lesson
                            {
                                Id = (int)reader["LessonID"],
                                Title = (string)reader["Title"],
                                Description = (string)reader["Description"],
                                Url = (string)reader["Url"],
                                DownloadUrl = (string)reader["DownloadUrl"],
                                ThumbnailUrl = (string)reader["ThumbnailUrl"],
                                IsProtected = (bool)reader["IsProtected"],
                                FileType = reader["FileType"] == DBNull.Value ? null : (string)reader["FileType"],
                                CourseItemID = (int)reader["CourseItemID"],
                                CourseID = (int)reader["CourseID"],
                                DisplayOrder = (int)reader["DisplayOrder"],
                                IsPublished = (bool)reader["IsPublished"]
                            });
                        }
                    }
                }
            }

            using (SqlConnection connection = new SqlConnection(DestinationDatabase))
            {
                connection.Open();
                string insertCourseItemQuery = @"INSERT INTO MSLCatalog.CourseItems (CourseID, DisplayOrder, IsPublished) OUTPUT INSERTED.CourseItemID VALUES (@CourseID, @DisplayOrder, @IsPublished);";
                using (SqlCommand sqlCommand = new SqlCommand(insertCourseItemQuery, connection))
                {
                    foreach (Lesson lesson in lessons)
                    {
                        sqlCommand.Parameters.Clear();
                        sqlCommand.Parameters.AddWithValue("@CourseID", courseMapping[lesson.CourseID]);
                        sqlCommand.Parameters.AddWithValue("@DisplayOrder", lesson.DisplayOrder);
                        sqlCommand.Parameters.AddWithValue("@IsPublished", lesson.IsPublished);
                        lesson.CourseItemID = (int)sqlCommand.ExecuteScalar();
                    }
                }

                //// Read SAS token for source storage account
                string sourceSASUri = GetContainerSasUri(GetContainerReference(SourceStorage, contentMigrationContainerName), SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.List);
                CloudBlobContainer sourceContainer = new CloudBlobContainer(new Uri(sourceSASUri));

                //// Write SAS token for destination storage account
                string destSASUri = GetContainerSasUri(GetContainerReference(DestinationStorage, contentMigrationContainerName), SharedAccessBlobPermissions.Write | SharedAccessBlobPermissions.Delete);
                CloudBlobContainer destContainer = new CloudBlobContainer(new Uri(destSASUri));

                string insertLessonQuery = @"INSERT INTO MSLCatalog.Lesson (AuthorId, Title, Description, Url, DownloadUrl, ThumbnailUrl, IsProtected, FileType, CourseItemID) OUTPUT INSERTED.LessonID VALUES (-1, @Title, @Description, @Url, @DownloadUrl, @ThumbnailUrl, @IsProtected, @FileType, @CourseItemID);";
                using (SqlCommand sqlCommand = new SqlCommand(insertLessonQuery, connection))
                {
                    foreach (Lesson lesson in lessons)
                    {
                        sqlCommand.Parameters.Clear();
                        sqlCommand.Parameters.AddWithValue("@Title", lesson.Title);
                        sqlCommand.Parameters.AddWithValue("@Description", lesson.Description);
                        sqlCommand.Parameters.AddWithValue("@IsProtected", lesson.IsProtected);
                        sqlCommand.Parameters.AddWithValue("@FileType", lesson.FileType ?? string.Empty);
                        sqlCommand.Parameters.AddWithValue("@CourseItemID", lesson.CourseItemID);

                        //// If the lesson is of type video, upload the video using the destination AMS account
                        //// If the lesson is an external link or empty, copy the URL and DownloadUrl
                        //// If the lesson is of any other type, copy the lesson from the source container to the destination container
                        if (lesson.FileType != null && lesson.FileType.Equals("Video"))
                        {
                            string lessonURL = CleanUrl(lesson.DownloadUrl);
                            int lastIndex = lessonURL.LastIndexOf('/');
                            int secondLastIndex = lessonURL.LastIndexOf('/', lastIndex - 1);
                            string containerName = lessonURL.Substring(secondLastIndex + 1, lastIndex - secondLastIndex - 1);

                            string sourceSASUriString = GetContainerSasUri(GetContainerReference(SourceStorage, containerName), SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.List);
                            CloudBlobContainer sourcContainer = new CloudBlobContainer(new Uri(sourceSASUriString));

                            List<string> urls = UploadToAMS(context, lessonURL.Substring(lessonURL.LastIndexOf('/') + 1, lessonURL.Length - lessonURL.LastIndexOf('/') - 1), sourcContainer);
                            sqlCommand.Parameters.AddWithValue("@Url", urls[2]);
                            sqlCommand.Parameters.AddWithValue("@DownloadUrl", urls[0]);
                            sqlCommand.Parameters.AddWithValue("@ThumbnailUrl", urls[1]);
                        }
                        else if (string.IsNullOrEmpty(lesson.FileType) || lesson.FileType.Equals("ExternalLink"))
                        {
                            sqlCommand.Parameters.AddWithValue("@Url", lesson.Url);
                            sqlCommand.Parameters.AddWithValue("@DownloadUrl", lesson.DownloadUrl);
                            sqlCommand.Parameters.AddWithValue("@ThumbnailUrl", lesson.ThumbnailUrl);
                        }
                        else
                        {
                            string uploadedUrl = UploadBlob(sourceContainer, destContainer, lesson.Url, courseMapping[lesson.CourseID]);
                            sqlCommand.Parameters.AddWithValue("@Url", uploadedUrl);
                            sqlCommand.Parameters.AddWithValue("@DownloadUrl", uploadedUrl);
                            sqlCommand.Parameters.AddWithValue("@ThumbnailUrl", lesson.ThumbnailUrl);
                        }

                        sqlCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// Migrate the questions
        /// </summary>
        /// <returns>Question mapping</returns>
        public static Dictionary<int, int> MigrateQuestion()
        {
            List<Question> questions = new List<Question>();
            Dictionary<int, int> questionMapping = new Dictionary<int, int>();
            using (SqlConnection sqlConnection = new SqlConnection(SourceDatabase))
            {
                string fetchQuestionQuery = @"SELECT QuestionId, QuestionContent, Answer, AnswerOptions, AnswerComments, UsageCount, IsShuffleAnswers, Weightage FROM MSLCatalog.Question;";
                using (SqlCommand sqlCommand = new SqlCommand(fetchQuestionQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Question question = new Question();
                            question.QuestionId = (int)reader["QuestionId"];
                            question.QuestionContent = reader["QuestionContent"].ToString();
                            question.Answer = reader["Answer"].ToString();
                            question.AnswerOptions = reader["AnswerOptions"].ToString();
                            question.AnswerComments = reader["AnswerComments"].ToString();
                            question.UsageCount = (int)reader["UsageCount"];
                            question.IsShuffleAnswers = (bool)reader["IsShuffleAnswers"];
                            question.Weightage = (double)reader["Weightage"];
                            questions.Add(question);
                        }
                    }
                }
            }

            using (SqlConnection sqlConnection = new SqlConnection(DestinationDatabase))
            {
                string insertQuestionQuery = @"INSERT INTO MSLCatalog.Question (AuthorId, QuestionTypeId, IsActive, IsPrivate, CategoryId, CreateDateTime, QuestionContent, Answer, AnswerOptions, AnswerComments, UsageCount, IsShuffleAnswers, Weightage) OUTPUT INSERTED.QuestionId VALUES (-1, 2, 1, 0, 0, getdate(), @QuestionContent, @Answer, @AnswerOptions, @AnswerComments, @UsageCount, @IsShuffleAnswers, @Weightage);";
                using (SqlCommand sqlCommand = new SqlCommand(insertQuestionQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    int questionId = -1;
                    foreach (Question question in questions)
                    {
                        sqlCommand.Parameters.Clear();
                        sqlCommand.Parameters.AddWithValue("@QuestionContent", question.QuestionContent);
                        sqlCommand.Parameters.AddWithValue("@Answer", question.Answer);
                        sqlCommand.Parameters.AddWithValue("@AnswerOptions", question.AnswerOptions);
                        sqlCommand.Parameters.AddWithValue("@AnswerComments", question.AnswerComments);
                        sqlCommand.Parameters.AddWithValue("@UsageCount", question.UsageCount);
                        sqlCommand.Parameters.AddWithValue("@IsShuffleAnswers", question.IsShuffleAnswers);
                        sqlCommand.Parameters.AddWithValue("@Weightage", question.Weightage);
                        questionId = (int)sqlCommand.ExecuteScalar();
                        questionMapping.Add(question.QuestionId, questionId);
                    }
                }
            }

            return questionMapping;
        }

        /// <summary>
        /// Migrate Quiz
        /// </summary>
        /// <param name="courseMapping">Course mapping</param>
        /// <param name="coursesJson">Custom string of courses</param>
        /// <returns>Mapping of Quiz</returns>
        public static Dictionary<int, int> MigrateQuiz(Dictionary<int, int> courseMapping, string coursesJson)
        {
            List<KC> quizzes = new List<KC>();
            Dictionary<int, int> courseItemsMapping = new Dictionary<int, int>();
            Dictionary<int, int> quizMapping = new Dictionary<int, int>();
            using (SqlConnection sqlConnection = new SqlConnection(SourceDatabase))
            {
                string fetchKCQuery = !string.IsNullOrEmpty(coursesJson) ? @"SELECT KC.KCId, CI.CourseId, CI.DisplayOrder, CI.IsPublished, CI.CourseItemId, KC.TotalScore, KC.TotalQuestions, KC.Title, KC.IsShuffleQuestions, " +
"KC.IsCertificationKC, KC.IsAnswerCorrectnessHidden, KC.ReminderBeforeDays, KC.IsSurvey, KC.QuizType, KC.PassingPercent, KC.NumOfAttempts FROM MSLCatalog.Course Course INNER JOIN MSLCatalog.CourseItems CI ON Course.CourseId = CI.CourseId INNER JOIN MSLCatalog.KC KC ON CI.CourseItemId = KC.CourseItemId AND Course.CourseName IN " + coursesJson + ";"
: @"SELECT KC.KCId, CI.CourseId, CI.DisplayOrder, CI.IsPublished, CI.CourseItemId, KC.TotalScore, KC.TotalQuestions, KC.Title, KC.IsShuffleQuestions, " +
"KC.IsCertificationKC, KC.IsAnswerCorrectnessHidden, KC.ReminderBeforeDays, KC.IsSurvey, KC.QuizType, KC.PassingPercent, KC.NumOfAttempts FROM MSLCatalog.CourseItems CI INNER JOIN MSLCatalog.KC KC ON CI.CourseItemId = KC.CourseItemId;";
                using (SqlCommand sqlCommand = new SqlCommand(fetchKCQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            KC kc = new KC();
                            kc.Id = (int)reader["KCId"];
                            kc.CourseId = (int)reader["CourseId"];
                            kc.DisplayOrder = (int)reader["DisplayOrder"];
                            kc.IsPublished = (bool)reader["IsPublished"];
                            kc.CourseItemId = (int)reader["CourseItemId"];
                            kc.TotalScore = (int)reader["TotalScore"];
                            kc.TotalQuestions = (int)reader["TotalQuestions"];
                            kc.Title = reader["Title"].ToString();
                            kc.IsShuffleQuestions = (bool)reader["IsShuffleQuestions"];
                            kc.IsCertificationKC = (bool)reader["IsCertificationKC"];
                            kc.IsAnswerCorrectnessHidden = (bool)reader["IsAnswerCorrectnessHidden"];
                            kc.ReminderBeforeDays = (int)reader["ReminderBeforeDays"];
                            kc.IsSurvey = (bool)reader["IsSurvey"];
                            kc.QuizType = (byte)reader["QuizType"];
                            kc.PassingPercent = (byte)reader["PassingPercent"];
                            kc.NumOfAttempts = (int)reader["NumOfAttempts"];
                            quizzes.Add(kc);
                        }
                    }
                }
            }

            using (SqlConnection sqlConnection = new SqlConnection(DestinationDatabase))
            {
                sqlConnection.Open();
                string insertCourseItemsQuery = @"INSERT INTO MSLCatalog.CourseItems (CourseId, DisplayOrder, IsPublished, IsChild) OUTPUT INSERTED.CourseItemId VALUES (@CourseId, @DisplayOrder, @IsPublished, 0);";
                using (SqlCommand sqlCommand = new SqlCommand(insertCourseItemsQuery, sqlConnection))
                {
                    int courseItemId = -1;
                    foreach (KC kc in quizzes)
                    {
                        sqlCommand.Parameters.Clear();
                        sqlCommand.Parameters.AddWithValue("@CourseId", courseMapping[kc.CourseId]);
                        sqlCommand.Parameters.AddWithValue("@DisplayOrder", kc.DisplayOrder);
                        sqlCommand.Parameters.AddWithValue("@IsPublished", kc.IsPublished);
                        courseItemId = (int)sqlCommand.ExecuteScalar();
                        courseItemsMapping.Add(kc.CourseItemId, courseItemId);
                    }
                }

                string insertKCQuery = @"INSERT INTO MSLCatalog.KC (AuthorId, TotalScore, TotalQuestions, CreateDateTime, StartDateTime, EndDateTime, Title, IsExamMode, IsShuffleQuestions, IsCertificationKC, IsAnswerCorrectnessHidden, ReminderBeforeDays, IsSurvey, CourseItemId, QuizType, PassingPercent, NumOfAttempts) OUTPUT INSERTED.KCId " +
                    "VALUES (-1, @TotalScore, @TotalQuestions, getdate(), getdate(), getdate(), @Title, 0, @IsShuffleQuestions, @IsCertificationKC, @IsAnswerCorrectnessHidden, @ReminderBeforeDays, @IsSurvey, @CourseItemId, @QuizType, @PassingPercent, @NumOfAttempts);";
                using (SqlCommand sqlCommand = new SqlCommand(insertKCQuery, sqlConnection))
                {
                    int quizId = -1;
                    foreach (KC kc in quizzes)
                    {
                        sqlCommand.Parameters.Clear();
                        sqlCommand.Parameters.AddWithValue("@TotalScore", kc.TotalScore);
                        sqlCommand.Parameters.AddWithValue("@TotalQuestions", kc.TotalQuestions);
                        sqlCommand.Parameters.AddWithValue("@Title", kc.Title);
                        sqlCommand.Parameters.AddWithValue("@IsShuffleQuestions", kc.IsShuffleQuestions);
                        sqlCommand.Parameters.AddWithValue("@IsCertificationKC", kc.IsCertificationKC);
                        sqlCommand.Parameters.AddWithValue("@IsAnswerCorrectnessHidden", kc.IsAnswerCorrectnessHidden);
                        sqlCommand.Parameters.AddWithValue("@ReminderBeforeDays", kc.ReminderBeforeDays);
                        sqlCommand.Parameters.AddWithValue("@IsSurvey", kc.IsSurvey);
                        sqlCommand.Parameters.AddWithValue("@CourseItemId", courseItemsMapping[kc.CourseItemId]);
                        sqlCommand.Parameters.AddWithValue("@QuizType", kc.QuizType);
                        sqlCommand.Parameters.AddWithValue("@PassingPercent", kc.PassingPercent);
                        sqlCommand.Parameters.AddWithValue("@NumOfAttempts", kc.NumOfAttempts);
                        quizId = (int)sqlCommand.ExecuteScalar();
                        quizMapping.Add(kc.Id, quizId);
                    }
                }
            }

            return quizMapping;
        }

        /// <summary>
        /// Migrate quiz questions
        /// </summary>
        /// <param name="quizMapping">Quiz mapping</param>
        /// <param name="questionMapping">Question mapping</param>
        /// <param name="coursesJson">Custom string of courses</param>
        public static void MigrateQuizQuestions(Dictionary<int, int> quizMapping, Dictionary<int, int> questionMapping, string coursesJson)
        {
            List<KCQuestion> quizQuestions = new List<KCQuestion>();
            using (SqlConnection sqlConnection = new SqlConnection(SourceDatabase))
            {
                string fetchKCQuestionQuery = !string.IsNullOrEmpty(coursesJson) ? @"SELECT KCId, QuestionId, DisplayOrder FROM MSLCatalog.KCQuestion WHERE KCId IN " + 
                    "(SELECT KC.KCId FROM MSLCatalog.Course Course INNER JOIN MSLCatalog.CourseItems CI ON Course.CourseId = CI.CourseId INNER JOIN MSLCatalog.KC KC ON CI.CourseItemId = KC.CourseItemId AND Course.CourseName IN " + coursesJson + ");"
                    : @"SELECT KCId, QuestionId, DisplayOrder FROM MSLCatalog.KCQuestion;";
                using (SqlCommand sqlCommand = new SqlCommand(fetchKCQuestionQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            quizQuestions.Add(new KCQuestion()
                            {
                                KCId = (int)reader["KCId"],
                                QuestionId = (int)reader["QuestionId"],
                                DisplayOrder = (int)reader["DisplayOrder"]
                            });
                        }
                    }
                }
            }

            using (SqlConnection sqlConnection = new SqlConnection(DestinationDatabase))
            {
                string insertKCQuestionQuery = @"INSERT INTO MSLCatalog.KCQuestion (KCId, QuestionId, DisplayOrder) VALUES (@KCId, @QuestionId, @DisplayOrder);";
                using (SqlCommand sqlCommand = new SqlCommand(insertKCQuestionQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    foreach (KCQuestion quizQuestion in quizQuestions)
                    {
                        sqlCommand.Parameters.Clear();
                        sqlCommand.Parameters.AddWithValue("@KCId", quizMapping[quizQuestion.KCId]);
                        sqlCommand.Parameters.AddWithValue("@QuestionId", questionMapping[quizQuestion.QuestionId]);
                        sqlCommand.Parameters.AddWithValue("@DisplayOrder", quizQuestion.DisplayOrder);
                        sqlCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// Helper function for returning course names from the CSV file
        /// </summary>
        /// <param name="csvPath">CSV file path containing a list of custom courses</param>
        /// <returns>List of courses read from the CSV</returns>
        private static List<string> ReadCoursesCSV(string csvPath)
        {
            List<string> courses = new List<string>();
            using (var reader = new StreamReader(csvPath))
            {
                while (!reader.EndOfStream)
                {
                    courses.Add(reader.ReadLine().Split(';')[0]);
                }
            }

            return courses;
        }

        /// <summary>
        /// Helper function to return a custom string for all courses
        /// </summary>
        /// <param name="words">List containing input words</param>
        /// <returns>JSON string of words</returns>
        private static string CreateCustomString(List<string> words)
        {
            string jsonString = "(";
            bool isFirst = true;
            foreach (string word in words)
            {
                if (isFirst)
                {
                    jsonString += "'" + word + "'";
                    isFirst = false;
                }
                else
                {
                    jsonString += ", '" + word + "'";
                }
            }

            jsonString += ")";

            return jsonString;
        }

        /// <summary>
        /// Helper function to encode any remaining videos on the platform
        /// </summary>
        private static void EncodeRemainingVideos()
        {
            List<Lesson> lessons = new List<Lesson>();
            using (SqlConnection sourceConnection = new SqlConnection(DestinationDatabase))
            {
                sourceConnection.Open();
                string fetchLessonsQuery = @"SELECT LessonId, DownloadUrl FROM MSLCatalog.Lesson WHERE Url LIKE '%fabrikamtrainingmediasvc%' AND (FileType = '' OR FileType IS NULL);";
                using (SqlCommand sourceCommand = new SqlCommand(fetchLessonsQuery, sourceConnection))
                {
                    using (SqlDataReader reader = sourceCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lessons.Add(new Lesson
                            {
                                Id = (int)reader["LessonId"],
                                DownloadUrl = reader["DownloadUrl"].ToString()
                            });
                        }
                    }
                }

                string updateLessonQuery = @"UPDATE MSLCatalog.Lesson SET Url = @Url, DownloadUrl = @DownloadUrl, ThumbnailUrl = @ThumbnailUrl, FileType = 'Video' WHERE LessonId = @LessonId;";
                using (SqlCommand sqlCommand = new SqlCommand(updateLessonQuery, sourceConnection))
                {
                    foreach (Lesson lesson in lessons)
                    {
                        sqlCommand.Parameters.Clear();

                        string lessonURL = CleanUrl(lesson.DownloadUrl);
                        int lastIndex = lessonURL.LastIndexOf('/');
                        int secondLastIndex = lessonURL.LastIndexOf('/', lastIndex - 1);
                        string containerName = lessonURL.Substring(secondLastIndex + 1, lastIndex - secondLastIndex - 1);

                        string sourceSASUriString = GetContainerSasUri(GetContainerReference(SourceStorage, containerName), SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.List);
                        CloudBlobContainer container = new CloudBlobContainer(new Uri(sourceSASUriString));

                        List<string> urls = UploadToAMS(context, lessonURL.Substring(lessonURL.LastIndexOf('/') + 1, lessonURL.Length - lessonURL.LastIndexOf('/') - 1), container);
                        sqlCommand.Parameters.AddWithValue("@Url", urls[2]);
                        sqlCommand.Parameters.AddWithValue("@DownloadUrl", urls[0]);
                        sqlCommand.Parameters.AddWithValue("@ThumbnailUrl", urls[1]);
                        sqlCommand.Parameters.AddWithValue("@LessonId", lesson.Id);
                        sqlCommand.ExecuteNonQuery();

                        Console.WriteLine("Lesson uploaded successfully");
                    }
                }
            }
        }

        /// <summary>
        /// Get container reference with the given connection string
        /// </summary>
        /// <param name="storageConnectionString">Storage account connection string</param>
        /// <param name="containerName">Storage container name</param>
        /// <returns>Container reference</returns>
        private static CloudBlobContainer GetContainerReference(string storageConnectionString, string containerName)
        {
            CloudStorageAccount storageAccount = GetCloudStorageAccount(storageConnectionString);
            CloudBlobClient client = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = client.GetContainerReference(containerName);

            return container;
        }

        /// <summary>
        /// Method to programmatically obtain the SAS URI for a container
        /// </summary>
        /// <param name="container">Storage container</param>
        /// <param name="permissions">SAS permissions</param>
        /// <returns>Secured Access Signature Uri</returns>
        private static string GetContainerSasUri(CloudBlobContainer container, SharedAccessBlobPermissions permissions)
        {
            SharedAccessBlobPolicy sasConstraints = new SharedAccessBlobPolicy();
            sasConstraints.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddHours(24);
            sasConstraints.Permissions = permissions;
            string sasContainerToken = container.GetSharedAccessSignature(sasConstraints);
            
            return container.Uri + sasContainerToken;
        }

        /// <summary>
        /// Load certificate for authenticating app service to active directory application
        /// </summary>
        private static void LoadADAuthenticationCertificate()
        {
            X509Store certStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            certStore.Open(OpenFlags.ReadWrite);
            certStore.Add(new X509Certificate2(
                Convert.FromBase64String(CertificateKey),
                string.Empty,
                X509KeyStorageFlags.PersistKeySet));
            certStore.Close();
        }

        /// <summary>
        /// Get media context services object
        /// </summary>
        /// <returns>CloudMediaContext object</returns>
        private static CloudMediaContext GetMediaContext()
        {
            AzureAdClientCertificate clientCertificate = new AzureAdClientCertificate(AMSClientID, ADCertificateThumbprint);
            AzureAdTokenCredentials credentials = new AzureAdTokenCredentials(TenantName, AzureEnvironments.AzureCloudEnvironment);
            AzureAdTokenProvider provider = new AzureAdTokenProvider(credentials);

            return new CloudMediaContext(new Uri(SecureUrl(RestEndpoint)), provider);
        }

        /// <summary>
        /// Secure the url
        /// </summary>
        /// <param name="url">Unsecured url</param>
        /// <returns>Secured url</returns>
        private static string SecureUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return url;
            }

            if (url.StartsWith(httpPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return string.Concat(httpsPrefix, url.Substring(httpPrefix.Length));
            }

            return url;
        }

        /// <summary>
        /// Clean the URL in case the SAS URL is appended to the original URL
        /// </summary>
        /// <param name="lessonURL">The URL of the blob to be cleaned</param>
        /// <returns>The cleaned URL</returns>
        private static string CleanUrl(string lessonURL)
        {
            if (lessonURL.LastIndexOf('?') != -1)
            {
                lessonURL = lessonURL.Substring(0, lessonURL.LastIndexOf('?'));
            }

            return HttpUtility.UrlDecode(lessonURL);
        }

        /// <summary>
        /// Gets the cloud storage account.
        /// </summary>
        /// <param name="storageConnectionString">Storage connection string</param>
        /// <returns>Cloud Storage Account.</returns>
        private static CloudStorageAccount GetCloudStorageAccount(string storageConnectionString)
        {
            char[] c = new char[] { ';' };
            string[] s = storageConnectionString.Split(c);
            string azureStorageAccountName = s[1];
            azureStorageAccountName = azureStorageAccountName.Substring("AccountName=".Length);
            string azureStorageAccountKey = s[2];
            azureStorageAccountKey = azureStorageAccountKey.Substring("AccountKey=".Length);
            CloudStorageAccount cloudStorageAccount = new CloudStorageAccount(new StorageCredentials(azureStorageAccountName, azureStorageAccountKey), true);

            return cloudStorageAccount;
        }

        /// <summary>
        /// Copy the lesson blob specified from the source container to the destination container
        /// </summary>
        /// <param name="sourceContainer">Source container</param>
        /// <param name="destContainer">Destination container</param>
        /// <param name="lessonURL">URL of the blob to be copied</param>
        /// <param name="courseId">Course ID</param>
        /// <returns>URL of the copied blob</returns>
        private static string UploadBlob(CloudBlobContainer sourceContainer, CloudBlobContainer destContainer, string lessonURL, int courseId)
        {
            lessonURL = CleanUrl(lessonURL);
            int lastIndex = lessonURL.LastIndexOf('/');
            int secondLastIndex = lessonURL.LastIndexOf('/', lastIndex - 1);

            CloudBlockBlob sourceBlob = sourceContainer.GetBlockBlobReference(lessonURL.Substring(secondLastIndex + 1));
            CloudBlockBlob destBlob = destContainer.GetBlockBlobReference(courseId + "/" + lessonURL.Substring(lastIndex + 1));
            destBlob.StartCopy(sourceBlob);

            return destBlob.Uri.ToString();
        }

        /// <summary>
        /// Method to generate the thumbnail and multi-bitrate encoding video assets using AMS
        /// </summary>
        /// <param name="context">CloudMediaContext object</param>
        /// <param name="blobName">Input blob name</param>
        /// <param name="sourceContainer">Source container</param>
        /// <returns>List of input video asset URL, thumbnail URL and multi-bitrate streaming URL</returns>
        private static List<string> UploadToAMS(CloudMediaContext context, string blobName, CloudBlobContainer sourceContainer)
        {
            List<string> urls = new List<string>();

            //// Create input video asset
            IAsset inputAsset = UploadFile(sourceContainer.GetBlockBlobReference(blobName), AssetCreationOptions.None, context, DestinationStorage);
            string downloadUrl = inputAsset.Uri.ToString() + "/" + blobName;

            //// Create thumbnail asset and locator
            string configurationXMLFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MediaEncoderStandard_ThumbnailPreset.xml");
            IAsset thumbnailAsset = GenerateVideoThumbnail(inputAsset, configurationXMLFilePath, context);
            context.Locators.Create(LocatorType.Sas, thumbnailAsset, AccessPermissions.Read, TimeSpan.FromDays(3000));
            IAssetFile imageAssetFile = thumbnailAsset.AssetFiles.Where(af => af.Name.EndsWith(".jpg")).First();
            string thumbnailUrl = thumbnailAsset.Locators.First().BaseUri + "/" + imageAssetFile.Name + thumbnailAsset.Locators.First().ContentAccessComponent;

            //// Create asset corresponding to multi-bitrate encoded videos and streaming URL
            IAsset encodedAsset = EncodeMultiBitrateVideos(context, inputAsset, AssetCreationOptions.None);
            context.Locators.Create(
                LocatorType.OnDemandOrigin,
                encodedAsset,
                AccessPermissions.Read,
                TimeSpan.FromDays(3000));

            string encodedUrl = encodedAsset.GetMpegDashUri().ToString();

            urls.Add(downloadUrl);
            urls.Add(thumbnailUrl);
            urls.Add(encodedUrl);

            return urls;
        }

        /// <summary>
        /// Create an asset corresponding to the input video file
        /// </summary>
        /// <param name="sourceBlob">The input video blob</param>
        /// <param name="options">AssetCreation options</param>
        /// <param name="context">CloudMediaContext object</param>
        /// <param name="storageConnectionString">Storage connection string</param>
        /// <returns>Asset corresponding to the input video</returns>
        private static IAsset UploadFile(CloudBlockBlob sourceBlob, AssetCreationOptions options, CloudMediaContext context, string storageConnectionString)
        {
            StorageCredentials storageCredentials = new StorageCredentials(storageConnectionString.Split(';')[1].Substring("AccountName=".Length), storageConnectionString.Split(';')[2].Substring("AccountKey=".Length));
            sourceBlob.FetchAttributes();
            IAsset inputAsset = context.Assets.CreateFromBlob(sourceBlob, storageCredentials, options);

            return inputAsset;
        }

        /// <summary>
        /// Create the thumbnail asset of the input video
        /// </summary>
        /// <param name="inputAsset">Input asset</param>
        /// <param name="configurationFile">Configuration file for the thumbnail</param>
        /// <param name="context">CloudMediaContext object</param>  
        /// <returns>Asset corresponding to the thumbnail image</returns>
        private static IAsset GenerateVideoThumbnail(IAsset inputAsset, string configurationFile, CloudMediaContext context)
        {
            IJob job = context.Jobs.Create("Video thumbnail job");
            IMediaProcessor mediaProcessor = context.MediaProcessors.GetLatestMediaProcessorByName(MediaProcessorNames.MediaEncoderStandard);

            string configuration = File.ReadAllText(configurationFile);

            ITask task = job.Tasks.AddNew("Video thumbnail task", mediaProcessor, configuration, TaskOptions.None);
            task.InputAssets.Add(inputAsset);
            task.OutputAssets.AddNew("Video thumbnail output asset", AssetCreationOptions.None);
            job.Submit();

            // Check job execution and wait for it to finish
            Task progressJobTask = job.GetExecutionProgressTask(CancellationToken.None);
            progressJobTask.Wait();

            if (job.State == JobState.Finished)
            {
                Console.WriteLine("Thumbnail asset uploaded successfully");
            }

            return job.OutputMediaAssets[0];
        }

        /// <summary>
        /// Multi-bitrate encoding of MP4s
        /// </summary>
        /// <param name="context">CloudMediaContext object</param>
        /// <param name="inputAsset">Input asset</param>
        /// <param name="options">AssetCreation Options</param>
        /// <returns>Asset corresponding to the multi-bitrate encoding of MP4s</returns>
        private static IAsset EncodeMultiBitrateVideos(CloudMediaContext context, IAsset inputAsset, AssetCreationOptions options)
        {
            IJob job = context.Jobs.CreateWithSingleTask(
                "Media Encoder Standard",
                "Adaptive Streaming",
                inputAsset,
                inputAsset.Name + " Multibitrate",
                options);

            Console.WriteLine("Submitting transcoding job...");

            job.Submit();
            job = job.StartExecutionProgressTask(
                j =>
                {
                    Console.WriteLine("Job state : {0}", j.State);
                    Console.WriteLine("Job progress : {0}", j.GetOverallProgress());
                },
                CancellationToken.None).Result;

            Console.WriteLine("Transcoding job finished.");

            return job.OutputMediaAssets[0];
        }
    }
}
