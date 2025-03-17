// ***********************************************************************
// <copyright file="Program.cs" company="Microsoft Corporation">
//     (c) © 2012 Microsoft. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace DeploymentHealthCheckJob
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Net;
    using System.Threading.Tasks;
    using DeploymentHealthCheckJob.Models;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Blob;
    using Newtonsoft.Json;
    using SendGrid;
    using SendGrid.Helpers.Mail;

    /// <summary>
    /// Main class Program
    /// </summary>
    public class Program
    {
        /// <summary>
        /// Container name
        /// </summary>
        private static readonly string ContainerName = "healthcheck";

        /// <summary>
        /// File name of blob
        /// </summary>
        private static readonly string BlobFile = "SangamDeploymentsV2.csv";
        
        /// <summary>
        /// Health API 
        /// </summary>
        private static readonly string HealthAPI = "/api/health/gethealth";

        /// <summary>
        /// Main method
        /// </summary>
        /// <param name="args">args for main method</param>
        public static void Main(string[] args)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string deploymentsFilePath = DownloadFile();
            List<Deployment> deployments = GetDeployments(deploymentsFilePath);
            List<DeploymentHealth> deploymentsHealth = GetDeploymentHealth(deployments);
            ProcessEmail(ComposeMailBody(deploymentsHealth)).Wait();
        }

        /// <summary>
        /// Helper method for composing mail from deploymentsHealth
        /// </summary>
        /// <param name="deploymentsHealth">Object with response of deployment health</param>
        /// <returns>mail body</returns>
        public static string ComposeMailBody(List<DeploymentHealth> deploymentsHealth)
        {
            string htmlContent = "<table border='1'>" +
                "<tr>" +
                    "<th style='width:5%;'>No.</th>" +
                    "<th style='width:10%;'>Deployment State</th>" +
                    "<th style='width:10%;'>Deployment Name</th>" +
                    "<th style='width:15%;'>Deployment URL</th>" +
                    "<th style='width:8%;'>Database Health</th>" +
                    "<th style='width:8%;'>Storage Health</th>" +
                    "<th style='width:9%;'>Home Page Health</th>" +
                    "<th style='width:12%;'>Version</th>" +
                    "<th style='width:8%;'>App Store Listing</th>" +
                    "<th style='width:15%;'>Consolidated Error</th>" +
                "</tr>";
            int counter = 0;
            foreach (DeploymentHealth deploymentHealth in deploymentsHealth)
            {
                htmlContent +=
                    "<tr>" +
                        "<td style='width:5%;'>" + (++counter).ToString() + "</td>" +
                        "<td style='width:10%;'>" + deploymentHealth.DeploymentState + "</td>" +
                        "<td style='width:10%;'>" + deploymentHealth.DeploymentName + "</td>" +
                        "<td style='width:15%;'>" + deploymentHealth.DeploymentURL + "</td>" +
                        "<td style='width:8%;'>" + deploymentHealth.DatabaseHealth + "</td>" +
                        "<td style='width:8%;'>" + deploymentHealth.AzureStorageHealth + "</td>" +
                        "<td style='width:9%;'>" + deploymentHealth.HomePageHealth + "</td>" +
                        "<td style='width:12%;'>" + deploymentHealth.Version + "</br>" + deploymentHealth.AppVersion + "</br>" + deploymentHealth.DatabaseVersion + "</td>" +
                        "<td style='width:8%;'>" + deploymentHealth.AppStoreListing + "</td>" +
                        "<td style='width:15%;'>" + deploymentHealth.ConsolidatedError + "</td>" +
                    "</tr>";
            }

            htmlContent += "</table>";

            return htmlContent;
        }

        /// <summary>
        /// Process daily health report email
        /// </summary>
        /// <param name="mailBody">Email body</param>
        /// <returns>Sends email and returns an await</returns>
        public static async Task ProcessEmail(string mailBody)
        {
            var apiKey = ConfigurationManager.AppSettings["SendGridAPIKey"];
            var client = new SendGridClient(apiKey);
            var msg = new SendGridMessage()
            {
                From = new EmailAddress("sangamhealthadmin@microsoft.com", "Sangam Health Admin (Daily Reminder)"),
                Subject = "Sangam deployments health report",
                PlainTextContent = "Sangam deployments health",
                HtmlContent = mailBody
            };
            msg.AddTo(new EmailAddress("skillzen-client@microsoft.com", "Sangam Dev Team"));
            msg.AddTo(new EmailAddress("aramamu@microsoft.com", "Arun Ramamurthi"));
            msg.AddTo(new EmailAddress("machakr@microsoft.com", "Mayukh Chakraborty"));
            //// msg.AddTo(new EmailAddress("adiagar@microsoft.com", "Aditya Agarwal"));
            var response = await client.SendEmailAsync(msg);
        }

        /// <summary>
        /// Gets the deployment health of configured deployments
        /// </summary>
        /// <param name="deployments">URL of all deployments</param>
        /// <returns>List of health of deployments</returns>
        public static List<DeploymentHealth> GetDeploymentHealth(List<Deployment> deployments)
        {
            List<DeploymentHealth> deploymentsHealth = new List<DeploymentHealth>();
            foreach (Deployment deployment in deployments)
            {
                DeploymentHealth deploymentHealth = null;
                if (deployment.Status == 1)
                {
                    try
                    {
                        var request = WebRequest.Create(string.Concat(deployment.URL, HealthAPI));
                        WebResponse response = request.GetResponse();

                        var responseReader = new StreamReader(response.GetResponseStream());
                        var responseData = responseReader.ReadToEnd();
                        deploymentHealth = JsonConvert.DeserializeObject<DeploymentHealth>(responseData);
                        deploymentHealth.DeploymentName = deployment.Name;
                        deploymentHealth.DeploymentURL = deployment.URL;
                        deploymentHealth.DeploymentState = deployment.State;
                        deploymentHealth.AppStoreListing = GetPlayStoreListingStatus(deployment.PlayStoreUrl);
                    }
                    catch (Exception e)
                    {
                        deploymentHealth = new DeploymentHealth()
                        {
                            AzureStorageHealth = "Not Ok",
                            DatabaseHealth = "Not Ok",
                            HomePageHealth = "Not Ok",
                            ConsolidatedError = e.ToString(),
                            DeploymentName = deployment.Name,
                            DeploymentURL = deployment.URL,
                            DeploymentState = deployment.State,
                            AppStoreListing = GetPlayStoreListingStatus(deployment.PlayStoreUrl)
                    };   
                    }
                    finally
                    {
                        deploymentsHealth.Add(deploymentHealth);
                    }
                }
                else
                {
                    deploymentHealth = new DeploymentHealth();
                    deploymentHealth.AzureStorageHealth = "NA";
                    deploymentHealth.DatabaseHealth = "NA";
                    deploymentHealth.HomePageHealth = "NA";
                    deploymentHealth.ConsolidatedError = "NA";
                    deploymentHealth.DeploymentName = deployment.Name;
                    deploymentHealth.DeploymentURL = deployment.URL;
                    deploymentHealth.DeploymentState = deployment.State;
                    deploymentHealth.AppStoreListing = GetPlayStoreListingStatus(deployment.PlayStoreUrl);

                    deploymentsHealth.Add(deploymentHealth);
                }
            }

            return deploymentsHealth;
        }

        /// <summary>
        /// Check the HTTP Status code for an URL
        /// </summary>
        /// <param name="url">URL for testing</param>
        /// <returns>HTTP Status for the URL</returns>
        private static HttpStatusCode GetResponseStatusCode(string url)
        {
            HttpStatusCode statusCode = HttpStatusCode.NotFound;
            try
            {
                var request = WebRequest.Create(url);
                HttpWebResponse webresponse = (HttpWebResponse)request.GetResponse();
                statusCode = webresponse.StatusCode;
            }
            catch (Exception)
            {
                statusCode = HttpStatusCode.NotFound;
            }

            return statusCode;
        }
        
        /// <summary>
        /// Check whether the APp is listed on PlayStore or not
        /// </summary>
        /// <param name="url">PlayStore URL of the APP</param>
        /// <returns>PlayStore status of the App</returns>
        private static string GetPlayStoreListingStatus(string url)
        {
            string status = "NA";
            if (!string.IsNullOrEmpty(url) && !url.Equals("NA"))
            {
                HttpStatusCode statusCode = GetResponseStatusCode(url);
                status = (HttpStatusCode.OK == statusCode) ? "OK" : "NOT_OK";
            }

            return status;
        }
        
        /// <summary>
        /// Fetch CSV URL from storage
        /// </summary>
        /// <returns>CSV URL from azure storage</returns>
        private static string DownloadFile()
        {
            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(ConfigurationManager.AppSettings["MlxStorageConnectionString"]);
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();
            CloudBlobContainer container = blobClient.GetContainerReference(ContainerName);
            CloudBlockBlob blob = container.GetBlockBlobReference(BlobFile);

            return blob.Uri.ToString();
        }

        /// <summary>
        /// Gets all deployments
        /// </summary>
        /// <param name="csvURL">URL of the CSV file</param>
        /// <returns>List of Deployment</returns>
        private static List<Deployment> GetDeployments(string csvURL)
        {
            List<Deployment> deployments = new List<Deployment>();
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(csvURL);
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                StreamReader reader = new StreamReader(response.GetResponseStream());
                //// Skip the header line
                reader.ReadLine();
                while (!reader.EndOfStream)
                {
                    string[] fields = reader.ReadLine().Split(',');
                    Deployment deployment = new Deployment()
                    {
                        Name = fields[0],
                        URL = fields[1],
                        Status = int.Parse(fields[2]),
                        State = fields[3],
                        PlayStoreUrl = fields[4]
                    };
                    deployments.Add(deployment);
                }
            }

            return deployments;
        }
    }
}