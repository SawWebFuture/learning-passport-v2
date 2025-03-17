//-------------------------------------------------------------------------------------
// <copyright file="IndexDocFilesAsyncProcessor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Async.Operations
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Azure.Search.Models;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Newtonsoft.Json;

    /// <summary>
    /// Async processor for indexing summarizable documents
    /// </summary>
    public class IndexDocFilesAsyncProcessor : AsyncOperationProcessor
    {
        /// <summary>
        /// Logger instance.
        /// </summary>
        private readonly ILogger<IndexDocFilesAsyncProcessor> logger;

        /// <summary>
        /// Instance of CognitiveSearchHelper to index the documents.
        /// </summary>
        private readonly CognitiveSearchHelper cognitiveSearchHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="IndexDocFilesAsyncProcessor"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="cognitiveSearchHelper">Instance of CognitiveSearchHelper </param>
        public IndexDocFilesAsyncProcessor(
            ILogger<IndexDocFilesAsyncProcessor> logger, 
            CognitiveSearchHelper cognitiveSearchHelper)
        {
            this.logger = logger;
            this.cognitiveSearchHelper = cognitiveSearchHelper;
        }

        /// <inheritdoc/>
        public override async Task ExecuteAsync(AsyncTaskExecutorMessage message)
        {
            try
            {
                var indexSummarizableDocsMessage = JsonConvert.DeserializeObject<InitiateIndexerMessage>(message.Content);
                var indexerExecutionInfo = this.cognitiveSearchHelper.GetIndexerStatus();
                if (indexerExecutionInfo == null || indexerExecutionInfo.Status != IndexerStatus.Running)
                {
                    logger.LogError($"Unknown issue with indexer. Indexer status: {indexerExecutionInfo.Status}");
                    return;
                }

                var lastRunresult = indexerExecutionInfo.LastResult;

                while (true)
                {
                    // Check if the last run is null or last run time is null
                    if (lastRunresult == null || lastRunresult.StartTime == null)
                    {
                        // Run indexer on doc content index
                        await this.cognitiveSearchHelper.RunIndexerOnDocContentIndexAsync();
                        return;
                    }

                    // Check if the last run time is less than the message creation time
                    else if (lastRunresult.StartTime <= indexSummarizableDocsMessage.MessageCreationDateTime)
                    {
                        // Check if the indexing is in progress
                        if (lastRunresult.Status == IndexerExecutionStatus.InProgress)
                        {
                            // Wait for indexer to complete current run
                            logger.LogInformation("Waiting for indexer to complete current run");
                            await Task.Delay(10000);
                        }
                        else
                        {
                            // Run indexer on doc content index
                            await this.cognitiveSearchHelper.RunIndexerOnDocContentIndexAsync();
                            return;
                        }
                    }
                    else
                    {
                        logger.LogInformation("Indexer is already running on the latest data");

                        // Indexer is already running on the latest data
                        return;
                    }
                }
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, new Dictionary<string, string>(), LoggingConstants.ScenarioTags.SummarizeContent));
            }
        }
    }
}
