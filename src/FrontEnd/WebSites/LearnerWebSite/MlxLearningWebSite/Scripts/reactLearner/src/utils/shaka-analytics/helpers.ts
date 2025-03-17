import { LogProperties, MetricsOptions } from "./types";
import shaka from 'shaka-player/dist/shaka-player.ui'

export const getStreamIdFromUri = (uri: string | null) => {
  if (!uri) {
    return "unknown";
  }

  const match = uri.match(/\/\/[^/]+\/[^/]+\/([^/]+)\//);
  if (match && match[1]) {
    return match[1];
  }

  return "unknown";
};


export const getLogProperties = (options: MetricsOptions): LogProperties => {
  return {
    StreamId: options.streamId() || getStreamIdFromUri(options.player.getAssetUri()),
    PlayerVersion: options.playerVersion || "unknown",
    MimeType: options.player.getManifestType() || "unknown",
    isLive: options.player.isLive() ? "live" : "vod",
  };
}

export const isShakaError = (error: any): error is shaka.util.Error => {
  // check if error has the properties category, severity, code, message and stack
  return error.category !== undefined && error.severity !== undefined && error.code !== undefined && error.message !== undefined && error.stack !== undefined;
}

export const getErrorMessage = (error: any) => {
  if (isShakaError(error)) {
    return `Code: ${error.code}\n Message: ${error.message} \n Severity: ${error.severity} \n Category: ${error.category} \n Stack: ${error.stack}`;
  }

  return 'unknown error';
}