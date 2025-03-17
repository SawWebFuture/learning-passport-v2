// <copyright file="AbrConfiguration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Commons.Configurations;

/// <summary>
/// Adaptive Bitrate configuration
/// </summary>
public class AbrConfiguration
{
    /// <summary>
    /// Gets or sets a value indicating whether custom screen size restrictions
    /// should be enabled in VoD streaming.
    /// </summary>
    public bool EnableCustomScreenSizeRestrictions { get; set; }

    /// <summary>
    /// Gets or sets the maximum streaming bandwidth restriction in bits/sec.
    /// </summary>
    public int MaxBandwidth { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether adaptive event metrics need to be collected.
    /// </summary>
    public bool EnableAdaptationMetrics { get; set; }
}
