// <copyright file="Rendition.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using Microsoft.Azure.Management.Media.Models;

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// Rendition/preset class.
    /// </summary>
    public class Rendition
    {
        /// <summary>
        /// Resolution of the video preset. It represents the height of the video. 
        /// When this value is configured in the preset, the process will retain the aspect audio and discard the width and height, otherwise, you must configure the width and height values.
        /// FFMpeg parameter example: [v0]scale=w=-1:h={resolution}[v0out];
        /// </summary>
        public int? Resolution { get; set; }

        /// <summary>
        /// Width of the video. Configure when the width of the rendition, will be discarded if the resolution is configured.
        /// FFMpeg parameter example: [v0]scale=w={width}:h={height}[v0out];
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// Height of the video. Configure when the height of the rendition, will be discarded if the resolution is configured.
        /// FFMpeg parameter example: [v0]scale=w={width}:h={height}[v0out];
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// Name of the rendition. Used as an alias for a video stream in the FFMpeg command.
        /// <see cref="Rendition.Alias"/>
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Frame rate of the video.
        /// FFMpeg parameter example: -r {frameRate}
        /// </summary>
        public double? FrameRate { get; set; }

        /// <summary>
        /// Expected bitrate for the video.
        /// FFMpeg parameter example: -b:v {bitRateExpected}
        /// </summary>
        public string? BitRateExpected { get; set; }

        /// <summary>
        /// Maximum bitrate. If we set the min and max rate with the same value, the bitrate will always be (roughly) the same, even if it is not needed. For constant bitrate.
        /// FFMpeg parameter example: -maxrate {bitRateMax}
        /// </summary>
        public string? BitRateMax { get; set; }

        /// <summary>
        /// Minimum bitrate. If we set the min and max rate with the same value, the bitrate will always be (roughly) the same, even if it is not needed. For constant bitrate.
        /// FFMpeg paramter example: -minrate {bitRateMin}
        /// </summary>
        public string? BitRateMin { get; set; }

        /// <summary>
        /// Buffer size. Depends on the profile level of the video being encoded. Set only if you're encoding for a hardware device.
        /// FFmpeg parameter example: -bufsize {bufferSize}
        /// </summary>
        public string? BufferSize { get; set; }

        /// <summary>
        /// Encoder preset. ultrafast, superfast, veryfast, faster, fast, medium (used as default preset), slow, slower, veryslow.
        /// FFmpeg parameter example: -preset {preset}
        /// </summary>
        public string? Preset { get; set; }

        /// <summary>
        /// Minimum keyint interval (GOP length), the minimum distance between I-frames.
        /// Recommended default: 25
        /// FFmpeg parameter example: -keyint_min {keyIntMin}
        /// </summary>
        public int? KeyIntMin { get; set; }

        /// <summary>
        /// Keyframe interval, also known as GOP length. This determines the maximum distance between I-frames. 
        /// Very high GOP lengths will result in slightly more efficient compression but will make seeking in the video somewhat more difficult.
        /// Recommended default: 250
        /// FFmpeg parameter example: -g {keyInt}
        /// </summary>
        public int? KeyInt { get; set; }

        /// <summary>
        /// Adjusts the sensitivity of x264's scene cut detection. Rarely needs to be adjusted.
        /// Recommended default: 40
        /// FFmpeg parameter example: -sc_threshold {scTreshold}
        /// </summary>
        public int? ScTreshold { get; set; }

        /// <summary>
        /// Sets the encoding profile for a H264 codec. baseline, main, high.
        /// FFmpeg parameter example: -profile {profile}
        /// </summary>
        public string? Profile { get; set; }

        /// <summary>
        /// Sets the level of the H264 codec. The level defines the maximum capabilities or limitations of the codec in terms of resolution, bit rate, frame rate, and other features.
        /// FFmpeg parameter example: -level {level}
        /// </summary>
        public string? Level { get; set; }

        /// <summary>
        /// Sets the maximum number of concurrent B-frames that x264 can use.
        /// Default: 3
        /// FFmpeg parameter example: -bf {bFrames}
        /// </summary>
        public int? BFrames { get; set; }

        /// <summary>
        /// Sets the strategy used by x264 to decide when to use B-frames.
        /// FFmpeg parameter example: -b_strategy {adaptiveBFrame}
        /// </summary>
        public int? AdaptiveBFrame { get; set; }

        /// <summary>
        /// Sets the number of slices used by x264, and forces rectangular slices.
        /// FFmpeg parameter example: -slices {slices}
        /// </summary>
        public int? Slices { get; set; }

        /// <summary>
        /// Sets the number of reference frames each P-frame can use. The range is from 0-16.
        /// Default: 3
        /// FFmpeg parameter example: -refs {referenceFrames}
        /// </summary>
        public int? ReferenceFrames { get; set; }

        /// <summary>
        /// Sets the entropy encoder.
        /// FFmpeg parameter example: -coder {entropyEncoder}
        /// </summary>
        public string? EntropyEncoder { get; set; }

        /// <summary>
        /// Gets the alies used to name a video stream in ffmpeg command.
        /// Example: v{alias}
        /// </summary>
        public string Alias => GetAlias();

        /// <summary>
        /// Gets the video stream alias based on the configured properties.
        /// </summary>
        /// <returns> alias </returns>
        private string GetAlias()
        {
            if (!string.IsNullOrWhiteSpace(this.Name))
            {
                return MediaEncodingConstants.AliasV + this.Name;
            }

            if (this.Resolution.HasValue)
            {
                return MediaEncodingConstants.AliasV + this.Resolution;
            }

            return MediaEncodingConstants.AliasV + this.Height;
        }
    }
}
