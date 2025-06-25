// ***********************************************************************
// <copyright file="IOTHubConnectionHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using Azure.Core;
using Azure.Identity;

namespace Microsoft.Learning.Mlx.DAL.Offline
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Azure.Devices;
    using Microsoft.Azure.Devices.Shared;
    using Microsoft.Azure.Storage.Blob;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Wrapper class that provides functionality for service to Azure IOT hub connection.
    /// This provides utility methods required for MCT online instance to Azure hub connection.
    /// </summary>
    public class IOTHubConnectionHelper
    {
        /// <summary>
        /// Duration for which the SAS token for content sync container is valid.
        /// </summary>
        private const int SASExpiryDuration = 24 * 7;

        /// <summary>
        /// Buffer duration to consider a container SAS token stale to avoid last minute expiry of tokens.
        /// </summary>
        private const int SASExpiryBufferDuration = Commons.Constants.OneHourSeconds * 24;

        /// <summary>
        /// Page size for device fetch request to IOTHub.
        /// </summary>
        private const int PageSize = 50;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<IOTHubConnectionHelper> logger;

        /// <summary>
        /// Injected instance of cloud storage Helper.
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Injected instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Service client representing the connection to IOT hub.
        /// </summary>
        private readonly RegistryManager registryManager;

        /// <summary>
        /// Creates instance of <see cref="IOTHubConnectionHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="registryManager">Instance of registry manager.</param>
        /// <param name="tokenCredential">Instance of Token credential class</param>
        public IOTHubConnectionHelper(ILogger<IOTHubConnectionHelper> logger, CloudStorageHelper cloudStorageHelper, IDataAccessFactory dataAccessFactory, TokenCredential tokenCredential, RegistryManager registryManager = null)
        {
            this.logger = logger;
            this.cloudStorageHelper = cloudStorageHelper;
            this.dataAccessFactory = dataAccessFactory;

            if (registryManager == null && (!string.IsNullOrWhiteSpace(ConfigHelper.IotHubHostname) || !string.IsNullOrWhiteSpace(Secrets.GetIotHubConnectionString())))
            {
                this.registryManager = !string.IsNullOrWhiteSpace(ConfigHelper.IotHubHostname) ? RegistryManager.Create(ConfigHelper.IotHubHostname, tokenCredential) 
                    : RegistryManager.CreateFromConnectionString(Secrets.GetIotHubConnectionString());
            }
            else
            {
                this.registryManager = registryManager;
            }
        }

        /// <summary>
        /// Fetches module twins for mctwebsite module for all the edge devices.
        /// </summary>
        /// <returns>Module twins for mctwebsite modules for all iot edge devices connected to the IOT hub.</returns>
        public async Task<List<Azure.Devices.Shared.Twin>> FetchEdgeDeviceTwinsAsync()
        {
            List<Azure.Devices.Shared.Twin> devices = new List<Azure.Devices.Shared.Twin>();

            var query = registryManager.CreateQuery("SELECT * FROM devices.modules where devices.modules.moduleId = 'mctwebsite'", PageSize);
            while (query.HasMoreResults)
            {
                IEnumerable<Azure.Devices.Shared.Twin> deviceTwins = await query.GetNextAsTwinAsync();
                devices.AddRange(deviceTwins);
            }

            return devices;
        }

        /// <summary>
        /// Adds the given properties to list of device edge properties.
        /// </summary>
        /// <returns>Task</returns>
        public async Task UpdateDevicePropertiesAsync(Twin device)
        {
            try
            {
                string desiredPropertiesJsonString = device.Properties.Desired.ToJson();
                string reportedPropertiesJsonString = device.Properties.Reported.ToJson();

                DateTime desiredLastUpdatedTimestamp = GetLastUpdatedTimeStamp(desiredPropertiesJsonString);
                DateTime reportedLastUpdatedTimestamp = GetLastUpdatedTimeStamp(reportedPropertiesJsonString);

                // DO nothing in case desired updated time > reported properties time stamp 
                if (desiredLastUpdatedTimestamp.CompareTo(DateTime.Now.AddDays(-1)) == 1 &&
                    desiredLastUpdatedTimestamp.CompareTo(reportedLastUpdatedTimestamp) == 1)
                {
                    return;
                }

                ContentSyncModel desiredProperties = GetContentSyncData(desiredPropertiesJsonString);
                ContentSyncModel reportedProperties = GetContentSyncData(reportedPropertiesJsonString);

                // Need to update Acknowledgement ,retry count only in case desired updated time <= reported properties
                // else we end up updating retry count every day while the device is not internet connected
                if (reportedLastUpdatedTimestamp.CompareTo(desiredLastUpdatedTimestamp) != -1)
                {
                    updateAcknowledgementAndRetryCount(reportedProperties, desiredProperties);
                }

                ContentSyncModel updatedSyncData = await GetUpdatedContentSyncDataAsync(desiredProperties, device.DeviceId);

                string sasUrl = updatedSyncData.ContainerSasUrl;
                if (string.IsNullOrWhiteSpace(sasUrl) || cloudStorageHelper.IsSASTokenStale(sasUrl, SASExpiryBufferDuration))
                {
                    updatedSyncData.ContainerSasUrl = cloudStorageHelper.GetSASUrlForContainer(
                        Constants.ContentSyncStorageContainer,
                        SharedAccessBlobPermissions.Read,
                        DateTime.UtcNow.AddHours(SASExpiryDuration));
                }

                string desiredPropertiesString = JsonConvert.SerializeObject(updatedSyncData);
                var newDesiredProps = $@"{{properties: {{ desired: {{{Constants.DevicePropertiesMessagesJsonKey}: {desiredPropertiesString}}} }} }}";

                await registryManager.UpdateTwinAsync(device.DeviceId, device.ModuleId, newDesiredProps, device.ETag);

                // Update space metrics of the edge device 
                if (reportedLastUpdatedTimestamp.CompareTo(desiredLastUpdatedTimestamp) != -1)
                {
                    updateEdgeDeviceSpaceInfo(reportedProperties, device.DeviceId);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceDataSync));
            }
        }

        /// <summary>
        /// Publishes the device identity details to desired properties of edge device
        /// </summary>
        /// <param name="edgeDevice">Edge device details</param>
        public virtual async Task PublishDeviceIdentityAsync(EdgeDevice edgeDevice)
        {
            EdgeDeviceIdentityRegistrationModel edgeDeviceIdentity = new EdgeDeviceIdentityRegistrationModel
            {
                DevicePrefix = edgeDevice.DevicePrefix
            };

            string identityString = JsonConvert.SerializeObject(edgeDeviceIdentity);
            var newDesiredProps = $@"{{properties: {{ desired: {{{Constants.DevicePropertiesIdentityJsonKey}: {identityString}}} }} }}";

            Twin deviceTwin = await registryManager.GetTwinAsync(edgeDevice.DeviceName, Constants.MctwebsiteModuleName);
            await registryManager.UpdateTwinAsync(deviceTwin.DeviceId, deviceTwin.ModuleId, newDesiredProps, deviceTwin.ETag);
        }

        /// <summary>
        /// Generates the new ContentSyncModel data that represents the content update that needs to be done on the edge device.
        /// </summary>
        /// <param name="desired">Desired properties for the edge device.</param>
        /// <param name="deviceName">Device name of the edge device.</param>
        /// <returns>ContentSyncModel data representing the content to be synced.</returns>
        private async Task<ContentSyncModel> GetUpdatedContentSyncDataAsync(ContentSyncModel desired, string deviceName)
        {
            List<SQLContentSyncRequestModel> sqlContentSyncRequests = await dataAccessFactory.GetEdgeDeviceContentSyncInstance()
                                                                .GetContentForSyncingAsync(deviceName, ConfigHelper.DesiredPropertiesMessageLimit);

            desired.Requests = new List<ContentSyncRequest>();

            foreach (SQLContentSyncRequestModel requestModel in sqlContentSyncRequests)
            {
                ContentSyncActionType syncActionType = (ContentSyncActionType)Enum.ToObject(typeof(ContentSyncActionType), requestModel.ActionType);

                if (syncActionType.Equals(ContentSyncActionType.CourseDelete) || syncActionType.Equals(ContentSyncActionType.SyncBranding))
                {
                    desired.Requests.Add(new ContentSyncRequest
                    {
                        Action = (ContentSyncActionType)Enum.ToObject(typeof(ContentSyncActionType), requestModel.ActionType),
                        Id = requestModel.Id,
                        Body = JsonConvert.SerializeObject(new CourseDeleteSyncMessage
                        {
                            Id = requestModel.ContentUuid.ToString()
                        })
                    });
                }
                else if (syncActionType.Equals(ContentSyncActionType.CourseUpload))
                {
                    desired.Requests.Add(new ContentSyncRequest
                    {
                        Action = (ContentSyncActionType)Enum.ToObject(typeof(ContentSyncActionType), requestModel.ActionType),
                        Id = requestModel.Id,
                        Body = JsonConvert.SerializeObject(new CourseUploadSyncMessage
                        {
                            Id = requestModel.CourseUuid.ToString(),
                            CategoryId = requestModel.CategoryUuid.ToString(),
                            CategoryName = requestModel.CategoryName
                        })
                    });
                }
            }

            return desired;
        }

        /// <summary>
        /// Acknowledge the sync content
        /// </summary>
        /// <param name="reportedProperties">Reported properties</param>
        /// <param name="desiredProperties">Desired properties</param>
        private void updateAcknowledgementAndRetryCount(ContentSyncModel reportedProperties, ContentSyncModel desiredProperties)
        {
            List<int> acknowledgedMessageIds = new List<int>();
            List<int> unSyncedRequestIds = new List<int>();

            if (reportedProperties?.Acknowledgements?.Count > 0)
            {
                acknowledgedMessageIds = reportedProperties.Acknowledgements.Select(x => x.Id).ToList();
                dataAccessFactory.GetEdgeDeviceContentSyncInstance().UpdateAcknowledgement(acknowledgedMessageIds);
            }

            if (desiredProperties?.Requests?.Count > 0)
            {
                unSyncedRequestIds = desiredProperties.Requests.Where(x => !acknowledgedMessageIds.Contains(x.Id)).Select(x => x.Id).ToList();
                dataAccessFactory.GetEdgeDeviceContentSyncInstance().IncrementRetryCount(unSyncedRequestIds);
            }
        }

        /// <summary>
        /// Gets the Content Sync data from the device properties (Desired or Reported) in the device twin
        /// </summary>
        /// <param name="properties">Device properties containing Content Sync data</param>
        /// <returns>The data that will be used for Content Synchronization</returns>
        private ContentSyncModel GetContentSyncData(string properties)
        {
            JObject propertiesJson = JObject.Parse(properties);
            JToken messages = (JToken)propertiesJson.GetValue(Constants.DevicePropertiesMessagesJsonKey, StringComparison.OrdinalIgnoreCase);
            if (messages != null)
            {
                try
                {
                    ContentSyncModel contentSyncData = JsonConvert.DeserializeObject<ContentSyncModel>(messages.ToString());
                    return contentSyncData;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceDataSync));
                }
            }

            return new ContentSyncModel();
        }

        /// <summary>
        /// Return the lastUpdated Timestamp of given desired/reported  properties message
        /// </summary>
        /// <param name="properties">Desired/Reported twin properties.</param>
        /// <returns>Last updated Timestamp of message metadata</returns>
        private DateTime GetLastUpdatedTimeStamp(string properties)
        {
            JObject propertiesJson = JObject.Parse(properties);
            JToken lastUpdatedTimeStampJToken = null;

            try
            {
                lastUpdatedTimeStampJToken = propertiesJson[Constants.DevicePropertiesMetadataJsonKey][Constants.DevicePropertiesMessagesJsonKey][Constants.DevicePropertiesLastUpdatedJsonKey];
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceDataSync));
            }

            if (lastUpdatedTimeStampJToken != null)
            {
                try
                {
                    DateTime lastUpdatedTimeStamp = System.DateTime.Parse(lastUpdatedTimeStampJToken.ToString());
                    return lastUpdatedTimeStamp;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceDataSync));
                }
            }

            return default(DateTime);
        }

        /// <summary>
        /// Update the space metric information of the edge devices
        /// </summary>
        /// <param name="reportedProperties">Reported properties</param>
        /// <param name="deviceName">Device Name</param>
        private void updateEdgeDeviceSpaceInfo(ContentSyncModel reportedProperties, string deviceName)
        {
            dataAccessFactory.GetEdgeDeviceInstance().UpdateSpaceInfo(reportedProperties.SpaceInfo, deviceName);
        }
    }
}
