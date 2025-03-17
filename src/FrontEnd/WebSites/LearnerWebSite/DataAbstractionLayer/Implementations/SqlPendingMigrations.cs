// <copyright file="SqlPendingMigrations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Threading.Tasks;
    
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Method implementations for PendingMigrations store
    /// </summary>
    public class SqlPendingMigrations : SqlCommonTask, IPendingMigrations
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlPendingMigrations"/> class
        /// </summary>
        public SqlPendingMigrations()
            : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlPendingMigrations"/> class
        /// </summary>
        public SqlPendingMigrations(MlxContainer context)
        {
            Init(context);
        }

        /// <inheritdoc />
        public Task<PendingMigrations> GetAsync(int migrationTaskType)
        {
            return DbContext.PendingMigrations
                            .FirstOrDefaultAsync(t => t.TaskType == migrationTaskType);
        }

        /// <inheritdoc />
        public Task<List<PendingMigrations>> ListAsync(Expression<Func<PendingMigrations, bool>> expression)
        {
            return DbContext.PendingMigrations
                            .Where(expression)
                            .AsNoTracking()
                            .ToListAsync();
        }

        /// <inheritdoc />
        public Task<List<PendingMigrations>> ListAsync()
        {
            return DbContext.PendingMigrations
                            .AsNoTracking()
                            .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<PendingMigrations> UpdateAsync(PendingMigrations migrationOperation)
        {
            // attach new dateTime
            migrationOperation.ChangeDateTime = DateTime.UtcNow;

            DbContext.Entry(migrationOperation).State = EntityState.Modified;
            await DbContext.SaveChangesAsync();

            return migrationOperation;
        }

        /// <inheritdoc />
        public async Task DeleteAsync(PendingMigrations migrationOperation)
        {
            DbContext.PendingMigrations.Remove(migrationOperation);
            await DbContext.SaveChangesAsync();
        }
    }
}
