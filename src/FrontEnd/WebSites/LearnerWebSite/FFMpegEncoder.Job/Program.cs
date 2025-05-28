// <copyright file="Program.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Azure.Core;
using Azure.Identity;
using Azure.Messaging.ServiceBus;

using CommunityTraining.EncoderJob;
using CommunityTraining.EncoderJob.Helpers;
using CommunityTraining.EncoderJob.Models;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;

using Microsoft.Azure.Storage;

using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts;
using Microsoft.Learning.Mlx.DAL.Helpers;
using Microsoft.Learning.Mlx.DAL.Implementations.CacheImplementations;
using Microsoft.Learning.Mlx.DAL.Mapping;
using Microsoft.Learning.Mlx.Diagnostics;
using Microsoft.Learning.Mlx.StAL;

using Serilog;

var builder = Host.CreateApplicationBuilder(args);

var appInsightsConnectionString = builder.Configuration.GetValue<string>("APPLICATIONINSIGHTS_CONNECTION_STRING");

ArgumentNullException.ThrowIfNullOrWhiteSpace(appInsightsConnectionString);

var telemetryConfiguration = new TelemetryConfiguration { ConnectionString = appInsightsConnectionString };

AppInsightsTelemetryHelper.TelemetryConfigure(new TelemetryClient(telemetryConfiguration));

// configure logging
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console(restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Debug)
    .WriteTo.ApplicationInsights(
        telemetryConfiguration,
        TelemetryConverter.Traces,
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information)
    .CreateLogger();

builder.Services.AddApplicationInsightsTelemetryWorkerService(options =>
{
    options.ConnectionString = appInsightsConnectionString;
});

builder.Logging.ClearProviders();

builder.Logging.AddSerilog();

builder.Services.AddSingleton(_ =>
{
    var appSettings = builder.Configuration.GetSection("Settings").Get<AppSettings>() ?? new AppSettings();
    return appSettings;
});

builder.Services.AddSingleton(_ =>
{
    return CloudStorageAccount.Parse(Secrets.GetStorageConnectionString());
});

builder.Services.AddSingleton<CloudStorage>();

builder.Services.AddSingleton<CloudStorageHelper>();

builder.Services.AddSingleton<ICBlobSAS, BlobSASCache>();

builder.Services.AddSingleton<SecureAccessHelper>();

builder.Services.AddAutoMapper(typeof(CourseProfile), typeof(LessonProfile), typeof(KCProfile));

builder.Services.AddSingleton<ConfigHelper>();

builder.Services.AddSingleton<IDataAccessFactory, DataAccessFactory>();

builder.Services.AddSingleton<AzureStorageHelper>();

builder.Services.AddSingleton<AzCopyHelper>();

builder.Services.AddSingleton<TokenCredential>(x => 
{
    TokenCredential tokenCredential;
    var clientId = builder.Configuration.GetValue<string>("AZURE_CLIENT_ID");
    if (builder.Environment.IsProduction())
    {
        tokenCredential = string.IsNullOrWhiteSpace(clientId) ? new ManagedIdentityCredential() : new ManagedIdentityCredential(clientId: clientId);
    }
    else
    {
        tokenCredential = new DefaultAzureCredential(); // CodeQL [SM05137] This is non-production testing code which doesn't get invoked in production.
    }

    return tokenCredential;
});

// register service bus receiver
builder.Services.AddSingleton(serviceProvider =>
{
    var serviceBusClient = default(ServiceBusClient);
    var serviceBusClientOptions = new ServiceBusClientOptions()
    {
        TransportType = ServiceBusTransportType.AmqpWebSockets
    };

    var appSettings = serviceProvider.GetRequiredService<AppSettings>();
    var serviceBusNamespace = appSettings.ServiceBusSettings.Namespace;

    if (!string.IsNullOrEmpty(serviceBusNamespace))
    {
        var tokenCredential = serviceProvider.GetRequiredService<TokenCredential>();
        string serviceBusFqdn = $"{serviceBusNamespace}.servicebus.windows.net";
        serviceBusClient = new ServiceBusClient(serviceBusFqdn, tokenCredential, serviceBusClientOptions);
    }
    else
    {
        throw new ArgumentNullException(serviceBusNamespace);
    }

    return serviceBusClient.CreateReceiver(appSettings.ServiceBusSettings.Queue, new ServiceBusReceiverOptions()
    {
        ReceiveMode = ServiceBusReceiveMode.ReceiveAndDelete
    });
});

builder.Services.AddSingleton(serviceProvider =>
{
    var appSettings = serviceProvider.GetRequiredService<AppSettings>();
    return CloudStorageAccount.Parse(appSettings.AzureStorageSettings.ConnectionString);
});

builder.Services.AddHostedService<EncodingJob>();

// init config helper and secrets
ConfigHelper.Init(builder.Configuration);

SecretsHelper.PopulateSecrets(builder.Configuration);

var host = builder.Build();

try
{
    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Encoding job worker service terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}