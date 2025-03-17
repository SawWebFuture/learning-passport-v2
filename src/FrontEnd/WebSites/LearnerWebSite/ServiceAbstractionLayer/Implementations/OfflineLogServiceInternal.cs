// ***********************************************************************
// <copyright file="OfflineLogServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.Build.Framework;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class OfflineLogServiceInternal
    /// </summary>
    public class OfflineLogServiceInternal : IOfflineLogServiceInternal
    {
        /// <summary>
        /// Instance of Ilogger
        /// </summary>
        private ILogger<OfflineLogServiceInternal> logger;

        /// <summary>
        /// Instance of CommonTaskHelper
        /// </summary>
        private CommonTaskHelper commonTaskHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfflineLogServiceInternal" /> class.
        /// </summary>
        /// <param name="logger">Instance of Ilogger</param>
        /// <param name="commonTaskHelper">CommonTaskHelper.</param>
        public OfflineLogServiceInternal(ILogger<OfflineLogServiceInternal> logger, CommonTaskHelper commonTaskHelper) 
        {
            this.logger = logger;
            this.commonTaskHelper = commonTaskHelper;
        }

        /// <inheritdoc/>
        public async Task<string> GenerateLogsZipAsync()
        {
            try
            {
                logger.LogDebug("Generating logs zip file...");
             
                string tempZipDestinationFilepath = Path.GetTempPath();
                string tempZipFilename = string.Format(Constants.OfflineLogsZipFilenameFormat, CommonHelper.GenerateRandomString());
                List<string> logfilesPaths = Directory.GetFiles(Constants.OfflineLogFilesLocation).ToList();

                // Zip log files and store in temp location
                string tempZipFilepath = await commonTaskHelper.ZipFilesAsync(tempZipFilename, tempZipDestinationFilepath, logfilesPaths);

                logger.LogDebug($"Created logs zip file - {tempZipFilepath}");

                return tempZipFilepath;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.GenerateOfflineLogsZip));
                throw new HttpException(
                                    httpStatus: HttpStatusCode.InternalServerError,
                                    code: ErrorCode.InternalServerError.ToString(),
                                    message: ErrorResource.ErrorGenerateOfflineLogsZip,
                                    innerException: ex);
            }
        }
    }
}
