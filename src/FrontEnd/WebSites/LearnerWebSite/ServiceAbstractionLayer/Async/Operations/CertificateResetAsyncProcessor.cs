//-------------------------------------------------------------------------------------
// <copyright file="CertificateResetAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Reset Certificate status bit Async operation processor.
    /// </summary>
    /// <seealso cref="CertificateResetAsyncProcessor" />
    public class CertificateResetAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CertificateResetAsyncProcessor> logger;

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateResetAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of dataAccessFactory </param>
        public CertificateResetAsyncProcessor(ILogger<CertificateResetAsyncProcessor> logger, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <inheritdoc/>
        public override Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                ILearnerCourseActivity lcaDAO = dataAccessFactory.GetLearnerCourseActivityInstance(DbCommandTimeOut);
                lcaDAO.MarkLearnerCertificatesDirty();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.AllLearnerCertificateReset));
                throw;
            }

            return Task.CompletedTask;
        }
    }
}