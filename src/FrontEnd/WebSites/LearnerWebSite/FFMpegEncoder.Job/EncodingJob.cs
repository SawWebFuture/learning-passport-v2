// <copyright file="EncodingJob.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace CommunityTraining.EncoderJob;

using System.Drawing;

using Azure;

using Azure.Messaging.ServiceBus;
using Azure.Storage.Blobs.Models;

using CommunityTraining.EncoderJob.Helpers;
using CommunityTraining.EncoderJob.Models;

using FFMpegCore;
using FFMpegCore.Exceptions;

using Microsoft.ApplicationInsights;

using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.DAL.Contracts;
using Microsoft.Learning.Mlx.MCTMediaServices;
using Microsoft.Learning.Mlx.MCTMediaServices.Helpers;
using Microsoft.Learning.Mlx.Models;
using Microsoft.Learning.Mlx.Models.Encoding;
using Microsoft.Learning.Mlx.Models.Enums;
using Newtonsoft.Json;
using Polly;
using Polly.Retry;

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
            AddRetry(new RetryStrategyOptions<Result<int>>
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
        this.logger.LogInformation("[process-started] Encoding Job Worker started at {dateTime}.", DateTime.UtcNow);
        this.logger.LogInformation("Getting FFMpeg version...");

        var version = FFMpegHelper.GetVersion();

        this.logger.LogInformation("FFMpeg version: {version}", version);

        var receiveMessageResult = await this.ReceiveMessageAsync()
            .ConfigureAwait(false);

        if (!receiveMessageResult.IsSuccess)
        {
            this.logger.LogError(receiveMessageResult.Exception, "[process-finished-with-error] Could not receive encoding job message.");
            Environment.Exit(1);
        }

        var message = receiveMessageResult.Value!;
        var encodingPaths = GetPaths(appSettings.WorkingDirectory, message);
        var exitCode = 0;

        using (this.logger.BeginScope("{assetId} - {jobName}", message.AssetId, message.JobName))
        {
            try
            {
                var processMessageResult = await resiliencyPipeline.ExecuteAsync(
                    async token =>
                    {
                        return await this.ProcessMessageAsync(message, encodingPaths, token)
                            .ConfigureAwait(false);
                    }, cancellationToken)
                    .ConfigureAwait(false);

                if (!processMessageResult.IsSuccess)
                {
                    this.logger.LogError(processMessageResult.Exception, "[process-finished-with-error] Could not process encoding job message. Error details: {error}", processMessageResult.Error);
                    exitCode = 1;
                    return;
                }

                this.logger.LogInformation("[process-finished-success] Encoding Job Worker finished at {dateTime}.", DateTime.UtcNow);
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
        var snapshotSecods = percentage / 100 * dutationInSeconds;
        var outputFilePath = string.Format(MediaEncodingConstants.InputPathFormat, outputPath, MediaConstants.DefaultThumbnailFileName);

        await FFMpeg.SnapshotAsync(videoFilePath, outputFilePath, new Size(-2, height), TimeSpan.FromSeconds(snapshotSecods))
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Geths the paths for the input, output and other directories.
    /// </summary>
    /// <param name="workingDirectory"> job working directory. </param>
    /// <param name="message"> encoding job message. </param>
    /// <returns> The inputs and outputs paths for the encoding process. </returns>
    private static EncodingPaths GetPaths(string workingDirectory, EncodingJobMessage message)
    {
        return new EncodingPaths(workingDirectory, message.InputAssetContainer, message.OutputAssetContainer, message.FileName);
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

    /// <summary>
    /// Analyses the input asset for details like audio, video, duration, framerate, etc.
    /// </summary>
    /// <param name="localFilePath">The local relative path to the input asset.</param>
    /// <returns>Result. The result object contains the media analysis object if FFProbe is successful or FFMpegException if failure.</returns>
    private static Result<IMediaAnalysis> AnalyseInputAsset(string localFilePath)
    {
        try
        {
            var mediaAnalysis = FFProbe.Analyse(localFilePath);
            if (mediaAnalysis is null)
            {
                return Result<IMediaAnalysis>.Failure(new FFMpegException(FFMpegExceptionType.File, "Unable to generate media information from FFProbe"));
            }

            return Result<IMediaAnalysis>.Success(mediaAnalysis);
        }
        catch (FFMpegException ex)
        {
            return Result<IMediaAnalysis>.Failure(ex);
        }
    }

    private async Task<Result<int>> ProcessMessageAsync(EncodingJobMessage message, EncodingPaths encodingPaths, CancellationToken cancellationToken)
    {
        var inputBlobPropertiesResult = await this.WaitForBlobCopyAsync(
                containerName: message.InputAssetContainer,
                blobName: message.FileName)
            .ConfigureAwait(false);

        if (!inputBlobPropertiesResult.IsSuccess)
        {
            this.logger.LogError("Could not get the input blob properties. Error details: {error}", inputBlobPropertiesResult.Error);
            return Result<int>.Failure(inputBlobPropertiesResult.Exception!);
        }

        this.logger.LogInformation("Deleting source file from client upload container");
        await this.RemoveSourceBlobAsync(inputBlobPropertiesResult.Value!)
            .ConfigureAwait(false);

        this.logger.LogInformation("Creating encoding directories for asset {assetId}...", message.AssetId);

        var createDirectoriesResult = CreateDirectories(encodingPaths);
        if (!createDirectoriesResult.IsSuccess)
        {
            this.logger.LogError("Could not create directories for asset {assetId}. Error details: {error}", message.AssetId, createDirectoriesResult.Error);
            return Result<int>.Failure(createDirectoriesResult.Exception!);
        }

        this.logger.LogInformation("Getting active media job for asset {assetId}...", message.AssetId);

        var getActiveJobResult = await this.GetActiveMediaJobAsync(message.AssetId)
            .ConfigureAwait(false);

        if (!getActiveJobResult.IsSuccess)
        {
            this.logger.LogError(getActiveJobResult.Exception!, "Could not get the active media job for asset {assetId}.", message.AssetId);
            return Result<int>.Failure(getActiveJobResult.Exception!);
        }

        var activeJob = getActiveJobResult.Value!;
        var activeJobDataObj = this.dataAccessFactory.GetActiveMediaJobsInstance();

        try
        {
            this.logger.LogInformation("Updating encoding status for asset {assetId} to {status}", message.AssetId, ActiveMediaJobEncodingStatus.RUNNING);
            await activeJobDataObj.UpdateEncodingStatusAsync(activeJob.AssetID, ActiveMediaJobEncodingStatus.RUNNING)
                .ConfigureAwait(false);

            var progressTracker = this.SetupProgressTracker(activeJobDataObj, activeJob.AssetID);

            this.logger.LogInformation("Downloading asset {assetId} from container {container} to {inputPath}", message.AssetId, message.InputAssetContainer, encodingPaths.InputPath);
            await this.DownloadFileAsync(
                    message.InputAssetContainer,
                    message.FileName,
                    encodingPaths.InputPath,
                    progressTracker.UpdateDownloadProgress,
                    cancellationToken)
                .ConfigureAwait(false);

            this.logger.LogInformation("Analyzing media {mediaFile}...", encodingPaths.VideoFilePath);
            var mediaAnalysisResult = AnalyseInputAsset(encodingPaths.VideoFilePath);

            if (!mediaAnalysisResult.IsSuccess)
            {
                this.logger.LogError(mediaAnalysisResult.Exception, "FFProbe failed to analyze media {mediaFile}.", encodingPaths.VideoFilePath);
                return Result<int>.Failure(mediaAnalysisResult.Exception!);
            }

            var mediaAnalysis = mediaAnalysisResult.Value!;

            var isAudioFile = mediaAnalysis.IsAudioFile();
            var hasAudio = mediaAnalysis.HasAudio();
            var hasVideo = mediaAnalysis.HasVideo();

            this.logger.LogInformation(
                "Basic media info for asset {assetId}. Duration: {duration} | Format: {format} | BitRate: {bitRate} | IsAudioFile: {isAudioFile} | HasAudioStream: {hasAudio} | HasVideoStream: {hasVideo}",
                message.AssetId,
                mediaAnalysis.Duration,
                mediaAnalysis.Format.FormatName,
                mediaAnalysis.Format.BitRate,
                isAudioFile,
                hasAudio,
                hasVideo);

            if (!isAudioFile)
            {
                this.logger.LogInformation("Getting thumbnail for asset {assetId}...", message.AssetId);
                await GetThumbnailAsync(
                        encodingPaths.VideoFilePath,
                        encodingPaths.ThumbnailPath,
                        this.appSettings.EncoderSettings.ThumbnailHeight,
                        mediaAnalysis.Duration,
                        MediaEncodingConstants.DefaultThumbnailPercentage)
                    .ConfigureAwait(false);
            }

            this.telemetryClient.TrackEvent("FFMpegEncoding", new Dictionary<string, string>() { { "AssetId", message.AssetId } });
            await this.TranscodeAsync(
                    message.AssetId,
                    encodingPaths,
                    mediaAnalysis,
                    progressTracker.UpdateEncodingProgress,
                    cancellationToken)
                .ConfigureAwait(false);

            await this.UploadOutputAssetsAsync(
                    message.AssetId,
                    message.OutputAssetContainer,
                    encodingPaths,
                    progressTracker.UpdateUploadProgress,
                    cancellationToken)
                .ConfigureAwait(false);

            this.logger.LogInformation("Finished upload process for asset {assetId} to storage {destinationStorageAccount}", message.AssetId, azureStorageHelper.AccountName);

            await ProcessSuccessEncodingStatusAsync(activeJob, !isAudioFile).ConfigureAwait(false);

            return Result<int>.Success(0);
        }
        catch (Exception ex)
        {
            this.logger.LogError(ex, "An error occurred while processing the message for asset {assetId}, removing the active media job", message.AssetId);
            await this.HandleFinalEncodingStatusAsync(activeJob.AssetID, ActiveMediaJobEncodingStatus.ERROR)
                .ConfigureAwait(false);

            return Result<int>.Failure(ex);
        }
    }

    /// <summary>
    /// Processes active media jobs that are in a Finished state.
    /// </summary>
    /// <param name="activeJob"> active media job </param>
    /// <param name="isVideoFile"> whether the file is video or not </param>
    private async Task ProcessSuccessEncodingStatusAsync(ActiveMediaJobDto activeJob, bool isVideoFile)
    {
        var activeLesson = await this.dataAccessFactory.GetLessonInstance().GetAsync(activeJob.LessonId)
            .ConfigureAwait(false);
        this.logger.LogInformation("Lesson Data - DownloadUrl {DownloadUrl} - ThumbnailUrl {ThumbnailUrl} - Url: {Url} - VideoAsset: {VideoAsset}", activeLesson.DownloadUrl, activeLesson.ThumbnailUrl, activeLesson.Url, activeLesson.VideoAsset);

        int courseId = this.dataAccessFactory.GetCourseItemInstance().GetCourseIdByCourseItemId(activeLesson.CourseItemId);

        this.logger.LogInformation("Updating Lesson Urls (Url, PlaybackUrl, DownloadUrl, ThumbnailUrl, VideoAsset)");

        // The assetId is obtained by parsing the AssetID property of the ActiveMediaJob (e.g. "AssetID:input-1ef56fd6-6b8a-479e-9682-ad220c314d40")
        var assetId = activeJob.AssetID[14..];
        string url = MediaAssetsHelper.GetDashManifestUrl(assetId);
        string playbackUrl = MediaAssetsHelper.GetDashManifestUrl(assetId);
        string downloadUrl = MediaAssetsHelper.GetDownloarUrl(assetId);
        string thumbnailUrl = isVideoFile ? MediaAssetsHelper.GetThumbnailUrl(assetId) : string.Empty;

        // Store the input and output asset ids.
        string videoAsset = JsonConvert.SerializeObject(new MediaAsset
        {
            InputMediaAssetName = activeJob.AssetID[8..],
            ThumbnailAssetName = isVideoFile ? MediaAssetsHelper.GetOutputRelativePath(assetId) : string.Empty,
            OutputMediaAssetName = MediaAssetsHelper.GetOutputRelativePath(assetId),
        });

        await this.dataAccessFactory.GetLessonInstance().UpdateLessonUrlsAsync(courseId, activeLesson.LessonId, url, playbackUrl, downloadUrl, isVideoFile, thumbnailUrl, videoAsset)
            .ConfigureAwait(false);
        this.logger.LogInformation("Updated Lesson in Database");

        await this.HandleFinalEncodingStatusAsync(activeJob.AssetID, ActiveMediaJobEncodingStatus.FINISHED)
            .ConfigureAwait(false);
    }

    private async Task HandleFinalEncodingStatusAsync(string assetId, ActiveMediaJobEncodingStatus status)
    {
        this.logger.LogInformation("Updating the status of the asset {assetId} to {status}", assetId, status);
        await this.dataAccessFactory.GetActiveMediaJobsInstance().UpdateEncodingStatusAsync(assetId, status)
            .ConfigureAwait(false);

        // Admin UI depends on the final job state to refresh the page. Hence when a job
        // is finished, it is not instantly removed from the active media jobs table, to
        // provide UI with sufficient time to observe a finished state in its subsequent
        // polls and auto-refresh without having the admin to do it manually.
        await Task.Delay(60000).ConfigureAwait(false);

        this.logger.LogInformation("Removing the active media job with asset id {assetId}", assetId);
        await this.dataAccessFactory.GetActiveMediaJobsInstance().DeleteActiveMediaJobAsync(assetId)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Waits for the input blob copy operation to complete.
    /// </summary>
    /// <param name="containerName">Container name.</param>
    /// <param name="blobName">Blob name.</param>
    /// <returns>Task. Result of the task contains the blob properties.</returns>
    private async Task<Result<BlobProperties>> WaitForBlobCopyAsync(string containerName, string blobName)
    {
        while (true)
        {
            var blobProperties = await this.azureStorageHelper.GetBlobPropertiesAsync(containerName, blobName)
                .ConfigureAwait(false);

            if (!blobProperties.BlobCopyStatus.HasValue)
            {
                return Result<BlobProperties>.Failure(new InvalidOperationException($"Unable to verify blob copy status for {containerName}/{blobName}"));
            }

            switch (blobProperties.BlobCopyStatus.Value)
            {
                case CopyStatus.Failed:
                case CopyStatus.Aborted:
                    return Result<BlobProperties>.Failure(new InvalidOperationException($"Blob copy failed for {containerName}/{blobName}"));

                case CopyStatus.Pending:
                    this.logger.LogInformation("Waiting for copy operation of {containerName}/{blobName}", containerName, blobName);
                    break;

                case CopyStatus.Success:
                    this.logger.LogInformation("Blob copy succeeded for {containerName}/{blobName}", containerName, blobName);
                    return Result<BlobProperties>.Success(blobProperties);
            }

            await Task.Delay(1000)
                .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Gets the message from the queue.
    /// </summary>
    /// <returns> The encoding job message </returns>
    private async Task<Result<EncodingJobMessage, Exception>> ReceiveMessageAsync()
    {
        try
        {
            this.logger.LogInformation("Receiving encoding job message...");
            var rawMessage = await this.serviceBusReceiver.ReceiveMessageAsync()
                .ConfigureAwait(false);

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
            var activeMediaJob = await this.dataAccessFactory.GetActiveMediaJobsInstance()
                .GetByAssetIdAsync(assetId)
                .ConfigureAwait(false);

            if (activeMediaJob is null)
            {
                return Result<ActiveMediaJobDto>.Failure(new Exception($"No active job found for asset {assetId}"));
            }

            return Result<ActiveMediaJobDto>.Success(activeMediaJob);
        }
        catch (Exception ex)
        {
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
        var blobSasToken = await this.azureStorageHelper.GenerateBlobSasTokenAsync(destinationContainer, true)
            .ConfigureAwait(false);

        if (!string.IsNullOrEmpty(this.appSettings.AzureStorageSettings.FileShareName))
        {
            this.logger.LogInformation("Getting az copy params to upload from file share to storage");

            var fileShareSasToken = this.azureStorageHelper.GenerateFileShareSasToken();
            var fromFileShareToBlobParams = new AzCopyParams
            {
                FromTo = AzCopyFromTo.FileShareToBlob,
                StorageAccountName = this.azureStorageHelper.AccountName,
                SourceFilesPath = Path.Combine(encodingPaths.FileShareOutputPath, "*"),
                SourceContainerName = this.appSettings.AzureStorageSettings.FileShareName,
                SourceSASToken = fileShareSasToken,
                DestinationContainerName = destinationContainer,
                DestinationSASToken = blobSasToken,
            };

            return fromFileShareToBlobParams;
        }

        this.logger.LogInformation("Getting az copy params to upload from volume to storage");
        var fromLocalToBlobParams = new AzCopyParams
        {
            FromTo = AzCopyFromTo.LocalToBlob,
            StorageAccountName = this.azureStorageHelper.AccountName,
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
            await this.azureStorageHelper.DeleteBlobAsync(ClientUploadContainer, ClientUploadContainer, copySource)
                .ConfigureAwait(false);
        }
        catch (RequestFailedException ex)
        {
            this.logger.LogError(ex, "Unable to delete source blob");
        }
    }

    private EncodingJobProgress SetupProgressTracker(IActiveMediaJobs activeJobsDataObj, string assetId)
    {
        var progressTracker = new EncodingJobProgress(
            progressNotificationSecondsInterval: this.appSettings.EncoderSettings.ProgressNotificationSecondsInterval,
            progressNotificationPercentageInterval: this.appSettings.EncoderSettings.ProgressNotificationPercentageInterval);

        progressTracker.OnCombinedProgressIntervalElapsed += async (progress) =>
        {
            progress = Math.Round(progress, 2);

            this.logger.LogInformation("Updating encoding progress for job {assetId} to {progress}", assetId, progress);
            await activeJobsDataObj.UpdateEncodingProgressAsync(assetId, progress)
                .ConfigureAwait(false);
        };

        return progressTracker;
    }

    private async Task DownloadFileAsync(
        string containerName,
        string fileName,
        string downloadPath,
        Action<double> downloadProgressHandler,
        CancellationToken cancellationToken)
    {
        var downloadProgress = new Progress<double>(downloadProgressHandler);
        await this.azureStorageHelper.DownloadBlobFileToLocalDirAsync(
                containerName: containerName,
                blobName: fileName,
                downloadPath: downloadPath,
                progress: downloadProgress,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task TranscodeAsync(
        string assetId,
        EncodingPaths localPathResolver,
        IMediaAnalysis mediaAnalysis,
        Action<double> onPercentageProgress,
        CancellationToken cancellationToken)
    {
        // Get FFMpeg processor
        this.logger.LogInformation("Getting FFMpeg processor for asset {assetId}...", assetId);
        var processor = FFMpegArgumentProcessorHelper.GetProcessor(
            localPathResolver.VideoFilePath,
            localPathResolver.DashManifestOutputFilePath,
            localPathResolver.Mp4DownloadVideoPath,
            this.appSettings.EncoderSettings,
            mediaAnalysis);

        this.logger.LogInformation("FFMpeg arguments for asset {assetId}: {arguments}", assetId, processor.Arguments);

        if (this.appSettings.EncoderSettings.LogFFMpegOutputToStdOut)
        {
            // FFMpeg process sends its output to the stderr stream
            processor.NotifyOnError(data => logger.LogInformation("[FFMpeg]: {data}", data));
        }

        // Set progress notification event handler
        processor.NotifyOnProgress(onPercentageProgress, mediaAnalysis.Duration);

        this.logger.LogInformation("Starting FFMpeg encoding process for asset {assetId}...", assetId);

        await processor.ProcessAsynchronously(throwOnError: true)
            .ConfigureAwait(false);

        this.logger.LogInformation("Finished FFMpeg encoding process for asset {assetId}...", assetId);
        this.logger.LogInformation("Waiting for file to be ready for upload...");

        await Task.Delay(5000, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task UploadOutputAssetsAsync(
        string assetId,
        string outputAssetContainer,
        EncodingPaths localPathResolver,
        Action<double> onUploadProgress,
        CancellationToken cancellationToken)
    {
        this.logger.LogInformation("Starting upload process for asset {assetId}", assetId);

        var azCopyParams = await this.GetAzCopyParamsAsync(outputAssetContainer, localPathResolver)
            .ConfigureAwait(false);

        var azCopyProgress = new Progress<double>(onUploadProgress);
        await this.azCopyHelper.ExecuteAzCopyAsync(azCopyParams, azCopyProgress, cancellationToken)
            .ConfigureAwait(false);
    }
}
