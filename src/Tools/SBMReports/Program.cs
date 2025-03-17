// ***********************************************************************
// <copyright file="Program.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace SBMReports
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Data.SqlClient;
    using System.IO;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Blob;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class Program
    /// </summary>
    public class Program
    {
        /// <summary>
        /// The CSV registered list sensitive
        /// </summary>
        private static readonly string CsvRegisteredListSensitive = @"SBMRegisteredListSensitive.csv";

        /// <summary>
        /// The CSV registered list non sensitive
        /// </summary>
        private static readonly string CsvRegisteredListNonSensitive = @"SBMRegisteredListNonSensitive.csv";

        /// <summary>
        /// The CSV certificate list
        /// </summary>
        private static readonly string CsvCertificateList = @"SBMCertificateList.csv";

        /// <summary>
        /// The CSV registered list sensitive file
        /// </summary>
        private static readonly string CsvRegisteredListSensitiveFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CsvRegisteredListSensitive);

        /// <summary>
        /// The CSV registered list non sensitive file
        /// </summary>
        private static readonly string CsvRegisteredListNonSensitiveFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CsvRegisteredListNonSensitive);

        /// <summary>
        /// The CSV certificate list file
        /// </summary>
        private static readonly string CsvCertificateListFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CsvCertificateList);

        /// <summary>
        /// The reporting container
        /// </summary>
        private static readonly string ReportingContainer = "sbmreports";

        /// <summary>
        /// The reports container
        /// </summary>
        private static CloudBlobContainer reportsContainer = null;

        /// <summary>
        /// Defines the entry point of the application.
        /// </summary>
        /// <param name="args">The arguments.</param>
        public static void Main(string[] args)
        {
            List<DataExported> dataExported = GenerateReports();
            GenerateCSV(dataExported);
        }

        /// <summary>
        /// Generates the reports.
        /// </summary>
        /// <returns>List of Data Exported</returns>
        private static List<DataExported> GenerateReports()
        {
            List<DataExported> exportedData = new List<DataExported>();
            int exceptionCount = 0;
            using (SqlConnection sqlConnection = new SqlConnection(ConfigurationManager.AppSettings["DBConnectionString"]))
            {
                string query = @"SELECT C.CourseName, FirstName + ' ' + LastName AS 'UserName', EmailAddress, Phone, NumCompletedLessons, NumPublishedLessons, NumCompletedKCs, NumPublishedKCs, CASE WHEN C.CertificateStatus = 2 THEN CONVERT(VARCHAR, ExamScore) ELSE 'Not Applicable' END AS 'ExamScore', MU.CreateDateTime AS 'Site Registration Date', CU.CreatedDate AS 'Course Registration Date', CASE WHEN CourseEndDateTime IS NULL THEN 'Not Certified' ELSE CONVERT(VARCHAR, CourseEndDateTime, 101) END AS 'CertificateDate', CustomProfileFields
FROM MSLCatalog.MLXUser MU INNER JOIN MSLCatalog.LearnerCourseActivity LCA ON MU.UserID = LCA.UserID INNER JOIN MSLCatalog.Course C ON LCA.CourseID = C.CourseID INNER JOIN MSLCatalog.CourseUsers CU ON C.CourseID = CU.CourseId AND MU.UserID = CU.UserId;";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlConnection.Open();
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                JObject customProfileFieldObject = reader["CustomProfileFields"] != null ? JObject.Parse(reader["CustomProfileFields"].ToString()) : null;

                                var dataExported = new DataExported();
                                dataExported.CourseName = reader["CourseName"].ToString();
                                dataExported.UserName = reader["UserName"].ToString();
                                dataExported.State = customProfileFieldObject != null && customProfileFieldObject["1"] != null ? customProfileFieldObject["1"].ToString() : string.Empty;
                                dataExported.City = customProfileFieldObject != null && customProfileFieldObject["2"] != null ? customProfileFieldObject["2"].ToString() : string.Empty;
                                dataExported.DesignationType = customProfileFieldObject != null && customProfileFieldObject["3"] != null ? customProfileFieldObject["3"].ToString() : string.Empty;
                                dataExported.Designation = customProfileFieldObject != null && customProfileFieldObject["4"] != null ? customProfileFieldObject["4"].ToString() : string.Empty;
                                dataExported.Gender = customProfileFieldObject != null && customProfileFieldObject["5"] != null ? customProfileFieldObject["5"].ToString() : string.Empty;
                                dataExported.EmailAddress = reader["EmailAddress"].ToString();
                                dataExported.Phone = reader["Phone"].ToString();
                                dataExported.LessonCompletion = reader["NumCompletedLessons"].ToString() + " out of " + reader["NumPublishedLessons"].ToString();
                                dataExported.KCCompletion = reader["NumCompletedKCs"].ToString() + " out of " + reader["NumPublishedKCs"].ToString();
                                dataExported.ExamScore = reader["ExamScore"].ToString();
                                dataExported.SiteRegistrationDate = reader["Site Registration Date"].ToString();
                                dataExported.CourseRegistrationDate = reader["Course Registration Date"].ToString();
                                dataExported.CertificateDate = reader["CertificateDate"].ToString();
                                exportedData.Add(dataExported);
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine("Exception count : " + ++exceptionCount + ". Exception : " + e.ToString());
                                continue;
                            }
                        }
                    }
                }
            }

            return exportedData;
        }

        /// <summary>
        /// Generates the CSV.
        /// </summary>
        /// <param name="exportedData">The exported data.</param>
        private static void GenerateCSV(List<DataExported> exportedData)
        {
            List<string> registeredListSensitiveHeaders = new List<string>()
            {
                "Course",
                "Name",
                "State",
                "City",
                "Designation Type",
                "Designation",
                "Gender",
                "Phone",
                "Email Address",
                "Lesson Completion",
                "Quiz Completion",
                "Exam Score",
                "Site Registration Date",
                "Course Registration Date",
                "Certificate Date"
            };

            using (StreamWriter writer = new StreamWriter(CsvRegisteredListSensitiveFile))
            {
                foreach (string header in registeredListSensitiveHeaders)
                {
                    writer.Write(header + ",");
                }

                writer.WriteLine();

                // Loop through the data and add to CSV
                foreach (DataExported data in exportedData)
                {
                    if (data.CourseName.Contains(","))
                    {
                        data.CourseName = "\"" + data.CourseName + "\"";
                    }

                    writer.Write(data.CourseName + ",");

                    if (data.UserName.Contains(","))
                    {
                        data.UserName = "\"" + data.UserName + "\"";
                    }

                    writer.Write(data.UserName + ",");

                    if (data.State.Contains(","))
                    {
                        data.State = "\"" + data.State + "\"";
                    }

                    writer.Write(data.State + ",");

                    if (data.City.Contains(","))
                    {
                        data.City = "\"" + data.City + "\"";
                    }

                    writer.Write(data.City + ",");

                    if (data.DesignationType.Contains(","))
                    {
                        data.DesignationType = "\"" + data.DesignationType + "\"";
                    }

                    writer.Write(data.DesignationType + ",");

                    if (data.Designation.Contains(","))
                    {
                        data.Designation = "\"" + data.Designation + "\"";
                    }

                    writer.Write(data.Designation + ",");

                    if (data.Gender.Contains(","))
                    {
                        data.Gender = "\"" + data.Gender + "\"";
                    }

                    writer.Write(data.Gender + ",");

                    if (data.Phone.Contains(","))
                    {
                        data.Phone = "\"" + data.Phone + "\"";
                    }

                    writer.Write(data.Phone + ",");

                    if (data.EmailAddress.Contains(","))
                    {
                        data.EmailAddress = "\"" + data.EmailAddress + "\"";
                    }

                    writer.Write(data.EmailAddress + ",");

                    if (data.LessonCompletion.Contains(","))
                    {
                        data.LessonCompletion = "\"" + data.LessonCompletion + "\"";
                    }

                    writer.Write(data.LessonCompletion + ",");

                    if (data.KCCompletion.Contains(","))
                    {
                        data.KCCompletion = "\"" + data.KCCompletion + "\"";
                    }

                    writer.Write(data.KCCompletion + ",");

                    if (data.ExamScore.Contains(","))
                    {
                        data.ExamScore = "\"" + data.ExamScore + "\"";
                    }

                    writer.Write(data.ExamScore + ",");

                    writer.Write(data.SiteRegistrationDate + ",");
                    writer.Write(data.CourseRegistrationDate + ",");
                    writer.Write(data.CertificateDate);

                    writer.WriteLine();
                }
            }

            List<string> registeredListNonSensitiveHeaders = new List<string>()
            {
                "Course",
                "Name",
                "State",
                "City",
                "Designation Type",
                "Designation"
            };

            using (StreamWriter writer = new StreamWriter(CsvRegisteredListNonSensitiveFile))
            {
                foreach (string header in registeredListNonSensitiveHeaders)
                {
                    writer.Write(header + ",");
                }

                writer.WriteLine();

                // Loop through all data and write to CSV
                foreach (DataExported data in exportedData)
                {
                    if (data.CourseName.Contains(","))
                    {
                        data.CourseName = "\"" + data.CourseName + "\"";
                    }

                    writer.Write(data.CourseName + ",");

                    if (data.UserName.Contains(","))
                    {
                        data.UserName = "\"" + data.UserName + "\"";
                    }

                    writer.Write(data.UserName + ",");

                    if (data.State.Contains(","))
                    {
                        data.State = "\"" + data.State + "\"";
                    }

                    writer.Write(data.State + ",");

                    if (data.City.Contains(","))
                    {
                        data.City = "\"" + data.City + "\"";
                    }

                    writer.Write(data.City + ",");

                    if (data.DesignationType.Contains(","))
                    {
                        data.DesignationType = "\"" + data.DesignationType + "\"";
                    }

                    writer.Write(data.DesignationType + ",");

                    if (data.Designation.Contains(","))
                    {
                        data.Designation = "\"" + data.Designation + "\"";
                    }

                    writer.Write(data.Designation + ",");

                    writer.WriteLine();
                }
            }

            List<string> certificateListHeaders = new List<string>()
            {
                "Course",
                "Name",
                "State",
                "City",
                "Designation Type",
                "Designation",
                "Certificate Date"
            };

            using (StreamWriter writer = new StreamWriter(CsvCertificateListFile))
            {
                foreach (string header in certificateListHeaders)
                {
                    writer.Write(header + ",");
                }

                writer.WriteLine();

                // Loop through all data and write to CSV
                foreach (DataExported data in exportedData)
                {
                    if (data.CourseName.Contains(","))
                    {
                        data.CourseName = "\"" + data.CourseName + "\"";
                    }

                    writer.Write(data.CourseName + ",");

                    if (data.UserName.Contains(","))
                    {
                        data.UserName = "\"" + data.UserName + "\"";
                    }

                    writer.Write(data.UserName + ",");

                    if (data.State.Contains(","))
                    {
                        data.State = "\"" + data.State + "\"";
                    }

                    writer.Write(data.State + ",");

                    if (data.City.Contains(","))
                    {
                        data.City = "\"" + data.City + "\"";
                    }

                    writer.Write(data.City + ",");

                    if (data.DesignationType.Contains(","))
                    {
                        data.DesignationType = "\"" + data.DesignationType + "\"";
                    }

                    writer.Write(data.DesignationType + ",");

                    if (data.Designation.Contains(","))
                    {
                        data.Designation = "\"" + data.Designation + "\"";
                    }

                    writer.Write(data.Designation + ",");

                    writer.Write(data.CertificateDate);

                    writer.WriteLine();
                }
            }

            UploadToBlob(CsvRegisteredListSensitiveFile, CsvRegisteredListSensitive);
            UploadToBlob(CsvRegisteredListNonSensitiveFile, CsvRegisteredListNonSensitive);
            UploadToBlob(CsvCertificateListFile, CsvCertificateList);
        }

        /// <summary>
        /// Uploads to BLOB.
        /// </summary>
        /// <param name="csvFile">The CSV file.</param>
        /// <param name="blobName">Name of the BLOB.</param>
        private static void UploadToBlob(string csvFile, string blobName)
        {
            if (reportsContainer == null)
            {
                SetContainer();
            }

            CloudBlockBlob blob = reportsContainer.GetBlockBlobReference(blobName);
            using (Stream file = File.OpenRead(csvFile))
            {
                blob.UploadFromStream(file);
            }
        }

        /// <summary>
        /// Sets the container.
        /// </summary>
        private static void SetContainer()
        {
            if (reportsContainer == null)
            {
                CloudStorageAccount storageAccount = CloudStorageAccount.Parse(ConfigurationManager.AppSettings["StorageConnection"]);
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
                reportsContainer = blobClient.GetContainerReference(ReportingContainer);
                if (reportsContainer.CreateIfNotExists())
                {
                    reportsContainer.SetPermissions(new BlobContainerPermissions { PublicAccess = BlobContainerPublicAccessType.Container });
                }
            }
        }
    }
}
