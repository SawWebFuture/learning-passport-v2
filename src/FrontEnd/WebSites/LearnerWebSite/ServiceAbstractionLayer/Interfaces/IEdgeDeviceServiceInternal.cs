// **************************************************************************
// <copyright file="IEdgeDeviceServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Models.Offline;

    /// <summary>
    /// Interface for Offline Device service
    /// </summary>
    public interface IEdgeDeviceServiceInternal
    {
        /// <summary>
        /// Gets the list of Edge Devices in paginated format
        /// </summary>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">The required page size</param>
        /// <returns>JSON Results</returns>
        Task<EdgeDeviceListModel> GetEdgeDevicesAsync(int skip = 0, int pageSize = 100);
    }
}
