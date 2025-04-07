// <copyright file="AzureStorageSettings.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace CommunityTraining.EncoderJob.Models;

using Microsoft.Learning.Mlx.Commons;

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
