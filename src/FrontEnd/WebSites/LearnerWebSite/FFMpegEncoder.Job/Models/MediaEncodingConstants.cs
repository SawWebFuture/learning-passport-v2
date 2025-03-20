// <copyright file="MediaEncodingConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace FFMpegEncoder.Job.Models
{
    /// <summary>
    /// Encoding job constants.
    /// </summary>
    public class MediaEncodingConstants
    {
        /// <summary>
        /// The default bitrate for audio encoding.
        /// </summary>
        public const int DefaultAudioBitrate = 128000;
        
        /// <summary>
        /// SAS token expiry time. 
        /// </summary>
        public const int SASTokenExpiryTime = 3600;

        /// <summary>
        /// The default percetage of the video we want to get the thumbnail.
        /// </summary>
        public const double DefaultThumbnailPercentage = 10;

        /// <summary>
        /// The default percentage interval to trigger progress notification.
        /// </summary>
        public const int DefaultProgressNotificationPercentageInterval = 10;

        /// <summary>
        /// The default seconds interval to trigger progress notification.
        /// </summary>
        public const int DefaultProgressNotificationSecondsInterval = 10;

        /// <summary>
        /// URL format for storage container with SAS token.
        /// </summary>
        public const string StorageContainerUrlWithSASFormat = "https://{0}.blob.core.windows.net/{1}/{2}";

        /// <summary>
        /// URL format for file share with SAS token.
        /// </summary>
        public const string FileShareUrlWithSASFormat = "https://{0}.file.core.windows.net/{1}/{2}{3}";

        /// <summary>
        /// Command to copy files from local to blob storage.
        /// </summary>
        public const string LocalToBlobCommand = "copy \"{0}\" \"{1}\" --overwrite=true --recursive=true --preserve-smb-info=true --log-level=INFO --trailing-dot=Enable";

        /// <summary>
        /// Command to copy files from file share to blob storage.
        /// </summary>
        public const string FileShareToBlobCommand = "copy \"{0}\" \"{1}\" --overwrite=true --from-to=FileBlob --recursive=true --preserve-smb-info=true --log-level=INFO --trailing-dot=Enable";

        /// <summary>
        /// Command to upload the log file to the storage account.
        /// </summary>
        public const string UploadLogAzCopyCommand = "copy \"{0}\" \"{1}\" --overwrite=true --log-level=INFO --trailing-dot=Enable";

        /// <summary>
        /// Input path format.
        /// </summary>
        public const string InputPathFormat = "{0}/{1}";

        /// <summary>
        /// Download path format.
        /// </summary>
        public const string DownloadPathFormat = "{0}{1}";

        /// <summary>
        /// The constant for string "v".
        /// </summary>
        public const string AliasV = "v";

        /// <summary>
        /// FFMpeg Base Filter
        /// </summary>
        public const string BaseFilter = "-filter:v ";

        /// <summary>
        /// FFMpeg Base Filter without format filter
        /// </summary>
        public const string BaseFilterWithoutFormatFilter = "{0}\"{1}\" ";

        /// <summary>
        /// FFMpeg Base Filter with format filter
        /// </summary>
        public const string BaseFilterWithFormatFilter = "{0}\"{1},{2}\" ";

        /// <summary>
        /// Ffmpeg setting for Scale filter with resolution
        /// </summary>
        public const string ScaleFilterWithResolutionFormat = @"scale=w=-2:h={0}";

        /// <summary>
        /// Ffmpeg setting for Scale filter with width and height
        /// </summary>
        public const string ScaleFilterWithWidthFormat = @"scale=w={0}:h={1}";

        /// <summary>
        /// Pixel 420p value
        /// </summary>
        public const string Pixel420p = "yuv420p";

        /// <summary>
        /// Format for stream filter
        /// </summary>
        public const string StreamFilterFormat = ":v:{0} ";

        /// <summary>
        /// Format for Video Encoder params with stream option
        /// </summary>
        public const string VideoEncoderParamsWithStreamFormat = " -{0}{1} {2}";

        /// <summary>
        /// Scale with resolution filter format
        /// </summary>
        public const string ScaleWithResolutionFilterFormat = "scale=w=-2:h={0},pad=iw:ih:(ow-iw)/2:(oh-ih)/2";

        /// <summary>
        /// Scale with width filter format
        /// </summary>
        public const string ScaleWithWidthFilterFormat = "scale=w={0}:h={1}:force_original_aspect_ratio=decrease,pad={0}:{1}:(ow-iw)/2:(oh-ih)/2";

        /// <summary>
        /// Base complex filter option format
        /// </summary>
        public const string BaseComplexFilterFormat = "[0:v]split={0}";

        /// <summary>
        /// Format for multi video presets filter
        /// </summary>
        public const string MultiVideoPresetsFilterFormat = "[{0}in{1}]";

        /// <summary>
        /// Format for multi video presets filter with scale format
        /// </summary>
        public const string MultiVideoPresetsFilterWithScaleFormat = "; [{0}in{1}] {2}[{0}out{1}]";

        /// <summary>
        /// Format for multi video presets filter with scale and format
        /// </summary>
        public const string MultiVideoPresetsFilterWithScaleAndFormat = "; [{0}in{1}] {2},{3}[{0}out{1}]";

        /// <summary>
        /// Format for complex filter with values
        /// </summary>
        public const string ComplexFilterWithValuesFormat = " -filter_complex \"{0}\"";

        /// <summary>
        /// Format for filters with parameters
        /// </summary>
        public const string FilterWithParamsFormat = " libx264 -x264-params \"nal-hrd=cbr:force-cfr=1\" {0}";

        /// <summary>
        /// Pixel 420p format
        /// </summary>
        public const string Pixel420pFormat = "format=yuv420p";

        /// <summary>
        /// FFMpeg setting for Video mapping
        /// </summary>
        public const string VideoMapFiltersFormat = " -map \"[{0}out{1}]\" {2}";

        /// <summary>
        /// FFMpeg setting for Audio Encoder
        /// </summary>
        public const string AudioEncoderOptionFormat = " -c:a aac -b:a {0}";

        /// <summary>
        /// FFMpeg setting for Audio file output
        /// </summary>
        public const string AudioMapOptionFormat = " -map 0:a? {0}";

        /// <summary>
        /// FFMpeg setting for MP4 file output
        /// </summary>
        public const string MP4VideoOutputOptionFormat = "-f mp4 \"{0}/{1}\" -y";

        /// <summary>
        /// FFMpeg binary probe version argument
        /// </summary>
        public const string FFMpegProbeVersionArgument = "-version";

        /// <summary>
        /// FFMpeg setting for HLS output argument
        /// </summary>
        public const string HlsOutputArgumentOption = "-f dash -use_timeline 1 -use_template 1 -seg_duration 2 -streaming 1 -hls_playlist 1 -hls_master_name {0} -init_seg_name \"data/init-stream$RepresentationID$.$ext$\" -media_seg_name \"data/chunk-stream$RepresentationID$-$Number%05d$.$ext$\"  -shortest";
    }
}
