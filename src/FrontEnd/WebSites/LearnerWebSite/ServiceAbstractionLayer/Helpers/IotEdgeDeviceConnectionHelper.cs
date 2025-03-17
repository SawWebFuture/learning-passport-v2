// <copyright file="IotEdgeDeviceConnectionHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Azure.Devices.Client;
    using Microsoft.Azure.Devices.Shared;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Wrapper class that provides functionality for Edge device to Azure IoT Hub connection.
    /// Provides utility methods needed for communication between Edge device and IoT Hub.
    /// </summary>
    public class IotEdgeDeviceConnectionHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<IotEdgeDeviceConnectionHelper> logger;

        /// <summary>
        /// Client representing connection of the mct module to IoT Hub
        /// </summary>
        private readonly ModuleClient client;

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="IotEdgeDeviceConnectionHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public IotEdgeDeviceConnectionHelper(ILogger<IotEdgeDeviceConnectionHelper> logger)
        {
            this.logger = logger;
            if (ConfigHelper.HubDevice)
            {
                // this is used only for local testing.
                if (!string.IsNullOrEmpty(Secrets.GetIotHubDeviceConnectionString()))
                {
                    this.client = ModuleClient.CreateFromConnectionString(Secrets.GetIotHubDeviceConnectionString());
                }
                else
                {
                    this.client = ModuleClient.CreateFromEnvironmentAsync().GetAwaiter().GetResult();
                }
            }       
        }
        #endregion

        #region Public Methods

        /// <summary>
        /// Return the Device Twin
        /// </summary>
        /// <returns>A <see cref="Task{Twin}"/> representing the result of the asynchronous operation.</returns>
        public async Task<Twin> GetDeviceTwinAsync()
        {
            return await client.GetTwinAsync();
        }

        /// <summary>
        /// Gets the content sync data to be synchronized from desired properties of device twin
        /// </summary>
        /// <returns>The content data to be synchronized</returns>
        public ContentSyncModel GetDesiredContentSyncData(Twin clientTwin)
        {
            string desiredProperties = GetDesiredPropertiesFromTwin(clientTwin);
            logger.LogDebug($"Desired properties - {desiredProperties}");
            return GetContentSyncDataFromDeviceProperties(desiredProperties);
        }

        /// <summary>
        /// Gets the content sync data reported by this Edge instance from reported properties of device twin
        /// </summary>
        /// <returns>The reportedly synchronized content data</returns>
        public ContentSyncModel GetReportedContentSyncData(Twin clientTwin)
        {
            string reportedProperties = GetReportedPropertiesFromTwin(clientTwin);
            logger.LogDebug($"Reported Properties - {reportedProperties}");
            return GetContentSyncDataFromDeviceProperties(reportedProperties);
        }

        /// <summary>
        /// Publishes the Edge instance's content sync data to Reported Properties in IoT Hub
        /// </summary>
        /// <param name="contentSyncData">The Edge instance's content sync data</param>
        public async Task PublishContentSyncDataToReportedPropertiesAsync(ContentSyncModel contentSyncData)
        {
            TwinCollection reportedProperties = new TwinCollection();
            reportedProperties[Constants.DevicePropertiesMessagesJsonKey] = JsonConvert.SerializeObject(contentSyncData);
            
            logger.LogDebug($"Publishing to reported properties... properties: {JsonConvert.SerializeObject(reportedProperties)}");
            
            await this.client.UpdateReportedPropertiesAsync(reportedProperties);
        }

        /// <summary>
        /// Gets the Content Sync data from the device properties (Desired or Reported) in the device twin
        /// </summary>
        /// <param name="properties">Device properties containing Content Sync data</param>
        /// <returns>The data that will be used for Content Synchronization</returns>
        public ContentSyncModel GetContentSyncDataFromDeviceProperties(string properties)
        {
            JToken messages;
            ContentSyncModel contentSyncData = new ContentSyncModel();
            JObject propertiesJson = JObject.Parse(properties);

            bool messagesExists = propertiesJson.TryGetValue(Constants.DevicePropertiesMessagesJsonKey, StringComparison.OrdinalIgnoreCase, out messages);
            if (messagesExists)
            {
                try
                {
                    contentSyncData = JsonConvert.DeserializeObject<ContentSyncModel>(messages.ToString());
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.IotEdgeDeviceConnectionHelper));
                }
            }

            return contentSyncData;
        }

        /// <summary>
        /// Gets the device identity details from desired properties of device twin
        /// </summary>
        /// <returns>The device identity details</returns>
        public virtual async Task<EdgeDeviceIdentityRegistrationModel> GetDesiredDeviceIdentityAsync()
        {
            Twin twin = await GetDeviceTwinAsync();
            string desiredProperties = GetDesiredPropertiesFromTwin(twin);
            return GetIdentityDetailsFromDeviceProperties(desiredProperties);
        }

        /// <summary>
        /// Gets the device identity details from the device properties (Desired or Reported) in the device twin
        /// </summary>
        /// <param name="properties">Device properties containing device identity details</param>
        /// <returns>The device identity details</returns>
        public EdgeDeviceIdentityRegistrationModel GetIdentityDetailsFromDeviceProperties(string properties)
        {
            if (string.IsNullOrWhiteSpace(properties))
            {
                return null;
            }

            EdgeDeviceIdentityRegistrationModel deviceIdentitytDetails = null;
            JObject propertiesJson = JObject.Parse(properties);

            bool identityDetailsExists = propertiesJson.TryGetValue(Constants.DevicePropertiesIdentityJsonKey, StringComparison.OrdinalIgnoreCase, out JToken identityDetails);
            if (identityDetailsExists)
            {
                deviceIdentitytDetails = JsonConvert.DeserializeObject<EdgeDeviceIdentityRegistrationModel>(identityDetails.ToString());
            }

            return deviceIdentitytDetails;
        }
        #endregion

        #region Private Methods

        /// <summary>
        /// Gets the Edge device's desired properties from the device twin
        /// </summary>
        /// <returns>string containing desired properties in JSON format</returns>
        private string GetDesiredPropertiesFromTwin(Twin clientTwin)
        {
            TwinCollection desiredProperties = clientTwin.Properties.Desired;
            return desiredProperties.ToJsonString();
        }

        /// <summary>
        /// Gets the edge device's reported properties from the device twin
        /// </summary>
        /// <returns>string containing reported properties in JSON format</returns>
        private string GetReportedPropertiesFromTwin(Twin clientTwin)
        {
            TwinCollection reportedProperties = clientTwin.Properties.Reported;
            return reportedProperties.ToJsonString();
        }
        #endregion
    }
}