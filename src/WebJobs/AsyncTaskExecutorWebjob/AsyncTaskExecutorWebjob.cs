// ***********************************************************************
// <copyright file="AsyncTaskExecutorWebjob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace AsyncTaskExecutorJob
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Azure.Search;
    using Microsoft.Azure.Storage;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Mapping;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.NotificationLayer.Implementation;
    using Microsoft.Learning.Mlx.StAL;
    using Polly;
    using Polly.Extensions.Http;

    /// <summary>
    /// The main class for the web job.
    /// </summary>
    public class AsyncTaskExecutorWebjob
    {
        /// <summary>
        /// Configuration batch size for the webjob.
        /// </summary>
        private const int BatchSize = 1;

        /// <summary>
        /// The main method.
        /// </summary>
        public static async Task Main()
        {
            var builder = new HostBuilder();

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
                    { Constants.DatabaseConnectionString, Secrets.GetDatabaseConnectionString() }
                };
                config.AddInMemoryCollection(webjobConfigDictionary);
            });

            builder.ConfigureWebJobs(b =>
            {
                b.AddAzureStorageCoreServices();
                b.AddAzureStorage(storageConfig =>
                {
                    storageConfig.BatchSize = BatchSize;
                    storageConfig.MaxDequeueCount = ConfigHelper.MaxRetryCountForWebJobs;
                });
            });

            builder.ConfigureServices(services =>
            {
                // Http Client configuration for summarization service.
                services.AddHttpClient(Constants.SummaryGenerationHttpClient)
                .AddPolicyHandler(GetRetryPolicy());

                // Http Client configuration for certificate service.
                services.AddHttpClient(Constants.CertificateHttpClient)
                .AddPolicyHandler(GetRetryPolicy());

                services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
                services.AddSingleton<GroupCourseUserAdditionAsyncProcessor>();
                services.AddSingleton<CourseDeletionAsyncProcessor>();
                services.AddSingleton<SmartGroupUserUpdationAsyncProcessor>();
                services.AddSingleton<UserAdditionAsyncProcessor>();
                services.AddSingleton<UserDeletionAsyncProcessor>();
                services.AddSingleton<GroupLearningPathUpdationAsyncProcessor>();
                services.AddSingleton<LearningPathCourseAssignmentAsyncProcessor>();
                services.AddSingleton<GroupCourseRemovalAsyncProcessor>();
                services.AddSingleton<GroupUserRemovalAsyncProcessor>();
                services.AddSingleton<LearningPathCourseRemovalAsyncProcessor>();
                services.AddSingleton<CourseUpdateAsyncProcessor>();
                services.AddSingleton<CertificateResetAsyncProcessor>();
                services.AddSingleton<CourseNotificationGenerationAsyncProcessor>();
                services.AddSingleton<LearningPathCourseUserAdditionAsyncProcessor>();
                services.AddSingleton<RestrictedCourseGroupCopyAsyncProcessor>();
                services.AddSingleton<CourseCompletionUpdateAsyncProcessor>();

                services.AddSingleton<LearnerSmartGroupMembershipUpdateAsyncProcessor>();
                services.AddSingleton<LearningPathCompletionUpdateAsyncProcessor>();
                services.AddSingleton<UserContentProgressDeletionAsyncProcessor>();
                services.AddSingleton<UpsertUsersAsyncProcessor>();
                services.AddSingleton<AssignCourseToUsersAsyncProcessor>();
                services.AddSingleton<AddUsersToAGroupAsyncProcessor>();
                services.AddSingleton<UpdateCategoryOrganizationAsyncProcessor>();
                services.AddSingleton<UserContactMigrationAsyncProcessor>();

                services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
                services.AddSingleton<CourseDataProvider>();
                services.AddSingleton<IOTHubConnectionHelper>();
                services.AddSingleton<OfflineContentSyncJsonHelper>();
                services.AddSingleton<CloudStorageHelper>();
                services.AddSingleton<OrganizationHelper>();
                services.AddSingleton<NotificationHelper>();
                services.AddSingleton<EditCourseHelper>();
                services.AddSingleton<ILearningPathLearnerServiceInternal, LearningPathLearnerServiceInternal>();
                services.AddSingleton<SecureAccessHelper>();
                services.AddSingleton<CloudStorage>();
                services.AddSingleton<NotificationProcessorFactory>();
                services.AddSingleton<AuthorizationManager>();
                services.AddSingleton<UserDataImportHelper>();
                services.AddSingleton<ContentExchangeHelper>();
                services.AddSingleton<BlobOperation>();
                services.AddSingleton<FileHelper>();
                services.AddSingleton<AsyncOperationOrchestrator>();
                services.AddSingleton<CommonHelper>();
                services.AddSingleton<LearningPathCertificateGenerationAsyncProcessor>();
                services.AddSingleton<ICBlobSAS, BlobSASCache>();
                services.AddSingleton<VideoCertificateHelper>();
                services.AddSingleton<VideoCertificateRetrievalHelper>();
                services.AddSingleton<CloudStorageAccount>(x =>
                {
                    return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
                });
                services.AddSingleton<IManageUserService, ManageUserService>();
                services.AddSingleton<BlobStore>();
                services.AddSingleton<CommonImageHelper>();
                services.AddSingleton<FileExtensionContentTypeProvider>(x =>
                {
                    FileExtensionContentTypeProvider contentTypeProvider = new FileExtensionContentTypeProvider();
                    contentTypeProvider.Mappings.Add(Constants.EpubContentTypeMapping);
                    return contentTypeProvider;
                });
                services.AddSingleton<ScormHelper>();
                services.AddSingleton<ConfigHelper>();
                services.AddSingleton<QueueServiceProvider>();
                services.AddSingleton<ICertificateServiceInternal, CertificateServiceInternal>();
                services.AddSingleton<IPDFHelper, DummyPDFHelper>();
                services.AddSingleton<SmartGroupOperationHelper>();
                services.AddSingleton<ConfigHelper>();
                services.AddSingleton<VideoIndexerAPIsHelper>();
                services.AddSingleton<CognitiveSearchHelper>();
                services.AddSingleton<OpenAiAPIsHelper>();
                services.AddSingleton<SummaryGenerationAsyncProcessor>();
                services.AddSingleton<IndexDocFilesAsyncProcessor>();
                services.AddSingleton<IndexMediaFileAsyncProcessor>();
                services.AddSingleton<OrgSettingSyncAsyncProcess>();

                if ((ConfigHelper.IsContentSummarizationEnabled || ConfigHelper.OpenAIChatBotEnabled) && !string.IsNullOrWhiteSpace(ConfigHelper.CognitiveSearchServiceName) && !string.IsNullOrWhiteSpace(Secrets.GetCognitiveSearchAdminApiKey()))
                {
                    services.AddSingleton(x =>
                    {
                        return new SearchServiceClient(ConfigHelper.CognitiveSearchServiceName, new SearchCredentials(Secrets.GetCognitiveSearchAdminApiKey()));
                    });
                }
                else
                {
                    services.AddSingleton(x =>
                    {
                        return new SearchServiceClient(Constants.DummySearchServiceName, new SearchCredentials(Constants.DummySearchServiceApiKey));
                    });
                }

                var storageAccount = services.BuildServiceProvider().GetService<CloudStorageAccount>();
                string blobEndpoint = storageAccount.BlobEndpoint.ToString().TrimEnd('/');
                ContentDeliveryHelper.SetContentEndpoint(blobEndpoint);

                // Setting up environment variable stating the application runtime context
                Environment.SetEnvironmentVariable(Constants.ApplicationRuntimeContext, Constants.WebJobApplicationEnvironment);
            });

            builder.UseConsoleLifetime();

            var host = builder.Build();
            using (host)
            {
                await host.RunAsync();
            }
        }

        /// <summary>
        /// Configures retry policy that is used for HttpClient.
        /// </summary>
        /// <returns>Retry policy to be used for http client.</returns>
        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }
    }
}
