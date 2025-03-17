// ***********************************************************************
// <copyright file="CommonTaskHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.IO;
    using System.IO.Compression;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// CommonTaskInternal class
    /// </summary>
    public class CommonTaskHelper
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        public CommonTaskHelper(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
        }

        #region Public

        /// <summary>
        /// Log the operation in Audit Log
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
        public void LogOperationInAuditLog(int userId, int orgId, string actionType, string firstParamName, string firstParamValue, string secondParamName = "", string secondParamValue = "", int offerId = 0, int courseId = 0)
        {
            var auditLog = this.GetAuditLogObject(userId, orgId, actionType, firstParamName, firstParamValue, secondParamName, secondParamValue, offerId, courseId);
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
        }

        /// <summary>
        /// Given a list of source filepaths, creates a zip of the given files at the specified destination path
        /// </summary>
        /// <param name="zipFilename">Name of the zip file to be created</param>
        /// <param name="zipDestinationPath">Path where zip is to be created</param>
        /// <param name="sourceFilepaths">Paths of all the files to be zipped</param>
        /// <returns>Path of the created zip</returns>
        public virtual async Task<string> ZipFilesAsync(string zipFilename, string zipDestinationPath, List<string> sourceFilepaths)
        {
            if (string.IsNullOrWhiteSpace(zipDestinationPath))
            {
                throw new HttpException(HttpStatusCode.BadRequest, "InvalidParams", "One or more parameters are invalid");
            }

            string zipFilepath = Path.Combine(zipDestinationPath, zipFilename);

            using (ZipArchive archive = ZipFile.Open(zipFilepath, ZipArchiveMode.Create))
            {
                foreach (string sourceFilepath in sourceFilepaths)
                {
                    using (FileStream sourceFilestream = File.Open(sourceFilepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        ZipArchiveEntry archiveEntry = archive.CreateEntry(Path.GetFileName(sourceFilepath), CompressionLevel.Optimal);
                        using (Stream outputStream = archiveEntry.Open())
                        {
                            await sourceFilestream.CopyToAsync(outputStream);
                        }
                    }
                }

                archive.Dispose();
            }

            return zipFilepath;
        }
        #endregion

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
        [ExcludeFromCodeCoverage]
        private AuditLog GetAuditLogObject(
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