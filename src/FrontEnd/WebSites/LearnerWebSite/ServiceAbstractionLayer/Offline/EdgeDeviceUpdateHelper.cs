// ***********************************************************************
// <copyright file="EdgeDeviceUpdateHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Offline
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class EdgeDeviceRegistrationHelper
    /// </summary>
    public class EdgeDeviceUpdateHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<EdgeDeviceUpdateHelper> logger;

        /// <summary>
        /// Instance of IOTHubConnectionHelper class
        /// </summary>
        private readonly IOTHubConnectionHelper iotHubConnectionHelper;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceUpdateHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="iotHubConnectionHelper">Instance of IOTHubConnectionHelper class.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        public EdgeDeviceUpdateHelper(ILogger<EdgeDeviceUpdateHelper> logger, IOTHubConnectionHelper iotHubConnectionHelper, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.iotHubConnectionHelper = iotHubConnectionHelper;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Registers the Edge Device on online instance
        /// </summary>
        /// <param name="registrationData">The device registration details</param>
        /// <returns>Whether device was registered successfully</returns>
        public async Task<bool> RegisterDeviceAsync(EdgeDeviceRegistrationData registrationData)
        {
            logger.LogInformation(string.Format("Registering device: {0}", registrationData.DeviceId));

            try
            {
                IEdgeDevice edgeDeviceDAO = this.dataAccessFactory.GetEdgeDeviceInstance();
                EdgeDevice edgeDevice = await edgeDeviceDAO.GetEdgeDeviceByNameAsync(registrationData.DeviceId);

                if (edgeDevice != default(EdgeDevice))
                {
                    logger.LogInformation("Device already exists.");
                    bool incompleteRegistration = false;

                    if (!edgeDevice.IsActive)
                    {
                        incompleteRegistration = true;
                        edgeDevice.IsActive = true;
                        logger.LogInformation("Marking device as active.");
                    }

                    if (string.IsNullOrWhiteSpace(edgeDevice.DevicePrefix))
                    {
                        incompleteRegistration = true;
                        edgeDevice.DevicePrefix = GenerateDevicePrefix(edgeDevice);
                        logger.LogInformation("Generating device prefix.");
                    }

                    if (incompleteRegistration)
                    {
                        try
                        {
                            edgeDeviceDAO.UpdateEdgeDevice(edgeDevice);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, null);
                            throw new Exception("Device could not be updated.");
                        }
                    }
                }
                else
                {
                    edgeDevice = new EdgeDevice
                    {
                        DeviceName = registrationData.DeviceId,
                    };

                    try
                    {
                        edgeDeviceDAO.AddEdgeDevice(edgeDevice);
                        edgeDevice.DevicePrefix = GenerateDevicePrefix(edgeDevice);
                        edgeDeviceDAO.UpdateEdgeDevice(edgeDevice);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, null);
                        throw new Exception("Device addition failed.");
                    }
                }

                try
                {
                    await iotHubConnectionHelper.PublishDeviceIdentityAsync(edgeDevice);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, null);
                    throw new Exception("Identity could not be published to IoT Hub.");
                }

                logger.LogInformation(string.Format("Device successfully registered: {0}", registrationData.DeviceId));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, null);
                logger.LogInformation(string.Format("Device registration unsuccessful: {0}", registrationData.DeviceId));
                throw new SangamException(ErrorResource.ErrorEdgeDeviceUpdate, ErrorResourceCode.ErrorEdgeDeviceUpdate, System.Net.HttpStatusCode.FailedDependency, LoggingConstants.Severity.Ordinary);
            }

            return true;
        }

        /// <summary>
        /// Deactivates an edge device on online instance
        /// </summary>
        /// <param name="registrationData">The device registration details</param>
        /// <returns>Whether device was successfully deactivated</returns>
        public async Task<bool> DeactivateDeviceAsync(EdgeDeviceRegistrationData registrationData)
        {
            logger.LogInformation(string.Format("Deactivating device: {0}", registrationData.DeviceId));

            try
            {
                IEdgeDevice edgeDeviceDAO = this.dataAccessFactory.GetEdgeDeviceInstance();
                EdgeDevice edgeDevice = await edgeDeviceDAO.GetEdgeDeviceByNameAsync(registrationData.DeviceId);

                if (edgeDevice != default(EdgeDevice))
                {
                    edgeDevice.IsActive = false;

                    try
                    {
                        edgeDeviceDAO.UpdateEdgeDevice(edgeDevice);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, null);
                        throw new Exception("Device could not be updated.");
                    }
                }
                else
                {
                    throw new Exception("Device does not exist.");
                }

                logger.LogInformation(string.Format("Device successfully deactivated: {0}", registrationData.DeviceId));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, null);
                logger.LogInformation(string.Format("Device deactivation unsuccessful: {0}", registrationData.DeviceId));
                throw new SangamException(ErrorResource.ErrorEdgeDeviceUpdate, ErrorResourceCode.ErrorEdgeDeviceUpdate, System.Net.HttpStatusCode.FailedDependency, LoggingConstants.Severity.Ordinary);
            }

            return true;
        }

        /// <summary>
        /// Verify the device prefix for all edge devices
        /// in case of missing it'll register the device
        /// </summary>
        /// <param name="device">The device details</param>
        /// <returns><see cref="Task"/> representing the result of the asynchronous operation.</returns>
        public async Task VerifyDevicePrefixPropertiesAsync(Azure.Devices.Shared.Twin device)
        {
            try
            {
                EdgeDeviceIdentityRegistrationModel identity = GetDeviceIdentity(device.Properties.Desired.ToJson());

                if (identity == null || string.IsNullOrWhiteSpace(identity.DevicePrefix))
                {
                    // register the device
                    EdgeDeviceRegistrationData deviceRegistrationDetail = new EdgeDeviceRegistrationData { DeviceId = device.DeviceId };
                    await RegisterDeviceAsync(deviceRegistrationDetail);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.EdgeDeviceIdentityVerification));
            }
        }

        /// <summary>
        /// Generates the device prefix
        /// </summary>
        /// <param name="device">The edge device</param>
        /// <returns>The device prefix string</returns>
        private string GenerateDevicePrefix(EdgeDevice device)
        {
            // The prefix is generated using the assigned DeviceId.
            // The DeviceId is converted into a custom Base-26 string and this string is used as the device prefix
            // Using a custom base-26 system, with only alphabets as the characters. A = 0, B = 1, ..., Z = 25.
            return CommonsHelper.IntegerToCustomBaseString(device.DeviceId, Enumerable.Range('A', 26).Select(x => (char)x).ToArray());
        }

        /// <summary>
        /// Gets the device identity from desired string property
        /// </summary>
        /// <param name="properties">Desired property</param>
        /// <returns>EdgeDeviceIdentityRegistrationModel</returns>
        private EdgeDeviceIdentityRegistrationModel GetDeviceIdentity(string properties)
        {
            JObject propertiesJson = JObject.Parse(properties);
            JToken identity = (JToken)propertiesJson.GetValue(Constants.DevicePropertiesIdentityJsonKey, StringComparison.OrdinalIgnoreCase);
            if (identity != null)
            {
                EdgeDeviceIdentityRegistrationModel edgeDeviceIdentity = JsonConvert.DeserializeObject<EdgeDeviceIdentityRegistrationModel>(identity.ToString());
                return edgeDeviceIdentity;
            }

            return null;
        }
    }
}