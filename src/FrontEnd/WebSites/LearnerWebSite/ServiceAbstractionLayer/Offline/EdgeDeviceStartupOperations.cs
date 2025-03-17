// *****************************************************************************
// <copyright file="EdgeDeviceStartupOperations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// *****************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Offline
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Contains operations that need to be run on edge device during startup
    /// </summary>
    public class EdgeDeviceStartupOperations
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<EdgeDeviceStartupOperations> logger;

        /// <summary>
        /// Instance of ManageUserService object for offline identity user management
        /// </summary>
        private readonly IManageUserService manageUserService;

        /// <summary>
        /// Instance of DataAccessFactory object
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of OfflineDeviceDetails object
        /// </summary>
        private readonly OfflineDeviceDetails offlineDeviceDetails;

        /// <summary>
        /// Creates instance of <see cref="EdgeDeviceStartupOperations"/>
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="manageUserService">Instance of ManageUserService</param>
        /// <param name="dataAccessFactory">Instance of DataAccessFactory</param>
        /// <param name="offlineDeviceDetails">Instance of OfflineDeviceDetails</param>
        public EdgeDeviceStartupOperations(ILogger<EdgeDeviceStartupOperations> logger, IManageUserService manageUserService, IDataAccessFactory dataAccessFactory, OfflineDeviceDetails offlineDeviceDetails)
        {
            this.logger = logger;
            this.manageUserService = manageUserService;
            this.dataAccessFactory = dataAccessFactory;
            this.offlineDeviceDetails = offlineDeviceDetails;
        }

        /// <summary>
        /// Performs startup operations which need to be run on edge device
        /// </summary>
        public async Task StartupEdgeDeviceAsync()
        {
            try
            {
                await CreateDefaultSuperadminAsync(); 
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceStartupOperations));
            }
        }

        /// <summary>
        /// Creates a default superadmin user on edge device
        /// </summary>
        private async Task CreateDefaultSuperadminAsync()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ConfigHelper.EdgeDeviceAdminUsername) && !string.IsNullOrWhiteSpace(ConfigHelper.EdgeDeviceAdminPassword))
                {
                    string username = ConfigHelper.EdgeDeviceAdminUsername;
                    string password = ConfigHelper.EdgeDeviceAdminPassword;
                    string devicePrefix = await offlineDeviceDetails.GetDevicePrefixAsync();

                    if (!string.IsNullOrWhiteSpace(devicePrefix))
                    {
                        username = string.Concat(devicePrefix, username);
                    }
                    
                    bool adminPresent = await manageUserService.CheckIfUserExistsAsync(username);

                    if (!adminPresent)
                    {
                        logger.LogInformation("Creating default admin...");

                        await manageUserService.AddUserAsync(username, password, null, null);
                        await dataAccessFactory.GetUserInstance().AddSuperAdminAsync(username, Constants.DefaultUserId);

                        logger.LogInformation("Default admin created!");
                    }
                    else
                    {
                        logger.LogInformation("Default admin account already present.");
                    }
                }
                else
                {
                    logger.LogInformation("Default admin username or password not found. Skipping admin creation.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceStartupOperations));
                logger.LogInformation("Error occurred while creating default admin.");
            }
        }
    }
}
