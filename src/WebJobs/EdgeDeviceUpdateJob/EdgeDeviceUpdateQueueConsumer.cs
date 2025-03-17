// ***********************************************************************
// <copyright file="EdgeDeviceUpdateQueueConsumer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace EdgeDeviceUpdateJob
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Azure.Messaging.EventGrid;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Offline;
    using Newtonsoft.Json;

    /// <summary>
    /// Class EdgeDeviceUpdateQueueConsumer
    /// </summary>
    public class EdgeDeviceUpdateQueueConsumer
    {
        /// <summary>
        /// Empty device name text for exception.
        /// </summary>
        private const string EmptyDeviceName = "Empty device name";

        /// <summary>
        /// Unsupported Edge Device Update Event text for exception.
        /// </summary>
        private const string UnsupportedUpdateEvent = "Unsupported edge device update event";

        /// <summary>
        /// Instance of EdgeDeviceUpdateHelper class
        /// </summary>
        private readonly EdgeDeviceUpdateHelper edgeDeviceUpdateHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceUpdateQueueConsumer"/> class.
        /// </summary>
        /// <param name="edgeDeviceUpdateHelper">Instance of IOTHubConnectionHelper class.</param>
        public EdgeDeviceUpdateQueueConsumer(EdgeDeviceUpdateHelper edgeDeviceUpdateHelper)
        {
            this.edgeDeviceUpdateHelper = edgeDeviceUpdateHelper;
        }

        /// <summary>
        /// Process messages in Edge Device Update queue.
        /// </summary>
        /// <param name="deviceUpdateEvent">The Edge Device Update queue data.</param>
        [Singleton]
        public async Task ProcessQueueMessageAsync([QueueTrigger(Constants.EdgeDeviceUpdateQueue)] EdgeDeviceUpdateMessage deviceUpdateEvent)
        {
            try
            {
                if (deviceUpdateEvent != null)
                {                    
                    /*
                    Logger.LogInfoMessage("Received message: " + deviceUpdateEvent.ToJsonString());
                    EdgeDeviceRegistrationData registrationData = JsonConvert.DeserializeObject<EdgeDeviceRegistrationData>(deviceUpdateEvent.Data.ToJsonString());

                    if (string.IsNullOrWhiteSpace(registrationData.DeviceId))
                    {
                        throw new Exception(EmptyDeviceName);
                    }

                    switch (deviceUpdateEvent.EventType)
                    {
                        case SystemEventNames.IotHubDeviceCreated: await edgeDeviceUpdateHelper.RegisterDeviceAsync(registrationData);
                            break;

                        case SystemEventNames.IotHubDeviceDeleted: await edgeDeviceUpdateHelper.DeactivateDeviceAsync(registrationData);
                            break;

                        default: throw new Exception(UnsupportedUpdateEvent);
                    }*/
                }
            }
            catch (Exception ex)
            {
                Dictionary<string, string> exceptionMetaData = new Dictionary<string, string>()
                {
                    { "Event Details",  deviceUpdateEvent.ToJsonString() }
                };
                // Logger.LogException(ex, exceptionMetaData);
                throw new SangamException(ErrorResource.ErrorEdgeDeviceUpdate, ErrorResourceCode.ErrorEdgeDeviceUpdate, System.Net.HttpStatusCode.FailedDependency, LoggingConstants.Severity.Ordinary);
            }
        }
    }
}
