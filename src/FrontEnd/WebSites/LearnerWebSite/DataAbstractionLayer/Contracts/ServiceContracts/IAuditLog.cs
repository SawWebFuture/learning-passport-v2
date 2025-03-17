// ***********************************************************************
// <copyright file="IAuditLog.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Interface IAuditLog
    /// </summary>  
    public interface IAuditLog
    {
        /// <summary>
        /// Insert an entry in audit log
        /// </summary>
        /// <param name="auditLog">audit Log object</param>
        /// <returns>Audit Log id</returns>
        int InsertAuditLog(AuditLog auditLog);

        /// <summary>
        /// Gets the audit log for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>List of AuditLog</returns>
        List<AuditLog> GetAuditLogForUser(int userId);
    }
}
