//-------------------------------------------------------------------------------------
// <copyright file="CourseCertificateGenerationAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Course certificate generation processor.
    /// </summary>
    /// <seealso cref="CourseCertificateGenerationAsyncProcessor" />
    public class CourseCertificateGenerationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<CourseCertificateGenerationAsyncProcessor> logger;

        /// <summary>
        /// Instance of ICertificateServiceInternal to access certificate service.
        /// </summary>
        private readonly ICertificateServiceInternal certificateService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseCertificateGenerationAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="certificateService">Instance of ICertificateServiceInternal </param>
        [ExcludeFromCodeCoverage]
        public CourseCertificateGenerationAsyncProcessor(ILogger<CourseCertificateGenerationAsyncProcessor> logger, ICertificateServiceInternal certificateService)
        {
            this.logger = logger;
            this.certificateService = certificateService;
        }

        /// <summary>
        /// execute the task defined as per message.
        /// </summary>
        /// <param name="message">Queue message object</param>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                CourseCertificateGenerationMessage messageContent = JsonConvert.DeserializeObject<CourseCertificateGenerationMessage>(message.Content);
                await certificateService.GenerateCourseCertificateAsync(
                    messageContent.UserContact,
                    messageContent.CourseId,
                    messageContent.CertificateEligibilityCriteria,
                    new LearnerCourseCertificateProgress()
                    {
                        AverageExamScore = messageContent.AverageExamScore,
                        MaximumExamScore = messageContent.MaximumExamScore,
                        ChangeDatetime = messageContent.CertificateDateTime,
                        CurrentCertificateUrl = messageContent.CurrentCertificateUrl
                    });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CourseCertificateGeneration));
                throw;
            }
        }
    }
}
