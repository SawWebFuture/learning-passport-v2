// ***********************************************************************
// <copyright file="ContentMarketplaceDataSyncJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.DAL.Helpers;
using Microsoft.Learning.Mlx.Models;
using Newtonsoft.Json.Linq;
using Microsoft.Azure.Cosmos.Table;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.ApplicationInsights;
using Microsoft.Learning.Mlx.Diagnostics;

namespace ContentMarketplaceDataSyncWebJob
{
    /// <summary>
    /// Job responsible for synchronizing content marketplace data.
    /// This job fetches course data, updates storage, and logs the processing status.
    /// </summary>
    public class ContentMarketplaceDataSyncJob
    {
        /// <summary>
        /// Instance of Storage service used for populating the tables
        /// </summary>
        private readonly IPopulateStorageAccountHelper storageHelper;

        /// <summary>
        /// Instance of logger
        /// </summary>
        private readonly ILogger<ContentMarketplaceDataSyncJob> logger;

        /// <summary>
        /// Instance of Configuration
        /// </summary>
        private readonly IConfiguration configuration;

        /// <summary>
        /// Defines the entry point of the WebJob.
        /// </summary>
        public static async Task Main()
        {
            var host = Host.CreateDefaultBuilder()
                            .ConfigureLogging((context, b) =>
                            {
                                b.AddConfiguration(context.Configuration.GetSection("Logging:ApplicationInsights"));

                                // If connection string key exists in any config, use it to enable Application Insights.
                                string appInsightsConnectionString = context.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"];
                                if (!string.IsNullOrWhiteSpace(appInsightsConnectionString))
                                {
                                    b.AddApplicationInsightsWebJobs(o => o.ConnectionString = appInsightsConnectionString);
                                    TelemetryConfiguration telemetryConfiguration = new TelemetryConfiguration { ConnectionString = appInsightsConnectionString };
                                    AppInsightsTelemetryHelper.TelemetryConfigure(new TelemetryClient(telemetryConfiguration));
                                }
                            })
                            .ConfigureServices((context, services) => 
                            {
                                IConfiguration configuration = context.Configuration;

                                ConfigHelper.Init(configuration);
                                SecretsHelper.PopulateSecrets(configuration);

                                // Register necessary services
                                services.AddSingleton<IPopulateStorageAccountHelper, PopulateStorageAccountHelper>();
                                services.AddSingleton<ContentMarketplaceDataSyncJob>();
                                services.AddSingleton(configuration);
                                services.AddSingleton<CloudTableClient>(sp => ContentMarketplaceTableClientFactory.CreateCloudTableClient(sp));
                            }).Build();

            using (host)
            {
                var logger = host.Services.GetRequiredService<ILogger<ContentMarketplaceDataSyncJob>>();
                try
                {
                    // Retrieve and execute the job
                    var job = host.Services.GetRequiredService<ContentMarketplaceDataSyncJob>();
                    await job.RunAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error in running job");
                    throw;
                }
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ContentMarketplaceDataSyncJob"/> class.
        /// </summary>
        /// <param name="storageHelper">Helper class for storage operations.</param>
        /// <param name="logger">Logger instance for logging messages.</param>
        /// <param name="configuration">Application configuration settings.</param>
        public ContentMarketplaceDataSyncJob(
            IPopulateStorageAccountHelper storageHelper,
            ILogger<ContentMarketplaceDataSyncJob> logger,
            IConfiguration configuration)
        {
            this.storageHelper = storageHelper;
            this.logger = logger;
            this.configuration = configuration;
        }

        public async Task RunAsync()
        {
            try
            {
                // Read values from appsettings.json
                string? contentProviderTableName = configuration["AzureTableStorage:ContentProviderTableName"];
                string? courseTableName = configuration["AzureTableStorage:CourseContentTableName"];
                string? providerJsonPath = Path.Combine(configuration["ContentMetadataFilesFolder"], configuration["ContentProvidersMetadataFile"]);

                await InsertContentProvidersToTableAsync(providerJsonPath, contentProviderTableName);

                List<string> courseFiles = ExtractCourseContentFiles(providerJsonPath);
                if (courseFiles.Count > 0)
                {
                    logger.LogInformation($"Found {courseFiles.Count} content JSON files: {string.Join(", ", courseFiles)}");
                    foreach (var contentFile in courseFiles)
                    {
                        string contentJsonPath = Path.Combine(configuration["ContentMetadataFilesFolder"], contentFile);
                        await InsertCoursesToTableAsync(contentJsonPath, courseTableName);
                    }
                }
                else
                {
                    logger.LogWarning("No content JSON files found in provider JSON.");
                }

                logger.LogInformation("Content marketplace job completed successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing content files");
                throw;
            }
        }

        /// <summary>
        /// Reads course data from a JSON file, converts it into CourseStorageEntity objects, 
        /// and inserts them into Azure Table Storage.
        /// </summary>
        /// <param name="jsonFilePath">The file path of the JSON containing course data.</param>
        /// <param name="courseTable">The name of the Azure Table Storage table where the courses will be inserted.</param>
        /// <returns>A Task representing the asynchronous operation.</returns>
        private async Task InsertCoursesToTableAsync(string jsonFilePath, string? courseTable)
        {
            if (!File.Exists(jsonFilePath))
            {
                logger.LogWarning($"Course file not found: {jsonFilePath}");
                return;
            }

            string jsonContent = await File.ReadAllTextAsync(jsonFilePath);
            var courseContents = JsonConvert.DeserializeObject<CourseContentList>(jsonContent);
            List<CourseStorageEntity> courseEntities = FlattenCourseContent(courseContents);

            // Insert courses into Azure Table Storage
            await storageHelper.PopulateTableAsync(courseTable, courseEntities);
        }

        /// <summary>
        /// Reads content provider data from a JSON file, converts it into ContentProviderEntity objects, 
        /// and inserts them into Azure Table Storage.
        /// </summary>
        /// <param name="jsonFilePath">The file path of the JSON containing content provider data.</param>
        /// <param name="providerTable">The name of the Azure Table Storage table where data will be inserted.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        private async Task InsertContentProvidersToTableAsync(string jsonFilePath, string? providerTable)
        {
            if (!File.Exists(jsonFilePath))
            {
                logger.LogWarning($"Content Provider file not found: {jsonFilePath}");
                return;
            }

            string jsonContent = await File.ReadAllTextAsync(jsonFilePath);
            var providerWrappers = JsonConvert.DeserializeObject<ContentProviders>(jsonContent);

            List<ContentProviderEntity> providerEntities = new List<ContentProviderEntity>();

            if (providerWrappers != null)
            {
                foreach (var provider in providerWrappers.ContentProvidersList)
                {
                    providerEntities.Add(new ContentProviderEntity(provider));
                }
            }
            
            logger.LogInformation($"{providerEntities.Count} Content Providers found.");

            // Insert content providers into Azure Table Storage
            await storageHelper.PopulateTableAsync(providerTable, providerEntities);
        }

        /// <summary>
        /// Flattens a CourseContent object into a list of CourseStorageEntity objects 
        /// for storage in Azure Table Storage.
        /// </summary>
        /// <param name="courseContents">CourseContent object to be flattened.</param>
        /// <returns>A list of CourseStorageEntity objects containing individual course details.</returns>
        private List<CourseStorageEntity> FlattenCourseContent(CourseContentList courseContents)
        {
            if (courseContents == null)
            {
                return new List<CourseStorageEntity>();
            }

            List<CourseStorageEntity> courseEntities = new List<CourseStorageEntity>();
            foreach (var course in courseContents.CourseList ?? new List<CourseItem>())
            {
                var courseEntity = new CourseStorageEntity(
                    courseContents.ContentProviderId,
                    courseContents.ContentProviderName,
                    course);
                courseEntities.Add(courseEntity);
            }
            
            logger.LogInformation($"Flattened {courseEntities.Count} courses for Azure Table Storage.");
            return courseEntities;
        }

        /// <summary>
        /// Extracts course content file names from the provider JSON.
        /// </summary>
        /// <param name="jsonFilePath">The file path of the provider JSON.</param>
        /// <returns>A list of course content file names.</returns>
        private List<string> ExtractCourseContentFiles(string jsonFilePath)
        {
            List<string> courseFiles = new List<string>();

            if (!File.Exists(jsonFilePath))
            {
                logger.LogWarning($"Provider file not found: {jsonFilePath}");
                return courseFiles;
            }

            try
            {
                string jsonContent = File.ReadAllText(jsonFilePath);
                var providerData = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonContent);

                if (providerData == null || !providerData.ContainsKey("ContentProvidersList"))
                {
                    logger.LogWarning("Provider JSON is empty or does not contain 'ContentProvidersList'.");
                    return courseFiles;
                }

                if (providerData["ContentProvidersList"] is JArray providerList)
                {
                    foreach (var item in providerList)
                    {
                        if (item is JObject contentProvider &&
                            contentProvider.TryGetValue("CourseOfferingsFileName", out JToken? value) &&
                            !string.IsNullOrWhiteSpace(value.ToString()))
                        {
                            string contentFileName = value.ToString();
                            courseFiles.Add(contentFileName);
                            logger.LogInformation($"Found CourseOfferingsFileName: {contentFileName}");
                        }
                    }
                }

                logger.LogInformation($"Extracted {courseFiles.Count} course content file names.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error parsing provider JSON.");
            }

            return courseFiles;
        }
    }
}