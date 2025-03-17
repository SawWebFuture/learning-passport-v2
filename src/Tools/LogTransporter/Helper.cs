// ***********************************************************************
// <copyright file="Helper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace LogTransporter
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Threading;
    using LogTransporter.Models;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.DataContracts;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Blob;
    using Newtonsoft.Json;

    /// <summary>
    /// Helper functions for uploading logs to application insights
    /// </summary>
    public class Helper
    {
        /// <summary>
        /// Local path where downloaded logs are stored
        /// </summary>
        private const string LocalLogDirectoryPath = @"D:\home\TempLogs";

        /// <summary>
        /// Local path where existing log directories are stored
        /// </summary>
        private const string ExistingLogPath = LocalLogDirectoryPath + @"\existingLogs.txt";

        /// <summary>
        /// Prefix directory name
        /// </summary>
        private const string DiagnosticsLogPrefix = "diagnosticlogscontainer";

        /// <summary>
        /// Key used for exception message while logging
        /// </summary>
        private const string ExceptionMessagePrefix = "Exception message";

        /// <summary>
        /// Interval between any two calls made to application insight
        /// </summary>
        private const int IntervalBetweenTwoCalls = 1000;

        /// <summary>
        /// Interval between any two different log files
        /// </summary>
        private const int IntervalBetweenTwoFiles = 10000;

        /// <summary>
        /// String to search for blob name, continuous export folder contains this name
        /// </summary>
        private const string AppInsights = "appinsights";

        /// <summary>
        /// Date formatter string to get date
        /// </summary>
        private const string DateFormat = "d2";

        /// <summary>
        /// ApplicationName key which differentiates between deployments
        /// </summary>
        private const string ApplicationNameKey = "ApplicationName";

        /// <summary>
        /// Application Insights TelemetryClient Instance
        /// </summary>
        private readonly TelemetryClient telemetryClient = new TelemetryClient();

        /// <summary>
        /// Local File Name for downloaded files
        /// </summary>
        private readonly string localFileNamePrefix = LocalLogDirectoryPath + @"\log";

        /// <summary>
        /// Storage account name
        /// </summary>
        private readonly string storageAccountName = ConfigurationManager.AppSettings["LogsStorageAccountName"];

        /// <summary>
        /// Storage Account Key
        /// </summary>
        private readonly string storageAccountKey = ConfigurationManager.AppSettings["LogsStorageAccountKey"];

        /// <summary>
        /// Instrumentation Key for Application Insights
        /// </summary>
        private readonly string instrumentationKey = ConfigurationManager.AppSettings["ApplicationInsightsInstrumentationKey"];

        /// <summary>
        /// HashSet that maintains existing blobs
        /// </summary>
        private readonly HashSet<string> existingBlobs = new HashSet<string>();

        /// <summary>
        /// Blobs path which will be parsed and pushed to app insight
        /// </summary>
        private Dictionary<DataType, HashSet<string>> blobPaths = new Dictionary<DataType, HashSet<string>>();

        /// <summary>
        /// Number of blobs downloaded
        /// </summary>
        private int downloadedLogCount;

        /// <summary>
        /// Total number of exception logs
        /// </summary>
        private int totalLogsCount;

        /// <summary>
        /// Types of data being collected from application insight
        /// </summary>
        private enum DataType
        {
            /// <summary>
            /// Event data
            /// </summary>
            Event,

            /// <summary>
            /// Requests data
            /// </summary>
            Requests,

            /// <summary>
            /// Exception data
            /// </summary>
            Exceptions,

            /// <summary>
            /// Logs data
            /// </summary>
            Logs
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Helper"/> class
        /// </summary>
        public void Preprocessing()
        {
            Console.WriteLine("Preprocessing...");
            this.blobPaths.Add(DataType.Event, new HashSet<string>());
            this.blobPaths.Add(DataType.Exceptions, new HashSet<string>());
            this.blobPaths.Add(DataType.Requests, new HashSet<string>());
            this.downloadedLogCount = 0;

            if (Directory.Exists(LocalLogDirectoryPath))
            {
                if (File.Exists(ExistingLogPath))
                {
                    this.existingBlobs.UnionWith(File.ReadAllLines(ExistingLogPath));
                }

                Directory.Delete(LocalLogDirectoryPath, true);
            }

            Thread.Sleep(2000);
            Directory.CreateDirectory(LocalLogDirectoryPath);
            this.totalLogsCount = 0;

            TelemetryConfiguration.Active.InstrumentationKey = this.instrumentationKey;
        }

        /// <summary>
        /// Method to download logs and application insight data of previous and current day from telemetry store and save them locally
        /// </summary>
        public void DownloadFiles()
        {
            Console.WriteLine("Connecting to Azure Storage account " + this.storageAccountName + " and creating client.");
            CloudStorageAccount account = CloudStorageAccount.Parse("AccountName=" + this.storageAccountName + ";AccountKey=" + this.storageAccountKey + ";EndpointSuffix=core.windows.net;DefaultEndpointsProtocol=https;");
            CloudBlobClient client = account.CreateCloudBlobClient();

            Console.WriteLine("Iterating through all containers in account " + this.storageAccountName);
            foreach (var container in client.ListContainers(null, ContainerListingDetails.All))
            {
                Console.WriteLine("Now inspecting container " + container.Name);
                foreach (IListBlobItem blob in container.ListBlobs())
                {
                    CloudBlobDirectory directory = blob as CloudBlobDirectory;
                    foreach (CloudBlobDirectory deploymentDirectory in directory.ListBlobs())
                    {
                        if (deploymentDirectory.Prefix.Contains(AppInsights))
                        {
                            foreach (DataType dataType in Enum.GetValues(typeof(DataType)))
                            {
                                this.DownloadFile(deploymentDirectory, dataType.ToString() + "/" + this.GetAppInsightDirectoryFormat(DateTime.UtcNow.AddDays(-1), "-"), dataType);
                                this.DownloadFile(deploymentDirectory, dataType.ToString() + "/" + this.GetAppInsightDirectoryFormat(DateTime.UtcNow, "-"), dataType);
                            }
                        }
                        else
                        {
                            this.DownloadFile(deploymentDirectory, this.GetAppInsightDirectoryFormat(DateTime.UtcNow.AddDays(-1), "/"), DataType.Logs);
                            this.DownloadFile(deploymentDirectory, this.GetAppInsightDirectoryFormat(DateTime.UtcNow, "/"), DataType.Logs);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Push downloaded blob data to app insight
        /// </summary>
        public void PushData()
        {
            this.PushLogs();
            //// this.PushEvents();
            //// this.PushExceptions();
            //// this.PushRequests();
        }

        /// <summary>
        /// Download files from blob
        /// </summary>
        /// <param name="deploymentDirectory">Reference to cloud blob directory</param>
        /// <param name="itemName">Folder path to be downloaded</param>
        /// <param name="dataType">Datatype depending on which data handling will be different</param>
        private void DownloadFile(CloudBlobDirectory deploymentDirectory, string itemName, DataType dataType)
        {
            HashSet<string> logs = new HashSet<string>();
            CloudBlobDirectory previousDayDirectory = deploymentDirectory.GetDirectoryReference(itemName);
            foreach (CloudBlockBlob blob in previousDayDirectory.ListBlobs(true, BlobListingDetails.All))
            {
                if (this.existingBlobs.Contains(blob.Name))
                {
                    Console.WriteLine("Skipping " + blob.Name);
                }
                else
                {
                    Console.WriteLine("Downloading " + blob.Name);
                    if (DataType.Logs.Equals(dataType))
                    {
                        blob.DownloadToFile(this.localFileNamePrefix + (this.downloadedLogCount++) + ".csv", FileMode.CreateNew);
                    }
                    else
                    {
                        string blobCompletePath = Path.Combine(LocalLogDirectoryPath, blob.Name);
                        Directory.CreateDirectory(Path.GetDirectoryName(blobCompletePath));
                        blob.DownloadToFile(blobCompletePath, FileMode.CreateNew);
                        this.blobPaths[dataType].Add(blobCompletePath);
                    }
                }

                logs.Add(blob.Name);
            }

            File.WriteAllLines(ExistingLogPath, logs);
        }

        /// <summary>
        /// Push events to application insight
        /// </summary>
        private void PushEvents()
        {
            foreach (string eventBlobPath in this.blobPaths[DataType.Event])
            {
                // to be implemented
            }
        }

        /// <summary>
        /// Push exceptions to app insight
        /// </summary>
        private void PushExceptions()
        {
            foreach (string exceptionBlobPath in this.blobPaths[DataType.Exceptions])
            {
                // to be implemented 
            }
        }

        /// <summary>
        /// Push requests data to app insight
        /// </summary>
        private void PushRequests()
        {
            foreach (string requestBlobPath in this.blobPaths[DataType.Requests])
            {
                string[] lines = File.ReadAllLines(requestBlobPath);
                foreach (string jsonstring in lines)
                {
                    RequestModel requests = JsonConvert.DeserializeObject<RequestModel>(jsonstring);

                    foreach (Request request in requests.Request)
                    {
                        try
                        {
                            RequestTelemetry requestTelemetry = new RequestTelemetry()
                            {
                                Id = request.Id,
                                Name = request.Name,
                                ResponseCode = request.ResponseCode,
                                Success = request.Success,
                                Url = new Uri(request.Url),
                                Duration = new TimeSpan(request.DurationMetric.SampledValue),
                                //// Could not find alternative to this below obsolete property
#pragma warning disable 618
                                HttpMethod = request.UrlData.Protocol,
                                Timestamp = DateTimeOffset.Parse(requests.Context.Data.EventTime)
                            };
                            requestTelemetry.Properties.Add(ApplicationNameKey, request.UrlData.Host);
                            this.telemetryClient.TrackRequest(requestTelemetry);
                            this.telemetryClient.Flush();
                        }
                        catch (Exception)
                        {
                            continue;
                            //// skip the current request
                        }
                        //// Thread.Sleep(IntervalBetweenTwoCalls);
                    }
                }
                //// Thread.Sleep(IntervalBetweenTwoFiles);
            }
        }

        /// <summary>
        /// Method to iterate across all downloaded files and push them to Application Insights
        /// </summary>
        private void PushLogs()
        {
            for (int i = 0; i < this.downloadedLogCount; ++i)
            {
                try
                {
                    this.PushCSVToAppInsights(this.localFileNamePrefix + i + ".csv");
                }
                catch (Exception)
                {
                    continue;
                }
            }

            Console.WriteLine("Total Exceptions logged: " + this.totalLogsCount);
        }

        /// <summary>
        /// Method to parse CSV information into exception telemetry and pushing the same to application insights
        /// </summary>
        /// <param name="path">Path to downloaded CSV File</param>
        private void PushCSVToAppInsights(string path)
        {
            Console.WriteLine("Pushing " + path + " to AppInsights");
            var parser = new Microsoft.VisualBasic.FileIO.TextFieldParser(path)
            {
                TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited
            };

            parser.SetDelimiters(new string[] { "," });
            parser.ReadFields();
            while (!parser.EndOfData)
            {
                string[] row = parser.ReadFields();
                Dictionary<string, string> exceptionInfo = JsonConvert.DeserializeObject<Dictionary<string, string>>(row[8]);
                DateTimeOffset timestamp = default(DateTimeOffset);
                DateTimeOffset.TryParse(row[0], out timestamp);

                ExceptionTelemetry exceptionTelemetry = new ExceptionTelemetry(new Exception(exceptionInfo[ExceptionMessagePrefix]))
                {
                    ProblemId = exceptionInfo[ExceptionMessagePrefix],
                    Timestamp = timestamp
                };

                exceptionTelemetry.Properties.Add(ApplicationNameKey, row[2].Split('-')[0]);
                foreach (var infoItem in exceptionInfo)
                {
                    if (infoItem.Key != ExceptionMessagePrefix)
                    {
                        exceptionTelemetry.Properties.Add(infoItem.Key, infoItem.Value);
                    }
                }

                this.telemetryClient.TrackException(exceptionTelemetry);
                this.telemetryClient.Flush();
                //// Thread.Sleep(IntervalBetweenTwoCalls);
                ++this.totalLogsCount;
            }

            //// Thread.Sleep(IntervalBetweenTwoFiles);
        }

        /// <summary>
        /// Method to get directory format for blobs
        /// </summary>
        /// <param name="date">Date translates to directory format</param>
        /// <param name="delimiter">Delimeter which constructs the directory name</param>
        /// <returns>Directory format for blobs</returns>
        private string GetAppInsightDirectoryFormat(DateTime date, string delimiter)
        {
            return date.Year.ToString() + delimiter + date.Month.ToString(DateFormat) + delimiter + date.Day.ToString(DateFormat);
        }
    }
}