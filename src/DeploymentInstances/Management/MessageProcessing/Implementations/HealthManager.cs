// ***********************************************************************
// <copyright file="HealthManager.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MessageProcessing.Implementations
{
    using System;
    using System.Globalization;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;
    using Management.Health;
    using Management.Helpers;
    using Management.Logging;
    using Management.MessageProcessing.Contracts;
    using Management.Models.Deployment;
    using Microsoft.ApplicationInsights;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage.Table;
    using Newtonsoft.Json;

    /// <summary>
    /// Class DeploymentManager
    /// </summary>
    public class HealthManager : IHealthManager
    {
        /// <summary>
        /// Gets or sets the logger
        /// </summary>
        private ILogger logger;

        /// <summary>
        /// Gets or sets the telemetry client
        /// </summary>
        private TelemetryClient telemetryClient;

        /// <summary>
        /// Gets or sets the health information storage table
        /// </summary>
        private CloudTable healthInformationTable;

        /// <summary>
        /// Gets or sets the deployment information storage table
        /// </summary>
        private CloudTable deploymentInformationTable;

        #region Public methods

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthManager" /> class
        /// </summary>
        /// <param name="loggerInstance">Logger instance</param>
        /// <param name="telemetryClient">Telemetry client instance</param>
        /// <param name="healthInformationTable">Health information table</param>
        /// <param name="deploymentInformationTable">Deployment information table</param>
        public HealthManager(
            ILogger loggerInstance,
            TelemetryClient telemetryClient,
            CloudTable healthInformationTable,
            CloudTable deploymentInformationTable)
        {
            this.logger = loggerInstance;
            this.telemetryClient = telemetryClient;
            this.healthInformationTable = healthInformationTable;
            this.deploymentInformationTable = deploymentInformationTable;
        }

        /// <summary>
        /// Insert health record
        /// </summary>
        /// <param name="healthStatus">Health status</param>
        /// <param name="websiteName">Website name</param>
        /// <returns>Task for recording health information</returns>
        public async Task InsertHealthRecord(DeploymentHealth healthStatus, string websiteName)
        {
            DeploymentHealthEntry healthStatusEntry = new DeploymentHealthEntry
            {
                WebsiteName = websiteName,
                OverAllStatus = HealthStatus.Red.ToString()
            };

            try
            {
                if (healthStatus != null)
                {
                    healthStatusEntry.OverAllStatus = healthStatus.OverAllStatus.ToString();
                    healthStatusEntry.Database = healthStatus.Details.Database.ToString();
                    healthStatusEntry.Blob = healthStatus.Details.Blob.ToString();
                    healthStatusEntry.Cache = healthStatus.Details.Cache.ToString();
                    healthStatusEntry.LocalStorage = healthStatus.Details.LocalStorage.ToString();
                    healthStatusEntry.LandingPage = healthStatus.Details.LandingPage.ToString();
                    healthStatusEntry.VideoCertificate = JsonConvert.SerializeObject(healthStatus.Details.Certificate);

                    DeploymentHealthSummary healthSummary = GetHealthStatusSummary(healthStatus);
                    IManagedApplicationsManager managedApplicationsManager = new ManagedApplicationsManager(this.logger, this.telemetryClient, this.deploymentInformationTable);
                    await managedApplicationsManager.UpdateDeploymentHealthStatus(websiteName, healthSummary);
                }

                healthStatusEntry.PartitionKey = CryptoHelper.CalculateRowKey(healthStatusEntry.WebsiteName);
                healthStatusEntry.RowKey = CryptoHelper.CalculateRowKey(string.Concat(healthStatusEntry.WebsiteName, DateTime.Now.ToString()));
                TableOperation insertOperation = TableOperation.InsertOrReplace(healthStatusEntry);
                await this.healthInformationTable.ExecuteAsync(insertOperation);
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackHealthStatusInsertionException(healthStatusEntry.WebsiteName, ex);
            }
        }

        /// <summary>
        /// Get health status of a website
        /// </summary>
        /// <param name="websiteName">Website name</param>
        /// <returns>Health Information</returns>
        public DeploymentHealth GetHealthStatus(string websiteName)
        {
            DeploymentHealth healthStatus = null;
            Stream responseStream = null;
            try
            {
                string healthApiEndpoint = string.Format(CultureInfo.InvariantCulture, Constants.HealthApiEndpoint, websiteName);
                WebRequest healthApiRequest = WebRequest.Create(healthApiEndpoint);
                healthApiRequest.Method = "GET";
                healthApiRequest.ContentType = Constants.JSONContentTypeHeadervalue;

                WebResponse response = healthApiRequest.GetResponse();
                if (((HttpWebResponse)response).StatusCode == HttpStatusCode.OK)
                {
                    responseStream = response.GetResponseStream();
                    using (StreamReader streamReader = new StreamReader(responseStream))
                    {
                        string body = streamReader.ReadToEnd();

                        if (string.IsNullOrWhiteSpace(body))
                        {
                            this.logger.LogHealthStatusRetrievalFailure(websiteName, ((HttpWebResponse)response).StatusCode);
                        }
                        else
                        {
                            healthStatus = JsonConvert.DeserializeObject<DeploymentHealth>(body);
                        }
                    }
                }
                else
                {
                    this.logger.LogHealthStatusRetrievalFailure(websiteName, ((HttpWebResponse)response).StatusCode);
                }
            }
            catch (Exception ex)
            {
                this.telemetryClient.TrackHealthStatusRetrievalException(websiteName, ex);
            }
            finally
            {
                responseStream?.Dispose();
            }

            return healthStatus;
        }
        #endregion

        /// <summary>
        /// Get health status summary
        /// </summary>
        /// <param name="healthStatus">Health status</param>
        /// <returns>Health information summary</returns>
        private static DeploymentHealthSummary GetHealthStatusSummary(DeploymentHealth healthStatus)
        {
            DeploymentHealthSummary healthSummary = new DeploymentHealthSummary
            {
                OverAllStatus = healthStatus.OverAllStatus.ToString(),
                DatabaseStatus = healthStatus.Details.Database.Status.ToString(),
                BlobStatus = healthStatus.Details.Blob.Status.ToString(),
                CacheStatus = healthStatus.Details.Cache.Status.ToString(),
                LocalStorageStatus = healthStatus.Details.LocalStorage.Status.ToString(),
                CertificateExpiryDate = healthStatus.Details.Certificate.ExpiryDate,
                LandingPageStatus = healthStatus.Details.LandingPage.Status.ToString()
            };

            return healthSummary;
        }
    }
}
