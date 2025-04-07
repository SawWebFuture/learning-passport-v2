// ***********************************************************************
// <copyright file="DeploymentKeysCreation.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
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
    using Management.Models.Telemetry;
    using Management.RequestValidation;
    using Management.RequestValidation.FunctionsRequestValidation;
    using Management.Storage.Contracts;
    using Microsoft.ApplicationInsights;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Azure.WebJobs.Extensions.Http;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class DeploymentKeysCreation
    /// </summary>
    public static class DeploymentKeysCreation
    {
        /// <summary>
        /// Gets or sets the Telemetry Client
        /// </summary>
        private static readonly TelemetryClient TelemetryClient = new TelemetryClient(new TelemetryConfiguration(Environment.GetEnvironmentVariable(Constants.ApplicationInsightsSettingName)));

        /// <summary>
        /// Create deployment keys
        /// </summary>
        /// <param name="request">HTTP Request</param>
        /// <param name="deploymentInformation">Deployment information storage table object</param>
        /// <param name="logger">Logger instance</param>
        /// <returns>Action Result</returns>
        [FunctionName("DeploymentKeysCreation")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v1/diagnostics")] HttpRequest request,
            [Table(Constants.DeploymentInformationTableName)] CloudTable deploymentInformation,
            ILogger logger)
        {
            CustomerDetails customerDetails = null;
            try
            {
                using (var content = new StreamReader(request.Body).ReadToEndAsync())
                {
                    customerDetails = JsonConvert.DeserializeObject<CustomerDetails>(content.Result);
                }

                // Check for a token in the headers
                string token = RequestValidationHelper.GetToken(request.Headers);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return new UnauthorizedResult();
                }

                if (string.IsNullOrWhiteSpace(customerDetails.WebsiteName))
                {
                    logger.LogError(ErrorResources.WebsiteNameMissing);
                    return new BadRequestObjectResult(new Error(ErrorCode.WebsiteNameMissing, ErrorResources.WebsiteNameMissing));
                }

                // Get deployment information from data source
                Deployment latestDeployment = await DeploymentHelper.GetDeploymentBasedOnWebsiteNameAsync(customerDetails.WebsiteName, deploymentInformation);

                if (latestDeployment == null)
                {
                    logger.LogDeploymentInformationMissingError(LogHelper.ScrubLog(customerDetails.WebsiteName));
                    return new BadRequestObjectResult(new Error(ErrorCode.DeploymentInformationMissing, ErrorResources.DeploymentInformationMissing));
                }

                // Validate token based on the tenantId and objectId retrieved above
                IFunctionsRequestValidator logsRequestValidation = new FunctionsRequestValidator();
                bool isTokenValid = await logsRequestValidation.IsTokenValid(token, latestDeployment.TenantId, latestDeployment.ObjectId);

                if (!isTokenValid)
                {
                    logger.LogUnauthorizedMSITokenError(LogHelper.ScrubLog(customerDetails.WebsiteName));
                    return new UnauthorizedResult();
                }

                // [TODO] : move to DI.
                IStorageTable storageInstance = new StorageTable(Environment.GetEnvironmentVariable(Constants.TelemetryStoreConnectionString));
                CustomerEntity customerInformation = null;
                if (await storageInstance.ElementExistsAsync(Constants.CustomerDataFieldName, customerDetails.WebsiteName, Constants.CustomerDetailsTable))
                {
                    customerInformation = await DiagnosticsHelper.UpdateCustomerTokensAsync(customerDetails.WebsiteName, storageInstance);
                }
                else
                {
                    customerInformation = await DiagnosticsHelper.CreateCustomerTokensAsync(customerDetails.WebsiteName, customerDetails.SubscriptionId, storageInstance);
                }

                return new JsonResult(new CustomerTokens()
                {
                    CustomerGUID = customerInformation.CustomerId,
                    TelemetryToken = customerInformation.TelemetrySAS,
                    DiagnosticsToken = customerInformation.ErrorSAS
                });
            }
            catch (Exception ex)
            {
                TelemetryClient.TrackDeploymentKeyCreationError(ex);
                return new StatusCodeResult(500);
            }
        }
    }
}
