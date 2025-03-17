// <copyright file="EncodingJobProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// EncodingJobProgress class. Used to track the progress of an encoding job.
    /// </summary>
    public class EncodingJobProgress
    {
        /// <summary>
        /// Progress of the FFMpeg encoding process.
        /// </summary>
        public double EncodingProgress { get; private set; }

        /// <summary>
        /// Progress of the upload process.
        /// </summary>
        public double UploadProgress { get; private set; }

        /// <summary>
        /// Progress of the download process.
        /// </summary>
        public double DownloadProgress { get; private set; }

        /// <summary>
        /// Event that is triggered when the combined progress changes.
        /// </summary>
        public event Action<double>? OnCombinedProgressChanged;

        /// <summary>
        /// Event that is triggered when the combined progress interval elapses.
        /// </summary>
        public event Func<double, Task>? OnCombinedProgressIntervalElapsed;

        /// <summary>
        /// Weight assigned to the FFMpeg encoding process.
        /// </summary>
        private const double EncodingWeight = 0.8;

        /// <summary>
        /// Weight assigned to the upload process.
        /// </summary>
        private const double UploadWeight = 0.1;

        /// <summary>
        /// Weight assigned to the download process.
        /// </summary>
        private const double DownloadWeight = 0.1;

        /// <summary>
        /// Seconds interval to trigger progress notification.
        /// </summary>
        private readonly int progressNotificationSecondsInterval;

        /// <summary>
        /// Percentage interval to trigger progress notification.
        /// </summary>
        private readonly int progressNotificationPercentageInterval;

        /// <summary>
        /// Last time the progress was tracked.
        /// </summary>
        private DateTime LastTrackedTime { get; set; } = DateTime.Now;

        /// <summary>
        /// Last tracked progress.
        /// </summary>
        private double LastTrackedProgress { get; set; } = 0;

        /// <summary>
        /// Initializes a new instance of the <see cref="EncodingJobProgress"/> class.
        /// </summary>
        /// <param name="progressNotificationSecondsInterval"> seconds interval to trigger progress notification. </param>
        /// <param name="progressNotificationPercentageInterval"> seconds interval to trigger progress notification. </param>
        public EncodingJobProgress(int progressNotificationSecondsInterval, int progressNotificationPercentageInterval)
        {
            this.progressNotificationPercentageInterval = progressNotificationPercentageInterval;
            this.progressNotificationSecondsInterval = progressNotificationSecondsInterval;
        }

        /// <summary>
        /// Updates the FFMpeg encoding progress.
        /// </summary>
        /// <param name="progress"> current progress. </param>
        public void UpdateEncodingProgress(double progress)
        {
            EncodingProgress = progress;
            UpdateCombinedProgress();
        }

        /// <summary>
        /// Updates the download progress.
        /// </summary>
        /// <param name="progress"> current progress. </param>
        public void UpdateDownloadProgress(double progress)
        {
            DownloadProgress = progress;
            UpdateCombinedProgress();
        }

        /// <summary>
        /// Updates the upload progress.
        /// </summary>
        /// <param name="progress"> current progress. </param>
        public void UpdateUploadProgress(double progress)
        {
            UploadProgress = progress;
            UpdateCombinedProgress();
        }

        /// <summary>
        /// Updates the combined progress.
        /// </summary>
        private void UpdateCombinedProgress()
        {
            double combinedProgress = (EncodingProgress * EncodingWeight) + (UploadProgress * UploadWeight) + (DownloadProgress * DownloadWeight);
            OnCombinedProgressChanged?.Invoke(combinedProgress);
            var elapsedTime = DateTime.Now - LastTrackedTime;
            if (elapsedTime >= TimeSpan.FromSeconds(progressNotificationSecondsInterval) || combinedProgress - LastTrackedProgress >= progressNotificationPercentageInterval)
            {
                LastTrackedTime = DateTime.Now;
                LastTrackedProgress = combinedProgress;
                OnCombinedProgressIntervalElapsed?.Invoke(combinedProgress);
            }
        }
    }
}
