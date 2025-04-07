// ***********************************************************************
// <copyright file="CertificateGeneratorJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CertificateGeneratorJob
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Threading.Tasks;

    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.Storage;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
    using Microsoft.Learning.Mlx.DAL.Mapping;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTMediaServices.Implementations;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Implementations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.StAL;
    using PDFHelper;

    using Polly;
    using Polly.Extensions.Http;

    /// <summary>
    /// The main class for the web job.
    /// </summary>
    public class CertificateGeneratorJob
    {
        /// <summary>
        /// The main method.
        /// </summary>
        public static async Task Main()
        {
            var builder = new HostBuilder();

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
            });

            builder.ConfigureWebJobs(b =>
            {
                b.AddAzureStorageCoreServices();
                b.AddAzureStorage(storageConfig =>
                {
                    storageConfig.BatchSize = ConfigHelper.MaxParallelismForCertificateGeneration;
                    storageConfig.MaxDequeueCount = ConfigHelper.MaxRetryCountForWebJobs;
                });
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

            builder.ConfigureServices(services =>
            {
                // Http Client configuration for certificate service.
                services.AddHttpClient(Constants.CertificateHttpClient)
                .AddPolicyHandler(GetRetryPolicy());
                
                services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
                services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
                services.AddSingleton<CloudStorageAccount>(x =>
                {
                    return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
                });
                services.AddSingleton<CloudStorage>();
                services.AddSingleton<CloudStorageHelper>();
                services.AddSingleton<BlobStore>();
                services.AddSingleton<VideoCertificateHelper>();
                services.AddSingleton<VideoCertificateRetrievalHelper>();
                services.AddSingleton<BlobOperation>();
                services.AddSingleton<ICBlobSAS, BlobSASCache>();
                services.AddSingleton<SecureAccessHelper>();
                if (ConfigHelper.CertificateProvider == 1)
                {
                    services.AddSingleton<IPDFHelper, IronPDFHelper>();
                }
                else
                {
                    services.AddSingleton<HTMLParser>();
                    services.AddSingleton<IPDFHelper, QuestPDFHelper>();
                }

                services.AddSingleton<ICertificateServiceInternal, CertificateServiceInternal>();

                services.AddSingleton<OrgSettingSyncAsyncProcess>();
                services.AddSingleton<CourseCertificateGenerationAsyncProcessor>();
                services.AddSingleton<LearningPathCertificateGenerationAsyncProcessor>();
                services.AddSingleton<ConfigHelper>();

                var storageAccount = services.BuildServiceProvider().GetService<CloudStorageAccount>();
                string blobEndpoint = storageAccount.BlobEndpoint.ToString().TrimEnd('/');
                ContentDeliveryHelper.SetContentEndpoint(blobEndpoint);

                // Setting up environment variable stating the application runtime context
                Environment.SetEnvironmentVariable(Constants.ApplicationRuntimeContext, Constants.WebJobApplicationEnvironment);
            })
           .UseConsoleLifetime();

            var host = builder.Build();
            using (host)
            {
                if (ConfigHelper.CertificateProvider == 1)
                {
                    host.Services.GetService<IPDFHelper>().InitializeDependencies();
                }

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
