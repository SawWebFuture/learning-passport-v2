//-------------------------------------------------------------------------------------
// <copyright file="OpenAiAPIsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using Microsoft.Azure.Devices.Common;
    using Microsoft.DeepDev;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Contains helper methods to use OpenAI's APIs
    /// </summary>
    public class OpenAiAPIsHelper
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private readonly ILogger<OpenAiAPIsHelper> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenAiAPIsHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        public OpenAiAPIsHelper(ILogger<OpenAiAPIsHelper> logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Summarize the list of strings and return List of Summaries
        /// </summary>
        /// <param name="courseId">Id of the course for which summary is edited</param>
        /// <param name="lessonId">Id of the lesson for which summary is edited</param>
        /// <param name="text">Text to be summarized</param>
        /// <returns>List of summaries generated</returns>
        public async Task<List<string>> SummarizeAsync(int courseId, int lessonId, string text)
        {
            var chunks = await this.BreakStringBasedOnBPETokenizationAsync(courseId, lessonId, text, SAL.Constants.TextDavinci003Model, SAL.Constants.OpenAISummarizationInputTokenSize);
            List<string> summaries = new ();
            foreach (string chunk in chunks)
            {
                var res = await SummarizeTextAsync(chunk);
                if (!res.IsNullOrWhiteSpace())
                {
                    summaries.Add(res);
                }

                await Task.Delay(1000);
            }

            return summaries;
        }

        /// <summary>
        /// Summarizes the given text asynchronously.
        /// </summary>
        /// <param name="text">The text to be summarized.</param>
        /// <returns>Summarized text</returns>
        private async Task<string> SummarizeTextAsync(string text)
        {
            try
            {
                var endpointGPT = ConfigHelper.OpenAIURL;
                var apiKey = Secrets.GetOpenAIAPIKey();
                var requestBody = new
                {
                    prompt = $"{text} TL;DR",
                    temperature = ConfigHelper.OpenAITemperature,
                    max_tokens = SAL.Constants.MaxTokensForOpenAISummarization,
                    stop = "<|im_end|>"
                };

                using var httpClient = new HttpClient();
                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json);
                content.Headers.ContentType = new MediaTypeHeaderValue(Constants.ApplicationJson);
                content.Headers.Add(Constants.ApiKey, apiKey);
                var response = await httpClient.PostAsync(endpointGPT, content);
                if (response.IsSuccessStatusCode)
                {
                    string responseJson = await response.Content.ReadAsStringAsync();
                    dynamic responseObject = JsonConvert.DeserializeObject(responseJson);
                    var summary = responseObject.choices[0].text.Value ?? null;
                    return summary;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    throw new HttpException(
                        httpStatus: response.StatusCode,
                        code: ErrorCode.InternalServerError.ToString(),
                        message: ErrorResource.OpenAIAPIRateLimitExceeded);
                }
                else
                {
                    throw new HttpException(
                        httpStatus: response.StatusCode,
                        code: ErrorCode.InternalServerError.ToString(),
                        message: response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.SummarizeContent));
                throw;
            }
        }

        /// <summary>
        /// Splits the given text into chunks of atmost size <paramref name="chunkSize"/> based on BPE Tokenization
        /// </summary>
        /// <param name="courseId">Id of the course for which summary is edited</param>
        /// <param name="lessonId">Id of the lesson for which summary is edited</param>
        /// <param name="text">Text to be split</param>
        /// <param name="modelName">Name of the model for which the tokenization is being performed</param>
        /// <param name="chunkSize">Max size of the chunk</param>
        /// <returns>List of chunks from the string</returns>
        private async Task<List<string>> BreakStringBasedOnBPETokenizationAsync(int courseId, int lessonId, string text, string modelName, int chunkSize)
        {
            ITokenizer Tokenizer = await TokenizerBuilder.CreateByModelNameAsync(modelName);
            List<string> chunks = new ();
            List<int> chunk = new ();
            List<int> tokens = Tokenizer.Encode(text, new List<string>());
            AppInsightsTelemetryHelper.TrackInfoMessage($"[ContentSummarization] GenerateSummary ContentLenghtInTokens: {tokens.Count}");
            foreach (var token in tokens)
            {
                if (chunk.Count < chunkSize)
                {
                    chunk.Add(token);
                }
                else
                {
                    var decodedString = Tokenizer.Decode(chunk.ToArray());
                    chunks.Add(decodedString);
                    chunk = new List<int> { token };
                }
            }

            chunks.Add(Tokenizer.Decode(chunk.ToArray()));
            return chunks;
        }
    }
}
