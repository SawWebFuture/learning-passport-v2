// <copyright file="EncodingJobMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Encoding;

/// <summary>
/// Represents a message queue for FFMpeg jobs.
/// </summary>
public class EncodingJobMessage
{
    /// <summary>
    /// Gets or sets the file name.
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// Gets or sets the job name.
    /// </summary>
    public string JobName { get; set; }

    /// <summary>
    /// Gets or sets the output asset container name.
    /// </summary>
    public string OutputAssetContainer { get; set; }

    /// <summary>
    /// Gets or sets the input asset container name.
    /// </summary>
    public string InputAssetContainer { get; set; }

    /// <summary>
    /// Gets or sets the asset id.
    /// </summary>
    public string AssetId => $"AssetID:{InputAssetContainer}";
}
