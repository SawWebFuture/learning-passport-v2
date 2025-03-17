// <copyright file="IPendingMigrations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;
    using System.Threading.Tasks;
    
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// CRUD operations interface for PendingMigrations store
    /// </summary>
    public interface IPendingMigrations
    {
        /// <summary>
        /// Gets the migration task by identifier
        /// </summary>
        /// <param name="migrationTaskType">Migration task type</param>
        Task<PendingMigrations> GetAsync(int migrationTaskType);

        /// <summary>
        /// Lists all migration tasks
        /// </summary>
        /// <param name="expression">Expression returning a boolean value based on comparison operations on the PendingMigrations object</param>
        Task<List<PendingMigrations>> ListAsync(Expression<Func<PendingMigrations, bool>> expression);

        /// <summary>
        /// Lists all migration tasks
        /// </summary>
        Task<List<PendingMigrations>> ListAsync();

        /// <summary>
        /// Updates the migration task entry with the specified properties
        /// </summary>
        /// <param name="migrationOperation">Migration operation to be updated</param>
        Task<PendingMigrations> UpdateAsync(PendingMigrations migrationOperation);

        /// <summary>
        /// Deletes the migration task entry
        /// </summary>
        /// <param name="migrationOperation">Migration task to be deleted</param>
        Task DeleteAsync(PendingMigrations migrationOperation);
    }
}
