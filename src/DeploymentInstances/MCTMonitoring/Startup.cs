// <copyright file="Startup.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using MCTMonitoring;
using Microsoft.Azure.Functions.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

[assembly: FunctionsStartup(typeof(Startup))]

namespace MCTMonitoring
{
    using MCTMonitoring.Services;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Service startup class.
    /// </summary>
    public class Startup : FunctionsStartup
    {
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
        /// Gets configuration object.
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Service configuration function.
        /// </summary>
        /// <param name="builder">IFunctionsHostBuilder.</param>
        public override void Configure(IFunctionsHostBuilder builder)
        {
            builder.Services.AddLogging();
            builder.Services.AddHttpClient();
            builder.Services.AddScoped<IAlertsManagementService, AlertsManagementService>();
            builder.Services.AddScoped<IKeyVaultService, KeyVaultService>();
            builder.Services.AddScoped<IDataExplorerService, DataExplorerService>();
            builder.Services.AddSingleton<IUptimeMonitoringService, UptimeMonitoringService>();
        }
    }
}
