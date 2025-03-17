// <copyright file="FFMpegArgumentProcessorHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Text;
using FFMpegCore;
using FFMpegEncoder.Job.Models;
using Microsoft.Learning.Mlx.MCTMediaServices;

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// FFMpegArgumentProcessorHelper class. Used to generate FFMpegArgumentProcessor instances.
    /// </summary>
    public static class FFMpegArgumentProcessorHelper
    {
        /// <summary>
        /// Gets the argument processor.
        /// </summary>
        /// <param name="inputFilePath"> path of the inputFilePath file. </param>
        /// <param name="outputFilePath"> path of the output file. </param>
        /// <param name="mp4DownloadVideoOutputPath"> path for the mp4 video used for download. </param>
        /// <param name="settings"> encoder settings. </param>
        /// <param name="mediaInfo"> infor about the inputFilePath file. </param>
        /// <returns> FFMpegArgumentProcessor </returns>
        public static FFMpegArgumentProcessor GetProcessor(string inputFilePath, string outputFilePath, string mp4DownloadVideoOutputPath, EncoderSettings settings, IMediaAnalysis mediaInfo)
        {
            var isAudioFile = IsAudioFile(mediaInfo);
            if (isAudioFile)
            {
                return GetAudioProcessor(inputFilePath, outputFilePath, mp4DownloadVideoOutputPath, settings, mediaInfo);
            }

            return GetVideoProcessor(inputFilePath, outputFilePath, mp4DownloadVideoOutputPath, settings, mediaInfo);
        }

        /// <summary>
        /// Checks if the media file is an audio file
        /// </summary>
        /// <param name="mediaInfo"> media info of the file. </param>
        /// <returns> bool that indicates if it is an audio file or not. </returns>
        public static bool IsAudioFile(this IMediaAnalysis mediaInfo)
        {
            var isAudioFile = HasAudio(mediaInfo) && !HasVideo(mediaInfo);
            return isAudioFile;
        }

        /// <summary>
        /// Checks if the media file has audio
        /// </summary>
        /// <param name="mediaInfo"> media info of the file. </param>
        /// <returns> bool that indicates if the current file has audio streams. </returns>
        public static bool HasAudio(this IMediaAnalysis mediaInfo)
        {
            var hasAudio = mediaInfo.PrimaryAudioStream != null;
            return hasAudio;
        }

        /// <summary>
        /// Checks if the media file has Video
        /// </summary>
        /// <param name="mediaInfo"> media info of the file. </param>
        /// <returns> bool  that indicates if the current file has video streams. </returns>
        public static bool HasVideo(this IMediaAnalysis mediaInfo)
        {
            var hasAudio = mediaInfo.PrimaryVideoStream != null;
            return hasAudio;
        }

        /// <summary>
        /// Gets the audio processor. Used for audio files.
        /// </summary>
        /// <param name="inputFilePath"> path of the inputFilePath file. </param>
        /// <param name="outputFilePath"> path of the output file. </param>
        /// <param name="mp4DownloadVideoOutputPath"> path for the mp4 video used for download. </param>
        /// <param name="settings"> encoder settings. </param>
        /// <param name="mediaInfo"> infor about the inputFilePath file. </param>
        /// <returns> FFMpegArgumentProcessor </returns>
        private static FFMpegArgumentProcessor GetAudioProcessor(string inputFilePath, string outputFilePath, string mp4DownloadVideoOutputPath, EncoderSettings settings, IMediaAnalysis mediaInfo)
        {
            var bitrate = settings.AudioBitrate;
            var processor = FFMpegArguments.FromFileInput(inputFilePath)
                    .OutputToFile(outputFilePath, true, options => options
                        .WithAudioEncoderOption(bitrate)
                        .WithMP4VideoForDownloadOutputOption(mp4DownloadVideoOutputPath)
                        .WithAudioEncoderOption(bitrate)
                        .WithHlsOutputOption(mediaInfo));

            return processor;
        }

        /// <summary>
        /// Gets the video processor. Used for video files.
        /// </summary>
        /// <param name="inputFilePath"> path of the input file. </param>
        /// <param name="outputFilePath"> path of the output file. </param>
        /// <param name="mp4DownloadVideoOutputPath"> path for the mp4 video used for download. </param>
        /// <param name="settings"> encoder settings. </param>
        /// <param name="mediaInfo"> infor about the input file. </param>
        /// <returns> FFMpegArgumentProcessor </returns>
        private static FFMpegArgumentProcessor GetVideoProcessor(string inputFilePath, string outputFilePath, string mp4DownloadVideoOutputPath, EncoderSettings settings, IMediaAnalysis mediaInfo)
        {
            var processor = FFMpegArguments.FromFileInput(inputFilePath)
                    .OutputToFile(outputFilePath, true, options =>
                        options

                            // Add sections for download video output
                            .WithFilterOption(settings.DownloadVideoPreset ?? settings.Presets.Last(), mediaInfo)
                            .WithVideoEncoderOption(settings.DownloadVideoPreset ?? settings.Presets.Last())
                            .WithAudioEncoderOption(settings.AudioBitrate)
                            .WithMP4VideoForDownloadOutputOption(mp4DownloadVideoOutputPath)

                            // Add sections for HLS/DASH output
                            .WithFilterComplexOption(settings, mediaInfo)
                            .WithVideoMapOptions(settings.Presets)
                            .WithAudioMapOption(settings)
                            .WithHlsOutputOption(mediaInfo));

            return processor;
        }

        /// <summary>
        /// Adds the -filter option for the specific preset and media
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="preset"> preset for basic filter. </param>
        /// <param name="mediaInfo"> media info for basic filter. </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithFilterOption(this FFMpegArgumentOptions options, Rendition preset, IMediaAnalysis mediaInfo)
        {
            options.WithCustomArgument(GetFilterOption(preset, mediaInfo));
            return options;
        }

        /// <summary>
        /// Adds the video encoder option (-c:v) for the specific preset
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="preset"> preset for video encoder. </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithVideoEncoderOption(this FFMpegArgumentOptions options, Rendition preset)
        {
            options.WithCustomArgument(GetVideoEncoderOption(preset));
            return options;
        }

        /// <summary>
        /// Adds the audio encoder option (-c:a) for the specific preset
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="defaultAudioBitRate"> default audio bitrate. </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithAudioEncoderOption(this FFMpegArgumentOptions options, int defaultAudioBitRate)
        {
            options.WithCustomArgument(GetAudioEncoderOption(defaultAudioBitRate));
            return options;
        }

        /// <summary>
        /// Adds the -filter_complex option for the specific presets and media info.
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="settings"> encoder settings. </param>
        /// <param name="mediaInfo"> media info. </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithFilterComplexOption(this FFMpegArgumentOptions options, EncoderSettings settings, IMediaAnalysis mediaInfo)
        {
            options.WithCustomArgument(GetFilterComplexOption(settings.Presets, mediaInfo));
            return options;
        }

        /// <summary>
        /// Adds the -map option for the video streams for the specific presets
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="presets"> encoding presets. </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithVideoMapOptions(this FFMpegArgumentOptions options, List<Rendition> presets)
        {
            options.WithCustomArgument(GetVideoMapOptions(presets));
            return options;
        }

        /// <summary>
        /// Adds the -map option for the audio stream
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="settings"> encoder settings. </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithAudioMapOption(this FFMpegArgumentOptions options, EncoderSettings settings)
        {
            options.WithCustomArgument(GetAudioMapOption(settings.AudioBitrate));
            return options;
        }

        /// <summary>
        /// Adds the output option -f mp4 for the download output
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="outputPath"> path of the MP4 video output </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithMP4VideoForDownloadOutputOption(this FFMpegArgumentOptions options, string outputPath)
        {
            options.WithCustomArgument(GetMP4VideoForDownloadOutputOption(outputPath));
            return options;
        }

        /// <summary>
        /// Adds the output option for HLS/DASH output -f dash
        /// </summary>
        /// <param name="options"> FFMpegArgumentOptions instance. </param>
        /// <param name="mediaInfo"> media info of the file to be processed/encoded. </param>
        /// <returns> FFMpegArgumentOptions </returns>
        private static FFMpegArgumentOptions WithHlsOutputOption(this FFMpegArgumentOptions options, IMediaAnalysis mediaInfo)
        {
            options.WithCustomArgument(GetHlsOutputOption());
            return options;
        }

        /// <summary>
        /// Gets the basic filter option for the the specific preset and media
        /// </summary>
        /// <param name="preset"> preset. </param>
        /// <param name="mediaInfo"> media info. </param>
        /// <returns> filter option </returns>
        private static string GetFilterOption(Rendition preset, IMediaAnalysis mediaInfo)
        {
            var baseFilter = MediaEncodingConstants.BaseFilter;
            var scale = GetScaleForFilterOption(preset);
            var format = GetFormatForFilterOption(mediaInfo);

            if (string.IsNullOrEmpty(format))
            {
                return string.Format(MediaEncodingConstants.BaseFilterWithoutFormatFilter, baseFilter, scale);
            }

            return string.Format(MediaEncodingConstants.BaseFilterWithFormatFilter, baseFilter, format, scale);
        }

        /// <summary>
        /// Gets the scale parameter for the filter option based on the preset settings.
        /// </summary>
        /// <param name="preset"> preset </param>
        /// <returns> scale parameter </returns>
        private static string GetScaleForFilterOption(Rendition preset)
        {
            if (preset.Resolution.HasValue)
            {
                return string.Format(MediaEncodingConstants.ScaleFilterWithResolutionFormat, preset.Resolution);
            }

            return string.Format(MediaEncodingConstants.ScaleFilterWithWidthFormat, preset.Width, preset.Height);
        }

        /// <summary>
        /// Gets the format parameter for the filter/filter complex option based on the media info pixel format.
        /// This is used to convert the pixel format to yuv420p if it is not already in that format.
        /// 
        /// NOTE: This is a quick fix for the pixel format issue we found wiht .dv videos, but that 
        /// might happen in videos that are not in yuv420p format.
        /// </summary>
        /// <param name="mediaInfo"> media info </param>
        /// <returns> format parameter </returns>
        private static string GetFormatForFilterOption(IMediaAnalysis mediaInfo)
        {
            if (mediaInfo.PrimaryVideoStream?.PixelFormat == MediaEncodingConstants.Pixel420p)
            {
                return string.Empty;
            }

            return MediaEncodingConstants.Pixel420pFormat;
        }

        /// <summary>
        /// Gets the video encoder option (-c:v) for the specific preset
        /// </summary>
        /// <param name="preset"> preset. </param>
        /// <param name="stream"> stream. </param>
        /// <returns> video encoder option </returns>
        private static string GetVideoEncoderOption(Rendition preset, int? stream = null)
        {
            var parameters = GetVideoParameters(preset, stream);
            var filter = "-c";
            if (stream.HasValue)
            {
                var streamFilter = string.Format(MediaEncodingConstants.StreamFilterFormat, stream);
                filter += streamFilter;
            }

            var filterWithParams = string.Format(MediaEncodingConstants.FilterWithParamsFormat, parameters);
            filter += filterWithParams;
            return filter;
        }

        /// <summary>
        /// Gets the FFMpeg video parmeters for the specifc preset
        /// </summary>
        /// <param name="preset"> preset </param>
        /// <returns> video parameters </returns>
        private static string GetVideoParameters(Rendition preset, int? stream = null)
        {
            var properties = preset.GetType().GetProperties();
            var parameters = properties.Select(property =>
            {
                var propertyName = property.Name;
                if (FFMpegParameters.VideoEncoderParameters.TryGetValue(propertyName, out var ffmpegArgument))
                {
                    var value = property.GetValue(preset);
                    if (value != null)
                    {
                        var streamParam = stream.HasValue ? string.Format(MediaEncodingConstants.StreamFilterFormat, stream) : string.Empty;
                        return string.Format(MediaEncodingConstants.VideoEncoderParamsWithStreamFormat, ffmpegArgument, streamParam, value);
                    }
                }

                return string.Empty;
            });

            return string.Join(" ", parameters);
        }

        /// <summary>
        /// Gets the scale parameter for the filter option based on the preset settings.
        /// </summary>
        /// <param name="preset"> preset </param>
        /// <returns> scale parameter </returns>
        private static string GetScaleForFilterComplexOption(Rendition preset)
        {
            if (preset.Resolution.HasValue)
            {
                return string.Format(MediaEncodingConstants.ScaleFilterWithResolutionFormat, preset.Resolution);
            }

            return string.Format(MediaEncodingConstants.ScaleFilterWithWidthFormat, preset.Width, preset.Height);
        }

        /// <summary>
        /// Gets the -filter_complex option for the specific presets and media info.
        /// </summary>
        /// <param name="videoPresets"> presets </param>
        /// <param name="mediaInfo"> media info </param>
        /// <returns> filter complex option </returns>
        private static string GetFilterComplexOption(List<Rendition> videoPresets, IMediaAnalysis mediaInfo)
        {
            var filters = string.Format(MediaEncodingConstants.BaseComplexFilterFormat, videoPresets.Count);

            for (int index = 0; index < videoPresets.Count; index++)
            {
                var preset = videoPresets[index];
                filters += string.Format(MediaEncodingConstants.MultiVideoPresetsFilterFormat, preset.Alias, index);
            }

            for (int index = 0; index < videoPresets.Count; index++)
            {
                var preset = videoPresets[index];
                var format = GetFormatForFilterOption(mediaInfo);
                var scale = GetScaleForFilterComplexOption(preset);
                if (string.IsNullOrEmpty(format))
                {
                    filters += string.Format(MediaEncodingConstants.MultiVideoPresetsFilterWithScaleFormat, preset.Alias, index, scale);
                }
                else
                {
                    filters += string.Format(MediaEncodingConstants.MultiVideoPresetsFilterWithScaleAndFormat, preset.Alias, index, format, scale);
                }
            }

            return string.Format(MediaEncodingConstants.ComplexFilterWithValuesFormat, filters);
        }

        /// <summary>
        /// Gets the -map options for the specific presets
        /// </summary>
        /// <param name="presets"> presets </param>
        /// <returns> video map options </returns>
        private static string GetVideoMapOptions(List<Rendition> presets)
        {
            var videoMap = presets.Select(preset =>
            {
                var index = presets.IndexOf(preset);
                var encoderSettings = GetVideoEncoderOption(preset, index);
                var filter = string.Format(MediaEncodingConstants.VideoMapFiltersFormat, preset.Alias, index, encoderSettings);
                return filter;
            });

            return string.Join(" ", videoMap);
        }

        /// <summary>
        /// Gets the audio encoder option (-c:a) for the specific preset
        /// </summary>
        /// <param name="defaultAudioBitRate"> default audio bitrate. </param>
        /// <returns> audio encoder options </returns>
        private static string GetAudioEncoderOption(int defaultAudioBitRate)
        {
            return string.Format(MediaEncodingConstants.AudioEncoderOptionFormat, defaultAudioBitRate);
        }

        /// <summary>
        /// Gets the audio map option for the audio stream 
        /// </summary>
        /// <param name="defaultAudioBitRate"> default audio bitrate </param>
        /// <returns> audio map option </returns>
        private static string GetAudioMapOption(int defaultAudioBitRate)
        {
            var encoderSettings = GetAudioEncoderOption(defaultAudioBitRate);
            return string.Format(MediaEncodingConstants.AudioMapOptionFormat, encoderSettings);
        }

        /// <summary>
        /// Gets the HLS/DASH output option -f dash
        /// </summary>
        /// <returns> HLS output option</returns>
        private static string GetHlsOutputOption()
        {
            var builder = new StringBuilder()
                .AppendFormat("-f dash -use_timeline 1 -use_template 1 -seg_duration 2 -streaming 1 -hls_playlist 1 -hls_master_name {0} ", MediaConstants.DefaultHlsManifestFileName)
                .Append(" -init_seg_name \"data/init-stream$RepresentationID$.$ext$\"")
                .Append(" -media_seg_name \"data/chunk-stream$RepresentationID$-$Number%05d$.$ext$\"  -shortest");

            return builder.ToString();
        }

        /// <summary>
        /// Gets the download output option -f mp4
        /// </summary>
        /// <param name="outputPath"> path of the MP4 video output </param>
        /// <returns> output option </returns>
        private static string GetMP4VideoForDownloadOutputOption(string outputPath)
        {
            return string.Format(MediaEncodingConstants.MP4VideoOutputOptionFormat, outputPath, MediaConstants.DefaultMp4DownloadFileName);
        }
    }
}
