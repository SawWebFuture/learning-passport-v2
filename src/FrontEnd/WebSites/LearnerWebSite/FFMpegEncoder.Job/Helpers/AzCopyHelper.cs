// <copyright file="AzCopyHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Diagnostics;
using System.Text.RegularExpressions;
using FFMpegEncoder.Job.Models;
using Microsoft.Learning.Mlx.Models;
using Microsoft.Learning.Mlx.Models.Enums;

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// AzCopy Helper class.
    /// </summary>
    public class AzCopyHelper
    {
        private const string LogFileExpression = "Log file is located at:";
        private readonly ILogger<AzCopyHelper> logger;

        /// <summary>
        /// AzCopyHelper constructor.
        /// </summary>
        /// <param name="logger"> logger instance. </param>
        public AzCopyHelper(ILogger<AzCopyHelper> logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Executes AzCopy command.
        /// </summary>
        /// <param name="azCopyParams"> params for the AzCopy command. </param>
        /// <param name="progress"> handler for progress tracking. </param>
        /// <param name="cancellationToken"> cancellationToken. </param>
        /// <returns> None </returns>
        public async Task ExecuteAzCopyAsync(
            AzCopyParams azCopyParams,
            IProgress<double> progress,
            CancellationToken cancellationToken)
        {
            var command = GetAzCopyCommand(azCopyParams);
            var logPath = string.Empty;

            using (var process = new Process())
            {
                process.StartInfo.FileName = "azcopy";

                process.StartInfo.Arguments = command;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();
                using (cancellationToken.Register(() => process.Kill()))
                {
                    var outputTask = Task.Run(async () =>
                    {
                        while (!process.StandardOutput.EndOfStream)
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            string azCopyLogLine = await process.StandardOutput.ReadLineAsync();
                            
                            if (!string.IsNullOrEmpty(azCopyLogLine))
                            {
                                logger.LogInformation("AzCopy: {azCopyLogLine}", azCopyLogLine);

                                // Check if azCopyLogLine contains Log file is located at:
                                if (azCopyLogLine.Contains(LogFileExpression))
                                {
                                    logPath = azCopyLogLine.Split(LogFileExpression)[1].Trim();
                                }

                                var progressRegex = new Regex(@"^\s*(\d+\.\d+)\s*%");
                                var match = progressRegex.Match(azCopyLogLine);
                                if (match.Success)
                                {
                                    if (double.TryParse(match.Groups[1].Value, out double percentage))
                                    {
                                        progress.Report(percentage);
                                    }
                                }
                            }
                        }
                    });

                    string error = await process.StandardError.ReadToEndAsync();

                    await Task.WhenAll(outputTask);

                    cancellationToken.ThrowIfCancellationRequested();
                    await process.WaitForExitAsync(cancellationToken);

                    if (process.ExitCode != 0)
                    {
                        logger.LogError("AzCopy exited with code {exitCode}. Error: {error}", process.ExitCode, error);
                        throw new Exception($"AzCopy exited with code {process.ExitCode}. Error: {error}");
                    }
                    else
                    {
                        logger.LogInformation("AzCopy executed successfully.");
                    }
                }
            }

            if (!string.IsNullOrEmpty(logPath))
            {
                logger.LogInformation("AzCopy log file: {logPath}", logPath);

                // New process to upload the log file to the storage account
                var logUploadCommand = GetUploadLogAzCopyCommand(logPath, azCopyParams);

                using (var process = new Process())
                {
                    process.StartInfo.FileName = "azcopy";

                    process.StartInfo.Arguments = logUploadCommand;
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true;
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.CreateNoWindow = true;

                    process.Start();
                    await process.WaitForExitAsync(cancellationToken);

                    if (process.ExitCode != 0)
                    {
                        logger.LogError("AzCopy log upload exited with code {exitCode}.", process.ExitCode);
                    }
                    else
                    {
                        logger.LogInformation("AzCopy log uploaded successfully.");
                    }
                }
            }
        }

        /// <summary>
        /// Gets the AzCopy command based on the AzCopyParams.
        /// </summary>
        /// <param name="azCopyParams"> AzCopy params. </param>
        /// <returns> The command as a string. </returns>
        private string GetAzCopyCommand(AzCopyParams azCopyParams)
        {
            var command = azCopyParams.FromTo switch
            {
                AzCopyFromTo.LocalToBlob => GetLocalToBlobCommand(azCopyParams),
                AzCopyFromTo.FileShareToBlob => GetFileShareToBlobCommand(azCopyParams),
                _ => throw new ArgumentException("Invalid AzCopyFromTo value", nameof(azCopyParams.FromTo)),
            };
            return command;
        }

        /// <summary>
        /// Gets the AzCopy command for copying from local to blob.
        /// </summary>
        /// <param name="azCopyParams"> AzCopy params.</param>
        /// <returns> The command as a string. </returns>
        private string GetLocalToBlobCommand(AzCopyParams azCopyParams)
        {
            var sourceUrl = azCopyParams.SourceFilesPath;
            var destinationUrl = string.Format(MediaEncodingConstants.StorageContainerUrlWithSASFormat, azCopyParams.StorageAccountName, azCopyParams.DestinationContainerName, azCopyParams.DestinationSASToken);
            var command = string.Format(MediaEncodingConstants.LocalToBlobCommand, sourceUrl.Replace("\\", "/"), destinationUrl.Replace("\\", "/"));
            logger.LogInformation("AzCopy command: {command}", command.Replace(azCopyParams.DestinationSASToken, "****"));

            return command;
        }

        /// <summary>
        /// Gets the AzCopy command for copying from file share to blob.
        /// </summary>
        /// <param name="azCopyParams"> AzCopy params.</param>
        /// <returns> The command as a string. </returns>
        private string GetFileShareToBlobCommand(AzCopyParams azCopyParams)
        {
            string sourceUrl = string.Format(MediaEncodingConstants.FileShareUrlWithSASFormat, azCopyParams.StorageAccountName, azCopyParams.SourceContainerName, azCopyParams.SourceFilesPath, azCopyParams.SourceSASToken);
            string destinationUrl = string.Format(MediaEncodingConstants.StorageContainerUrlWithSASFormat, azCopyParams.StorageAccountName, azCopyParams.DestinationContainerName, azCopyParams.DestinationSASToken);
            string command = string.Format(MediaEncodingConstants.FileShareToBlobCommand, sourceUrl.Replace("\\", "/"), destinationUrl.Replace("\\", "/"));
            logger.LogInformation("AzCopy command: {command}", command.Replace(azCopyParams.SourceSASToken, "****").Replace(azCopyParams.DestinationSASToken, "****"));

            return command;
        }

        /// <summary>
        /// Gets the AzCopy command for uploading the log file to the storage account.
        /// </summary>
        /// <param name="logPath"> the path to the log file. </param>
        /// <param name="azCopyParams"> AzCopy params.</param>
        /// <returns> The command as a string. </returns>
        private string GetUploadLogAzCopyCommand(string logPath, AzCopyParams azCopyParams)
        {
            var destinationUrl = string.Format(MediaEncodingConstants.StorageContainerUrlWithSASFormat, azCopyParams.StorageAccountName, azCopyParams.DestinationContainerName, azCopyParams.DestinationSASToken);
            var command = string.Format(MediaEncodingConstants.UploadLogAzCopyCommand, logPath, destinationUrl.Replace("\\", "/"));
            logger.LogInformation("AzCopy log command: {command}", command.Replace(azCopyParams.DestinationSASToken, "****"));

            return command;
        }
    }
}
