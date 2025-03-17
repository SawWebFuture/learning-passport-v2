//import shaka from 'shaka-player/dist/shaka-player.ui.debug';
import shaka from 'shaka-player/dist/shaka-player.ui'
import { MetricsState, WithMetricsOptions } from './types'
import getSink from './sink'
import { getStreamIdFromUri } from './helpers'

export const withMetricsCollector = (player: shaka.Player, mediaElement: HTMLMediaElement, options: WithMetricsOptions) => {
    const initialMetricsState = {
        // Loading information for tracking start, load times, unload events, stc
        load: {
            loadTime: 0, // in milliseconds
            loadStartTime: 0, // in milliseconds
            viewed: false, // flag to check if the video has been viewed (it is considered viewed when the playing event is fired for the first time).
            endedReached: false, // flag to check if the video has ended (it is considered ended when the ended event is fired).
            videoElementUsed: false,
            unloadDataSent: false, // flag to check if the data has been sent on the window unload event (the event can be called twice is some platforms so we need to make sure we only send the data once).
        },
        // Play intervals information for tracking the play time, fullscreen time, and the intervals of time which the viewer watched on
        playIntervals: {
            startTime: 0, // in seconds
            endTime: 0, // in seconds
            added: false,
            lastCheckedTime: 0, // in seconds
            arrayOfTimes: [] as Array<[number, number]>,
            overlappingArrayOfTimes: [] as Array<[number, number]>,
            sorted: false,
            totalSecondsFullscreen: 0, // in seconds
        },
        // Playback information for tracking the percentage of the video that has been played and other playback related information
        playback: {
            isSeeking: false,
            percentsAlreadyTracked: [] as number[],
            lastPercentTracked: -1,
            percentPlayed: 0,
            percentsPlayedInterval: options.percentsPlayedInterval || 1,
        },
        // Buffering information for tracking waiting events
        buffering: {
            bufferingTime: 0, // in milliseconds
            bufferingTimeStart: 0, // in milliseconds
            bufferingTimes: [] as number[],
        },
        // Bitrate information for tracking the quality of the video
        bitrate: {
            downloadedChunks: 0,
            failedDownloadedChunks: 0,
            lastBitrateTime: 0,
            currentBitrate: 0, // in bps
            sumBitrate: 0, // in bps
            avgBitrate: 0, // in bps
            currentBytesDownloaded: 0,
            lastBytesDownloaded: 0,
            perceivedBandwidth: 0,
            sumMeasuredBandwidth: 0, // in bps
            sumPerceivedBandwidth: 0, // in bps
        },
    } as MetricsState;
    let state = structuredClone(initialMetricsState);
    const getStreamId = () => state.streamId;
    const sink = getSink({ ...options, player, streamId: getStreamId });

    // Constants
    const eventManager = new shaka.util.EventManager();

    // Helper methods

    /**
     * @name getMeasuredBandwidth
     * @description Get the measured bandwidth for a specific download
     * @param {number} dataSize The size of the data downloaded in bytes
     * @param {number} downloadTime The time it took to download the data in milliseconds
     * @returns {number} The measured bandwidth in bits per second
     */
    const getMeasuredBandwidth = (dataSize: number, downloadTime: number) => {
        const downloadSpeed = (dataSize * 8) / (downloadTime / 1000); // bits per second
        return downloadSpeed;
    };

    /**
     * @name getLoadTime
     * @param {number} loadStartTime The time when the load started
     * @returns {number} The load time in milliseconds
     */
    const getLoadTime = (loadStartTime: number) => {
        const loadEndTime = performance.now();
        return loadEndTime - loadStartTime;
    };

    /**
     * @name calculateBufferAhead
     * @description Calculates the buffer ahead time in seconds
     * @param {number} currentTime media element current time in seconds
     * @returns {number}
     */
    const calculateBufferAhead = (currentTime: number) => {
        const bufferedInfo = player.getBufferedInfo();
        if (!bufferedInfo) {
            return;
        }

        const totalBufferedInfo = bufferedInfo.total;
        const endInfo = totalBufferedInfo[totalBufferedInfo.length - 1];
        if (!endInfo) {
            return;
        }
        const bufferAhead = endInfo.end - currentTime;

        return bufferAhead;
    };

    /**
     * @name getBufferingMetrics
     * @description Calculates the buffering metrics
     * @param {number} bufferingTimeStart time in milliseconds when the buffering started
     * @param {number} currentTime media element current time in seconds
     * @returns {Object}
     */
    const getBufferingMetrics = (
        bufferingTimeStart: number,
        currentTime: number
    ) => {
        const bufferingTimeEnd = performance.now();
        state.buffering.bufferingTime = bufferingTimeEnd - bufferingTimeStart;

        const bufferAhead = calculateBufferAhead(currentTime);

        const stats = player.getStats();
        const bufferingMetrics = {
            currentTime,
            bufferingTime: state.buffering.bufferingTime,
            perceivedBandwidth: stats.estimatedBandwidth,
            ...(bufferAhead && { buffered: bufferAhead }),
        };

        return bufferingMetrics;
    };

    /**
     * @name unloadData
     * @description it is used to send the data to the sink when on of the unload events is fired
     * Events tracked:
     * - buffering (if the player is buffering when the unload event is fired)
     * - percentPlayed (percentage of the video that has been played)
     * - bitrateQuality (average bitrate, average measured bandwidth, average perceived bandwidth)
     * - rebufferTime (total rebuffer time and rebuffer count)
     * - playbackSummary (play time, fullscreen time, rebuffer count, rebuffer time, avg bitrate, load time, percent played)
     * - playerStats (shaka player stats)
     */
    const unloadData = () => {
        const totalPlayTime = getTotalPlayTime();
        const totalFullscreenTime = state.playIntervals.totalSecondsFullscreen;
        const averageBitrate = state.bitrate.avgBitrate;
        const averageMeasuredBandwidth =
            state.bitrate.sumMeasuredBandwidth / state.bitrate.downloadedChunks;
        const averagePerceivedBandwidth =
            state.bitrate.sumPerceivedBandwidth / state.bitrate.downloadedChunks;
        // sum values from state.buffering.bufferingTimes

        const rebufferTime = state.buffering.bufferingTimes.reduce((acc, curr) => acc + curr, 0);
        const rebufferCount = state.buffering.bufferingTimes.length;

        const totalPercentViewed = Math.min(
            Math.round(
                (getTotalUniquePlayTime() / (mediaElement?.duration || 1)) * 100
            ),
            100
        );

        const failedDownloads = state.bitrate.failedDownloadedChunks;

        if (player.isBuffering()) {
            const bufferingMetrics = getBufferingMetrics(
                state.buffering.bufferingTimeStart,
                Math.round(mediaElement?.currentTime || 0)
            );
            if (bufferingMetrics) {
                sink.trackEvent("buffering", bufferingMetrics);
            }
        }

        sink.trackEvent("percentPlayed", {
            percentage: state.playback.percentPlayed,
        });

        if (state.bitrate.downloadedChunks > 0) {
            let bitrateQualityMetrics = {
                avgBitrate: averageBitrate,
                avgMeasuredBandwidth: averageMeasuredBandwidth,
                avgPerceivedBandwidth: averagePerceivedBandwidth,
            };
            sink.trackEvent("bitrateQuality", bitrateQualityMetrics);
        }

        sink.trackEvent("rebufferTime", {
            count: rebufferCount,
            totalRebufferTime: rebufferTime,
        });

        let playBackSummary = {
            playTime: totalPlayTime,
            fullscreenTime: totalFullscreenTime,
            rebufferCount: rebufferCount,
            rebufferTime: rebufferTime,
            avgBitrate: averageBitrate,
            loadTime:
                state.load.loadTime === 0
                    ? getLoadTime(state.load.loadStartTime)
                    : state.load.loadTime,
            percentPlayed: totalPercentViewed,
            failedDownloads: failedDownloads,
        };

        sink.trackEvent("playbackSummary", playBackSummary);
    };

    /**
     * @name updatePlayIntervals
     * @description Updates the play intervals
     * @param {number} time media element current time in seconds
     */
    const updatePlayIntervals = (time: number) => {
        const isFullscreen = document.fullscreenElement === mediaElement;
        if (time == state.playIntervals.lastCheckedTime + 1) {
            if (isFullscreen) {
                state.playIntervals.totalSecondsFullscreen += 1;
            }
        }

        if (
            !(
                time == state.playIntervals.lastCheckedTime ||
                time == state.playIntervals.lastCheckedTime + 1
            )
        ) {
            state.playIntervals.endTime = state.playIntervals.lastCheckedTime;

            state.playIntervals.arrayOfTimes.push([
                state.playIntervals.startTime,
                state.playIntervals.endTime,
            ]);
            state.playIntervals.added = true;

            state.playIntervals.startTime = time;
            state.playIntervals.added = false;
        }
        state.playIntervals.lastCheckedTime = time;
    };

    /**
     * @name updatePercentsPlayed
     * @description Updates the percents played
     * @param {number} currentTime media element current time in seconds
     * @param {number} duration media element duration in seconds
     */
    const updatePercentsPlayed = (currentTime: number, duration: number) => {
        let currentTimePercent = Math.round((currentTime / duration) * 100);
        if (currentTimePercent != state.playback.lastPercentTracked) {
            if (
                currentTimePercent % state.playback.percentsPlayedInterval == 0 &&
                currentTimePercent <= 100
            ) {
                if (
                    state.playback.percentsAlreadyTracked.indexOf(currentTimePercent) < 0
                ) {
                    if (currentTimePercent !== 0) {
                        state.playback.percentPlayed +=
                            state.playback.percentsPlayedInterval;
                    }
                    state.playback.percentsAlreadyTracked.push(currentTimePercent);
                }
                sink.trackEvent("percentReached", { percent: currentTimePercent });
            }
        }

        state.playback.lastPercentTracked = currentTimePercent;
    };

    // Helper methods for play intervals
    const sortAlgorithm = (a: number[], b: number[]) => {
        if (a[0] < b[0]) return -1;
        if (a[0] > b[0]) return 1;
        return 0;
    };

    // Helper methods for play intervals
    const getOverlappingArrayOfTimes = () => {
        if (!state.playIntervals.added) {
            state.playIntervals.endTime = Math.round(mediaElement?.currentTime || 0);
            state.playIntervals.arrayOfTimes.push([
                state.playIntervals.startTime,
                state.playIntervals.endTime,
            ]);
            state.playIntervals.added = true;
        }
        state.playIntervals.arrayOfTimes =
            state.playIntervals.arrayOfTimes.sort(sortAlgorithm);

        if (state.playIntervals.arrayOfTimes.length > 1) {
            state.playIntervals.overlappingArrayOfTimes.push(
                state.playIntervals.arrayOfTimes[0]
            );
            for (var i = 1; i < state.playIntervals.arrayOfTimes.length; i++) {
                if (
                    state.playIntervals.arrayOfTimes[i][0] <=
                    state.playIntervals.overlappingArrayOfTimes[
                    state.playIntervals.overlappingArrayOfTimes.length - 1
                    ][1]
                ) {
                    if (
                        state.playIntervals.arrayOfTimes[i][1] >
                        state.playIntervals.overlappingArrayOfTimes[
                        state.playIntervals.overlappingArrayOfTimes.length - 1
                        ][1]
                    ) {
                        var t0 =
                            state.playIntervals.overlappingArrayOfTimes[
                            state.playIntervals.overlappingArrayOfTimes.length - 1
                            ][0];
                        var t1 = state.playIntervals.arrayOfTimes[i][1];
                        state.playIntervals.overlappingArrayOfTimes.pop();
                        //overlappingArrayOfTimes
                        state.playIntervals.overlappingArrayOfTimes.push([t0, t1]);
                    }
                } else {
                    state.playIntervals.overlappingArrayOfTimes.push(
                        state.playIntervals.arrayOfTimes[i]
                    );
                }
            }
        } else {
            state.playIntervals.overlappingArrayOfTimes =
                state.playIntervals.arrayOfTimes;
        }

        state.playIntervals.sorted = true;
    };

    // Helper methods for play intervals
    const getTotalPlayTime = () => {
        if (!state.playIntervals.sorted) {
            getOverlappingArrayOfTimes();
        }
        var totalPlayTime = 0;
        for (var i = 0; i < state.playIntervals.arrayOfTimes.length; i++) {
            totalPlayTime +=
                state.playIntervals.arrayOfTimes[i][1] -
                state.playIntervals.arrayOfTimes[i][0];
        }
        return Math.round(totalPlayTime);
    };

    // Helper methods for play intervals
    const getTotalUniquePlayTime = () => {
        if (!state.playIntervals.sorted) {
            getOverlappingArrayOfTimes();
        }
        var totalUniquePlayTime = 0;
        for (
            var i = 0;
            i < state.playIntervals.overlappingArrayOfTimes.length;
            i++
        ) {
            totalUniquePlayTime +=
                state.playIntervals.overlappingArrayOfTimes[i][1] -
                state.playIntervals.overlappingArrayOfTimes[i][0];
        }
        return Math.round(totalUniquePlayTime);
    };

    // Event listeners
    /**
     * @name onPlayerLoading
     * @description Event listener for when the Shaka player has started loading
     * @param {Event} _event
     */
    const onPlayerLoading = (_event: Event) => {
        state.load.loadStartTime = performance.now();
    };

    /**
     * @name onPlayerLoaded
     * @description Event listener for when the Shaka player has finished loading
     * @param {Event} _event
     */
    const onPlayerLoaded = (_event: Event) => {
        const loadTime = getLoadTime(state.load.loadStartTime);
        state.load.loadTime = loadTime;
        sink.trackEvent("loadTime", { time: state.load.loadTime });
    };

    type BufferingEvent = Event & { buffering: boolean };

    // type guard for the buffering event
    const isBufferingEvent = (event: Event): event is BufferingEvent => {
        return (event as BufferingEvent).buffering !== undefined;
    };

    /**
     * @name onPlayerBuffering
     * @description Event listener for the SHaka player buffering event
     * @param {Event} event
     */
    const onPlayerBuffering = (event: Event) => {
        if (!isBufferingEvent(event)) {
            return;
        }
        if (event.buffering) {
            state.buffering.bufferingTimeStart = performance.now();
            return;
        }

        if (!event.buffering && state.buffering.bufferingTimeStart !== 0) {
            const bufferingMetrics = getBufferingMetrics(
                state.buffering.bufferingTimeStart,
                Math.round(mediaElement?.currentTime || 0)
            );
            state.buffering.bufferingTimes.push(bufferingMetrics.bufferingTime);
            state.buffering.bufferingTimeStart = 0;
            sink.trackEvent("buffering", bufferingMetrics);
        }
    };

    type DownloadFailedEvent = Event & { error: { code: number }, request: { uris: string[] } };

    // type guard for the download failed event
    const isDownloadFailedEvent = (
        event: Event
    ): event is DownloadFailedEvent => {
        return (event as DownloadFailedEvent).error !== undefined;
    };

    /**
     * @name onPlayerDownloadFailed
     * @description Event listener for the Shaka player download failed event
     * @param {Event} event
     */
    const onPlayerDownloadFailed = (event: Event) => {
        if (!isDownloadFailedEvent(event)) {
            return;
        }

        const requestStreamId = getStreamIdFromUri(event.request.uris[0]);

        // When switching between streams, a download failed event can be fired for the previous stream
        if (requestStreamId !== state.streamId) {
            return;
        }

        sink.trackEvent("downloadFailed", {
            error: event.error.code,
        });
        state.bitrate.failedDownloadedChunks += 1;
    };

    type ErrorEvent = Event & {
        detail: { code: number; category: string; severity: string };
    };

    // type guard for the error event
    const isErrorEvent = (event: Event): event is ErrorEvent => {
        return (event as ErrorEvent).detail !== undefined;
    };

    /**
     * @name onPlayerError
     * @description Event listener for the Shaka player error event
     * @param {Event} event
     */
    const onPlayerError = (event: Event) => {
        if (!isErrorEvent(event)) {
            return;
        }

        if (state.load.loadTime === 0) {
            let loadEndTime = performance.now();
            state.load.loadTime = loadEndTime - state.load.loadStartTime;
            sink.trackEvent("loadTime", { time: state.load.loadTime });
        }

        const currentTime = Math.round(mediaElement?.currentTime || 0);
        const { code, category, severity } = event.detail;

        sink.trackEvent(
            "error",
            { code, category, severity, currentTime },
            event.detail
        );
    };

    /**
     * @name onMediaElementPlay
     * @description Event listener for the media element play event. Fired when the media element starts playing.
     * @param {Event} event
     */
    const onMediaElementPlay = (event: Event) => {
        const currentTime = Math.round(mediaElement?.currentTime || 0);
        sink.trackEvent("play", { currentTime });
    };

    /**
     * @name onMediaElementPause
     * @description Event listener for the media element pause event. Fired when the media element is paused.
     * @param {Event} event
     */
    const onMediaElementPaused = (event: Event) => {
        const currentTime = Math.round(mediaElement?.currentTime || 0);
        const duration = Math.round(mediaElement?.duration || 0);
        if (currentTime !== duration && !state.playback.isSeeking) {
            sink.trackEvent("pause", { currentTime: currentTime });
        }
    };

    /**
     * @name onMediaElementSeeking
     * @description Event listener for the media element seeking event. Fired when the media element is seeking a new position.
     * @param {Event} event
     */
    const onMediaElementSeeking = (event: Event) => {
        state.playback.isSeeking = true;
        const currentTime = Math.round(mediaElement?.currentTime || 0);
        sink.trackEvent("seek", { currentTime });
    };

    /**
     * @name onMediaElementPlaying
     * @description Event listener for the media element playing event. Fired when playback is ready to start after having been paused or delayed due to lack of data.
     * @param {Event} event
     */
    const onMediaElementPlaying = (event: Event) => {
        state.playback.isSeeking = false;
        if (!state.load.viewed) {
            sink.trackEvent("viewed");
        }
        state.load.viewed = true;
    };

    /**
     * @name onMediaElementLoadedMetadata
     * @description Event listener for the media element loadedmetadata event. Fired when the metadata has been loaded.
     * @param {Event} event
     */
    const onMediaElementLoadedMetadata = (event: Event) => {
        if (!state.streamId) {
            state.streamId = getStreamIdFromUri(player.getAssetUri());
        }

        sink.trackEvent("loadedmetadata");
        state.load.videoElementUsed = true;
    };

    /**
     * @name onMediaElementEnded
     * @description Event listener for the media element ended event. Fired when playback has stopped because the end of the media was reached.
     * @param {Event} event
     */
    const onMediaElementEnded = (event: Event) => {
        if (!state.load.endedReached) {
            sink.trackEvent("ended");
        }
        state.load.endedReached = true;
    };

    /**
     * @name onWindowUnloadEvents
     * @description Event listener for the window unload events. Fired on window onbeforeunloed or pagehide.
     * @param {Event} event
     */
    const onWindowUnloadEvents = (event: Event) => {
        if (!state.load.unloadDataSent) {
            state.load.unloadDataSent = true;
            unloadData();
        }
    };

    /**
     * @name onMediaElementTimeUpdate
     * @description Event listener for the media element timeupdate event. Fired when the current playback position has changed.
     * @param {Event} event
     */
    const onMediaElementTimeUpdate = (event: Event) => {
        const currentTime = Math.round(mediaElement?.currentTime || 0);
        const duration = Math.round(mediaElement?.duration || 0);
        updatePlayIntervals(currentTime);
        updatePercentsPlayed(currentTime, duration);
    };

    // Register response filter to calculate the bitrate
    const networkingEngine = player.getNetworkingEngine();

    networkingEngine?.registerResponseFilter((type, response) => {
        const bytesDownloaded = response.data.byteLength;
        const downloadTime = response.timeMs || 0;
        const currentTime = Date.now();
        const measuredBandwidth = getMeasuredBandwidth(
            bytesDownloaded,
            downloadTime
        );
        // increment the downloaded chunks
        state.bitrate.downloadedChunks += 1;
        state.bitrate.sumMeasuredBandwidth += measuredBandwidth;
        const estimatedBandwidth = player.getStats().estimatedBandwidth;
        if (estimatedBandwidth) {
            state.bitrate.sumPerceivedBandwidth += estimatedBandwidth;
        }

        // Update the current bytes downloaded
        if (isNaN(state.bitrate.currentBytesDownloaded)) {
            state.bitrate.currentBytesDownloaded = bytesDownloaded;
        } else {
            state.bitrate.currentBytesDownloaded += bytesDownloaded;
        }

        // Calculate the bitrate
        const lastBitrateTime = state.bitrate.lastBitrateTime;
        if (lastBitrateTime) {
            const durationInSeconds = (currentTime - lastBitrateTime) / 1000; // Convert milliseconds to seconds
            const bytesTransferred =
                state.bitrate.currentBytesDownloaded -
                state.bitrate.lastBytesDownloaded;
            const bit = bytesTransferred * 8; // Convert bytes to bits
            const bitrate = bit / durationInSeconds;

            state.bitrate.currentBitrate = bitrate;
            state.bitrate.sumBitrate += bitrate;
            state.bitrate.avgBitrate =
                state.bitrate.sumBitrate / state.bitrate.downloadedChunks;
        }
        state.bitrate.lastBytesDownloaded = state.bitrate.currentBytesDownloaded;
        state.bitrate.lastBitrateTime = currentTime;
    });

    const setupEventListeners = () => {
        eventManager.listen(player, "loading", onPlayerLoading);

        eventManager.listen(player, "loaded", onPlayerLoaded);

        eventManager.listen(player, "error", onPlayerError);

        eventManager.listen(player, "buffering", onPlayerBuffering);

        eventManager.listen(player, "downloadfailed", onPlayerDownloadFailed);

        eventManager.listen(mediaElement, "play", onMediaElementPlay);
        eventManager.listen(mediaElement, "pause", onMediaElementPaused);
        eventManager.listen(mediaElement, "seeked", onMediaElementSeeking);
        eventManager.listen(mediaElement, "playing", onMediaElementPlaying);

        eventManager.listen(
            mediaElement,
            "loadedmetadata",
            onMediaElementLoadedMetadata
        );

        eventManager.listen(mediaElement, "timeupdate", onMediaElementTimeUpdate);

        eventManager.listen(mediaElement, "ended", onMediaElementEnded);

        eventManager.listenOnce(window, "onbeforeunload", onWindowUnloadEvents);
        eventManager.listenOnce(window, "pagehide", onWindowUnloadEvents);
    }

    const removeEventListeners = () => {
        eventManager.removeAll();
    }

    const originalLoad = player.load.bind(player)
    // Override the load method to add metrics collector logic
    player.load = async function (assetUri: string, startTime?: number, mimeType?: string) {
        if (state.load.videoElementUsed) {
            unloadData();
            state = structuredClone(initialMetricsState)
        }
        state.streamId = getStreamIdFromUri(assetUri);

        return originalLoad(assetUri, startTime, mimeType);
    }

    const originalDestroy = player.destroy.bind(player)
    // override the destroy method to remove event listeners
    player.destroy = async function () {
        if (!state.load.unloadDataSent) {
            state.load.unloadDataSent = true;
            unloadData()
        }
        removeEventListeners();
        originalDestroy();
    }

    setupEventListeners();

    return player;
}