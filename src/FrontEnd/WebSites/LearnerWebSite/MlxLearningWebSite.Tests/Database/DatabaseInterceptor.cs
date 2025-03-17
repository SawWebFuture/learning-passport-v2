// <copyright file="DatabaseInterceptor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MlxLearningWebSite.Tests.Database
{
    using System;
    using System.Data.Common;
    using System.Data.Entity.Infrastructure.Interception;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Reflection;

    /// <summary>
    /// Test utility class to intercept database query calls from entity framework
    /// </summary>
    public class DatabaseInterceptor : DbCommandInterceptor
    {
        private readonly int ExceptionCount = 0;

        private readonly int ErrorNumber = 0;

        private int Counter = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="DatabaseInterceptor"/> class.
        /// </summary>
        /// <param name="exceptionCount">The maximum retry count as per the database configuration execution policy/</param>
        /// <param name="errorNumber">The error number to be tested for database retry</param>
        public DatabaseInterceptor(int exceptionCount, int errorNumber)
        {
            ExceptionCount = exceptionCount;
            ErrorNumber = errorNumber;
        }

        public override void ReaderExecuting(DbCommand command, DbCommandInterceptionContext<DbDataReader> interceptionContext)
        {
            if (Counter <= ExceptionCount)
            {
                Counter++;
                interceptionContext.Exception = GenerateDummySqlTransientException(ErrorNumber);
            }
        }

        /// <summary>
        /// Create dummy transient SQL Exception
        /// </summary>
        /// <returns>Dummy SQL Exeption object</returns>
        private static SqlException GenerateDummySqlTransientException(int errorNumber)
        {
            var errorCollection = GenerateSqlErrorCollection(errorNumber);

            var sqlExceptionConstructor = typeof(SqlException).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Where(c => c.GetParameters().Count() == 4).Single();
            var sqlException = (SqlException)sqlExceptionConstructor.Invoke(new object[] { "Dummy", errorCollection, null, Guid.NewGuid() });

            return sqlException;
        }

        private static SqlErrorCollection GenerateSqlErrorCollection(int errorNumber)
        {
            var sqlError = GenerateSqlError(errorNumber);

            var errorCollection = Activator.CreateInstance(typeof(SqlErrorCollection), true);
            var addMethod = typeof(SqlErrorCollection).GetMethod("Add", BindingFlags.Instance | BindingFlags.NonPublic);
            addMethod.Invoke(errorCollection, new[] { sqlError });

            return (SqlErrorCollection)errorCollection;
        }

        private static SqlError GenerateSqlError(int errorNumber)
        {
            var sqlErrorCtor = typeof(SqlError).GetConstructors(BindingFlags.Instance | BindingFlags.NonPublic).Where(c => c.GetParameters().Count() == 8).Single();
            var sqlError = sqlErrorCtor.Invoke(new object[] { errorNumber, (byte)0, (byte)0, string.Empty, string.Empty, string.Empty, 1, new Exception() });

            return (SqlError)sqlError;
        }
    }
}
