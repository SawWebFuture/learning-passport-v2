// ***********************************************************************
// <copyright file="SqlEdgeDevice.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.Offline;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL Implementation of ILesson interface
    /// </summary>
    public class SqlEdgeDevice : SqlCommonTask, IEdgeDevice
    {
        /// <summary>
        /// Instance of IDataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlEdgeDevice"/> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        public SqlEdgeDevice(IDataAccessFactory dataAccessFactory)
             : this(null, dataAccessFactory)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlEdgeDevice"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        /// <param name="dataAccessFactory">Instance of IDataAcessFactory</param>
        public SqlEdgeDevice(MlxContainer context, IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.Init(context);
        }

        /// <summary>
        /// Gets the Device Identity details of an Edge device
        /// </summary>
        /// <param name="deviceName">The name of the edge device</param>
        /// <returns>The Edge Device Identity details</returns>
        public Task<EdgeDevice> GetEdgeDeviceByNameAsync(string deviceName)
        {
            return this.DbContext.EdgeDevice.Where(device => device.DeviceName == deviceName).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets the Edge Device Name corresponding to the Device ID
        /// </summary>
        /// <param name="deviceId">The Id of the edge device</param>
        /// <returns>The Edge Device Identity details</returns>
        public Task<EdgeDevice> GetEdgeDeviceByIdAsync(int deviceId)
        {
            return this.DbContext.EdgeDevice.Where(device => device.DeviceId == deviceId).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Adds an edge device
        /// </summary>
        /// <param name="edgeDeviceIdentity">The edge device identity details</param>
        /// <returns>The new Edge Device Id</returns>
        public int AddEdgeDevice(EdgeDevice edgeDeviceIdentity)
        {
            if (this.DbContext.EdgeDevice.Any(device => device.DeviceName == edgeDeviceIdentity.DeviceName || device.DevicePrefix == edgeDeviceIdentity.DevicePrefix))
            {
                throw new SangamException(ErrorResource.ErrorUniqueEdgeDeviceViolation, ErrorResourceCode.ErrorUniqueEdgeDeviceViolation, HttpStatusCode.Conflict, Severity.Minor);
            }

            edgeDeviceIdentity.CreatedAt = DateTime.UtcNow;
            edgeDeviceIdentity.UpdatedAt = DateTime.UtcNow;
            edgeDeviceIdentity.IsActive = true;

            this.DbContext.EdgeDevice.Add(edgeDeviceIdentity);
            this.DbContext.SaveChanges();

            var auditLog = this.GetAuditLogObject(Constants.DefaultUserId, Constants.DefaultOrganizationId, "Add Edge Device", edgeDeviceIdentity.DeviceName, Convert.ToString(edgeDeviceIdentity.DeviceId));
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);

            return edgeDeviceIdentity.DeviceId;
        }

        /// <summary>
        /// Updates the Active status of an edge device
        /// </summary>
        /// <param name="edgeDeviceIdentity">The edge device identity</param>
        public void UpdateEdgeDevice(EdgeDevice edgeDeviceIdentity)
        {
            EdgeDevice ed = this.DbContext.EdgeDevice.Find(edgeDeviceIdentity.DeviceId);
            if (ed != null)
            {
                ed.DeviceName = edgeDeviceIdentity.DeviceName;
                ed.IsActive = edgeDeviceIdentity.IsActive;
                ed.DevicePrefix = edgeDeviceIdentity.DevicePrefix;
                ed.UpdatedAt = DateTime.UtcNow;

                this.DbContext.SaveChanges();

                var auditLog = this.GetAuditLogObject(Constants.DefaultUserId, Constants.DefaultOrganizationId, "Update Edge Device", edgeDeviceIdentity.DeviceName, edgeDeviceIdentity.DevicePrefix, Convert.ToString(edgeDeviceIdentity.IsActive));
                this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
            }
            else
            {
                throw new SangamException(ErrorResource.ErrorEdgeDeviceNotFound, ErrorResourceCode.ErrorEdgeDeviceNotFound, HttpStatusCode.NotFound, Severity.Minor);
            }
        }

        /// <summary>
        /// For updating the space metrics of the edge device
        /// </summary>
        /// <param name="spaceInfo">Space Information</param>
        /// <param name="deviceName">Edge Device Name</param>
        public void UpdateSpaceInfo(EdgeDeviceInfoModel spaceInfo, string deviceName)
        {
            EdgeDevice device = this.DbContext.EdgeDevice
                               .FirstOrDefault(ed => ed.DeviceName == deviceName);

            if (device != null)
            {
                device.UpdatedAt = DateTime.Now;
                device.UsedSpace = (int)Math.Round(spaceInfo.UsedSpace);
                device.AvailableSpace = (int)Math.Round(spaceInfo.AvailableSpace);
                device.TotalSpace = (int)Math.Round(spaceInfo.TotalSpace);

                this.DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// For fetching the latest space metrics on the edge device
        /// </summary>
        /// <param name="deviceId">Edge Device Id</param>
        public EdgeDevice GetEdgeDeviceSpaceInfo(int deviceId)
        {
            return this.DbContext.EdgeDevice
             .SingleOrDefault(ed => ed.DeviceId == deviceId);
        }

        /// <inheritdoc/>
        public Task<int> GetDeviceCountAsync()
        {
            return this.DbContext.EdgeDevice.CountAsync();
        }

        /// <inheritdoc/>
        public IEnumerable<EdgeDeviceModel> GetEdgeDevices(int skip, int pageSize)
        {
            return this.DbContext.EdgeDevice.OrderBy(device => device.DeviceId)
                .Skip(skip).Take(pageSize)
                .Select(device => new EdgeDeviceModel
                {
                    DeviceId = device.DeviceId,
                    DeviceName = device.DeviceName,
                    DevicePrefix = device.DevicePrefix,
                    CreatedAt = device.CreatedAt,
                    IsActive = device.IsActive
                });
        }
    }
}
