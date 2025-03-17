//-------------------------------------------------------------------------------------
// <copyright file="LearningPathCertificateGenerationAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Learning path certificate generation processor.
    /// </summary>
    /// <seealso cref="LearningPathCertificateGenerationAsyncProcessor" />
    public class LearningPathCertificateGenerationAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<LearningPathCertificateGenerationAsyncProcessor> logger;

        /// <summary>
        /// Instance of ICertificateServiceInternal to access certificate service.
        /// </summary>
        private readonly ICertificateServiceInternal certificateService;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathCertificateGenerationAsyncProcessor" /> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="certificateService">Instance of ICertificateServiceInternal </param>
        public LearningPathCertificateGenerationAsyncProcessor(ILogger<LearningPathCertificateGenerationAsyncProcessor> logger, ICertificateServiceInternal certificateService)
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
                LearningPathCertificateGenerationMessage messageContent = JsonConvert.DeserializeObject<LearningPathCertificateGenerationMessage>(message.Content);
                await certificateService.GenerateLearningPathCertificateAsync(
                    messageContent.UserContact,
                    messageContent.LearningPathId,
                    new LearningPathUserCertificate()
                    {
                        ChangeDatetime = messageContent.CertificateDateTime,
                        CertificateUrl = messageContent.CurrentCertificateUrl
                    }, messageContent.CurrentLanguageCode);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.LearningPathCertificateGeneration));
                throw;
            }
        }
    }
}
