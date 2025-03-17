// ***********************************************************************
// <copyright file="IEdgeDevice.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Taxonomy data access methods</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models.Offline;

    /// <summary>
    /// Contract for Edge Devices table related functionalities. To be called from DAL Layer only
    /// </summary>
    public interface IEdgeDevice
    {
        /// <summary>
        /// Adds an edge device
        /// </summary>
        /// <param name="edgeDeviceIdentity">The edge device identity details</param>
        /// <returns>The new Edge Device Id</returns>
        int AddEdgeDevice(EdgeDevice edgeDeviceIdentity);

        /// <summary>
        /// Gets the Device Identity details of an Edge device
        /// </summary>
        /// <param name="deviceName">The name of the edge device</param>
        /// <returns>The Edge Device Identity details</returns>
        Task<EdgeDevice> GetEdgeDeviceByNameAsync(string deviceName);

        /// <summary>
        /// Gets the Edge Device Name corresponding to the Device ID
        /// </summary>
        /// <param name="deviceId">The Id of the edge device</param>
        /// <returns>The Edge Device Identity details</returns>
        Task<EdgeDevice> GetEdgeDeviceByIdAsync(int deviceId);

        /// <summary>
        /// For updating the space metrics of the edge device
        /// </summary>
        /// <param name="spaceInfo">Space Information</param>
        /// <param name="deviceName">Edge Device Name</param>
        void UpdateSpaceInfo(EdgeDeviceInfoModel spaceInfo, string deviceName);

        /// <summary>
        /// For fetching the latest space metrics on the edge device
        /// </summary>
        /// <param name="deviceId">Edge Device Name</param>
        EdgeDevice GetEdgeDeviceSpaceInfo(int deviceId);

        /// <summary>
        /// Updates the Active status of an edge device
        /// </summary>
        /// <param name="edgeDeviceIdentity">The edge device identity</param>
        void UpdateEdgeDevice(EdgeDevice edgeDeviceIdentity);

        /// <summary>
        /// Gets the total number of Edge Devices
        /// </summary>
        /// <returns>Total number of edge devices</returns>
        Task<int> GetDeviceCountAsync();

        /// <summary>
        /// Gets paginated list of edge devices
        /// </summary>
        /// <param name="skip">The number of rows to skip</param>
        /// <param name="pageSize">The page size</param>
        /// <returns>List of edge devices</returns>
        IEnumerable<EdgeDeviceModel> GetEdgeDevices(int skip, int pageSize);
    }
}
