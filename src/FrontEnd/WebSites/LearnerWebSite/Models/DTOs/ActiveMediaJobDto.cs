// <copyright file="ActiveMediaJobDto.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models;

using System;

/// <summary>
/// Active Media Job Data Transfer Object.
/// </summary>
public class ActiveMediaJobDto
{
    /// <summary>
    /// Gets or sets the unique identifier for the media job.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the asset identifier.
    /// </summary>
    public string AssetID { get; set; }

    /// <summary>
    /// Gets or sets the job identifier.
    /// </summary>
    public string JobId { get; set; }

    /// <summary>
    /// Gets or sets the lesson identifier.
    /// </summary>
    public int LessonId { get; set; }

    /// <summary>
    /// Gets or sets the progress of the thumbnail task.
    /// </summary>
    public double ThumbnailTaskProgress { get; set; }

    /// <summary>
    /// Gets or sets the progress of the encoding task.
    /// </summary>
    public double EncodingTaskProgress { get; set; }

    /// <summary>
    /// Gets or sets the identifier for the thumbnail task.
    /// </summary>
    public string ThumbnailTaskId { get; set; }

    /// <summary>
    /// Gets or sets the identifier for the encoding task.
    /// </summary>
    public string EncodingTaskId { get; set; }

    /// <summary>
    /// Gets or sets the type of the job.
    /// </summary>
    public byte JobType { get; set; }

    /// <summary>
    /// Gets or sets the status of the thumbnail task.
    /// </summary>
    public string ThumbnailStatus { get; set; }

    /// <summary>
    /// Gets or sets the status of the encoding task.
    /// </summary>
    public string EncodingStatus { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the job was created.
    /// </summary>
    public DateTime CreateDateTime { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the job was last updated.
    /// </summary>
    public DateTime LastUpdateDateTime { get; set; }
}
