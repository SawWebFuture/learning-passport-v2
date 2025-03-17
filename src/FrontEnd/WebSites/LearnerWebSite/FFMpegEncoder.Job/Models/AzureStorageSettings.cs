// <copyright file="AzureStorageSettings.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.Commons;

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// AzureStorageSettings class.
    /// </summary>
    public class AzureStorageSettings
    {
        /// <summary>
        /// Azure Storage connection string.
        /// </summary>
        public string ConnectionString { get; set; } = Secrets.GetStorageConnectionString();

        /// <summary>
        /// Name of the file share where the encoding output will be stored.
        /// </summary>
        public string FileShareName { get; set; } = string.Empty;
    }
}
