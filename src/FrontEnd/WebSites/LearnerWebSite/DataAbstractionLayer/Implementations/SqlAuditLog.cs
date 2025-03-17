// ***********************************************************************
// <copyright file="SqlAuditLog.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL implementation for AuditLog schema.
    /// </summary>
    /// <seealso cref="IAuditLog" />
    public class SqlAuditLog : SqlCommonTask, IAuditLog
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlAuditLog"/> class.
        /// </summary>
        public SqlAuditLog()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlAuditLog"/> class.
        /// </summary>
        /// <param name="context">The MLX container.</param>
        public SqlAuditLog(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Create the new Organization.
        /// </summary>
        /// <param name="auditLog">audit Log object</param>
        /// <returns>Audit log id</returns>
        public int InsertAuditLog(AuditLog auditLog)
        {
            var auditLogIdParameter = new System.Data.Entity.Core.Objects.ObjectParameter("AuditLogId", typeof(int));
            this.DbContext.spAddAuditLog(
                                         auditLog.UserId, 
                                         auditLog.ActionType, 
                                         auditLog.ActionParam1Name, 
                                         auditLog.ActionParam1,
                                         auditLog.ActionParam2Name, 
                                         auditLog.ActionParam2, 
                                         auditLog.OrganizationId, 
                                         auditLog.OfferId,
                                         auditLog.CourseId, 
                                         auditLogIdParameter);
            return (int)auditLogIdParameter.Value;
        }

        /// <summary>
        /// Gets the audit log for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of AuditLog</returns>
        public List<AuditLog> GetAuditLogForUser(int userId)
        {
            return this.DbContext.AuditLog.Where(a => a.UserId == userId).ToList();
        }
    }
}