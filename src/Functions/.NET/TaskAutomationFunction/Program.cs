// <copyright file="Program.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace CommunityTraining.TaskFunctionApp;

using System;
using System.Threading.Tasks;

using CommunityTraining.TaskFunctionApp.Helpers;

using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Azure.Storage;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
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
using Microsoft.Learning.Mlx.SAL.Helpers;
using Microsoft.Learning.Mlx.SAL.MigrationOperations;
using Microsoft.Learning.Mlx.StAL;

/// <summary>
/// Entry point class.
/// </summary>
public class Program
{
    /// <summary>
    /// Entry point method for the function app.
    /// </summary>
    /// <param name="args">Arguments passed from cmd.</param>
    /// <returns>Task.</returns>
    public static async Task Main(string[] args)
    {
        var builder = FunctionsApplication.CreateBuilder(args);

        builder.ConfigureFunctionsWebApplication();

        var configuration = builder.Configuration;

        ConfigHelper.Init(configuration);
        SecretsHelper.PopulateSecrets(configuration);

        builder.Services
            .AddApplicationInsightsTelemetryWorkerService(options =>
            {
                options.ConnectionString = builder.Configuration.GetValue<string>("APPLICATIONINSIGHTS_CONNECTION_STRING");
            })
            .ConfigureFunctionsApplicationInsights();

        builder.Services.AddSingleton(x =>
        {
            return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
        });

        builder.Services.AddSingleton<ConfigHelper>();
        builder.Services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));
        builder.Services.AddSingleton<SecureAccessHelper>();
        builder.Services.AddSingleton<ICBlobSAS, BlobSASCache>();
        builder.Services.AddSingleton<IDataAccessFactory, DataAccessFactory>();
        builder.Services.AddSingleton<TelemetryHelpers>();
        builder.Services.AddSingleton<CloudStorage>();
        builder.Services.AddSingleton<CloudStorageHelper>();
        builder.Services.AddSingleton<OrganizationHelper>();
        builder.Services.AddSingleton<QueueServiceProvider>();
        builder.Services.AddSingleton<StorageTableServiceProvider>();
        builder.Services.AddSingleton<IOTHubConnectionHelper>();
        builder.Services.AddSingleton<OfflineContentSyncJsonHelper>();
        builder.Services.AddSingleton<CourseDataProvider>();

        // data migration services
        builder.Services.AddSingleton<MigrationOperationsOrchestrator>();

        var host = builder.Build();

        try
        {
            var storageAccount = host.Services.GetRequiredService<CloudStorageAccount>();
            string blobEndpoint = storageAccount.BlobEndpoint.ToString().TrimEnd('/');
            ContentDeliveryHelper.SetContentEndpoint(blobEndpoint);

            await host.RunAsync()
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            var logger = host.Services.GetService<ILogger<Program>>();
            logger.LogCritical(ex, "Exception occured in function startup.");
        }
    }
}