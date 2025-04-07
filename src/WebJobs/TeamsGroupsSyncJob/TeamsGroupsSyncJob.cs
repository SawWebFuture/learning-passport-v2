// ***********************************************************************
// <copyright file="TeamsGroupsSyncJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace TeamsGroupsSyncJob
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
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
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.StAL;

    // To learn more about Microsoft Azure WebJobs SDK, please see https://go.microsoft.com/fwlink/?LinkID=320976

    /// <summary>
    /// Class TeamsGroupsSyncJob
    /// </summary>
    public class TeamsGroupsSyncJob
    {        
        /// <summary>
        /// Defines the entry point of the WebJob.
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

            builder.ConfigureServices(services =>
            {
                services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
                services.AddSingleton<SecureAccessHelper>();
                services.AddSingleton<CloudStorageAccount>(x =>
                {
                    return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
                });
                services.AddSingleton<CloudStorage>();
                services.AddSingleton<CloudStorageHelper>();
                services.AddSingleton<ICBlobSAS, BlobSASCache>();
                services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
                services.AddSingleton<TeamsHelper>();
                services.AddSingleton<ConfigHelper>();

                // Setting up environment variable stating the application runtime context
                Environment.SetEnvironmentVariable(Constants.ApplicationRuntimeContext, Constants.WebJobApplicationEnvironment);
            })
           .UseConsoleLifetime();

            var host = builder.Build();
            using (host)
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // Need to add some other condition as well for whether this deployment is meant to be used for teams or not
                AuthenticationIdentity authenticationIdentity = (AuthenticationIdentity)Enum.ToObject(typeof(AuthenticationIdentity), ConfigHelper.IdpSelection);

                if (authenticationIdentity == AuthenticationIdentity.AzureAD)
                {
                    await host.Services.GetService<TeamsHelper>().SyncTeamsGroupsAsync();
                    await host.RunAsync();
                }
                else
                {
                    // Decrease the web job frequency to 1 year if it is not an Azure AD deployment
                    WebjobHelper.DecreaseGroupSyncWebjobFrequency();
                }
            }
        }
    }
}
