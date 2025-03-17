// <copyright file="CertificateMessagesFix.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.DAL.Queues;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using Microsoft.Learning.Mlx.Models;
using Microsoft.Learning.Mlx.SAL.Interfaces;
using Newtonsoft.Json;
using TaskAutomationFunction.Models;

namespace TaskAutomationFunction.Functions
{
    /// <summary>
    /// Timer triggered function for fixing certificate messages
    /// </summary>
    public class CertificateMessagesFix
    {
        /// <summary>
        /// Queue name for certificate messages fix
        /// </summary>
        private const string CertificateMessagesFixQueueName = "certimessagesfix";

        /// <summary>
        /// Instance of QueueServiceProvider.
        /// </summary>
        private readonly QueueServiceProvider queueServiceProvider;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of IUserProgressService
        /// </summary>
        private readonly IUserProgressService userProgressService;

        /// <summary>
        /// Instance of ILearningPathLearnerServiceInternal
        /// </summary>
        private readonly ILearningPathLearnerServiceInternal learningPathLearnerServiceInternal;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateMessagesFix"/> class.
        /// </summary>
        public CertificateMessagesFix(QueueServiceProvider queueServiceProvider, IDataAccessFactory dataAccessFactory, IUserProgressService userProgressService, ILearningPathLearnerServiceInternal learningPathLearnerServiceInternal)
        {
            this.queueServiceProvider = queueServiceProvider;
            this.dataAccessFactory = dataAccessFactory;
            this.userProgressService = userProgressService;
            this.learningPathLearnerServiceInternal = learningPathLearnerServiceInternal;
        }

        /// <summary>
        /// Requeues unprocessed or failed certificate generation messages back to Azure Queue
        /// </summary>
        /// <param name="queueMessage">Azure queue message</param>
        /// <param name="log">Logger</param>
        [FunctionName("CertificateMessagesFix")]
        public async Task RunAsync([QueueTrigger(CertificateMessagesFixQueueName, Connection = "MlxStorageConnectionString")] string queueMessage, ILogger log)
        {
            log.LogInformation("Starting Certificate Messages Fix.....");

            var certificatesFixQueueMessage = JsonConvert.DeserializeObject<CertificatesFixQueueMessage>(queueMessage);
            log.LogInformation($"Limit for processing course certificates: {certificatesFixQueueMessage.CourseCertificatesLimit}");
            log.LogInformation($"Limit for processing learning path certificates: {certificatesFixQueueMessage.LearningPathCertificatesLimit}");

            string certificateQueueName = Constants.CertificateGenerationQueue;

            if (certificatesFixQueueMessage.ClearQueue)
            {
                log.LogInformation("Clearing all messages from Certificate Queue.");
                IQueue queueService = queueServiceProvider.GetQueueService();
                await queueService.ClearQueueAsync(certificateQueueName);

                log.LogInformation("Changing status of all certificates in queue back to REGENERATE.");
                await dataAccessFactory.GetLearnerCourseActivityInstance().MarkAllCertificatesInQueueBackToRegenerateAsync();
                await dataAccessFactory.GetLearningPathUserInstance().MarkAllCertificatesInQueueBackToRegenerateAsync();
            }

            log.LogInformation("Fetching all course and learningPath certificates to process.");
            var courseCertificatesToProcess = await dataAccessFactory.GetLearnerCourseActivityInstance().GetAllCertificatesToProcessAsync(certificatesFixQueueMessage.CourseCertificatesLimit);
            var learningPathCertificatesToProcess = await dataAccessFactory.GetLearningPathUserInstance().GetAllCertificatesToProcessAsync(certificatesFixQueueMessage.LearningPathCertificatesLimit);

            log.LogInformation($"Got {courseCertificatesToProcess.Count} course certificates for reprocessing.");
            log.LogInformation($"Got {learningPathCertificatesToProcess.Count} learningPath certificates for reprocessing.");

            var languageCode = string.Empty;

            log.LogInformation($"starting enqueuing course certificates....");
            foreach (CourseUsers courseUser in courseCertificatesToProcess)
            {
                var mlxUser = new MlxUser()
                {
                    Id = courseUser.MLXUser.UserID,
                    EmailAddress = courseUser.MLXUser.EmailAddress
                };

                var processLearningPaths = false;

                // After enqueuing certificate to the queue, it will also update certificate status to provide resumability of this fix
                await userProgressService.EnsureCompletionAndGetCertificateIfApplicableAsync(mlxUser, courseUser.CourseId, languageCode, processLearningPaths);
            }

            log.LogInformation("Done enqueueing course certificates.");

            log.LogInformation($"starting enqueuing learningPath certificates....");
            foreach (LearningPathUserActivity lpua in learningPathCertificatesToProcess)
            {
                // After enqueuing certificate to the queue, it will also update certificate status to provide resumability of this fix
                await learningPathLearnerServiceInternal.EnsureAndGetCertificateIfApplicableAsync(lpua.MLXUser.UserID, lpua.MLXUser.EmailAddress, lpua.LearningPathID, languageCode);
            }

            log.LogInformation("Done enqueueing learningPath certificates.");
            log.LogInformation("Successfully Completed Certificate Message fix by requeuing unprocessed messages.");
        }
    }
}
