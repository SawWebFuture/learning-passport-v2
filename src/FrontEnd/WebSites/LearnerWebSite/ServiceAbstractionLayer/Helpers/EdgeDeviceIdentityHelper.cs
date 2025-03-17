// <copyright file="EdgeDeviceIdentityHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models.Offline;

    /// <summary>
    /// All Device Identity related operations for Edge device
    /// </summary>
    public class EdgeDeviceIdentityHelper
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<EdgeDeviceIdentityHelper> logger;

        /// <summary>
        /// Private reference to the injected instance of the IoTHubEdgeDeviceConnectionHelper
        /// </summary>
        private readonly IotEdgeDeviceConnectionHelper iotEdgeDeviceConnectionHelper;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceIdentityHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="iotEdgeDeviceConnectionHelper">Injected instance of IotEdgeDeviceConnectionHelper.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public EdgeDeviceIdentityHelper(ILogger<EdgeDeviceIdentityHelper> logger, IotEdgeDeviceConnectionHelper iotEdgeDeviceConnectionHelper, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.iotEdgeDeviceConnectionHelper = iotEdgeDeviceConnectionHelper;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Registers the Edge Device's identity based on desired properties in device twin
        /// </summary>
        public async Task<bool> RegisterEdgeDeviceIdentityAsync()
        {
            IEdgeDevice edgeDevicesDAO = dataAccessFactory.GetEdgeDeviceInstance();
            EdgeDevice edgeDeviceIdentity = await edgeDevicesDAO.GetEdgeDeviceByNameAsync(Constants.EdgeDeviceName);
            bool deviceRegistered = false;
            
            if (edgeDeviceIdentity == default(EdgeDevice))
            {
                logger.LogInformation("Registering Edge Device Identity.");
                EdgeDeviceIdentityRegistrationModel desiredDeviceIdentity = await iotEdgeDeviceConnectionHelper.GetDesiredDeviceIdentityAsync();

                if (desiredDeviceIdentity != null)
                {
                    logger.LogInformation(string.Format("Device identity details found in desired properties - {0}", desiredDeviceIdentity.ToJsonString()));
                    edgeDeviceIdentity = new EdgeDevice()
                    {
                        DeviceName = Constants.EdgeDeviceName,
                        DevicePrefix = desiredDeviceIdentity.DevicePrefix
                    };

                    try
                    {    
                        edgeDevicesDAO.AddEdgeDevice(edgeDeviceIdentity);
                        deviceRegistered = true;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, null);
                    }
                }
                else
                {
                    logger.LogInformation("No device identity found in desired properties.");
                }
            }
            else
            {
                deviceRegistered = true;
            }

            return deviceRegistered;
        }
    }
}
