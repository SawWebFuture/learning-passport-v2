// ***********************************************************************
// <copyright file="SqlUserStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL implementation for User status schema.
    /// </summary>
    /// <seealso cref="Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations.SqlCommonTask" />
    /// <seealso cref="Microsoft.Learning.Mlx.DAL.Contracts.IUserStatus" />
    public class SqlUserStatus : SqlCommonTask, IUserStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlUserStatus"/> class.
        /// </summary>
        public SqlUserStatus()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlUserStatus"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlUserStatus(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Gets list of users based on user status.
        /// </summary>
        /// <param name="status">The status.</param>
        /// <returns>List of Users</returns>
        public async Task<List<MLXUser>> GetUsersListAsync(Mlx.Models.UserStatus status)
        {
            var users = await (from user in this.DbContext.MLXUser
                    join userstatus in this.DbContext.UserStatus
                    on user.UserID equals userstatus.UserId
                    where userstatus.Status == (byte)status
                    select new
                    {
                        user.UserID,
                        user.ObjectID,
                        userstatus.TenantId
                    }).ToListAsync();

            return users.Select(x => new MLXUser() { UserID = x.UserID, ObjectID = x.ObjectID, TenantId = x.TenantId }).ToList();
        }

        /// <summary>
        /// Get user's status
        /// </summary>
        /// <param name="userId">User id</param>
        /// <returns>User status</returns>
        public UserStatus GetUserStatus(int userId)
        {
            return this.DbContext.UserStatus.Where(u => u.UserId == userId).FirstOrDefault();
        }

        /// <summary>
        /// Insert new user to user status table
        /// </summary>
        /// <param name="userId">User id</param>
        /// <param name="status">User status</param>
        /// <param name="tenantId">The tenant identifier.</param>
        public void InsertUserStatus(int userId, Mlx.Models.UserStatus status, string tenantId)
        {
            this.DbContext.UserStatus.Add(new UserStatus()
            {
                UserId = userId,
                Status = (byte)status,
                TenantId = tenantId
            });

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Updates the user status.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="status">The status.</param>
        public void UpdateUserStatus(int userId, Mlx.Models.UserStatus status)
        {
            var userStatus = this.DbContext.UserStatus.Where(u => u.UserId == userId).FirstOrDefault();
            if (userStatus != null)
            {
                userStatus.Status = (byte)status;
                this.DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Updates the user status.
        /// </summary>
        /// <param name="fromStatus">From status.</param>
        /// <param name="toStatus">To status.</param>
        public void UpdateUserStatus(Mlx.Models.UserStatus fromStatus, Mlx.Models.UserStatus toStatus)
        {
            this.DbContext.UserStatus.Where(u => u.Status == (byte)fromStatus).ToList()
                .ForEach(u => u.Status = (byte)toStatus);
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Updates the tenant identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        public async Task UpdateTenantIdAsync(int userId, string tenantId)
        {
            var userStatus = await this.DbContext.UserStatus.Where(u => u.UserId == userId).FirstOrDefaultAsync();
            if (userStatus != null)
            {
                userStatus.TenantId = tenantId;
                await this.DbContext.SaveChangesAsync();
            }
        }
    }
}
