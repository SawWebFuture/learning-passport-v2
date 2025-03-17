// **************************************************************************
// <copyright file="OfflineEdgeDeviceInfoServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************
namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Azure.Devices.Shared;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Serilog;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class OfflineEdgeDeviceInfoServiceInternal
    /// </summary>
    public class OfflineEdgeDeviceInfoServiceInternal : IOfflineEdgeDeviceInfoServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of Ilogger
        /// </summary>
        private ILogger<OfflineLogServiceInternal> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineEdgeDeviceInfoServiceInternal" /> class.
        /// </summary>
        /// <param name="logger">Instance of Ilogger</param>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        public OfflineEdgeDeviceInfoServiceInternal(ILogger<OfflineLogServiceInternal> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc/>
        public async Task<EdgeDeviceInfoModel> GetEdgeDeviceSpaceInfoAsync()
        {
            logger.LogInformation("Fetching Hub device Space Metrics...");

            DriveInfo drive = new DriveInfo(Directory.GetDirectoryRoot("/"));

            double totalSpace = (double)drive.TotalSize / Constants.BytetoGbConversion;
            double availableSpace = (double)drive.AvailableFreeSpace / Constants.BytetoGbConversion;
            double usedSpace = totalSpace - availableSpace;

            return new EdgeDeviceInfoModel
            {
                TotalSpace = totalSpace,
                UsedSpace = usedSpace,
                AvailableSpace = availableSpace
            };
        }

        /// <inheritdoc/>
        public async Task<EdgeDeviceInfoModel> GetOfflineDeviceSpaceInfoAsync(int deviceId)
        {
            var spaceInfo = this.dataAccessFactory.GetEdgeDeviceInstance().GetEdgeDeviceSpaceInfo(deviceId);
            if (spaceInfo != null)
            {
                return new EdgeDeviceInfoModel
                {
                    TotalSpace = spaceInfo.TotalSpace,
                    UsedSpace = spaceInfo.UsedSpace,
                    AvailableSpace = spaceInfo.AvailableSpace
                };
            }
            
            throw new HttpException(
                       httpStatus: HttpStatusCode.NotFound,
                       code: ErrorCode.ResourseNotFound.ToString(),
                       message: "Unable to Fetch Space Metric on the Edge device");
        }
    }
}