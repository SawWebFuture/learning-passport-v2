// <copyright file="VideoIndexerAPIsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using System.Web;
    using Microsoft.Azure.Devices.Common;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Models.Enums;
    using Newtonsoft.Json.Linq;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Contains helper methods to use Video Indexer's APIs
    /// </summary>
    public class VideoIndexerAPIsHelper
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private readonly ILogger<VideoIndexerAPIsHelper> logger;

        /// <summary>
        /// HttpClientFactory to make requests to media service endpoint.
        /// </summary>
        private readonly IHttpClientFactory httpClientFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="VideoIndexerAPIsHelper" /> class.
        /// </summary>
        /// <param name="logger">Logger instance</param>
        /// <param name="httpClientFactory">Instance of HttpClientFactory</param>
        public VideoIndexerAPIsHelper(ILogger<VideoIndexerAPIsHelper> logger, IHttpClientFactory httpClientFactory)
        {
            this.logger = logger;
            this.httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Uploads the file to Video Indexer
        /// </summary>
        /// <param name="name">Name of the media file</param>
        /// <param name="url">Blob storage URL of the media file</param>
        /// <param name="languageCode">Language code of the content</param>
        /// <returns>video id of the video on the video indexer</returns>
        public async Task<string> UploadMediaAsync(string name, string url, string languageCode)
        {
            try
            {
                string AccessToken = await GetTokenAsync();

                var tokens = url.Split('?');
                string videoUrl = tokens[0];
                string sasToken = HttpUtility.UrlEncode(tokens[1]);
                videoUrl = videoUrl + "?" + sasToken;

                string indexVideoApiUrl = string.Format(
                    ConfigHelper.VideoIndexerUploadVideoUrl,
                    ConfigHelper.VideoIndexerLocation,
                    ConfigHelper.VideoIndexerAccountId,
                    AccessToken,
                    name,
                    languageCode,
                    videoUrl);

                var client = this.httpClientFactory.CreateClient(Constants.SummaryGenerationHttpClient);
                var content = new MultipartFormDataContent();
                HttpResponseMessage response = await client.PostAsync(indexVideoApiUrl, content);
                string json = await response.Content.ReadAsStringAsync();
                dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                if (response.IsSuccessStatusCode)
                {
                    // Get the video ID
                    return result.id;
                }
                else
                {
                    throw new HttpException(
                            httpStatus: HttpStatusCode.InternalServerError,
                            code: ErrorCode.InternalServerError.ToString(),
                            message: (string)result.Message);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.IndexMediaFiles));
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError);
            }
        }

        /// <summary>
        /// Gets the transcription of the video file retrieived using VideoId
        /// </summary>
        /// <param name="videoId">Id of the video on Video Indexer</param>
        /// <returns>A <see cref="Task{TResult}"/> representing the result of the asynchronous operation.</returns>
        public async Task<(string, string)> GetTranscriptionAsync(string videoId)
        {
            try
            {
                var accessToken = await GetTokenAsync();
                string getVideoByVideoIdApiUrl = string.Format(
                    ConfigHelper.VideoIndexerGetVideoAPIUrl,
                    ConfigHelper.VideoIndexerLocation,
                    ConfigHelper.VideoIndexerAccountId,
                    videoId,
                    accessToken);

                while (true)
                {
                    var client = this.httpClientFactory.CreateClient(Constants.SummaryGenerationHttpClient);
                    HttpResponseMessage response = await client.GetAsync(getVideoByVideoIdApiUrl);
                    var responseStr = await response.Content.ReadAsStringAsync();
                    dynamic uploadResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(responseStr);
                    if (uploadResponse.state == VideoIndexerIndexingStatus.Processed.ToString())
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        dynamic result = Newtonsoft.Json.JsonConvert.DeserializeObject(json);
                        dynamic insights = result.videos[0].insights;
                        JArray transcriptsArray = insights.transcript as JArray;
                        JArray ocrArray = insights.ocr as JArray;
                        var transcripts = transcriptsArray != null && transcriptsArray.Count > 0 ? transcriptsArray.Select(j => (string)j["text"]).ToList() : new List<string>();
                        var ocrs = ocrArray != null && ocrArray.Count > 0 ? ocrArray.Select(j => (string)j["text"]).ToList() : new List<string>();
                        return (string.Join(" ", transcripts).Trim(), string.Join(" ", ocrs).Trim());
                    }
                    else if (uploadResponse.state == VideoIndexerIndexingStatus.Processing.ToString())
                    {
                        // Wait for 10 seconds before trying again
                        await Task.Delay(10000);
                    }
                    else
                    {
                        logger.LogError($"Unknown error while indexing media file on VideoIndexer. Response: {responseStr}");
                        throw new HttpException(
                            httpStatus: HttpStatusCode.InternalServerError,
                            code: ErrorCode.InternalServerError.ToString(),
                            message: ErrorResource.InternalServerError);
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.IndexMediaFiles));
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError);
            }
        }

        /// <summary>
        /// Generates the Access Token to access Video Indexer APIs
        /// </summary>
        /// <returns>Access Token string</returns>
        private async Task<string> GetTokenAsync()
        {
            try
            {
                var defaultCredToken = SecretsHelper.GetResourceAccessToken(ResourceType.ManagementResource);
                string getAccessTokenApiUrl = string.Format(ConfigHelper.VideoIndexerGetTokenAPIUrl, ConfigHelper.SubscriptionId, ConfigHelper.VideoIndexerResourceGroupName, ConfigHelper.VideoIndexerAccountName);

                var client = this.httpClientFactory.CreateClient(Constants.SummaryGenerationHttpClient);
                var payload = new
                {
                    permissionType = SAL.Constants.Contributor,
                    scope = SAL.Constants.Account
                };

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(Constants.BearerTokenAuthenticationScheme, defaultCredToken);
                var payloadJson = JObject.FromObject(payload).ToString();
                var content = new StringContent(payloadJson, System.Text.Encoding.UTF8, Constants.ApplicationJson);
                var response = await client.PostAsync(getAccessTokenApiUrl, content);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var accessToken = (string)JObject.Parse(responseJson).GetValue("accessToken");
                    if (accessToken.IsNullOrWhiteSpace())
                    {
                        throw new HttpException(
                            httpStatus: HttpStatusCode.NoContent,
                            code: ErrorCode.InternalServerError.ToString(),
                            message: ErrorResource.ErrorNoContent);
                    }

                    return accessToken;
                }
                else
                {
                    logger.LogError($"exception: {response.ToJsonString()}");
                    throw new HttpException(
                        httpStatus: HttpStatusCode.InternalServerError,
                        code: ErrorCode.InternalServerError.ToString(),
                        message: ErrorResource.InternalServerError);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.IndexMediaFiles));
                throw new HttpException(
                    httpStatus: HttpStatusCode.InternalServerError,
                    code: ErrorCode.InternalServerError.ToString(),
                    message: ErrorResource.InternalServerError);
            }
        }
    }
}
