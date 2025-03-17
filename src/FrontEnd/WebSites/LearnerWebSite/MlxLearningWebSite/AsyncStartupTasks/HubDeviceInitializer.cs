// <copyright file="HubDeviceInitializer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.AsyncStartupTasks
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Helpers;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Helpers;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Startup task for initializing hub device (db deployment and identity options)
    /// </summary>
    public class HubDeviceInitializer : IHostedService
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<HubDeviceInitializer> logger;

        /// <summary>
        /// The app configuration object
        /// [WARNING]: passing configuration around is not a good practice
        /// even though the configuration object is present in the DI container.
        /// Refactor to use Options Pattern as recommended for ASP .NET Core / ASP .NET
        /// </summary>
        private readonly IConfiguration configuration;

        /// <summary>
        /// DI instance of <see cref="SQLHelper"/>
        /// </summary>
        private readonly SQLHelper sqlHelper;

        /// <summary>
        /// DI instance of <see cref="PhoneLoginHelper"/>
        /// </summary>
        private readonly PhoneLoginHelper phoneLoginHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="HubDeviceInitializer"/> class
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="configuration">Configuration instance</param>
        /// <param name="sqlHelper">Sql Helper instance</param>
        /// <param name="phoneLoginHelper">Phone Login Helper instance</param>
        public HubDeviceInitializer(
            ILogger<HubDeviceInitializer> logger,
            IConfiguration configuration,
            SQLHelper sqlHelper,
            PhoneLoginHelper phoneLoginHelper)
        {
            this.logger = logger;
            this.configuration = configuration;
            this.sqlHelper = sqlHelper;
            this.phoneLoginHelper = phoneLoginHelper;
        }

        /// <inheritdoc />
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                // Deploy database
                sqlHelper.DeployDatabase(
                        Secrets.GetDatabaseConnectionString(),
                        configuration["AdminEmailAddress"],
                        configuration["SQLAdminUsername"],
                        configuration["SQLAdminPassword"]);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.InitializeHubDevice));
                throw;
            }
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
