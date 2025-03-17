// <copyright file="ActiveMediaJobProfile.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Learning.Mlx.DataAccess.Entities;
using Microsoft.Learning.Mlx.Models;

namespace Microsoft.Learning.Mlx.DAL.Mapping;

/// <summary>
/// Extensions for ActiveMediaJobs entity.
/// </summary>
public static class ActiveMediaJobProfile
{
    /// <summary>
    /// Convert active media job entity to DTO.
    /// </summary>
    /// <param name="job">ActiveMediaJob entity.</param>
    /// <returns>ActiveMediaJobDto object.</returns>
    public static ActiveMediaJobDto ToDto(this ActiveMediaJobs job)
    {
        return new ActiveMediaJobDto
        {
            Id = job.Id,
            AssetID = job.AssetID,
            JobId = job.JobId,
            LessonId = job.LessonId ?? 0,
            ThumbnailTaskProgress = job.ThumbnailTaskProgress,
            EncodingTaskProgress = job.EncodingTaskProgress,
            ThumbnailTaskId = job.ThumbnailTaskId,
            EncodingTaskId = job.EncodingTaskId,
            JobType = job.JobType,
            ThumbnailStatus = job.ThumbnailStatus,
            EncodingStatus = job.EncodingStatus,
            CreateDateTime = job.CreateDateTime,
            LastUpdateDateTime = job.LastUpdateDateTime
        };
    }
}
