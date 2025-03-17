// <copyright file="EncodingJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Drawing;

using Azure;

using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs.Models;

using FFMpegCore;

using FFMpegEncoder.Job.Helpers;
using FFMpegEncoder.Job.Models;

using Microsoft.ApplicationInsights;

using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.MCTMediaServices;
using Microsoft.Learning.Mlx.Models;
using Microsoft.Learning.Mlx.Models.Encoding;
using Microsoft.Learning.Mlx.Models.Enums;

using Polly;

namespace FFMpegEncoder.Job;

/// <summary>
/// Encoding Job background service class.
/// </summary>
public class EncodingJob : BackgroundService
{
    private static readonly string ClientUploadContainer = "clientcontentuploadcontainer";

    private readonly ILogger<EncodingJob> logger;
    private readonly IDataAccessFactory dataAccessFactory;
    private readonly ServiceBusReceiver serviceBusReceiver;
    private readonly AzureStorageHelper azureStorageHelper;
    private readonly AppSettings appSettings;
    private readonly AzCopyHelper azCopyHelper;
    private readonly TelemetryClient telemetryClient;
    private readonly ResiliencePipeline<Result<int>> resiliencyPipeline;
    private readonly HashSet<ActiveMediaJobEncodingStatus> finalJobStatuses =
        [ActiveMediaJobEncodingStatus.FINISHED, ActiveMediaJobEncodingStatus.ERROR];

    /// <summary>
    /// Initializes a new instance of the <see cref="EncodingJob"/> class.
    /// </summary>
    /// <param name="logger"> logger instance. </param>
    /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
    /// <param name="azureStorageHelper"> azure storage helper instance. </param>
    /// <param name="appSettings"> app settings instance. </param>
    /// <param name="azCopyHelper"> az copy helper instance. </param>
    /// <param name="serviceBusReceiver">ServiceBusReceiver injected in ctor.</param>
    /// <param name="telemetryClient">TelemetryClient injected in ctor.</param>
    public EncodingJob(
        ILogger<EncodingJob> logger,
        IDataAccessFactory dataAccessFactory,
        ServiceBusReceiver serviceBusReceiver,
        AzureStorageHelper azureStorageHelper,
        AppSettings appSettings,
        AzCopyHelper azCopyHelper,
        TelemetryClient telemetryClient)
    {
        this.logger = logger;
        this.dataAccessFactory = dataAccessFactory;
        this.serviceBusReceiver = serviceBusReceiver;
        this.azureStorageHelper = azureStorageHelper;
        this.appSettings = appSettings;
        this.azCopyHelper = azCopyHelper;
        this.telemetryClient = telemetryClient;

        this.resiliencyPipeline = new ResiliencePipelineBuilder<Result<int>>().
            AddRetry(new Polly.Retry.RetryStrategyOptions<Result<int>>
            {
                ShouldHandle = new PredicateBuilder<Result<int>>().HandleResult(result => !result.IsSuccess),
                MaxRetryAttempts = appSettings.MaxRetryAttemps,
                Delay = TimeSpan.FromSeconds(appSettings.RetryDelay),
                BackoffType = DelayBackoffType.Constant,
                OnRetry = (args) =>
                {
                    this.logger.LogWarning(args.Outcome.Result?.Exception, "Retrying encoding job {retryCount} of {maxRetryCount}", args.AttemptNumber + 1, appSettings.MaxRetryAttemps);
                    return default;
                }
            }).Build();
    }

    /// <summary>
    /// ExecuteAsync method for the background service.
    /// </summary>
    /// <param name="cancellationToken"> cancellation token. </param>
    /// <returns> None. </returns>
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("[process-started] Encoding Job Worker started at {dateTime}.", DateTime.UtcNow);
        logger.LogInformation("Getting FFMpeg version...");

        var version = FFMpegHelper.GetVersion();

        logger.LogInformation("FFMpeg version: {version}", version);

        var receiveMessageResult = await ReceiveMessageAsync();
        if (!receiveMessageResult.IsSuccess)
        {
            logger.LogError("[process-finished-with-error] Could not receive encoding job message. Error details: {error}", receiveMessageResult.Error);
            Environment.Exit(1);
        }

