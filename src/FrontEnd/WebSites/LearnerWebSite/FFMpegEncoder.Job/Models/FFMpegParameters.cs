// <copyright file="FFMpegParameters.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// FFMpegParameters class. Used to store FFMpeg parameters.
    /// </summary>
    public class FFMpegParameters
    {
        /// <summary>
        /// FFMpeg encoder parameters dictionary. Used top map the key of a rendition/preset to the corresponding FFMpeg parameter.
        /// </summary>
        public static Dictionary<string, string> VideoEncoderParameters = new Dictionary<string, string>
        {
            { "FrameRate", "r" },
            { "BitRateExpected", "b" },
            { "BitRateMax", "maxrate" },
            { "BitRateMin", "minrate" },
            { "BufferSize", "bufsize" },
            { "Preset", "preset" },
            { "KeyIntMin", "keyint_min" },
            { "KeyInt", "g" },
            { "ScTreshold", "sc_threshold" },
            { "Profile", "profile" },
            { "Level", "level" },
            { "BFrames", "bf" },
            { "AdaptiveBFrame", "b_strategy" },
            { "Slices", "slices" },
            { "ReferenceFrames", "refs" },
            { "EntropyEncoder", "coder" }
        };
    }
}
