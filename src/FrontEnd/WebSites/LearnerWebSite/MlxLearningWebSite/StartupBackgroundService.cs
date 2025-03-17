// ***********************************************************************
// <copyright file="StartupBackgroundService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Contracts;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Offline;
    using Microsoft.Learning.Mlx.StAL;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Background hosted service for running startup tasks independently and asynchronously.
    /// </summary>
    public class StartupBackgroundService : BackgroundService
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<StartupBackgroundService> logger;

        /// <summary>
        /// Instance to manage deployment version during service startup
        /// </summary>
        private readonly DeploymentVersionManager deploymentVersionManager;

        /// <summary>
        /// CloudStorage client wrapper instance.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Injected instance of IPDFHelper
        /// </summary>
        private readonly IPDFHelper pdfHelper;

        /// <summary>
        /// Injected instance of BackgroundJobsHelper.
        /// </summary>
        private readonly BackgroundJobsHelper backgroundJobsHelper;

        /// <summary>
        /// Injected instance of EdgeDeviceIdentityHelper
        /// </summary>
        private readonly EdgeDeviceIdentityHelper edgeDeviceIdentityHelper;

        /// <summary>
        /// Instance used for creating default organization config entry if it doesn't already exist
        /// </summary>
        private readonly OrganizationHelper organizationHelper;

        /// <summary>
        /// Injected instance of EdgeDeviceStartupOperations
        /// </summary>
        private readonly EdgeDeviceStartupOperations edgeDeviceStartupOperations;
        private readonly OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess;

        /// <summary>
        /// Initializes a new instance of the <see cref="StartupBackgroundService"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="deploymentVersionManager">Deployment version Manager</param>
        /// <param name="cloudStorageHelper">CloudStorageHelper instance</param>
        /// <param name="pdfHelper">IPDFHelper instance</param>
        /// <param name="backgroundJobsHelper">BackgroundJobsHelper instance</param>
        /// <param name="edgeDeviceIdentityHelper">EdgeDeviceIdentityHelper instance</param>
        /// <param name="organizationHelper">OrganizationHelper instance</param>
        /// <param name="edgeDeviceStartupOperations">EdgeDeviceStartupOperations instance</param>
        /// <param name="orgSettingSyncAsyncProcess">OrgSettingSyncAsyncProcess instance</param>
        public StartupBackgroundService(
            ILogger<StartupBackgroundService> logger,
            DeploymentVersionManager deploymentVersionManager,
            CloudStorageHelper cloudStorageHelper,
            IPDFHelper pdfHelper,
            BackgroundJobsHelper backgroundJobsHelper,
            EdgeDeviceIdentityHelper edgeDeviceIdentityHelper,
            OrganizationHelper organizationHelper,
            EdgeDeviceStartupOperations edgeDeviceStartupOperations,
            OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess)
        {
            this.logger = logger;
            this.deploymentVersionManager = deploymentVersionManager;
            this.cloudStorageHelper = cloudStorageHelper;
            this.pdfHelper = pdfHelper;
            this.backgroundJobsHelper = backgroundJobsHelper;
            this.edgeDeviceIdentityHelper = edgeDeviceIdentityHelper;
            this.organizationHelper = organizationHelper;
            this.edgeDeviceStartupOperations = edgeDeviceStartupOperations;
            this.orgSettingSyncAsyncProcess = orgSettingSyncAsyncProcess;
        }

        /// <inheritdoc />
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            List<Func<Task>> startupOperations = new List<Func<Task>>
            {
                // Set blob endpoint in AppConstants.
                () =>
                {
                    // TODO: Migrate to DI
                    ContentDeliveryHelper.SetContentEndpoint(cloudStorageHelper.Storage.BlobEndpoint);
                    return Task.CompletedTask;
                }
            };

            if (ConfigHelper.HubDevice)
            {
                // Creating default organization config if it doesn't already exists in offline
                startupOperations.Add(() => organizationHelper.CreateDefaultOrganizationConfigAsync());

                // Adding offline hub specific startup operations
                startupOperations.Add(() => this.backgroundJobsHelper.InitializeEdgeDeviceBackgroundJobsAsync());

                // run version upgrade as part of startup as there is no concept of TFA
                // in offline (online instance uses TFA for triggering version upgrade and migrations)
                startupOperations.Add(() => deploymentVersionManager.UpgradeAsync());

                startupOperations.Add(() => edgeDeviceIdentityHelper.RegisterEdgeDeviceIdentityAsync());

                startupOperations.Add(() => edgeDeviceStartupOperations.StartupEdgeDeviceAsync());
            }

            if (ConfigHelper.OfflineCloud)
            {
                startupOperations.Add(() => orgSettingSyncAsyncProcess.ExecuteAsync());
            }

            pdfHelper.InitializeDependencies();

            // Running each startup operation independently with exception handling
            foreach (Func<Task> startupOperation in startupOperations)
            {
                try
                {
                    await startupOperation.Invoke();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.StartupOperation));
                }
            }
        }
    }
}
