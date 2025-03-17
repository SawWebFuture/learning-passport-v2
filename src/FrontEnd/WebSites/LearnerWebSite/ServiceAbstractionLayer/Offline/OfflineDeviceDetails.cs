// *****************************************************************************
// <copyright file="OfflineDeviceDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// *****************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Offline
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;

    /// <summary>
    /// Provides details about the offline edge device.
    /// </summary>
    public class OfflineDeviceDetails
    {
        /// <summary>
        /// Device prefix for the IOT hub device, this gets initialized lazily.
        /// </summary>
        private static string DevicePrefix;

        /// <summary>
        /// Instance of data access factory object.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Creates instance of <see cref="OfflineDeviceDetails"/>
        /// </summary>
        /// <param name="dataAccessFactory">Instance of DataAccessFactory</param>
        public OfflineDeviceDetails(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Fetches edge device prefix for the offline edge device.
        /// </summary>
        /// <returns>Edge device prefix.</returns>
        public async Task<string> GetDevicePrefixAsync()
        {
            if (string.IsNullOrWhiteSpace(DevicePrefix))
            {
                string deviceIdentity = await GetDeviceIdentityAsync();
                DevicePrefix = !string.IsNullOrWhiteSpace(deviceIdentity) ? deviceIdentity + Constants.OfflineUsernameSeparator : string.Empty;
            }

            return DevicePrefix;
        }

        /// <summary>
        /// Gets device identity async
        /// </summary>
        /// <returns>Edge device identity.</returns>
        private async Task<string> GetDeviceIdentityAsync()
        {
            var edgeDevice = await dataAccessFactory.GetEdgeDeviceInstance().GetEdgeDeviceByNameAsync(Constants.EdgeDeviceName);
            return edgeDevice?.DevicePrefix;
        }
    }
}
