// ***********************************************************************
// <copyright file="NotificationRequestValidation.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using Management.Error;
    using Management.Logging;
    using Management.Models.Error;
    using Management.Models.Notifications;
    using Management.Notifications;
    using Management.RequestValidation;
    using Management.RequestValidation.NotificationsRequestValidation;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Azure.WebJobs.Extensions.Http;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Constants = Management.Constants;

    /// <summary>
    /// Class NotificationsRequestValidation
    /// </summary>
    public static class NotificationRequestValidation
    {
        /// <summary>
        /// Validate notifications request for Managed Applications
        /// </summary>
        /// <param name="request">HTTP Request</param>
        /// <param name="notificationType">Notification type</param>
        /// <param name="notificationsQueueMessages">Notifications Queue Messages</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>Action Result</returns>
        [FunctionName("NotificationRequestValidation")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v1/notifications/{notificationType}")] HttpRequest request,
            string notificationType,
            [Queue(Constants.NotificationsQueueName)] ICollector<string> notificationsQueueMessages,
            ILogger logger)
        {
            try
            {
                INotificationsRequestValidator notificationsRequestValidator = new NotificationsRequestValidator();

                // Get deployment information from data source
                string signature = RequestValidationHelper.GetQueryParameter(request.Query, Constants.NotificationsSignatureKey);
                if (string.IsNullOrWhiteSpace(signature) || !notificationsRequestValidator.IsSignatureValid(signature))
                {
                    return new UnauthorizedResult();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ErrorResources.UnauthorizedRequest);
                return new UnauthorizedResult();
            }

            try
            {
                StreamReader streamReader = new StreamReader(request.Body);
                string body = await streamReader.ReadToEndAsync();

                if (string.IsNullOrWhiteSpace(body))
                {
                    return new BadRequestObjectResult(new Error(ErrorCode.EmptyRequestBody, ErrorResources.InvalidRequestBody));
                }
                else if (string.IsNullOrWhiteSpace(notificationType) ||
                    (!notificationType.Equals(Constants.SubscriptionNotificationName, StringComparison.InvariantCultureIgnoreCase) &&
                    !notificationType.Equals(Constants.ResourceNotificationName, StringComparison.InvariantCultureIgnoreCase)))
                {
                    logger.LogRequestError(notificationType, LogHelper.ScrubLog(body), ErrorResources.InvalidNotificationType, ErrorCode.InvalidNotificationType);
                    return new BadRequestObjectResult(new Error(ErrorCode.InvalidNotificationType, ErrorResources.InvalidNotificationType));
                }
                else
                {
                    Notification notification = new Notification()
                    {
                        Type = notificationType.Equals(Constants.SubscriptionNotificationName, StringComparison.InvariantCultureIgnoreCase) ? NotificationType.Subscription : NotificationType.Resource,
                        Body = body
                    };

                    notificationsQueueMessages.Add(JsonConvert.SerializeObject(notification));
                    return new OkResult();
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ErrorResources.InvalidNotification);
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
