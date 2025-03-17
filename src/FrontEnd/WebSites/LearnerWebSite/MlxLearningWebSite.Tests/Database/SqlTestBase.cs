// ***********************************************************************
// <copyright file="SqlTestBase.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Linq;

    public class SqlTestBase : IDisposable
    {
        /// <summary>
        /// Cleanup all tables post the run.
        /// </summary>
        public void Dispose()
        {
            using var dbContext = DbTestsHelper.GetDatabaseContext();
            var tableNames = dbContext.Database.SqlQuery<string>("SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE " +
                "TABLE_SCHEMA='MSLCatalog' " +
                "AND TABLE_TYPE='BASE TABLE' " +
                "AND TABLE_NAME<>'Organization' " +
                "AND TABLE_NAME<>'MLXUser'" +
                "AND TABLE_NAME<>'CourseStatus'" +
                "AND TABLE_NAME<>'CertificateTemplates'").ToList();

            foreach (var tableName in tableNames)
            {
                dbContext.Database.ExecuteSqlCommand(string.Format("ALTER TABLE [MSLCatalog].[{0}] NOCHECK CONSTRAINT all;", tableName));
            }

            foreach (var tableName in tableNames)
            {
                dbContext.Database.ExecuteSqlCommand(string.Format("DELETE FROM [MSLCatalog].[{0}]", tableName));
            }

            foreach (var tableName in tableNames)
            {
                dbContext.Database.ExecuteSqlCommand(string.Format("ALTER TABLE [MSLCatalog].[{0}] CHECK CONSTRAINT all;", tableName));
            }

            dbContext.SaveChanges();
        }
    }
}
