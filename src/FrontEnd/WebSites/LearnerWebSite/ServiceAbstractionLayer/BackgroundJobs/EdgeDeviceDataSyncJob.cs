// <copyright file="EdgeDeviceDataSyncJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.BackgroundJobs
{
    using System;
    using System.IO;
    using System.Text;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Offline;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;
    using Quartz;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Background job for syncing user data from edge device to cloud.
    /// Concurrent execution is disallowed, thus preventing multiple instances of the job from running at the same time.
    /// </summary>
    [DisallowConcurrentExecution]
    public class EdgeDeviceDataSyncJob : IJob
    {
        private const string DatePattern = "yyyy-MM-dd";

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<EdgeDeviceDataSyncJob> logger;

        /// <summary>
        /// Instance of IUserServiceInternal.
        /// </summary>
        private readonly IUserServiceInternal userService;

        /// <summary>
        /// Instance of CloudStorageHelper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Instance of class to get offline device details.
        /// </summary>
        private readonly OfflineDeviceDetails offlineDeviceDetails;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceDataSyncJob"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="userService">Instance of UserService object.</param>
        /// <param name="cloudStorageHelper">Instance of UserService object.</param>
        /// <param name="offlineDeviceDetails"> Instance of OfflineDeviceDetails</param>
        public EdgeDeviceDataSyncJob(ILogger<EdgeDeviceDataSyncJob> logger, IUserServiceInternal userService, CloudStorageHelper cloudStorageHelper, OfflineDeviceDetails offlineDeviceDetails)
        {
            this.logger = logger;
            this.userService = userService;
            this.cloudStorageHelper = cloudStorageHelper;
            this.offlineDeviceDetails = offlineDeviceDetails;
        }

        /// <summary>
        /// This job uploads the edge device content to the local blob store, which is later synced to the cloud when the connection is available.
        /// </summary>
        /// <param name="context">A context bundle containing Job environment metadata and settings.</param>
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                // [TODO]:: Add changes for incremental download to reduce the amount of data that gets downloaded.
                string content = JsonConvert.SerializeObject(this.userService.ExportAllUsersProgress());
                string devicePrefix = await offlineDeviceDetails.GetDevicePrefixAsync();
                string blobName = string.Concat(devicePrefix, DateTime.UtcNow.ToString(DatePattern), Commons.Constants.JsonFileExtension);
                using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
                await cloudStorageHelper.UploadBlobAsync(blobName, Commons.Constants.ApplicationJson, stream, Commons.Constants.DataSyncBlobUploadContainer, false);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceDataSync));
            }
        }
    }
}
