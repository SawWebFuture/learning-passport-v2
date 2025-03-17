// <copyright file="BackgroundJobsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.Threading.Tasks;

    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.SAL.BackgroundJobs;

    using Quartz;

    /// <summary>
    /// Helper for managing background jobs.
    /// </summary>
    public class BackgroundJobsHelper
    {
        #region job group names

        /// <summary>
        /// Name of the job group containing MCT background jobs.
        /// </summary>
        private const string BackgroundJobsGroupName = "MCTBackgroundJobs";

        /// <summary>
        /// Name of the job group containing MCT background jobs for Edge device.
        /// </summary>
        private const string EdgeBackgroundJobsGroupName = "MCTEdgeBackgroundJobs";

        /// <summary>
        /// Nmae of the job group containing MCT background migration jobs.
        /// </summary>
        private const string BackgroundMigrationJobsGroupName = "MCTBackgroundMigrationJobs";

        #endregion

        #region job intervals

        /// <summary>
        /// Media Services job interval in seconds.
        /// </summary>
        private const int MediaServicesJobInterval = 30;

        /// <summary>
        /// <see cref="StreamingLocatorMigrationJob"/> interval in seconds.
        /// </summary>
        private const int StreamingLocatorMigrationJobInterval = 1800;

        #endregion

        /// <summary>
        /// Data sync job name.
        /// </summary>
        private const string DataSyncJob = "DataSyncJob";

        /// <summary>
        /// Data sync job trigger name.
        /// </summary>
        private const string DataSyncJobTrigger = "DataSyncJobTrigger";

        /// <summary>
        /// Edge Device Content Sync Job name
        /// </summary>
        private const string EdgeDeviceContentSyncJob = "EdgeDeviceContentSyncJob";

        /// <summary>
        /// Edge Device Compute Job name
        /// </summary>
        private const string EdgeDeviceComputeJob = "EdgeDeviceComputeJob";

        /// <summary>
        /// Edge Device Compute Job Trigger name
        /// </summary>
        private const string EdgeDeviceComputeJobTrigger = "EdgeDeviceComputeJobTrigger";

        /// <summary>
        /// Edge Device Data Migration Job Trigger name
        /// </summary>
        private const string EdgeDeviceDataMigrationJobTrigger = "EdgeDeviceDataMigrationJobTrigger";

        #region job keys

        /// <summary>
        /// Media Services job key
        /// </summary>
        private readonly JobKey mediaServicesJobKey;

        /// <summary>
        /// Streaming locator migration job key
        /// </summary>
        private readonly JobKey streamingLocatorMigrationJobKey;

        /// <summary>
        /// Edge device content sync job key
        /// </summary>
        private readonly JobKey edgeDeviceContentSyncJobKey;

        /// <summary>
        /// Edge device content sync job key
        /// </summary>
        private readonly JobKey edgeDeviceComputeJobKey;

        /// <summary>
        /// Edge device data migration job key
        /// </summary>
        private readonly JobKey edgeDeviceDataMigrationJobKey;

        #endregion

        /// <summary>
        /// Private instance of the Hosted Service Quartz scheduler.
        /// </summary>
        private readonly ISchedulerFactory backgroundJobsSchedulerFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="BackgroundJobsHelper"/> class.
        /// </summary>
        public BackgroundJobsHelper(
            ISchedulerFactory schedulerFactory)
        {
            // DI services
            this.backgroundJobsSchedulerFactory = schedulerFactory;

            this.mediaServicesJobKey = JobKey.Create("MediaServicesJob", BackgroundJobsGroupName);
            this.streamingLocatorMigrationJobKey = JobKey.Create("StreamingLocatorMigrationJob", BackgroundMigrationJobsGroupName);

            this.edgeDeviceContentSyncJobKey = JobKey.Create(EdgeDeviceContentSyncJob, EdgeBackgroundJobsGroupName);
            this.edgeDeviceComputeJobKey = JobKey.Create(EdgeDeviceComputeJob, EdgeBackgroundJobsGroupName);
            this.edgeDeviceDataMigrationJobKey = JobKey.Create("EdgeDeviceDataMigrationJob", EdgeBackgroundJobsGroupName);
        }

        /// <summary>
        /// Initialize and schedules all background jobs.
        /// </summary>
        public async Task InitializeBackgroundJobsAsync()
        {
            if (!ConfigHelper.HubDevice)
            {
                var backgroundJobsScheduler = await this.backgroundJobsSchedulerFactory.GetScheduler(Constants.BackgroundJobsSchedulerName);
                if (!(await backgroundJobsScheduler.CheckExists(this.mediaServicesJobKey)))
                {
                    IJobDetail job = JobBuilder.Create<FFMpegEncodingJobStatusCheckerJob>()
                                           .WithIdentity(this.mediaServicesJobKey)
                                           .Build();

                    ITrigger trigger = TriggerBuilder.Create()
                                                     .StartNow()
                                                     .WithSimpleSchedule(x => x
                                                        .WithIntervalInSeconds(MediaServicesJobInterval)
                                                        .RepeatForever())
                                                        .Build();

                    await backgroundJobsScheduler.ScheduleJob(job, trigger);
                }
            }
        }

        /// <summary>
        /// Initialize and schedules all Edge device background jobs.
        /// </summary>
        public async Task InitializeEdgeDeviceBackgroundJobsAsync()
        {
            if (ConfigHelper.HubDevice)
            {
                var backgroundJobsScheduler = await this.backgroundJobsSchedulerFactory.GetScheduler(Constants.BackgroundJobsSchedulerName);

                // Initialize Content Synchronization job
                IJobDetail contentSyncJob = JobBuilder.Create<EdgeDeviceContentSyncJob>()
                                           .WithIdentity(this.edgeDeviceContentSyncJobKey)
                                           .Build();

                ITrigger contentSyncTrigger = TriggerBuilder.Create()
                                                 .StartNow()
                                                 .WithSimpleSchedule(x => x
                                                    .WithIntervalInSeconds(ConfigHelper.EdgeDeviceContentSyncJobInterval)
                                                    .RepeatForever())
                                                    .Build();

                await backgroundJobsScheduler.ScheduleJob(contentSyncJob, contentSyncTrigger);

                // Initialize Data Synchronization job
                IJobDetail dataSyncJob = JobBuilder.Create<EdgeDeviceDataSyncJob>()
                 .WithIdentity(DataSyncJob)
                 .Build();

                // Schedule the data sync job daily once at midnight.
                ITrigger dataSyncTrigger = TriggerBuilder.Create()
                                 .StartNow()
                                 .WithSimpleSchedule(x => x
                                 .WithIntervalInSeconds(Constants.OneDaySeconds)
                                 .RepeatForever())
                                 .Build();

                await backgroundJobsScheduler.ScheduleJob(dataSyncJob, dataSyncTrigger);

                // Initialize Compute Job
                IJobDetail computeJob = JobBuilder.Create<EdgeDeviceComputeJob>()
                                        .WithIdentity(this.edgeDeviceComputeJobKey)
                                        .Build();

                ITrigger computeJobTrigger = TriggerBuilder.Create()
                    .WithIdentity(EdgeDeviceComputeJobTrigger)
                    .WithCronSchedule(ConfigHelper.EdgeDeviceComputeJobSchedule)
                    .StartNow()
                    .Build();

                await backgroundJobsScheduler.ScheduleJob(computeJob, computeJobTrigger);

                // create and schedule the edge device data migration job
                IJobDetail dataMigrationJob = JobBuilder.Create<EdgeDeviceDataMigrationJob>()
                                                        .WithIdentity(edgeDeviceDataMigrationJobKey)
                                                        .Build();

                ITrigger dataMigrationJobTrigger = TriggerBuilder.Create()
                                                                 .WithIdentity(EdgeDeviceDataMigrationJobTrigger)
                                                                 .WithCronSchedule("0 0/30 * * * ?")
                                                                 .Build();

                await backgroundJobsScheduler.ScheduleJob(dataMigrationJob, dataMigrationJobTrigger);
            }
        }

        /// <summary>
        /// Resumes the media services job.
        /// </summary>
        public virtual async Task ResumeMediaServicesJobAsync()
        {
            var backgroundJobsScheduler = await this.backgroundJobsSchedulerFactory.GetScheduler(Constants.BackgroundJobsSchedulerName);
            await backgroundJobsScheduler.ResumeJob(this.mediaServicesJobKey);
        }
    }
}