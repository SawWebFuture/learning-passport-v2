// **************************************************************************
// <copyright file="EdgeDeviceServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Class EdgeDeviceServiceInternal
    /// </summary>
    public class EdgeDeviceServiceInternal : IEdgeDeviceServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="EdgeDeviceServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        public EdgeDeviceServiceInternal(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc/>
        public async Task<EdgeDeviceListModel> GetEdgeDevicesAsync(int skip = 0, int pageSize = 100)
        {
            IEdgeDevice edgeDeviceDAO = dataAccessFactory.GetEdgeDeviceInstance();
            int totalDeviceCount = await edgeDeviceDAO.GetDeviceCountAsync();

            return new EdgeDeviceListModel
            {
                EdgeDevices = edgeDeviceDAO.GetEdgeDevices(skip, pageSize).ToList(),
                TotalDeviceCount = totalDeviceCount,
                NextLink = ServiceHelper.GetNextPageLink(totalDeviceCount, skip, pageSize)
            };
        }
    }
}
