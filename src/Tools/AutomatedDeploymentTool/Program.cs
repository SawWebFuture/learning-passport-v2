// ***********************************************************************
// <copyright file="Program.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary>For migrating the content of one Sangam deployment to another Sangam deployment</summary>
// ***********************************************************************

namespace MediaEncodingJob
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Security.Cryptography.X509Certificates;
    using System.Threading;
    using System.Threading.Tasks;
    using AutomatedDeploymentTool;
    using Microsoft.WindowsAzure.MediaServices.Client;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Auth;
    using Microsoft.WindowsAzure.Storage.Blob;
    using Newtonsoft.Json;

    /// <summary>
    /// Program class
    /// </summary>
    public class Program
    {
        /// <summary>
        /// http prefix
        /// </summary>
        private static readonly string HttpPrefix = "http://";

        /// <summary>
        /// https prefix
        /// </summary>
        private static readonly string HttpsPrefix = "https://";

        /// <summary>
        /// Source container where the blob hierarchy is present
        /// </summary>
        private static readonly string SourceContainerName = ConfigurationManager.AppSettings["SourceContainerName"];

        /// <summary>
        /// Video container where the videos are copied temporarily
        /// </summary>
        private static readonly string VideoContainerName = ConfigurationManager.AppSettings["VideoContainerName"];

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
        /// Destination AMS account Rest endpoint
        /// </summary>
        private static readonly string RestEndpoint = ConfigurationManager.AppSettings["MediaServicesRestEndpoint"];

        /// <summary>
        /// Database connection string
        /// </summary>
        private static readonly string DatabaseConnectionString = ConfigurationManager.AppSettings["DBConnection"];

        /// <summary>
        /// Azure storage connection string
        /// </summary>
        private static readonly string StorageConnectionString = ConfigurationManager.AppSettings["StorageConnection"];

        /// <summary>
        /// Main method
        /// </summary>
        /// <param name="args">Arguments array</param>
        public static void Main(string[] args)
        {
            LoadADAuthenticationCertificate();
            CloudMediaContext context = GetMediaContext();
            ListAllBlobCategories(context, SourceContainerName);
        }

        /// <summary>
        /// Creates a flat listing of blob hierarchy
        /// </summary>
        /// <param name="context">CloudMediaContext object</param>
        /// <param name="containerName">Storage container name</param>
        public static void ListAllBlobCategories(CloudMediaContext context, string containerName)
        {
            string sourceSASUri = GetContainerSasUri(GetContainerReference(StorageConnectionString, SourceContainerName), SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.List);
            CloudBlobContainer sourceContainer = new CloudBlobContainer(new Uri(sourceSASUri));
            string videoContainerSASUri = GetContainerSasUri(GetContainerReference(StorageConnectionString, VideoContainerName), SharedAccessBlobPermissions.Read | SharedAccessBlobPermissions.List | SharedAccessBlobPermissions.Write | SharedAccessBlobPermissions.Create);
            CloudBlobContainer videoContainer = new CloudBlobContainer(new Uri(videoContainerSASUri));
            
            Dictionary<string, int> categoryIDs = new Dictionary<string, int>();
            Dictionary<string, int> courseIDs = new Dictionary<string, int>();

            foreach (IListBlobItem item in sourceContainer.ListBlobs(null, false))
            {
                int x1 = item.Uri.ToString().LastIndexOf("/");
                string categoryName = item.Uri.ToString().Substring(x1 > 0 ? item.Uri.ToString().LastIndexOf("/", x1 - 1) : -1).Trim('/');
                int categoryID = AddCollegeToOrganization(categoryName);
                categoryIDs.Add(categoryName, categoryID);
            }

            foreach (string categoryName in categoryIDs.Keys)
            {
                var courseBlobs = sourceContainer.ListBlobs(prefix: categoryName, useFlatBlobListing: true);
                foreach (var blob in courseBlobs)
                {
                    int x1 = blob.Uri.ToString().LastIndexOf("/");
                    int x2 = blob.Uri.ToString().LastIndexOf("/", x1 - 1);
                    string courseName = blob.Uri.ToString().Substring(x2 + 1, x1 - x2 - 1);

                    if (!courseIDs.ContainsKey(courseName))
                    {
                        int courseID = AddProductToCollege(courseName, categoryIDs[categoryName]);
                        courseIDs.Add(courseName, courseID);
                    }

                    string moduleName = blob.Uri.ToString().Substring(blob.Uri.ToString().LastIndexOf("/") + 1, blob.Uri.ToString().Length - blob.Uri.ToString().LastIndexOf("/") - 1);
                    CloudBlockBlob sourceBlob = sourceContainer.GetBlockBlobReference(blob.Uri.ToString().Substring(blob.Uri.ToString().IndexOf(SourceContainerName) + SourceContainerName.Length + 1, blob.Uri.ToString().Length - blob.Uri.ToString().IndexOf(SourceContainerName) - SourceContainerName.Length - 1));
                    if (Path.GetExtension(moduleName).Equals(".mp4") || Path.GetExtension(moduleName).Equals(".mkv"))
                    {
                        CloudBlockBlob destinationBlob = videoContainer.GetBlockBlobReference(moduleName);
                        destinationBlob.StartCopy(sourceBlob);
                        List<string> urls = UploadToAMS(context, destinationBlob.Uri.ToString(), videoContainer);
                        AddLessonToProduct(courseIDs[courseName], moduleName.Substring(0, moduleName.LastIndexOf(".")), urls[2], urls[0], urls[1], "Video");
                    }
                    else if (Path.GetExtension(moduleName).Equals(".csv"))
                    {
                        string quizPath = Path.Combine(Environment.CurrentDirectory, moduleName);
                        using (var client = new WebClient())
                        {
                            client.DownloadFile(sourceBlob.Uri.ToString(), quizPath);
                        }

                        AddQuizToProduct(courseIDs[courseName], quizPath);
                    }
                    else
                    {
                        AddLessonToProduct(courseIDs[courseName], moduleName.Substring(0, moduleName.LastIndexOf(".")), sourceBlob.Uri.ToString(), sourceBlob.Uri.ToString(), string.Empty, Path.GetExtension(moduleName).Trim('.'));
                    }
                }
            }
        }

        /// <summary>
        /// Add offer
        /// </summary>
        /// <param name="offerName">Offer name</param>
        /// <returns>Offer Id</returns>
        public static int AddCollegeToOrganization(string offerName)
        {
            int offerId = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseConnectionString))
            {
                string insertOfferQuery = @"INSERT INTO MSLCatalog.Offer (OfferName, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, Logo) OUTPUT INSERTED.OfferID VALUES (@OfferName, getdate(), getdate(), -1, -1, '');";
                using (SqlCommand sqlCommand = new SqlCommand(insertOfferQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@OfferName", offerName);
                    offerId = (int)sqlCommand.ExecuteScalar();
                }

                string insertSubscriptionQuery = @"INSERT INTO MSLCatalog.Subscription (SubscriptionName, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, OrganizationID, OfferID) VALUES (@SubscriptionName, getdate(), getdate(), -1, -1, @OrganizationID, @OfferID);";
                using (SqlCommand sqlCommand = new SqlCommand(insertSubscriptionQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@SubscriptionName", offerName);
                    sqlCommand.Parameters.AddWithValue("@OrganizationID", 2);
                    sqlCommand.Parameters.AddWithValue("@OfferID", offerId);
                    sqlCommand.ExecuteNonQuery();
                }
            }

            return offerId;
        }

        /// <summary>
        /// Add course and also add the mapping to the offer
        /// </summary>
        /// <param name="productName">Course name</param>
        /// <param name="offerId">Offer Id</param>
        /// <returns>Course Id</returns>
        public static int AddProductToCollege(string productName, int offerId)
        {
            int productId = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseConnectionString))
            {
                string insertProductQuery = @"INSERT INTO MSLCatalog.Product (ProductName, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, ProductTypeID, IsActive) OUTPUT INSERTED.ProductID VALUES (@ProductName, getdate(), getdate(), -1, -1, 3, 1);";
                using (SqlCommand sqlCommand = new SqlCommand(insertProductQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@ProductName", productName);
                    productId = (int)sqlCommand.ExecuteScalar();
                }

                string insertOfferProductQuery = @"INSERT INTO MSLCatalog.OfferProduct (OfferID, ProductID, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy) VALUES (@OfferID, @ProductID, getdate(), getdate(), -1, -1);";
                using (SqlCommand sqlCommand = new SqlCommand(insertOfferProductQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@OfferID", offerId);
                    sqlCommand.Parameters.AddWithValue("@ProductID", productId);
                    sqlCommand.ExecuteNonQuery();
                }

                string insertCourseQuery = @"INSERT INTO MSLCatalog.Course (CourseName, CreateDatetime, ChangeDatetime, CreatedBy, UpdatedBy, CourseID, CourseRegistrationFlow, CertificateStatus, IsPublished, NumPublishedLessons, NumPublishedKCs, NumCourseEnrollments, NumCourseCompletions, CourseIconFileURL) VALUES (@CourseName, getdate(), getdate(), -1, -1, @CourseID, 2, 0, 1, 0, 0, 0, 0, '');";
                using (SqlCommand sqlCommand = new SqlCommand(insertCourseQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseName", productName);
                    sqlCommand.Parameters.AddWithValue("@CourseID", productId);
                    sqlCommand.ExecuteNonQuery();
                }

                string insertCourseInstructorQuery = @"INSERT INTO MSLCatalog.CourseInstructors (CourseID, InstructorEmailId, CreatedDate, CreatedBy) VALUES (@CourseID, 'projectsangamsuperadmn@outlook.com', getdate(), -1);";
                using (SqlCommand sqlCommand = new SqlCommand(insertCourseInstructorQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseID", productId);
                    sqlCommand.ExecuteNonQuery();
                }
            }

            return productId;
        }

        /// <summary>
        /// Add lesson to course
        /// </summary>
        /// <param name="courseID">Course Id</param>
        /// <param name="lessonTitle">Lesson name</param>
        /// <param name="url">Lesson source URL</param>
        /// <param name="downloadUrl">Download URL</param>
        /// <param name="thumbnailUrl">Thumbnail URL</param>
        /// <param name="fileType">File type</param>
        /// <returns>Lesson Id</returns>
        public static int AddLessonToProduct(int courseID, string lessonTitle, string url, string downloadUrl, string thumbnailUrl, string fileType)
        {
            int displayOrder = 0, courseItemID = -1, lessonID = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseConnectionString))
            {
                string getDisplayOrderQuery = @"SELECT DisplayOrder FROM MSLCatalog.CourseItems WHERE CourseID = @CourseID;";
                using (SqlCommand sqlCommand = new SqlCommand(getDisplayOrderQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@CourseID", courseID);
                    var dispOrder = sqlCommand.ExecuteScalar();
                    displayOrder = dispOrder != null ? (int)dispOrder + 1 : displayOrder + 1;
                }

                string insertCourseItemQuery = @"INSERT INTO MSLCatalog.CourseItems (CourseID, DisplayOrder, IsPublished) OUTPUT INSERTED.CourseItemID VALUES (@CourseID, @DisplayOrder, 1);";
                using (SqlCommand sqlCommand = new SqlCommand(insertCourseItemQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseID", courseID);
                    sqlCommand.Parameters.AddWithValue("@DisplayOrder", displayOrder);
                    courseItemID = (int)sqlCommand.ExecuteScalar();
                }

                string insertLessonQuery = @"INSERT INTO MSLCatalog.Lesson (AuthorId, Title, Description, Url, DownloadUrl, ThumbnailUrl, IsProtected, FileType, CourseItemID) OUTPUT INSERTED.LessonID VALUES (-1, @LessonTitle, '', @Url, @DownloadUrl, @ThumbnailUrl, 1, @FileType, @CourseItemID);";
                using (SqlCommand sqlCommand = new SqlCommand(insertLessonQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@LessonTitle", lessonTitle);
                    sqlCommand.Parameters.AddWithValue("@Url", url);
                    sqlCommand.Parameters.AddWithValue("@DownloadUrl", downloadUrl);
                    sqlCommand.Parameters.AddWithValue("@ThumbnailUrl", thumbnailUrl);
                    sqlCommand.Parameters.AddWithValue("@FileType", fileType);
                    sqlCommand.Parameters.AddWithValue("@CourseItemID", courseItemID);
                    lessonID = (int)sqlCommand.ExecuteScalar();
                }
            }

            return lessonID;
        }

        /// <summary>
        /// Method to add quiz to course
        /// </summary>
        /// <param name="courseID">Course ID</param>
        /// <param name="quizPath">Quiz path</param>
        public static void AddQuizToProduct(int courseID, string quizPath)
        {
            int displayOrder = 0, courseItemID = -1, questionID = -1, quizID = -1;
            using (SqlConnection sqlConnection = new SqlConnection(DatabaseConnectionString))
            {
                string getDisplayOrderQuery = @"SELECT DisplayOrder FROM MSLCatalog.CourseItems WHERE CourseID = @CourseID;";
                using (SqlCommand sqlCommand = new SqlCommand(getDisplayOrderQuery, sqlConnection))
                {
                    sqlConnection.Open();
                    sqlCommand.Parameters.AddWithValue("@CourseID", courseID);
                    var dispOrder = sqlCommand.ExecuteScalar();
                    displayOrder = dispOrder != null ? (int)dispOrder + 1 : displayOrder + 1;
                }

                string insertCourseItemQuery = @"INSERT INTO MSLCatalog.CourseItems (CourseID, DisplayOrder, IsPublished) OUTPUT INSERTED.CourseItemID VALUES (@CourseID, @DisplayOrder, 1);";
                using (SqlCommand sqlCommand = new SqlCommand(insertCourseItemQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@CourseID", courseID);
                    sqlCommand.Parameters.AddWithValue("@DisplayOrder", displayOrder);
                    courseItemID = (int)sqlCommand.ExecuteScalar();
                }

                List<int> questionIDs = new List<int>();
                string insertQuestionQuery = @"INSERT INTO MSLCatalog.Question (AuthorId, QuestionTypeId, IsActive, IsPrivate, CategoryId, CreateDatetime, QuestionContent, Answer, AnswerOptions, AnswerComments, ErrorReported, UsageCount, IsShuffleAnswers, Weightage) OUTPUT INSERTED.QuestionID " +
"VALUES (-1, 2, 1, @IsPrivate, 0, getdate(), @QuestionContent, @Answer, @AnswerOptions, @AnswerComments, 0, 1, @IsShuffleAnswers, 1);";
                using (SqlCommand sqlCommand = new SqlCommand(insertQuestionQuery, sqlConnection))
                {
                    using (var reader = new StreamReader(quizPath))
                    {
                        reader.ReadLine();
                        while (!reader.EndOfStream)
                        {
                            sqlCommand.Parameters.Clear();
                            var values = reader.ReadLine().Split(',');
                            sqlCommand.Parameters.AddWithValue("@QuestionContent", values[1]);
                            AnswerOptions answerOptions = new AnswerOptions()
                            {
                                Options = new List<string>()
                            };
                            answerOptions.Options.Add(values[2]);
                            answerOptions.Options.Add(values[3]);
                            answerOptions.Options.Add(values[4]);
                            answerOptions.Options.Add(values[5]);
                            sqlCommand.Parameters.AddWithValue("@AnswerOptions", JsonConvert.SerializeObject(answerOptions));
                            Answer answer = new Answer()
                            {
                                CorrectAnsers = new List<int>()
                            };
                            answer.CorrectAnsers.Add(Convert.ToInt32(values[6]));
                            sqlCommand.Parameters.AddWithValue("@Answer", JsonConvert.SerializeObject(answer));
                            sqlCommand.Parameters.AddWithValue("@IsPrivate", values[7]);
                            sqlCommand.Parameters.AddWithValue("@AnswerComments", values[8]);
                            sqlCommand.Parameters.AddWithValue("@IsShuffleAnswers", values[9]);
                            questionID = (int)sqlCommand.ExecuteScalar();
                            questionIDs.Add(questionID);
                        }
                    }
                }

                string insertQuizQuery = @"INSERT INTO MSLCatalog.KC (AuthorId, TotalScore, TotalQuestions, CreateDatetime, StartDatetime, EndDatetime, Title, IsExamMode, IsShuffleQuestions, IsCertificationKc, IsAnswerCorrectnessHidden, ReminderBeforeDays, IsSurvey, CourseItemId, QuizType, PassingPercent, NumOfAttempts) " +
                    "OUTPUT INSERTED.KCId VALUES (-1, 100, @TotalQuestions, getdate(), getdate(), getdate(), @Title, 0, @IsShuffleQuestions, 0, 0, 0, 0, @CourseItemId, @QuizType, @PassingPercent, @NumOfAttempts)";
                using (SqlCommand sqlCommand = new SqlCommand(insertQuizQuery, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@TotalQuestions", 0);
                    sqlCommand.Parameters.AddWithValue("@Title", "title");
                    sqlCommand.Parameters.AddWithValue("@IsShuffleQuestions", 1);
                    sqlCommand.Parameters.AddWithValue("@CourseItemId", courseItemID);
                    sqlCommand.Parameters.AddWithValue("@QuizType", 0);
                    sqlCommand.Parameters.AddWithValue("@PassingPercent", 0);
                    sqlCommand.Parameters.AddWithValue("@NumOfAttempts", 0);
                    quizID = (int)sqlCommand.ExecuteScalar();
                }

                string insertQuizQuestionQuery = @"INSERT INTO MSLCatalog.KCQuestion (KCId, QuestionId, DisplayOrder) VALUES (@KCId, @QuestionId, @DisplayOrder);";
                int questionDisplayOrder = 1;
                using (SqlCommand sqlCommand = new SqlCommand(insertQuizQuestionQuery, sqlConnection))
                {
                    foreach (int quesID in questionIDs)
                    {
                        sqlCommand.Parameters.Clear();
                        sqlCommand.Parameters.AddWithValue("@KCId", quizID);
                        sqlCommand.Parameters.AddWithValue("@QuestionId", quesID);
                        sqlCommand.Parameters.AddWithValue("@DisplayOrder", questionDisplayOrder++);
                        sqlCommand.ExecuteNonQuery();
                    }
                }
            }
        }

        /// <summary>
        /// Load certificate for authenticating app service to active directory application
        /// </summary>
        private static void LoadADAuthenticationCertificate()
        {
            X509Store certStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
            certStore.Open(OpenFlags.ReadWrite);
            certStore.Add(new X509Certificate2(
                Convert.FromBase64String(ConfigurationManager.AppSettings["CertificateKey"]),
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
        /// Get container reference with the given connection string
        /// </summary>
        /// <param name="connectionString">Storage account connection string</param>
        /// <param name="containerName">Storage container name</param>
        /// <returns>Container reference</returns>
        private static CloudBlobContainer GetContainerReference(string connectionString, string containerName)
        {
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = blobClient.GetContainerReference(containerName);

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
        /// Method to generate the thumbnail and multi-bitrate encoding video assets using AMS
        /// </summary>
        /// <param name="context">CloudMediaContext object</param>
        /// <param name="lessonURL">Lesson blob URL</param>
        /// <param name="sourceContainer">Source container</param>
        /// <returns>List of input video asset URL, thumbnail URL and multi-bitrate streaming URL</returns>
        private static List<string> UploadToAMS(CloudMediaContext context, string lessonURL, CloudBlobContainer sourceContainer)
        {
            List<string> urls = new List<string>();

            //// Create input video asset
            string lessonName = lessonURL.Substring(lessonURL.IndexOf(VideoContainerName) + VideoContainerName.Length + 1, lessonURL.Length - lessonURL.IndexOf(VideoContainerName) - VideoContainerName.Length - 1);
            IAsset inputAsset = UploadFile(sourceContainer.GetBlockBlobReference(lessonName), AssetCreationOptions.None, context, StorageConnectionString);
            string downloadUrl = inputAsset.Uri.ToString() + "/" + lessonURL.Substring(lessonURL.LastIndexOf(@"/") + 1, lessonURL.Length - lessonURL.LastIndexOf(@"/") - 1);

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

            if (url.StartsWith(HttpPrefix, StringComparison.OrdinalIgnoreCase))
            {
                return string.Concat(HttpsPrefix, url.Substring(HttpPrefix.Length));
            }

            return url;
        }
    }
}