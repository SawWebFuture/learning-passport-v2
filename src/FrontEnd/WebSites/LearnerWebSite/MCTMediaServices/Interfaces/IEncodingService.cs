// <copyright file="IEncodingService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTMediaServices.Interfaces;

using System.Threading.Tasks;

/// <summary>
/// IEncodingService interface.
/// </summary>
public interface IEncodingService
{
    /// <summary>
    /// Starts the encoding of the media file.
    /// </summary>
    /// <returns>Task.</returns>
    Task EncodeAsync(
        string assetId,
        string inputBlobUrl,
        int lessonId);
}
