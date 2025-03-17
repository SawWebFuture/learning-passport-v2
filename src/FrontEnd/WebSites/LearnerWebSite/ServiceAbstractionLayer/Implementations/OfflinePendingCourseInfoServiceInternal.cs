// **************************************************************************
// <copyright file="OfflinePendingCourseInfoServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************
namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Azure.Devices.Shared;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    /// <summary>
    /// Class OfflinePendingCourseInfoServiceInternal
    /// </summary>
    public class OfflinePendingCourseInfoServiceInternal : IOfflinePendingCourseInfoServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private reference to the injected instance of the IoTHubEdgeDeviceConnectionHelper
        /// </summary>
        private readonly IotEdgeDeviceConnectionHelper iotEdgeDeviceConnectionHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflinePendingCourseInfoServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        public OfflinePendingCourseInfoServiceInternal(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc/>
        public async Task<CourseSyncInfoModel> GetPendingCourseSyncCountAsync(int deviceId)
        {
            var device = await this.dataAccessFactory.GetEdgeDeviceInstance().GetEdgeDeviceByIdAsync(deviceId);
            List<PendingCourseSyncModel> pendingCourseSync = await this.dataAccessFactory.GetEdgeDeviceContentSyncInstance().GetPendingCourseSyncInfoAsync(device.DeviceName);
            if (pendingCourseSync != null)
            {
                pendingCourseSync.RemoveAll(course => course.IsContentSynced == true);

                return new CourseSyncInfoModel
                {
                    PendingCourseSyncCount = pendingCourseSync.Count,
                    PendingCourseSync = pendingCourseSync
                };
            }

            throw new HttpException(
                       httpStatus: HttpStatusCode.NotFound,
                       code: ErrorCode.ResourseNotFound.ToString(),
                       message: "Unable to Fetch Pending Course sync Details");
        }
    }
}
