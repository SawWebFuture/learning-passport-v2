//import shaka from 'shaka-player/dist/shaka-player.ui.debug';
import shaka from 'shaka-player/dist/shaka-player.ui'

const SinkTypeValues = {
    LOCALSTORAGE: "LOCALSTORAGE",
    CONSOLELOG: "CONSOLELOG",
    APPLICATIONINSIGHTS: "APPLICATIONINSIGHTS"
} as const;

export type SinkType = (typeof SinkTypeValues)[keyof typeof SinkTypeValues];

export type SinkOptions = {
    type: SinkType;
    debug?: boolean;
}
export type WithMetricsOptions = {
    percentsPlayedInterval?: number;
    sink: SinkOptions;
    pluginVersion?: string;
    enableMetricsInterval?: boolean;
    playerVersion: string;
};

export type MetricsOptions = WithMetricsOptions & { player: shaka.Player, streamId: () => string | undefined };

export type Sink = {
    trackEvent: (event: string, metrics?: any, error?: any) => void;
};

export type LogProperties = {
    StreamId: string;
    PlayerVersion: string;
    MimeType: string;
    isLive: string;
    errorMessage?: string;
};

export type LoadMetrics = {
    loadTime: number;
    loadStartTime: number;
    viewed: boolean;
    endedReached: boolean;
    videoElementUsed: boolean;
    unloadDataSent: boolean;
}

export type PlayIntervalsMetrics = {
    startTime: number;
    endTime: number;
    added: boolean;
    lastCheckedTime: number;
    arrayOfTimes: Array<[number, number]>;
    overlappingArrayOfTimes: Array<[number, number]>;
    sorted: boolean;
    totalSecondsFullscreen: number;
}

export type PlaybackMetrics = {
    isSeeking: boolean;
    percentsAlreadyTracked: number[];
    lastPercentTracked: number;
    percentPlayed: number;
    percentsPlayedInterval: number;
}

export type BufferingMetrics = {
    bufferingTime: number;
    bufferingTimeStart: number;
    bufferingTimes: number[];
}

export type BitrateMetrics = {
    downloadedChunks: number;
    failedDownloadedChunks: number;
    lastBitrateTime: number;
    currentBitrate: number;
    sumBitrate: number;
    avgBitrate: number;
    currentBytesDownloaded: number;
    lastBytesDownloaded: number;
    perceivedBandwidth: number;
    sumMeasuredBandwidth: number;
    sumPerceivedBandwidth: number;
}

export type MetricsState = {
    streamId?: string;
    load: LoadMetrics;
    playIntervals: PlayIntervalsMetrics;
    playback: PlaybackMetrics;
    buffering: BufferingMetrics;
    bitrate: BitrateMetrics;
}