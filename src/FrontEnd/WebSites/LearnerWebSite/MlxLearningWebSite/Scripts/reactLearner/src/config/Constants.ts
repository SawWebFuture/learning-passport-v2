/**
 * Media streaming constants.
 */
export class MediaStreamingConstants {

  // DASH manifest MIME type
  public static dashManifestMimeType: string = "application/dash+xml";

  // HLS manifest MIME type
  public static hlsManifestMimeType: string = "application/vnd.apple.mpegurl";

  // HLS manifest extension
  public static hlsManifestExtension: string = "m3u8";

  public static mp4Extension: string = "mp4";

  // MP4 MIME type
  public static mp4MimeType: string = "video/mp4";

  // Streaming widths for adaptive streaming
  public static streamingWidths: number[] = [240, 320, 480, 640, 960, 1280, 1920];
}

/**
 * Metrics name constants
 */
export class Metrics {

  // Metric name for adaptation
  public static StreamingAdaptation: string = "Adaptation";
}