        var message = receiveMessageResult.Value!;
        var encodingPaths = GetPaths(appSettings.WorkingDirectory, message);
        var exitCode = 0;
        using (logger.BeginScope("{assetId} - {jobName}", message.AssetId, message.JobName))
        {
            try
            {
                var processMessageResult = await resiliencyPipeline.ExecuteAsync(
                    async token =>
                    {
                        return await ProcessMessageAsync(message, encodingPaths, token);
                    }, cancellationToken);

                if (!processMessageResult.IsSuccess)
                {
                    logger.LogError(processMessageResult.Exception, "[process-finished-with-error] Could not process encoding job message. Error details: {error}", processMessageResult.Error);
                    exitCode = 1;
                    return;
                }

                logger.LogInformation("[process-finished-success] Encoding Job Worker finished at {dateTime}.", DateTime.UtcNow);
            }
            finally
            {
                DeleteDirectories(encodingPaths);
                Environment.Exit(exitCode);
            }
        }
    }

    /// <summary>
    /// Creates a thumbnail from the video file.
    /// </summary>
    /// <param name="videoFilePath"> path to the video file. </param>
    /// <param name="outputPath"> base path where the thumbnail must be created. </param>
    /// <param name="height"> thumnbnail height. </param>
    /// <param name="duration"> duration of the media. </param>
    /// <param name="percentage"> percentage of the video where we want to get the thumbnail. </param>
    /// <returns> None </returns>
    private static async Task GetThumbnailAsync(string videoFilePath, string outputPath, int height, TimeSpan duration, double percentage)
    {
        var dutationInSeconds = duration.TotalSeconds;
        var snapshotSecods = (percentage / 100) * dutationInSeconds;
        var outputFilePath = string.Format(MediaEncodingConstants.InputPathFormat, outputPath, MediaConstants.DefaultThumbnailFileName);

        await FFMpeg.SnapshotAsync(videoFilePath, outputFilePath, new Size(-2, height), TimeSpan.FromSeconds(snapshotSecods));
    }

    /// <summary>
    /// Geths the paths for the input, output and other directories.
    /// </summary>
    /// <param name="workingDirectory"> job working directory. </param>
    /// <param name="message"> encoding job message. </param>
    /// <returns> The inputs and outputs paths for the encoding process. </returns>
    private static EncodingPaths GetPaths(string workingDirectory, EncodingJobMessage message)
    {
        var paths = new EncodingPaths(workingDirectory, message.InputAssetContainer, message.OutputAssetContainer, message.FileName);
        return paths;
    }

    /// <summary>
    /// Creates directories if they don't exist.
    /// </summary>
    /// <param name="paths"> inputs and outputs paths for the encoding process. </param>
    /// <returns> Result </returns>
    private static Result<None, Exception> CreateDirectories(EncodingPaths paths)
    {
        // Create directories if they don't exist
        if (!DirectoryHelper.TryCreate(paths.LocalOutputPath, out var _))
        {
            return Result<None, Exception>.Failure(new Exception($"Could not create directory {paths.LocalOutputPath}"));
        }

        if (!DirectoryHelper.TryCreate(paths.ThumbnailPath, out var _))
        {
            return Result<None, Exception>.Failure(new Exception($"Could not create directory {paths.ThumbnailPath}"));
        }

        if (!DirectoryHelper.TryCreate(paths.ManifestSegmentsPath, out var _))
        {
            return Result<None, Exception>.Failure(new Exception($"Could not create directory {paths.ManifestSegmentsPath}"));
        }

        if (!DirectoryHelper.TryCreate(paths.Mp4DownloadVideoPath, out var _))
        {
            return Result<None, Exception>.Failure(new Exception($"Could not create directory {paths.Mp4DownloadVideoPath}"));
        }

        return Result<None, Exception>.Success();
    }

    /// <summary>
    /// Deletes directories if they don't exist.
    /// </summary>
    /// <param name="paths"> inputs and outputs paths for the encoding process. </param>
    private static void DeleteDirectories(EncodingPaths paths)
    {
        DirectoryHelper.TryDelete(paths.LocalOutputPath);
        DirectoryHelper.TryDelete(paths.InputPath);
    }

    private async Task<Result<int>> ProcessMessageAsync(EncodingJobMessage message, EncodingPaths encodingPaths, CancellationToken cancellationToken)
    {
        var inputBlobProperties = await this.WaitForBlobCopyAsync(
            containerName: message.InputAssetContainer,
            blobName: message.FileName);

        logger.LogInformation("Deleting source file from client upload container");
        await this.RemoveSourceBlobAsync(inputBlobProperties);

        logger.LogInformation("Creating encoding directories for asset {assetId}...", message.AssetId);

        var createDirectoriesResult = CreateDirectories(encodingPaths);
        if (!createDirectoriesResult.IsSuccess)
        {
            logger.LogError("Could not create directories for asset {assetId}. Error details: {error}", message.AssetId, createDirectoriesResult.Error);
            return Result<int>.Failure(createDirectoriesResult.Exception!);
        }

        logger.LogInformation("Getting active media job for asset {assetId}...", message.AssetId);

        var getActiveJobResult = await GetActiveMediaJobAsync(message.AssetId);
        if (!getActiveJobResult.IsSuccess)
        {
            logger.LogError("Could not get the active media job for asset {assetId}. Error details: {error}", message.AssetId, getActiveJobResult.Error);
            return Result<int>.Failure(getActiveJobResult.Exception!);
        }

        var activeJob = getActiveJobResult.Value!;

        try
        {
            await UpdateEncodingStatusAsync(activeJob.JobId, ActiveMediaJobEncodingStatus.RUNNING);

            // Setup EncodingJobProgress
            var progressTracker = new EncodingJobProgress(appSettings.EncoderSettings.ProgressNotificationSecondsInterval, appSettings.EncoderSettings.ProgressNotificationPercentageInterval);
            progressTracker.OnCombinedProgressIntervalElapsed += async (progress) =>
            {
                await UpdateEncodingProgressAsync(activeJob.JobId, progress);
            };

            logger.LogInformation("Downloading asset {assetId} from container {container} to {inputPath}", message.AssetId, message.InputAssetContainer, encodingPaths.InputPath);
            
            var downloadProgress = new Progress<double>(progressTracker.UpdateDownloadProgress);
            await azureStorageHelper.DownloadBlobFileToLocalDirAsync(message.InputAssetContainer, message.FileName, encodingPaths.InputPath, downloadProgress, cancellationToken);

            logger.LogInformation("Analyzing media {mediaFile}...", encodingPaths.VideoFilePath);
            
            var mediaInfo = FFProbe.Analyse(encodingPaths.VideoFilePath);
            if (mediaInfo == null)
            {
                logger.LogError("FFProbe failed to analyze media {mediaFile}", encodingPaths.VideoFilePath);
                throw new Exception($"FFProbe failed to analyze media {encodingPaths.VideoFilePath}");
            }

            // Log basic info
            var isAudioFile = mediaInfo.IsAudioFile();
            var hasAudio = mediaInfo.HasAudio();
            var hasVideo = mediaInfo.HasVideo();

            logger.LogInformation("Basic media info for asset {assetId}. Duration: {duration} | Format: {format} | BitRate: {bitRate} | IsAudioFile: {isAudioFile} | HasAudioStream: {hasAudio} | HasVideoStream: {hasVideo}", message.AssetId, mediaInfo.Duration, mediaInfo.Format.FormatName, mediaInfo.Format.BitRate, isAudioFile, hasAudio, hasVideo);
            
            if (!isAudioFile)
            {
                logger.LogInformation("Getting thumbnail for asset {assetId}...", message.AssetId);
                await GetThumbnailAsync(encodingPaths.VideoFilePath, encodingPaths.ThumbnailPath, appSettings.EncoderSettings.ThumbnailHeight, mediaInfo.Duration, MediaEncodingConstants.DefaultThumbnailPercentage);
            }

            // Get FFMpeg processor
            logger.LogInformation("Getting FFMpeg processor for asset {assetId}...", message.AssetId);

            var processor = FFMpegArgumentProcessorHelper.GetProcessor(encodingPaths.VideoFilePath, encodingPaths.DashManifestOutputFilePath, encodingPaths.Mp4DownloadVideoPath, appSettings.EncoderSettings, mediaInfo);

            logger.LogInformation("FFMpeg arguments for asset {assetId}: {arguments}", message.AssetId, processor.Arguments);

            if (appSettings.EncoderSettings.LogFFMpegOutputToStdOut)
            {
                // FFMpeg process sends its output to the stderr stream
                processor.NotifyOnError(data => logger.LogInformation("[FFMpeg]: {data}", data));
            }

            // Set progress notification event handler
            processor.NotifyOnProgress(progressTracker.UpdateEncodingProgress, mediaInfo.Duration);

            logger.LogInformation("Starting FFMpeg encoding process for asset {assetId}...", message.AssetId);
            
            this.telemetryClient.TrackEvent("FFMpegStartingEncoding", new Dictionary<string, string>() { { "AssetId", message.AssetId } });
            await processor.ProcessAsynchronously(throwOnError: true);

            logger.LogInformation("Finished FFMpeg encoding process for asset {assetId}...", message.AssetId);
            logger.LogInformation("Waiting for file to be ready for upload...");

            await Task.Delay(5000, cancellationToken);

            logger.LogInformation("Starting upload process for asset {assetId} to storage {destinationStorageAccount}", message.AssetId, azureStorageHelper.AccountName);

            var azCopyParams = await GetAzCopyParamsAsync(message.OutputAssetContainer, encodingPaths);
            var azCopyProgress = new Progress<double>(progressTracker.UpdateUploadProgress);

            await azCopyHelper.ExecuteAzCopyAsync(azCopyParams, azCopyProgress, cancellationToken);
            
            logger.LogInformation("Finished upload process for asset {assetId} to storage {destinationStorageAccount}", message.AssetId, azureStorageHelper.AccountName);

            await UpdateEncodingStatusAsync(activeJob.JobId, ActiveMediaJobEncodingStatus.FINISHED);

            return Result<int>.Success(0);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while processing the message for asset {assetId}", message.AssetId);
           
            await UpdateEncodingStatusAsync(activeJob.JobId, ActiveMediaJobEncodingStatus.ERROR);
            return Result<int>.Failure(ex);
        }
    }

    /// <summary>
    /// Waits for the input blob copy operation to complete.
    /// </summary>
    /// <param name="containerName">Container name.</param>
    /// <param name="blobName">Blob name.</param>
    /// <returns>Task. Result of the task contains the blob properties.</returns>
    private async Task<BlobProperties> WaitForBlobCopyAsync(string containerName, string blobName)
    {
        while (true)
        {
            var blobProperties = await this.azureStorageHelper.GetBlobPropertiesAsync(containerName, blobName);
            if (!blobProperties.BlobCopyStatus.HasValue)
            {
                throw new InvalidOperationException($"Unable to verify blob copy status for {containerName}/{blobName}");
            }

            switch (blobProperties.BlobCopyStatus.Value)
            {
                case CopyStatus.Failed:
                case CopyStatus.Aborted:
                    throw new InvalidOperationException($"Blob copy failed for {containerName}/{blobName}");

                case CopyStatus.Pending:
                    this.logger.LogInformation("Waiting for copy operation of {containerName}/{blobName}", containerName, blobName);
                    break;

                case CopyStatus.Success:
                    this.logger.LogInformation("Blob copy succeeded for {containerName}/{blobName}", containerName, blobName);
                    return blobProperties;
            }

            await Task.Delay(1000);
        }
    }

    /// <summary>
    /// Update the encoding progress in the database. Used for progress event handlers.
    /// </summary>
    /// <param name="jobId"> active media job id. </param>
    /// <param name="progress"> current progress. </param>
    /// <returns> None </returns>
    private async Task UpdateEncodingProgressAsync(string jobId, double progress)
    {
        try
        {
            await this.dataAccessFactory.GetActiveMediaJobsInstance()
                .UpdateEncodingProgressAsync(jobId, progress);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while updating the progress.");
        }
    }

    /// <summary>
    /// Update the encoding status in the database.
    /// </summary>
    /// <param name="jobId"> active media job id. </param>
    /// <param name="status"> encoding status. </param>
    /// <returns> None </returns>
    private async Task UpdateEncodingStatusAsync(string jobId, ActiveMediaJobEncodingStatus status)
    {
        await this.dataAccessFactory.GetActiveMediaJobsInstance()
            .UpdateEncodingStatusAsync(jobId, status);
    }

    /// <summary>
    /// Gets the message from the queue.
    /// </summary>
    /// <returns> The encoding job message </returns>
    private async Task<Result<EncodingJobMessage, Exception>> ReceiveMessageAsync()
    {
        try
        {
            logger.LogInformation("Receiving encoding job message...");
            var rawMessage = await serviceBusReceiver.ReceiveMessageAsync();
            if (rawMessage == null)
            {
                return Result<EncodingJobMessage>.Failure(new Exception("No message was found."));
            }

            var payload = rawMessage.Body.ToString();

            if (!JsonSerializerHelper.TryDeserialize(payload, out EncodingJobMessage? message))
            {
                return Result<EncodingJobMessage>.Failure(new Exception($"Message could not be deserialized. Invalid payload: {payload}"));
            }

            return Result<EncodingJobMessage>.Success(message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while trying to receive the encoding job message.");
            return Result<EncodingJobMessage>.Failure(ex);
        }
    }

    /// <summary>
    /// Gets the active media job.
    /// </summary>
    /// <param name="assetId"> asset id. </param>
    /// <returns> The active media job. </returns>
    private async Task<Result<ActiveMediaJobDto>> GetActiveMediaJobAsync(string assetId)
    {
        try
        {
            var activeMediaJob = await this.dataAccessFactory.GetActiveMediaJobsInstance().GetByAssetIdAsync(assetId);
            if (activeMediaJob == null)
            {
                return Result<ActiveMediaJobDto>.Failure(new Exception($"No active job found for asset {assetId}"));
            }

            return Result<ActiveMediaJobDto>.Success(activeMediaJob);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while trying to get the active media job for asset {assetId}", assetId);
            return Result<ActiveMediaJobDto>.Failure(ex);
        }
    }

    /// <summary>
    /// Gets the AzCopy parameters to upload the files to the storage account.
    /// </summary>
    /// <param name="destinationContainer"> the container where the files will be uploaded. </param>
    /// <param name="encodingPaths"> inputs and outputs paths for the encoding process. </param>
    /// <returns> AzCopyParams </returns>
    private async Task<AzCopyParams> GetAzCopyParamsAsync(string destinationContainer, EncodingPaths encodingPaths)
    {
        var blobSasToken = await azureStorageHelper.GenerateBlobSasTokenAsync(destinationContainer, true);
        if (!string.IsNullOrEmpty(appSettings.AzureStorageSettings.FileShareName))
        {
            logger.LogInformation("Getting az copy params to upload from file share to storage");

            var fileShareSasToken = azureStorageHelper.GenerateFileShareSasToken();
            var fromFileShareToBlobParams = new AzCopyParams
            {
                FromTo = AzCopyFromTo.FileShareToBlob,
                StorageAccountName = azureStorageHelper.AccountName,
                SourceFilesPath = Path.Combine(encodingPaths.FileShareOutputPath, "*"),
                SourceContainerName = appSettings.AzureStorageSettings.FileShareName,
                SourceSASToken = fileShareSasToken,
                DestinationContainerName = destinationContainer,
                DestinationSASToken = blobSasToken,
            };

            return fromFileShareToBlobParams;
        }

        logger.LogInformation("Getting az copy params to upload from volume to storage");
        var fromLocalToBlobParams = new AzCopyParams
        {
            FromTo = AzCopyFromTo.LocalToBlob,
            StorageAccountName = azureStorageHelper.AccountName,
            SourceFilesPath = Path.Combine(encodingPaths.LocalOutputPath, "*"),
            DestinationContainerName = destinationContainer,
            DestinationSASToken = blobSasToken,
        };

        return fromLocalToBlobParams;
    }

    private async Task RemoveSourceBlobAsync(BlobProperties blobProperties)
    {
        try
        {
            var copySource = blobProperties.CopySource.Segments.Last();
            await this.azureStorageHelper.DeleteBlobAsync(ClientUploadContainer, ClientUploadContainer, copySource);
        }
        catch (RequestFailedException ex)
        {
            this.logger.LogError(ex, "Unable to delete source blob");
        }
    }
}
