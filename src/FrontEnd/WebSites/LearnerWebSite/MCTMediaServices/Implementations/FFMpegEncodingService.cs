// <copyright file="FFMpegEncodingService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTMediaServices.Implementations;

using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

using global::Azure.Messaging.ServiceBus;

using Microsoft.Extensions.Logging;

using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.Diagnostics;
using Microsoft.Learning.Mlx.MCTMediaServices.Interfaces;
using Microsoft.Learning.Mlx.Models.Encoding;

/// <summary>
/// Encoding service abstract class for common implementations.
/// </summary>
/// <remarks>
/// Initializes a new instance of the EncodingService class.
/// </remarks>
public class FFMpegEncodingService(
    ILogger<FFMpegEncodingService> logger,
    IDataAccessFactory dataAccessFactory,
    ServiceBusClient serviceBusClient)
        : IEncodingService
{
    private readonly ILogger<FFMpegEncodingService> logger = logger;
    private readonly IDataAccessFactory dataAccessFactory = dataAccessFactory;
    private readonly ServiceBusSender serviceBusSender = serviceBusClient.CreateSender(MediaConstants.FFMpegEncodingQueueName);

    /// <inheritdoc />
    public async Task EncodeAsync(
        string assetId,
        string inputBlobUrl,
        int lessonId)
    {
        var inputBlobUrlSegments = new Uri(inputBlobUrl).Segments;

        var inputContainerName = assetId.Replace(AppConstants.AssetIDPrefix, string.Empty);
        var inputBlobName = inputBlobUrlSegments.Last();
        var outputContainerName = inputContainerName.Replace(MediaConstants.InputAssetNamePrefix, MediaConstants.OutputAssetNamePrefix);

        var queueMessage = new EncodingJobMessage()
        {
            FileName = inputBlobName,
            JobName = MediaConstants.DefaultJobName,
            OutputAssetContainer = outputContainerName,
            InputAssetContainer = inputContainerName
        };

        // when using ffmpeg, encoding is processed in FFMpegEncodingJob
        await this.serviceBusSender.SendMessageAsync(new ServiceBusMessage(new BinaryData(JsonSerializer.Serialize(queueMessage))));
        await this.dataAccessFactory.GetActiveMediaJobsInstance()
            .AddAsync(assetId, MediaConstants.DefaultJobName, lessonId);

        this.logger.LogInformation("Encoding queued for assetId: {assetId}", LoggerHelper.ScrubLog(assetId));
    }
}
