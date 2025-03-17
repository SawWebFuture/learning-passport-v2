// <copyright file="SqlCommonTask.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL implementation for Organization schema.
    /// </summary>
    public abstract class SqlCommonTask
    {
        /// <summary>
        /// Gets or sets the DB Context
        /// </summary>
        protected MlxContainer DbContext { get; set; }

        /// <summary>
        /// Initializes the DB Context object.
        /// </summary>
        /// <param name="context">DB context</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        protected void Init(MlxContainer context, int? connectionTimeout = null)
        {
            if (context == null)
            {
                this.DbContext = new MlxContainer(Secrets.GetDatabaseConnectionString());
            }
            else
            {
                this.DbContext = context;
            }
            
            if (connectionTimeout.HasValue)
            {
                this.DbContext.Database.CommandTimeout = connectionTimeout;
            }
        }

        /// <summary>
        /// Creates AuditLog object
        /// </summary>
        /// <param name="userId">Current User id who is doing the operation</param>
        /// <param name="orgId">Organization Id</param>
        /// <param name="actionType">Action performed by user</param>
        /// <param name="firstParamName">First parameter Name</param>
        /// <param name="firstParamValue">First parameter Value</param>
        /// <param name="secondParamName">Second parameter Name</param>
        /// <param name="secondParamValue">Second parameter Value</param>
        /// <param name="offerId">Offer id</param>
        /// <param name="courseId">Course id</param>
        /// <returns>Returns AuditLog</returns>
        protected AuditLog GetAuditLogObject(
                                           int userId, 
                                           int orgId, 
                                           string actionType, 
                                           string firstParamName, 
                                           string firstParamValue,
                                           string secondParamName = "",
                                           string secondParamValue = "", 
                                           int offerId = 0, 
                                           int courseId = 0)
        {
            AuditLog auditLog = new AuditLog
            {
                UserId = userId,
                OrganizationId = orgId,
                ActionType = actionType,
                ActionParam1Name = firstParamName,
                ActionParam1 = firstParamValue,
                ActionParam2Name = secondParamName,
                ActionParam2 = secondParamValue,
                OfferId = offerId,
                CourseId = courseId
            };
            return auditLog;
        }
    }
}