// ***********************************************************************
// <copyright file="OfflineProgressSyncJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace OfflineProgressSyncJob
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.Storage;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Mapping;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// This web job is responsible for syncing progress from the offline edge devices to the cloud instance.
    /// User progress data from IOT edge devices is periodically synced to cloud blob storage and
    /// the progress data is synced.
    /// </summary>
    public class OfflineProgressSyncJob
    {
        /// <summary>
        /// Defines the entry point of the WebJob.
        /// </summary>
        public static async Task Main()
        {
            HostBuilder builder = new HostBuilder();
            builder.ConfigureWebJobs(b =>
            {
                b.AddAzureStorageCoreServices();
                b.AddAzureStorageBlobs();
            });

            builder.ConfigureLogging((context, b) =>
            {
                b.AddConfiguration(context.Configuration.GetSection("Logging:ApplicationInsights"));

                // If connection string key exists in any config, use it to enable Application Insights.
                string appInsightsConnectionString = context.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];
                if (!string.IsNullOrWhiteSpace(appInsightsConnectionString))
                {
                    b.AddApplicationInsightsWebJobs(o => o.ConnectionString = appInsightsConnectionString);
                    TelemetryConfiguration telemetryConfiguration = new TelemetryConfiguration { ConnectionString = appInsightsConnectionString };
                    AppInsightsTelemetryHelper.TelemetryConfigure(new TelemetryClient(telemetryConfiguration));
                }
            });

            builder.ConfigureAppConfiguration((hostingContext, config) =>
            {
                IConfiguration configuration = config
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(Constants.ConfigurationFilename, optional: true)
                .AddEnvironmentVariables()
                .Build();

                ConfigHelper.Init(configuration);
                SecretsHelper.PopulateSecrets(configuration);

                var webjobConfigDictionary = new Dictionary<string, string>
                {
                    { Constants.WebJobConnectionString, Secrets.GetStorageConnectionString() },
                    { Constants.WebJobDashboardConnectionString, Secrets.GetStorageConnectionString() },
                };
                config.AddInMemoryCollection(webjobConfigDictionary);
            }).ConfigureServices(services =>
            {
                services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
                services.AddSingleton<QueueServiceProvider>();
                services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
                services.AddSingleton<CloudStorageAccount>(x =>
                {
                    return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
                });
                services.AddSingleton<CloudStorage>();
                services.AddSingleton<CloudStorageHelper>();
                services.AddSingleton<ICBlobSAS, BlobSASCache>();
                services.AddSingleton<CourseUpdateAsyncProcessor>();
                services.AddSingleton<CourseDeletionAsyncProcessor>();
                services.AddSingleton<GroupCourseUserAdditionAsyncProcessor>();
                services.AddSingleton<SmartGroupUserUpdationAsyncProcessor>();
                services.AddSingleton<UserAdditionAsyncProcessor>();
                services.AddSingleton<UserDeletionAsyncProcessor>();
                services.AddSingleton<LearningPathCourseAssignmentAsyncProcessor>();
                services.AddSingleton<GroupLearningPathUpdationAsyncProcessor>();
                services.AddSingleton<GroupCourseRemovalAsyncProcessor>();
                services.AddSingleton<GroupUserRemovalAsyncProcessor>();
                services.AddSingleton<LearningPathCourseRemovalAsyncProcessor>();
                services.AddSingleton<AsyncOperationOrchestrator>();

                services.AddSingleton<IOTHubConnectionHelper>();
                services.AddSingleton<OfflineContentSyncJsonHelper>();
                services.AddSingleton<CourseDataProvider>();
                services.AddSingleton<SecureAccessHelper>();
                services.AddSingleton<VideoCertificateHelper>();

                services.AddSingleton<UserDataImportHelper>();

                services.AddSingleton<SmartGroupOperationHelper>();
                services.AddSingleton<DeviceDataSyncProcessor>();
                services.AddSingleton<ConfigHelper>();

                // Setting up environment variable stating the application runtime context
                Environment.SetEnvironmentVariable(Constants.ApplicationRuntimeContext, Constants.WebJobApplicationEnvironment);
            })
            .UseConsoleLifetime();

            var host = builder.Build();
            using (host)
            {
                if (ConfigHelper.OfflineCloud)
                {
                    CloudStorageHelper cloudStorageHelper = host.Services.GetService<CloudStorageHelper>();
                    DeviceDataSyncProcessor deviceDataSyncProcessor = host.Services.GetService<DeviceDataSyncProcessor>();

                    Uri containerUri = new Uri(cloudStorageHelper.GetContainerReference(Constants.DataSyncBlobUploadContainer).Uri.AbsoluteUri);
                    var blobItems = cloudStorageHelper.ListContainerBlobs(containerUri);

                    foreach (CloudBlockBlob blobItem in blobItems)
                    {
                        var blobData = await cloudStorageHelper.DownloadFileAsync(Constants.DataSyncBlobUploadContainer, blobItem.Name);
                        using (var memoryStream = new MemoryStream(blobData))
                        {
                            try
                            {
                                await deviceDataSyncProcessor.UploadUserProgressDataAsync(memoryStream, -1);
                            }
                            catch (Exception)
                            {
                                throw new Exception(string.Format("User Progress Data Upload Failed: {0}", blobItem.Name));
                            }
                        }

                        // Upload processed blob to the datascyncompleted container to avoid re-processing
                        await cloudStorageHelper.CreateContainerAsync(Constants.SyncedUserProgressStorageContainer);
                        var contentUrl = await cloudStorageHelper.UploadBlobAsync(blobItem.Name, Constants.ApplicationJson, new MemoryStream(blobData), Constants.SyncedUserProgressStorageContainer, false);
                        if (!string.IsNullOrWhiteSpace(contentUrl))
                        {
                            await cloudStorageHelper.DeleteBlobAsync(blobItem.Name, Constants.DataSyncBlobUploadContainer, null);
                        }
                    }
                }
            }
        }
    }
}
