// <copyright file="Program.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite
{
    using System.Collections.Generic;

    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;

    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Serilog;

    /// <summary>
    /// Program Class
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Main Argument
        /// </summary>
        /// <param name="args">Args</param>
        public static void Main(string[] args)
        {
            var webApplicationOptions = new WebApplicationOptions
            {
                Args = args,
                WebRootPath = "./"
            };
            var builder = WebApplication.CreateBuilder(webApplicationOptions);

            builder.WebHost.UseIIS();
            var isHubDevice = bool.TryParse(builder.Configuration["HubDevice"], out bool hubDevice) && hubDevice;

            if (!isHubDevice)
            {
                var connectionString = builder.Configuration.GetValue<string>("APPLICATIONINSIGHTS_CONNECTION_STRING");
                builder.Logging
                    .AddApplicationInsights(
                        configureTelemetryConfiguration: (configuration) => configuration.ConnectionString = connectionString,
                        configureApplicationInsightsLoggerOptions: (options) => { })
                    .AddFilter("Azure.Core", LogLevel.Warning)
                    .AddFilter("Azure.Identity", LogLevel.Warning);
            }

            builder.Configuration.AddInMemoryCollection(
            [
                new KeyValuePair<string, string>("LoggingOverride:LogLevel:Default", LogLevel.Warning.ToString()),
                new KeyValuePair<string, string>("LoggingOverride:LogLevel:Microsoft", LogLevel.Warning.ToString()),
                new KeyValuePair<string, string>("LoggingOverride:LogLevel:Microsoft.Hosting.Lifetime", LogLevel.Information.ToString())
            ]);

            if (isHubDevice)
            {
                builder.WebHost.UseSerilog();
            }

            var startup = new Startup(builder.Configuration);
            startup.ConfigureServices(builder.Services, builder.Environment);

            var app = builder.Build();

            var env = app.Services.GetRequiredService<IWebHostEnvironment>();
            var logger = app.Services.GetRequiredService<ILogger<Startup>>();
            var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();

            startup.Configure(app, env, logger, loggerFactory);

            app.Run();
        }
    }
}
