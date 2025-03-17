// **************************************************************************
// <copyright file="IOfflineEdgeDeviceInfoServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************
namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models.Offline;

    /// <summary>
    /// Interface for Offline Edge Device Space service
    /// </summary>
    public interface IOfflineEdgeDeviceInfoServiceInternal
    {
        /// <summary>
        ///  Get the space information for the offline Edge device
        /// </summary>
        /// <returns>Response Message with HTTP status code and space related information if retrieved successfully</returns>
        /// <response code="200">Space Information of the Edge Device retrieved successfully</response>
        Task<EdgeDeviceInfoModel> GetEdgeDeviceSpaceInfoAsync();

        /// <summary>
        ///  Get the space information for the offline Edge device
        /// </summary>
        /// /// <param name="deviceId">The course identifier</param>
        /// <returns>Response Message with HTTP status code and space related information if retrieved successfully</returns>
        /// <response code="200">Space Information of the Edge Device retrieved successfully</response>
        Task<EdgeDeviceInfoModel> GetOfflineDeviceSpaceInfoAsync(int deviceId);
    }
}