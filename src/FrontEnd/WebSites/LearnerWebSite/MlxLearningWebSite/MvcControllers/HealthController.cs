// ***********************************************************************
// <copyright file="HealthController.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Timers;

    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.StaticFiles;

    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Storage;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Publisher;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.StAL;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;
    using static Microsoft.Learning.Mlx.FrontEnd.Constants;
    using Timer = System.Timers.Timer;

    /// <summary>
    /// Class HealthController.
    /// </summary>
    /// <seealso cref="BaseController" />
    /// A Rest API controller which calculates 
    /// and returns the health status of deployment.
    [ApiVersion("1.0")]
    public class HealthController : BaseController
    {
        /// <summary>
        /// URL for the logo to be used for health check
        /// </summary>
        private const string HealthCheckLogoUrl = "Content/images/logo.png";

        /// <summary>
        /// Cache key name for learner certificate generation health check
        /// </summary>
        private const string LearnerCertificateKeyName = "LEARNER_CERTGEN";

        /// <summary>
        /// Health check interval time in milliseconds
        /// </summary>
        private const double HealthCheckIntervalInMillis = 60000;

        /// <summary>
        /// Health check interval time for Learner certificate generation in milliseconds
        /// </summary>
        private const double LearnerCertificateHealthCheckIntervalInMillis = 600000;

        /// <summary>
        /// Last access time via different hosts in milliseconds
        /// </summary>
        private static readonly Dictionary<string, double> LastHostAccessTimeInMillis = new Dictionary<string, double>();

        /// <summary>
        /// The interval for the timer after which log level needs to be reset
        /// </summary>
        private static readonly double TimerIntervalMilliseconds = ConfigHelper.HubDevice ? (Constants.OneDaySeconds * 1000) : (Constants.OneHourSeconds * 1000);

        /// <summary>
        /// Timer to reset log level after the interval.
        /// </summary>
        private static Timer timer = new Timer(TimerIntervalMilliseconds);

        /// <summary>
        /// Last computed health data
        /// </summary>
        private static DeploymentHealth deploymentHealth;

        private readonly IDataAccessFactory dataAccessFactory;
        private readonly CloudStorageHelper cloudStorageHelper;
        private readonly ICertificateServiceInternal certificateService;
        private readonly BlobStore blobStore;
        private readonly IConfiguration configuration;
        private readonly IHttpClientFactory httpClientFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="HealthController"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="configuration">App service configuration object.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="cloudStorageHelper">Instance of CloudStorageHelper</param>
        /// <param name="blobStore">Instance of BlobStore.</param>
        /// <param name="certificateService">Certificate service object by DI</param>
        /// <param name="httpClientFactory">IHttpClientFactory injected in ctor.</param>
        public HealthController(
            ILogger<HealthController> logger,
            IConfiguration configuration,
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorageHelper,
            BlobStore blobStore,
            ICertificateServiceInternal certificateService,
            IHttpClientFactory httpClientFactory)
            : base(logger)
        {
            this.configuration = configuration;
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.blobStore = blobStore;
            this.certificateService = certificateService;
            this.httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Compute and get deployment health parameters
        /// </summary>
        /// <returns>Returns deployment health details</returns>
        /// <response code="200">Successful retrieval of deployment health details</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/health")]
        [ProducesResponseType(typeof(DeploymentHealth), StatusCodes.Status200OK)]
        public async Task<IActionResult> HealthCheckAsync()
        {
            string requestHost = new StringBuilder()
                .Append(HttpContext.Request.Scheme)
                .Append(Uri.SchemeDelimiter)
                .Append(HttpContext.Request.Host.Value)
                .ToString();

            var lastAccessTimeInMillis = LastHostAccessTimeInMillis.TryGetValue(requestHost, out double value) ? value : 0;

            if (lastAccessTimeInMillis == 0 ||
                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - lastAccessTimeInMillis > HealthCheckIntervalInMillis)
            {
                deploymentHealth = await this.GetCurrentHealthDataAsync(requestHost);
                LastHostAccessTimeInMillis[requestHost] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }

            return Ok(deploymentHealth);
        }

        /// <summary>
        /// Fetch current logger config.
        /// </summary>
        /// <returns>Current LoggerConfig object.</returns>
        [HttpGet]
        [Route("api/v{version:apiVersion}/health/loggerConfig")]
        [Produces("application/json")]
        public IActionResult GetLoggerConfig()
        {
            if (!IsAuthorized())
            {
                return Unauthorized();
            }

            // Fetch in memory config provider attached as config provider for the logger.
            // See Program.cs of MlxLearningWebSite
            IConfigurationSection logLevel = configuration.GetSection(LoggingConfigurationSectionKey);

            string defaultVal = logLevel.GetValue<string>("Default");
            var response = new LoggerConfig();

            // Based on current log level select appropriate enum value.
            switch (defaultVal)
            {
                case "Verbose": // Used by Serilog in Offline
                case "Trace":
                    response.LogLevel = LogLevel.Trace;
                    break;

                case "Debug":
                    response.LogLevel = LogLevel.Debug;
                    break;

                case "Information":
                    response.LogLevel = LogLevel.Information;
                    break;

                case "Warning":
                    response.LogLevel = LogLevel.Warning;
                    break;

                case "Error":
                    response.LogLevel = LogLevel.Error;
                    break;

                case "Fatal": // Used by Serilog in Offline
                case "Critical":
                    response.LogLevel = LogLevel.Critical;
                    break;

                case "None":
                    response.LogLevel = LogLevel.None;
                    break;
            }

            return Ok(response);
        }

        /// <summary>
        /// Updates logger config.
        /// </summary>
        /// <param name="request">LoggerConfig request object.</param>
        /// <returns>Updated LoggerConfig object.</returns>
        [HttpPost]
        [Route("api/v{version:apiVersion}/health/loggerConfig01")]
        [Consumes("application/json")]
        [Produces("application/json")]
        [IgnoreAntiforgeryToken]
        public IActionResult UpdateLoggerConfig([Required][FromBody] LoggerConfig request)
        {
            if (!IsAuthorized())
            {
                return Unauthorized();
            }

            lock (timer)
            {
                logger.LogWarning("Updating log level to {0} and video trace level to {1}", LoggerHelper.ScrubLog(request.LogLevel.ToString()), request.VideoTraceLevel);

                // Resetting previous active timer
                ResetTimer();

                // Fetch in memory config provider attached as config provider for the logger.
                // See Program.cs of MlxLearningWebSite
                IConfigurationSection logLevel = configuration.GetSection(LoggingConfigurationSectionKey);
                LogLevel requestLogLevel = request.LogLevel;

                if (ConfigHelper.HubDevice)
                {
                    string serilogConvertedLogLevel = LoggerHelper.ConvertToSerilogLogLevel(requestLogLevel);

                    // Updating existing log level config.
                    logLevel["Default"] = serilogConvertedLogLevel;
                    logLevel["Override:Microsoft"] = serilogConvertedLogLevel;
                    logLevel["Override:Microsoft.Learning"] = serilogConvertedLogLevel;
                    logLevel["Override:MlxLearningWebSite"] = serilogConvertedLogLevel;
                }
                else
                {
                    // Updating existing log level config.
                    logLevel["Default"] = requestLogLevel.ToString();
                    logLevel["Microsoft"] = requestLogLevel.ToString();
                }

                // Reload configuration so that the logger can pick up the changes.
                var configurationRoot = (IConfigurationRoot)configuration;
                configurationRoot.Reload();

                // Updating exisitng video trace config
                ConfigHelper.VideoTraceLevel = request.VideoTraceLevel;

                // Update existing verbose logging setting
                ConfigHelper.VerboseAuthenticationLoggingEnabled = request.EnableVerboseAuthenticationLogging;

                // Starting new timer which will reset the log level back to default value.
                RestartTimer();
                logger.LogWarning("Log level updated to {0} and video trace level to {1}", LoggerHelper.ScrubLog(request.LogLevel.ToString()), request.VideoTraceLevel);
            }

            return Ok(request);
        }

        /// <summary>
        /// Compute and get learner certificate generation health parameters
        /// </summary>
        /// <returns>Returns learner certificate generation  health details</returns>
        /// <response code="200">Successful retrieval of certificate generation  health details</response>
        [HttpGet]
        [Route("api/v{version:apiVersion}/certificates/health")]
        [ProducesResponseType(typeof(AttributeHealthStatus), StatusCodes.Status200OK)]
        public IActionResult GetLearnerCertificateHealth()
        {
            double lastAccessTimeInMillis = LastHostAccessTimeInMillis.ContainsKey(LearnerCertificateKeyName) ?
                LastHostAccessTimeInMillis[LearnerCertificateKeyName] : 0;

            if (lastAccessTimeInMillis == 0 ||
                DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - lastAccessTimeInMillis > LearnerCertificateHealthCheckIntervalInMillis)
            {
                var learnerCertHealth = this.GetLearnerCertificateGenerationHealthStatusAsync();
                LastHostAccessTimeInMillis[LearnerCertificateKeyName] = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                return Ok(learnerCertHealth);
            }
            else
            {
                return StatusCode((int)HttpStatusCode.TooManyRequests);
            }
        }

        /// <summary>
        /// Compute the detailed application health status
        /// </summary>
        /// <param name="landingPageUrl">The landing page url</param>
        /// <returns>Returns detailed application health status</returns>
        private async Task<DeploymentHealth> GetCurrentHealthDataAsync(string landingPageUrl)
        {
            string timeoutErrorString = string.Format(TimeoutErrorMessage, ThreadTimeoutInMillis);

            var databaseHealth = new AttributeHealthStatus(HealthStatus.Red, timeoutErrorString, ThreadTimeoutInMillis);
            var blobHealth = new AttributeHealthStatus(HealthStatus.Red, timeoutErrorString, ThreadTimeoutInMillis);
            var cacheHealth = new AttributeHealthStatus(HealthStatus.Red, timeoutErrorString, ThreadTimeoutInMillis);
            var localStorageHealth = new AttributeHealthStatus(HealthStatus.Red, timeoutErrorString, ThreadTimeoutInMillis);
            var landingPageHealth = new AttributeHealthStatus(HealthStatus.Red, timeoutErrorString, ThreadTimeoutInMillis);

            var serviceHealthCheckTasks = new List<Task>
            {
                Task.Run(() => databaseHealth = this.GetDatabaseHealth()),
                Task.Run(async () => blobHealth = await this.GetBlobHealthAsync()),
                Task.Run(() => cacheHealth = this.GetCacheHealth()),
                Task.Run(() => localStorageHealth = this.GetLocalStorageHealth()),
                Task.Run(async () => landingPageHealth = await this.GetLandingPageHealthAsync(landingPageUrl)),
            };

            await Task.WhenAll(serviceHealthCheckTasks);

            // All default values are populated with Timeout Error values, 
            // as the value will get updated in all other scenarios
            DeploymentHealthDetails deploymentHealthDetils = new DeploymentHealthDetails
            {
                Database = databaseHealth,
                Blob = blobHealth,
                Cache = cacheHealth,
                LocalStorage = localStorageHealth,
                LandingPage = landingPageHealth
            };

            var deploymentHealth = new DeploymentHealth
            {
                OverAllStatus = this.GetOverAllHealthStatus(deploymentHealthDetils),
                Details = deploymentHealthDetils
            };

            return deploymentHealth;
        }

        /// <summary>
        /// Compute overall application health status
        /// </summary>
        /// <param name="deploymentHealthDetils">deployment health model</param>
        /// <returns>Returns overall application health status</returns>
        private HealthStatus GetOverAllHealthStatus(DeploymentHealthDetails deploymentHealthDetils)
        {
            // This login will get enhanced in next iteration to intriduce Yellow status, 
            // thus not using reflection now
            HealthStatus overAllStatus = HealthStatus.Green;
            if (deploymentHealthDetils.Database.Status == HealthStatus.Red ||
                deploymentHealthDetils.Cache.Status == HealthStatus.Red ||
                deploymentHealthDetils.Blob.Status == HealthStatus.Red ||
                deploymentHealthDetils.LocalStorage.Status == HealthStatus.Red ||
                deploymentHealthDetils.LandingPage.Status == HealthStatus.Red)
            {
                overAllStatus = HealthStatus.Red;
            }

            return overAllStatus;
        }

        /// <summary>
        /// Compute DB Health
        /// Simulates insert and delete query
        /// </summary>
        /// <returns>Returns true if DB health check is successful</returns>
        private AttributeHealthStatus GetDatabaseHealth()
        {
            string checkValue = CommonHelper.GenerateRandomString();
            double startTime = DateTime.UtcNow.TimeOfDay.TotalMilliseconds;
            string errorString = this.ExecuteQuery(true, checkValue) + this.ExecuteQuery(false, checkValue);
            HealthStatus healthStatus = string.IsNullOrEmpty(errorString) ? HealthStatus.Green : HealthStatus.Red;
            return new AttributeHealthStatus(healthStatus, errorString, Math.Round(DateTime.UtcNow.TimeOfDay.TotalMilliseconds - startTime));
        }

        /// <summary>
        /// Execute DB query
        /// </summary>
        /// <param name="first">true - insert, false - delete</param>
        /// <param name="checkValue">Value inserted / deleted in table</param>
        /// <returns>Returns true if query is successful</returns>
        private string ExecuteQuery(bool first, string checkValue)
        {
            ITags tagDAO = dataAccessFactory.GetTagsInstance();
            if (first)
            {
                try
                {
                    int addReturnValue = tagDAO.AddTags(checkValue);
                    return addReturnValue > 0 ? string.Empty : "Error executing insert query";
                }
                catch (Exception e)
                {
                    logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.DBQueryExecution));
                    return string.Concat(ScenarioTags.DBQueryExecution.ToString(), Microsoft.Learning.Mlx.Commons.Constants.MessageDelimeter, e.ToString());
                }
            }
            else
            {
                try
                {
                    int deleteReturnValue = tagDAO.RemoveTags(checkValue);
                    return deleteReturnValue > 0 ? string.Empty : "Error executing delete query";
                }
                catch (Exception e)
                {
                    logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.DBQueryExecution));
                    return string.Concat(ScenarioTags.DBQueryExecution.ToString(), Microsoft.Learning.Mlx.Commons.Constants.MessageDelimeter, e.ToString());
                }
            }
        }

        /// <summary>
        /// Compute azure storage health
        /// Simulates blob upload and delete
        /// </summary>
        /// <returns>Returns true if Azure storage health check is successful</returns>
        private async Task<AttributeHealthStatus> GetBlobHealthAsync()
        {
            string blobName = CommonHelper.GenerateRandomString(10);
            string containerName = CommonHelper.GenerateRandomString();
            double startTime = DateTime.UtcNow.TimeOfDay.TotalMilliseconds;
            string errorString = this.UploadBlob(blobName, containerName) + await this.DeleteBlobAsync(blobName, containerName);
            HealthStatus healthStatus = string.IsNullOrEmpty(errorString) ? HealthStatus.Green : HealthStatus.Red;
            return new AttributeHealthStatus(healthStatus, errorString, Math.Round(DateTime.UtcNow.TimeOfDay.TotalMilliseconds - startTime));
        }

        /// <summary>
        /// Azure blob upload
        /// </summary>
        /// <param name="blobName">blob to be created</param>
        /// <param name="containerName">Container name</param>
        /// <returns>Returns true if blob upload is successful</returns>
        private string UploadBlob(string blobName, string containerName)
        {
            try
            {
                using (var fileStream = System.IO.File.OpenRead(HealthCheckLogoUrl))
                {
                    new FileExtensionContentTypeProvider().TryGetContentType(HealthCheckLogoUrl, out string contentType);
                    blobStore.UploadBlob(blobName, contentType, fileStream, containerName, false, string.Empty, string.Empty, true);
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.BlobUpload));
                return string.Concat(ScenarioTags.BlobUpload.ToString(), Microsoft.Learning.Mlx.Commons.Constants.MessageDelimeter, e.ToString());
            }

            return string.Empty;
        }

        /// <summary>
        /// Azure blob deletion
        /// </summary>
        /// <param name="blobName">blob to be deleted</param>
        /// <param name="containerName">Container name</param>
        /// <returns>Returns true if blob deletion is successful</returns>
        private async Task<string> DeleteBlobAsync(string blobName, string containerName)
        {
            try
            {
                await cloudStorageHelper.Storage.DeleteBlobAsync(blobName, containerName);
                await cloudStorageHelper.Storage.DeleteContainerAsync(containerName);
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.BlobDeletion));
                return string.Concat(ScenarioTags.BlobDeletion.ToString(), Microsoft.Learning.Mlx.Commons.Constants.MessageDelimeter, e.ToString());
            }

            return string.Empty;
        }

        /// <summary>
        /// Check cache health
        /// </summary>
        /// <returns>Returns empty string if sample key addition and deletion succeeds in cache</returns>
        private AttributeHealthStatus GetCacheHealth()
        {
            string errorString = string.Empty;
            double startTime = DateTime.UtcNow.TimeOfDay.TotalMilliseconds;
            try
            {
                string value = CommonHelper.GenerateRandomString();
                ICache cacheInstance = CacheFactory.GetCacheInstance();
                cacheInstance.Add(logger, "TEST_KEY", value);
                cacheInstance.Remove("TEST_KEY");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CacheOperation));
                errorString = string.Concat(ScenarioTags.CacheOperation.ToString(), Microsoft.Learning.Mlx.Commons.Constants.MessageDelimeter, ex.ToString());
            }

            HealthStatus healthStatus = string.IsNullOrEmpty(errorString) ? HealthStatus.Green : HealthStatus.Red;
            return new AttributeHealthStatus(healthStatus, errorString, Math.Round(DateTime.UtcNow.TimeOfDay.TotalMilliseconds - startTime));
        }

        /// <summary>
        /// Check local storage health 
        /// </summary>
        /// <returns>Returns empty string if new file write succeeds in local storage</returns>
        private AttributeHealthStatus GetLocalStorageHealth()
        {
            string errorString = string.Empty;
            double startTime = DateTime.UtcNow.TimeOfDay.TotalMilliseconds;
            try
            {
                string text = "Test Content";
                string docPath = Path.Combine(Constants.TempDirectory, "TEST_FOLDER_" + CommonHelper.GenerateRandomString());
                if (!Directory.Exists(docPath))
                {
                    Directory.CreateDirectory(docPath);
                }

                System.IO.File.WriteAllText(Path.Combine(docPath, "WriteFile.txt"), text);
                Directory.Delete(docPath, true);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.FileOperation));
                errorString = string.Concat(ScenarioTags.FileOperation.ToString(), Microsoft.Learning.Mlx.Commons.Constants.MessageDelimeter, ex.ToString());
            }

            HealthStatus healthStatus = string.IsNullOrEmpty(errorString) ? HealthStatus.Green : HealthStatus.Red;
            return new AttributeHealthStatus(healthStatus, errorString, Math.Round(DateTime.UtcNow.TimeOfDay.TotalMilliseconds - startTime));
        }

        /// <summary>
        /// Check Landing page status
        /// </summary>
        /// <param name="landingPageUrl">The landing page url</param>
        /// <returns>Returns landing page status</returns>
        private async Task<AttributeHealthStatus> GetLandingPageHealthAsync(string landingPageUrl)
        {
            var errorString = string.Empty;
            var errorStringBuilder = new StringBuilder();

            var startTime = DateTime.UtcNow.TimeOfDay.TotalMilliseconds;

            try
            {
                ServicePointManager.CheckCertificateRevocationList = true;

                var httpClient = this.httpClientFactory.CreateClient("LandingPageHealthCheckClient");
                var response = await httpClient.GetAsync(landingPageUrl);   // CodeQL [SM03781] This step is required to validate the url. Safe to ignore.

                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadAsStringAsync();
                    logger.LogInformation("Landing page health check received a non-OK HTTP status: {httpStatus}. Detailed message: {errorMessage}", response.StatusCode, errorResponse);

                    errorStringBuilder.Clear();
                    errorString = errorStringBuilder
                        .Append(ErrorResource.ErrorInLoadingLandingPage)
                        .Append(Constants.MessageDelimeter)
                        .AppendFormat("Received HTTP status: {0}", response.StatusCode)
                        .ToString();
                }
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Landing page health check failed.");

                errorStringBuilder.Clear();
                errorString = errorStringBuilder
                    .Append(ErrorResource.ErrorInLoadingLandingPage)
                    .Append(Constants.MessageDelimeter)
                    .ToString();
            }

            HealthStatus healthStatus = string.IsNullOrEmpty(errorString) ? HealthStatus.Green : HealthStatus.Red;
            return new AttributeHealthStatus(healthStatus, errorString, Math.Round(DateTime.UtcNow.TimeOfDay.TotalMilliseconds - startTime));
        }

        /// <summary>
        /// Checks if request is authorized to make this request.
        /// PublisherAuthorizationToken value is load as part of configuration from keyVault.
        /// </summary>
        private bool IsAuthorized()
        {
            if (ConfigHelper.HubDevice)
            {
                return true;
            }

            string requestVerificationToken = HttpContext.Request.Headers[Constants.RequestVerificationTokenHeader];
            string authorizedToken = ConfigHelper.PublisherAuthorizationToken;
            if (string.IsNullOrWhiteSpace(authorizedToken) || !authorizedToken.Equals(requestVerificationToken))
            {
                return false;
            }

            return true;
        }

        private void ResetTimer()
        {
            timer.Stop();

            // Clearing event handler queue
            timer.Dispose();
        }

        private void RestartTimer()
        {
            // Create a timer with given interval.
            timer = new Timer(TimerIntervalMilliseconds);
            timer.AutoReset = false;
            timer.Elapsed += ResetLoggerConfig;
            timer.Start();
        }

        private void ResetLoggerConfig(object sender, ElapsedEventArgs e)
        {
            logger.LogWarning("Resetting logger configuration. Start.");

            // Fetch in memory config provider attached as config provider for the logger.
            // See Program.cs of MlxLearningWebSite
            IConfigurationSection logLevel = configuration.GetSection(LoggingConfigurationSectionKey);

            if (ConfigHelper.HubDevice)
            {
                // Setting log level value back to defaults.
                logLevel["Default"] = "Information";
                logLevel["Override:Microsoft"] = "Warning";
                logLevel["Override:Microsoft.Learning"] = "Information";
                logLevel["Override:MlxLearningWebSite"] = "Information";
            }
            else
            {
                // Setting log level value back to defaults.
                logLevel["Default"] = "Information";
                logLevel["Microsoft"] = "Warning";
            }

            // Reload configuration so that the logger can pick up the changes.
            var configurationRoot = (IConfigurationRoot)configuration;
            configurationRoot.Reload();

            ConfigHelper.VideoTraceLevel = 0;
            ConfigHelper.VerboseAuthenticationLoggingEnabled = false;

            logger.LogWarning("Resetting logger configuration. End.");
        }

        /// <summary>
        /// Compute the learner certificate generation health status
        /// </summary>
        /// <returns>Returns learner certificate generation health status</returns>
        private async Task<AttributeHealthStatus> GetLearnerCertificateGenerationHealthStatusAsync()
        {
            AttributeHealthStatus learnerCertStatus = new AttributeHealthStatus();
            double startTime = DateTime.UtcNow.TimeOfDay.TotalMilliseconds;
            try
            {
                var defaultCertificateTemplate = new CertificateTemplate()
                {
                    TemplateId = Constants.DefaultCertificateTemplateId,
                    UseTemplateString = false,
                    Language = "en-US"
                };

                string previewCertificateUrl = null;

                var timeoutTokenSource = new CancellationTokenSource(210000);
                var certificatePreviewTask = this.certificateService.GetPreviewCertificateAsync(defaultCertificateTemplate, true);
                var delayTask = Task.Delay(TimeSpan.FromMinutes(3.5));

                Task completedTask = Task.WhenAny(certificatePreviewTask, delayTask);
                
                if (completedTask == certificatePreviewTask)
                {
                    previewCertificateUrl = await certificatePreviewTask;
                }

                if (string.IsNullOrWhiteSpace(previewCertificateUrl))
                {
                    learnerCertStatus.Status = HealthStatus.Red;
                    learnerCertStatus.Error = "TASK_TIMEOUT";
                }
                else
                {
                    learnerCertStatus.Status = HealthStatus.Green;
                }
            }
            catch (Exception ex)
            {
                learnerCertStatus.Status = HealthStatus.Red;
                learnerCertStatus.Error = ex.Message;
            }

            double endTime = DateTime.UtcNow.TimeOfDay.TotalMilliseconds;
            learnerCertStatus.ResponseTimeInMillis = endTime - startTime;
            return learnerCertStatus;
        }
    }
}
