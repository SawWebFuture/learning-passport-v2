// <copyright file="EdgeDeviceSyncWebJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace EdgedeviceContentSyncWebJob
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;
    using Azure.Core;
    using Azure.Identity;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.Azure.Devices.Shared;
    using Microsoft.Azure.Storage;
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
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Offline;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// EdgedeviceContentSyncWebJob.
    /// </summary>
    public class EdgeDeviceSyncWebJob
    {
        /// <summary>
        /// Main method for trigerring the job.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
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
                    storageConfig.BatchSize = 1;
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

            builder.ConfigureServices((context, services) =>
            {
                services.AddSingleton<TokenCredential>(x =>
                {
                    TokenCredential tokenCredential;
                    var clientId = Environment.GetEnvironmentVariable("AZURE_CLIENT_ID");
                    if (context.HostingEnvironment.IsProduction())
                    {
                        tokenCredential = string.IsNullOrWhiteSpace(clientId) ? new ManagedIdentityCredential() : new ManagedIdentityCredential(clientId: clientId);
                    }
                    else
                    {
                        tokenCredential = new DefaultAzureCredential(); // CodeQL [SM05137] This is non-production testing code which doesn't get invoked in production.
                    }

                    return tokenCredential;
                });

                services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
                services.AddSingleton<CloudStorageAccount>(x =>
                {
                    return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
                });
                services.AddSingleton<CloudStorage>();
                services.AddSingleton<CloudStorageHelper>();
                services.AddSingleton<SecureAccessHelper>();
                services.AddSingleton<ICBlobSAS, BlobSASCache>();
                services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
                services.AddSingleton<IOTHubConnectionHelper>();
                services.AddSingleton<EdgeDeviceUpdateHelper>();
                services.AddSingleton<ConfigHelper>();

                // Setting up environment variable stating the application runtime context
                Environment.SetEnvironmentVariable(Constants.ApplicationRuntimeContext, Constants.WebJobApplicationEnvironment);
            })
           .UseConsoleLifetime();

            var host = builder.Build();
            using (host)
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                if (ConfigHelper.OfflineCloud)
                {
                    IOTHubConnectionHelper iotHubConnectionHelper = host.Services.GetService<IOTHubConnectionHelper>();
                    EdgeDeviceUpdateHelper edgeDeviceUpdateHelper = host.Services.GetService<EdgeDeviceUpdateHelper>();

                    List<Twin> devices = await iotHubConnectionHelper.FetchEdgeDeviceTwinsAsync();

                    foreach (Twin device in devices)
                    {
                        await iotHubConnectionHelper.UpdateDevicePropertiesAsync(device);
                        await edgeDeviceUpdateHelper.VerifyDevicePrefixPropertiesAsync(device);
                    }
                }
            }
        }
    }
}