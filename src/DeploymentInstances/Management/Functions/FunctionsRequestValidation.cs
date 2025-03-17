// ***********************************************************************
// <copyright file="FunctionsRequestValidation.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Monitoring.Functions
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Management;
    using Management.Error;
    using Management.Helpers;
    using Management.Logging;
    using Management.Models.Deployment;
    using Management.Models.Error;
    using Management.RequestValidation;
    using Management.RequestValidation.FunctionsRequestValidation;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Azure.WebJobs.Extensions.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class FunctionsRequestValidation
    /// </summary>
    public static class FunctionsRequestValidation
    {
        /// <summary>
        /// Run method
        /// </summary>
        /// <param name="request">HTTP Request</param>
        /// <param name="websiteName">Website name</param>
        /// <param name="outputQueueMessages">Output queue messages</param>
        /// <param name="deploymentInformation">Deployment Information table</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>Action Result</returns>
        [FunctionName("LogsRequestValidation")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v1/logs/{websiteName}")] HttpRequest request,
            string websiteName,
            [Queue(Constants.LogsQueueName)] ICollector<string> outputQueueMessages,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformation,
            ILogger logger)
        {
            try
            {
                // Check for a token in the headers
                string token = RequestValidationHelper.GetToken(request.Headers);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return new UnauthorizedResult();
                }

                // Get deployment information from data source
                if (string.IsNullOrWhiteSpace(websiteName))
                {
                    logger.LogError(ErrorResources.WebsiteNameMissing);
                    return new BadRequestObjectResult(new Error(ErrorCode.WebsiteNameMissing, ErrorResources.WebsiteNameMissing));
                }

                Deployment deploymentEntry = await DeploymentHelper.GetDeploymentBasedOnWebsiteNameAsync(websiteName, deploymentInformation);

                if (deploymentEntry == null)
                {
                    logger.LogDeploymentInformationMissingError(websiteName);
                    return new BadRequestObjectResult(new Error(ErrorCode.DeploymentInformationMissing, ErrorResources.DeploymentInformationMissing));
                }

                // Validate token based on the tenantId and objectId retrieved above
                IFunctionsRequestValidator logsRequestValidation = new FunctionsRequestValidator();
                bool isTokenValid = await logsRequestValidation.IsTokenValid(token, deploymentEntry.TenantId, deploymentEntry.ObjectId);

                if (!isTokenValid)
                {
                    logger.LogUnauthorizedMSITokenError(websiteName);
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
                else
                {
                    outputQueueMessages.Add(JsonConvert.SerializeObject(new DeploymentLogsQueueMessage()
                    {
                        WebsiteName = websiteName,
                        DeploymentLogs = JsonConvert.DeserializeObject<DeploymentLogs>(body)
                    }));
                    return new OkResult();
                }                
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ErrorResources.InvalidRequestBody);

                // Not expecting client to handle any exceptions while logging exceptions itself. So returning Accepted Result.
                return new OkResult();
            }
        }
    }
}
