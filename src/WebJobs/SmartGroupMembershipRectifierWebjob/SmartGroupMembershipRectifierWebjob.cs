// ***********************************************************************
// <copyright file="SmartGroupMembershipRectifierWebjob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace SmartGroupMembershipRectifierWebjob
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.ApplicationInsights;
    using Microsoft.Azure.Storage;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.MCTMediaServices;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// The main class for the web job.
    /// </summary>
    public class AsyncTaskExecutorWebjob
    {
        /// <summary>
        /// Configuration file name for the webjob.
        /// </summary>
        private const string ConfigurationFilename = "appsettings.json";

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

            builder.ConfigureWebJobs(b =>
            {
                b.AddAzureStorageCoreServices();
                b.AddAzureStorage(storageConfig =>
                {
                    storageConfig.BatchSize = BatchSize;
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

            builder.ConfigureAppConfiguration((hostingContext, config) =>
            {
                IConfiguration configuration = config
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile(ConfigurationFilename, optional: true)
                .AddEnvironmentVariables()
                .Build();

                ConfigHelper.Init(configuration);
                SecretsHelper.PopulateSecrets(configuration);
                var webjobConfigDictionary = new Dictionary<string, string>
                {
                    { Constants.WebJobConnectionString, Secrets.GetStorageConnectionString() },
                    { Constants.WebJobDashboardConnectionString, Secrets.GetStorageConnectionString() },
                    { Constants.DatabaseConnectionString, Secrets.GetDatabaseConnectionString() },
                };
                config.AddInMemoryCollection(webjobConfigDictionary);
            }).ConfigureServices(services =>
            {
                services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
                services.AddSingleton<IOTHubConnectionHelper>();
                services.AddSingleton<CourseDataProvider>();
                services.AddSingleton<SecureAccessHelper>();
                services.AddSingleton<MediaServicesHelper>();
                services.AddSingleton<VideoCertificateHelper>();
                services.AddSingleton<CloudStorageHelper>();
                services.AddSingleton<CloudStorage>();
                services.AddSingleton<CloudStorageAccount>(x =>
                {
                    return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
                });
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
                await host.RunAsync();
            }
        }
    }
}
