// ***********************************************************************
// <copyright file="Startup.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using TaskAutomationFunction;

[assembly: FunctionsStartup(typeof(Startup))]

namespace TaskAutomationFunction
{
    using System;
    using System.IO;

    using Azure.Identity;
    using Azure.Messaging.ServiceBus;

    using global::TaskAutomationFunction.Helpers;

    using Microsoft.Azure.Functions.Extensions.DependencyInjection;
    using Microsoft.Azure.Storage;

    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Mapping;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Queues;
    using Microsoft.Learning.Mlx.DAL.StorageTable;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.MCTMediaServices.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.MigrationOperations;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// Service startup class.
    /// </summary>
    public class Startup : FunctionsStartup
    {
        /// <summary>
        /// Gets configuration object.
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Configuration file for function app
        /// </summary>
        private const string ConfigurationFilename = "local.settings.json";

        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        public Startup()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        /// <param name="configuration">IConfiguration.</param>
        public Startup(IConfiguration configuration)
        {
            this.Configuration = configuration;
        }

        /// <summary>
        /// Service configuration function.
        /// </summary>
        /// <param name="builder">IFunctionsHostBuilder.</param>
        public override void Configure(IFunctionsHostBuilder builder)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                 .SetBasePath(Directory.GetCurrentDirectory())
                 .AddJsonFile(ConfigurationFilename, optional: true)
                 .AddEnvironmentVariables()
                 .Build();

            ConfigHelper.Init(configuration);
            SecretsHelper.PopulateSecrets(configuration);

            builder.Services.AddSingleton(x =>
            {
                return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
            });

            builder.Services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
            builder.Services.AddSingleton<SecureAccessHelper>();
            builder.Services.AddSingleton<ICBlobSAS, BlobSASCache>();
            builder.Services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
            builder.Services.AddSingleton<TelemetryHelpers>();
            builder.Services.AddSingleton<CloudStorage>();
            builder.Services.AddSingleton<CloudStorageHelper>();
            builder.Services.AddSingleton<OrganizationHelper>();
            builder.Services.AddSingleton<VideoCertificateHelper>();
            builder.Services.AddSingleton<VideoCertificateRetrievalHelper>();
            builder.Services.AddSingleton<DeploymentMigrationHelper>();
            builder.Services.AddSingleton<DeploymentVersionManager>();
            builder.Services.AddSingleton<QueueServiceProvider>();
            builder.Services.AddSingleton<StorageTableServiceProvider>();
            builder.Services.AddSingleton<IOTHubConnectionHelper>();
            builder.Services.AddSingleton<BackgroundJobsHelper>();
            builder.Services.AddSingleton<ICourseServiceInternal, CourseServiceInternal>();
            builder.Services.AddSingleton<IUserProgressService, UserProgressService>();
            builder.Services.AddSingleton<ILearningPathLearnerServiceInternal, LearningPathLearnerServiceInternal>();
            builder.Services.AddSingleton<AsyncOperationOrchestrator>();
            builder.Services.AddSingleton<CourseCertificateGenerationAsyncProcessor>();
            builder.Services.AddSingleton<LearningPathCertificateGenerationAsyncProcessor>();
            builder.Services.AddSingleton<ConfigHelper>();
            builder.Services.AddSingleton<OfflineContentSyncJsonHelper>();
            builder.Services.AddSingleton<CourseDataProvider>();

            // data migration services
            builder.Services.AddSingleton<MigrationOperationsOrchestrator>();

            var storageAccount = builder.Services.BuildServiceProvider().GetService<CloudStorageAccount>();
            string blobEndpoint = storageAccount.BlobEndpoint.ToString().TrimEnd('/');
            ContentDeliveryHelper.SetContentEndpoint(blobEndpoint);
        }
    }
}
