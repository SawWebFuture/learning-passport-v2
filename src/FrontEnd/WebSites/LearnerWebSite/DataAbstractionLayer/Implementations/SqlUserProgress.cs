// ***********************************************************************
// <copyright file="SqlUserProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Data.SqlClient;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class SQL Learning path User.
    /// </summary>
    public class SqlUserProgress : SqlCommonTask, IUserProgress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlUserProgress"/> class.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="context">The MLX container.</param>
        public SqlUserProgress(int? connectionTimeout = null, MlxContainer context = null)
        {
            this.Init(context, connectionTimeout);
        }

        /// <summary>
        /// Delete progress of user in a learning path or course
        /// </summary>
        /// <param name="contentId">Identifier of content where progress has to be deleted</param>
        /// <param name="userIdentifier">User identifier whose progess as to be deleted</param>
        /// <param name="isLearningPath">Flag to determine if progress has to be deleted for learning path or course</param>
        /// <param name="adminUserId">User identifier of admin</param>
        public async Task DeleteProgressUserAsync(int contentId, string userIdentifier, bool isLearningPath, int adminUserId)
        {
            this.DbContext.Configuration.EnsureTransactionsForFunctionsAndCommands = false;

            SqlParameter errorCodeParam = new SqlParameter("@errorCode", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            await this.DbContext.Database.ExecuteSqlCommandAsync(
                    "EXEC [MSLCatalog].[spDeleteProgress] @contentId, @userIdentity, @isLearningPath, @byUserId, @errorCode = @errorCode OUTPUT",
                    new SqlParameter("@contentId", contentId)
                    {
                        SqlDbType = SqlDbType.Int
                    },
                    new SqlParameter("@userIdentity", userIdentifier)
                    {
                        SqlDbType = SqlDbType.NVarChar
                    },
                    new SqlParameter("@isLearningPath", isLearningPath)
                    {
                        SqlDbType = SqlDbType.Bit
                    },
                    new SqlParameter("@byUserId", adminUserId)
                    {
                        SqlDbType = SqlDbType.Int
                    },
                    errorCodeParam);

            int errorCode = errorCodeParam != null ? (int)errorCodeParam.Value : ErrorResourceCode.ErrorDeleteProgressGeneric;

            if (errorCode != 0)
            {
                if (errorCode == ErrorResourceCode.ErrorUserContactNotFound)
                {
                    throw new SangamException(ErrorResource.ErrorUserContactNotFound, ErrorResourceCode.ErrorUserContactNotFound, HttpStatusCode.NotFound, Severity.Minor);
                }
                else if (errorCode == ErrorResourceCode.ErrorLearningPathNotFound && isLearningPath)
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorLearningPathNotFound, contentId), ErrorResourceCode.ErrorLearningPathNotFound, HttpStatusCode.NotFound, Severity.Minor);
                }
                else if (errorCode == ErrorResourceCode.ErrorLearningPathNotFound)
                {
                    throw new SangamException(string.Format(ErrorResource.ErrorCourseNotFound, contentId), ErrorResourceCode.ErrorCourseNotFound, HttpStatusCode.NotFound, Severity.Minor);
                }
                else
                {
                    throw new SangamException(ErrorResource.ErrorDeleteProgressGeneric, ErrorResourceCode.ErrorDeleteProgressGeneric, HttpStatusCode.InternalServerError, Severity.Significant);
                }
            }
        }
    }
}