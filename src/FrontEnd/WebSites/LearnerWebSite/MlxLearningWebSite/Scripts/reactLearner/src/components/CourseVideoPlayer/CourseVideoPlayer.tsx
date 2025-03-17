import React from 'react';
import 'shaka-player/dist/controls.css';

import shaka from 'shaka-player/dist/shaka-player.ui';

import { Dispatch } from "redux";
import {
  ILessonContentCache,
  ILessonItem,
  LessonItemType,
  TextTrack,
} from "../../redux/lesson/models";
import { NetworkConnectivityStatus } from "../../redux/ui/models";
import {
  AudioPoster,
  Poster,
  textOverlayStyles,
  Video,
  VideoContainer
} from "./styles";

import DOMPurify from 'dompurify';
import { toastHelper } from '../../utils/toastHelper';
import { INotificationType } from '../AppNotification/AppNotification';
import { checkLocalMediaExists } from '../../offline/lesson/OfflineLessonManager';
import { AppConfig } from '../../config/appConfig';
import { GetLessonSASTokenRequest, SaveLessonProgressCheckpointRequest } from '../../redux/lesson/actions';
import { trackException, trackMetric } from '../../utils/AppInsightHelper';
import { connect } from 'react-redux';
import { IAppState } from '../../redux/models';
import { getLanguageKeyFromTextTrack, getMaxStreamingWidth } from '../../utils/PlayerUtils';
import { isSASTokenExpired } from '../../utils/SASHelper';
import { apiConstants } from '../../config/apiConstants';
import { withMetricsCollector } from '../../utils/shaka-analytics/withMetricsCollector';
import { isIOS } from '../../utils/AppUtils';
import { Metrics } from '../../config/Constants';

const enableSeekVideo = AppConfig.enableSeekVideo;

interface IProps {
  dispatch: Dispatch;
  updateCourseStatus: (lesson: ILessonItem, status: string) => void;
  autoPlay: boolean;
  courseId: number;
  lesson: ILessonItem;
  isLocked: boolean;
  isMobile: boolean;
  skin?: string;
  currentLanguage: string | undefined;
  networkStatus: NetworkConnectivityStatus;
}

interface IState {
  token?: string;
  skipClicked: boolean;
  isCompleted: boolean;
}

const playerConfig = {
  streaming: {
    useNativeHlsOnSafari: false,
    retryParameters: {
      maxAttempts: 7,
      baseDelay: 500, // Start with 500ms second delay
      backoffFactor: 2, // Double the delay each time
      fuzzFactor: 0.5, // Randomize the delay to avoid spikes
      timeout: 20000, // 20 seconds timeout
    },
  },
  abr: {
    restrictToScreenSize: true
  }
}

const uiConfig = {
  controlPanelElements: [
    'play_pause',
    'time_and_duration',
    'spacer',
    'mute',
    'volume',
    'fullscreen',
    'overflow_menu',
  ],
  overflowMenuButtons: ['captions', 'quality', 'playback_rate'],
};

class CourseVideoPlayer extends React.Component<IProps, IState> {
  player: shaka.Player | null;
  ui?: shaka.ui.Overlay;
  controls?: shaka.ui.Controls | null;
  eventManager: shaka.util.EventManager;
  lastValidTime: number;
  localVideoUrl: string;
  windowResizeObserver: ResizeObserver | null;

  videoComponentRef = React.createRef<HTMLVideoElement>();
  videoContainerRef = React.createRef<HTMLDivElement>();
  localStorageProgressInterval = React.createRef<NodeJS.Timeout | null>();
  serverStorageProgressInterval = React.createRef<NodeJS.Timeout | null>();
  isLocalStorageProgressRunning = React.createRef<boolean>();
  isServerStorageProgressRunning = React.createRef<boolean>();

  constructor(props: IProps) {
    super(props);
    this.state = {
      skipClicked: false,
      isCompleted: false
    }

    this.eventManager = new shaka.util.EventManager();
    this.localVideoUrl = "";
    this.lastValidTime = 0;
    this.player = null;
    this.windowResizeObserver = null;
  }

  public async componentDidMount() {
    shaka.polyfill.installAll();
    await this.initializeAsync();
  }

  public async componentWillUnmount() {
    try {
      await this.disposeAsync();
    } catch (error: any) {
      trackException(error, "VIDEO_PLAYER_UNMOUNT_ERROR");
    }
  }

  public async componentDidUpdate(prevProps: IProps, prevState: IState): Promise<void> {
    const { lesson } = this.props;
    const lessonChanged = prevProps.lesson.Data.Id !== lesson.Data.Id;
    const tokenChanged = prevProps.lesson.Data.PlaybackSASToken !== lesson.Data.PlaybackSASToken;

    if (prevProps.lesson.Data.PlaybackSASTokenError !== lesson.Data.PlaybackSASTokenError
      && !lesson.Data.PlaybackSASToken
      && !!lesson.Data.PlaybackSASTokenError
    ) {
      toastHelper("VideoLoadFailed", "VideLoad_Failed", INotificationType.error);
    }

    if (lessonChanged || tokenChanged) {
      await this.clearAutoSaveIntervals();
      this.player?.getNetworkingEngine()?.clearAllRequestFilters();
      if (this.player) {
        const isTokenRequired = this.isManifestType();
        await this.setVideoAsync(isTokenRequired)
      } else {
        await this.initializeAsync();
      }
    }

    if (prevState.skipClicked !== this.state.skipClicked && this.state.skipClicked) {
      this.showMessage("This lesson can't be skipped");
      this.setState({ skipClicked: false });
    }
  }

  /**
   * Initialize VoD streaming
   */
  private initializeAsync = async () => {
    if (!shaka.Player.isBrowserSupported()) {
      trackException(new Error('Browser not supported'), "VIDEO_PLAYER_BROWSER_NOT_SUPPORTED");
    }

    try {
      await this.createPlayerAsync();
      const isTokenRequired = this.isManifestType();
      await this.setVideoAsync(isTokenRequired)
    } catch (error) {
      this.onError(error);
    }
  }

  /**
 * Creates and attaches the player object.
 */
  private createPlayerAsync = async () => {
    const videoRef = this.videoComponentRef.current;
    const containerRef = this.videoContainerRef.current;

    if (!videoRef || !containerRef) throw new Error('Video component not found');

    this.player = withMetricsCollector(new shaka.Player(), videoRef, {
      playerVersion: shaka.Player.version || 'unknown',
      sink: { type: 'LOCALSTORAGE' },
    });

    await this.player.attach(videoRef);

    if (isIOS()) {
      // Enable native controls on iOS
      videoRef.controls = true;
    } else {
      this.ui = new shaka.ui.Overlay(this.player, containerRef, videoRef);
      this.ui.configure(uiConfig);
      this.controls = this.ui.getControls();
    }

    this.player.configure(playerConfig);
    this.setupEventListeners(videoRef);

    if (AppConfig.enableCustomScreenSizeRestrictions) {
      this.configureAbrRestrictions();
    }

    if (AppConfig.maxBandwidth !== 0) {
      this.player.configure('abr.restrictions.maxBandwidth', AppConfig.maxBandwidth);
    }
  }

  /**
   * Cleanup streaming
   */
  private disposeAsync = async () => {
    await this.clearAutoSaveIntervals();

    URL.revokeObjectURL(this.localVideoUrl);

    this.eventManager.removeAll();
    this.windowResizeObserver?.disconnect();

    this.player?.unload();
    this.player?.getNetworkingEngine()?.clearAllRequestFilters();
    this.player?.destroy();
  }

  /**
   * Callback function run during error event
   * @param error error object
   */
  private onError = (error: any) => {
    trackException(error, "VIDEO_PLAYER_ERROR");
  }

  private togglePlay = () => {
    const { current: videoRef } = this.videoComponentRef;
    if (!videoRef) return;

    if (videoRef.paused) {
      videoRef.play();
    } else {
      videoRef.pause();
    }
  }

  /**
   * Poster click event handler
   */
  private onAudioPosterClick = () => {
    this.togglePlay();
  }

  /**
   * Display message in player overlay
   * @param message message to be shown in player overlay
   */
  private showMessage = (message: string) => {
    const videoContainer = this.videoContainerRef.current;
    const messageOverlay = document.createElement('div');

    messageOverlay.innerText = message;

    // Apply styles from messageOverlay object
    Object.assign(messageOverlay.style, textOverlayStyles);

    videoContainer!.appendChild(messageOverlay);

    setTimeout(() => {
      videoContainer!.removeChild(messageOverlay);
    }, 2000);
  }

  /**
   * Seek event handler. In case disable skip
   * @returns {void}
   */
  private onSeek = (): void => {
    const { current: videoRef } = this.videoComponentRef;

    if (!videoRef) return;

    const maxProgress = this.getVideoMaxProgress();

    // guard against infinite recursion:
    const delta = videoRef.currentTime - this.lastValidTime; // if delta > 0 then we are seeking forward
    const isCompleted = this.props.lesson.CompletionPercentage === 100;
    const isSkipping = videoRef.currentTime > maxProgress && !isCompleted;
    const offset = 2; // seconds

    // disable seeking previous content if you want
    if (delta > offset && isSkipping) {
      videoRef.currentTime = this.lastValidTime;
      this.setState({ skipClicked: true });
    }
  }

  /**
   * Callback function run when HTMLMediaElement generates loadedMetadata event.
   * 
   * Refer: https://developer.mozilla.org/en-US/docs/Web/API/HTMLMediaElement/loadedmetadata_event
   * 
   * Sets the last viewed timestamp if lesson not 100% completed.
   * @returns {void}
   */
  private onLoadedMetadata = (): void => {
    const { current: videoRef } = this.videoComponentRef;
    if (!videoRef) return;

    // if lesson is 100% completed, start from beginning
    if (this.props.lesson.CompletionPercentage === 100) {
      return;
    }

    const maxProgress = this.getVideoMaxProgress();
    if (maxProgress > 0 &&
      videoRef.currentTime !== maxProgress &&
      maxProgress <= videoRef.duration) {
      videoRef.currentTime = maxProgress;
    }
  }

  /**
   * Callback function run when HTMLMediaElement generates loadedMetadata event.
   * 
   * Refer: https://developer.mozilla.org/en-US/docs/Web/API/HTMLMediaElement/ended_event
   * 
   * Using for updating lesson completion status.
   */
  private onEnd = () => {
    if (this.props.lesson.CompletionPercentage !== 100) {
      this.props.updateCourseStatus(this.props.lesson, "completed");
    }

    // save last progress
    const lessonId = this.props.lesson.CourseItemId;

    this.saveLocalProgress(lessonId);
    this.saveProgressAsync(lessonId);

    // reset to allow for rewind
    this.lastValidTime = 0;
  }

  /**
   * Used for resetting SAS token value
   * @param event    
   */
  private onPlayerError = (event: any) => {
    const error = event.detail

    // Update the SAS token when it expired
    if (error.code === shaka.util.Error.Code.BAD_HTTP_STATUS && error.data[1] === 403) {
      const isTokenRequired = this.isManifestType();
      this.setVideoAsync(isTokenRequired);
    }

    this.onError(error)
  }

  /**
   * Sets up all required event listeners.
   * @param player the player object
   * @param videoElement the HTMLVideoElement that the player object is attached to
   */
  private setupEventListeners = (videoElement: HTMLVideoElement) => {
    this.eventManager.listen(videoElement, 'ended', this.onEnd);
    this.eventManager.listen(videoElement, 'loadedmetadata', this.onLoadedMetadata);
    this.eventManager.listen(this.player, 'error', this.onPlayerError);

    this.eventManager.listen(videoElement, 'pause', () => {
      this.clearAutoSaveIntervals();
    });

    this.eventManager.listen(videoElement, 'play', () => {
      this.autoSaveProgress();
    });

    this.eventManager.listen(videoElement, 'timeupdate', () => {
      if (!videoElement.seeking) {
        this.lastValidTime = videoElement.currentTime;
      }
    });

    this.eventManager.listen(videoElement, 'canplay', () => {
      if (!isIOS() && this.props.autoPlay) {
        videoElement.play();
      }
    });

    if (!enableSeekVideo) {
      this.eventManager.listen(videoElement, 'seeking', this.onSeek);
    }

    if (this.ui && this.controls) {
      this.eventManager.listen(this.controls, 'error', this.onPlayerError);
    }

    if (AppConfig.enableAdaptationMetrics) {
      this.eventManager.listen(this.player, 'adaptation', this.onAdaptation);
    }
  }

  /**
   * Configure ABR max width and max height restrictions
   * whenever the screen dimensions change.
   */
  private configureAbrRestrictions = () => {
    this.windowResizeObserver = new ResizeObserver(entries => {
      entries.forEach(entry => {
        const maxStreamingWidth = getMaxStreamingWidth(entry.contentRect.width);
        this.player?.configure('abr.restrictions.maxWidth', maxStreamingWidth);
      });
    });

    this.windowResizeObserver.observe(document.body);
  }

  /**
   * Adaptation event callback
   * @param event event object containing the old track and new track
   */
  private onAdaptation = (event: any) => {
    const newTrack: shaka.extern.Track = event.newTrack;
    const customDimensions = new Map<string, any>();

    customDimensions.set("lessonId", this.props.lesson.Data.Id);
    customDimensions.set("deviceBandwidth", newTrack.bandwidth);

    trackMetric(Metrics.StreamingAdaptation, newTrack.videoBandwidth as number, customDimensions);
  }

  /**
   * Sets up network request filters (before network events are fired)
   * @param type request type
   * @param request network request object
   */
  private networkRequestFilter = (type: shaka.net.NetworkingEngine.RequestType, request: shaka.extern.Request) => {
    if (type === shaka.net.NetworkingEngine.RequestType.MANIFEST && isIOS()) {
      request.headers['RequestVerificationToken'] = GetUserInfo().authToken;
    }
    if (type === shaka.net.NetworkingEngine.RequestType.SEGMENT && !isIOS() && !request.uris[0]?.includes('.vtt')) {
      request.uris[0] += this.state.token;
    }
  };

  /**
   * Get HLS manifest from DASH manifest URL
   */
  private getHlsManifest = (playbackUrl: string): string => {
    return apiConstants.proxyManifest(playbackUrl)
      .replace(".mpd", ".m3u8")
      .replace("https://", "")
  }

  /**
  * Sets the video url to local or remote url based on network connectivity
  * and local media download
  * @param isTokenRequired determines if video url is manifest url or native format
  */
  private setVideoAsync = async (isTokenRequired: boolean): Promise<void> => {
    const { networkStatus, lesson } = this.props;
    const { isLessonDownloaded, lessonContent } = await checkLocalMediaExists(
      lesson.CourseItemId
    );
    await this.player?.unload();
    networkStatus === NetworkConnectivityStatus.Offline
      ? isLessonDownloaded
        ? this.setLocalVideoAsync(lessonContent)
        : this.setRemoteVideo(isTokenRequired)
      : this.setRemoteVideo(isTokenRequired);
  }

  /**
   * Loads the local video URL in the player
   * @param lessonContent lesson content data from cache
   */
  private setLocalVideoAsync = async (lessonContent: ILessonContentCache | undefined) => {
    const { videoComponentRef } = this;
    const videoRef = videoComponentRef.current;

    if (!videoRef) throw new Error('Video component reference not found');
    if (!this.player) throw new Error('Shaka player not initialized');

    if (!lessonContent) {
      toastHelper("Lesson content is not available for viewing offline.", "Lesson unavailable", INotificationType.error);
      throw new Error('Lesson content is not available for viewing offline.');
    }

    const lessonMediaBlob = new Blob([lessonContent.data], {
      type: lessonContent.contentType,
    });

    URL.revokeObjectURL(this.localVideoUrl);
    this.localVideoUrl = URL.createObjectURL(lessonMediaBlob);

    try {
      await this.player.load(this.localVideoUrl, 0, 'video/mp4');
      this.loadSubtitles();
    } catch (error) {
      this.onError(error);
      toastHelper("VideoLoadFailed", "VideLoad_Failed", INotificationType.error)
    }
  }

  /**
   * 
   * @param isTokenRequired Determines whether token required or not
   * @returns {void}
   */
  private setRemoteVideo = async (isTokenRequired: boolean): Promise<void> => {
    if (!isTokenRequired || AppConfig.isHubDevice) {
      this.loadVideoAsync(false);
      return
    }
    const token = this.props.lesson.Data.PlaybackSASToken;
    if (!token || isSASTokenExpired(token)) {
      const lessonId = this.props.lesson.Data.Id;
      const blobUrl = this.props.lesson.Data.PlaybackUrl;
      this.props.dispatch(GetLessonSASTokenRequest.create({ lessonId, blobUrl }));
    } else {
      this.setState(
        {
          token: token,
        },
        () => this.loadVideoAsync(true)
      );
    }
  }

  /**
   * Loads the remote video (DASH/HLS manifest) and subtitles
   * @param isTokenRequired Determines whether token required or not
   */
  private loadVideoAsync = async (isTokenRequired: boolean) => {
    const { videoComponentRef } = this;
    const videoRef = videoComponentRef.current;

    if (!videoRef) throw new Error('Video component reference not found');
    if (!this.player) throw new Error('Shaka player not initialized');

    let videoUrl = this.props.lesson.Data.PlaybackUrl;
    if (isIOS()) {
      videoUrl = this.getHlsManifest(this.props.lesson.Data.PlaybackUrl)
    }

    if (isTokenRequired && !isIOS()) {
      this.player.getNetworkingEngine()?.registerRequestFilter(this.networkRequestFilter);
    }

    try {
      await this.player.load(isTokenRequired ? videoUrl + this.state.token : videoUrl);
      this.loadSubtitles();
    } catch (error) {
      this.onError(error);
      toastHelper("VideoLoadFailed", "VideLoad_Failed", INotificationType.error)
    }
  }

  /**
   * Load subtitles into the player
   */
  private loadSubtitles = () => {
    const videoRef = this.videoComponentRef.current;
    let videoTextTracks: TextTrack[] = [];
    if (this.props.lesson.Data.VideoTextTracks) {
      const parsedTracks = JSON.parse(this.props.lesson.Data.VideoTextTracks);
      videoTextTracks = parsedTracks?.textTracks || [];
    }

    if (videoTextTracks?.length > 0) {
      try {
        videoTextTracks.forEach(async t => {
          if (!this.player) throw new Error('Shaka player not initialized');

          const key = getLanguageKeyFromTextTrack(t);

          if (isIOS() && videoRef) {
            this.addSubtitleTrack(videoRef, t.src, key || t.label, t.label);
          } else {
            await this.player.addTextTrackAsync(t.src, key || t.label, 'subtitles', 'text/vtt')
          }
        });
      } catch (error) {
        trackException(error as Error, "ADD_TEXT_TRACK_ERROR");
      }
    }
  }

  /**
   * Add subtitle track
   * @param videoElement HTMLVideoElement to which player is attached
   * @param url Subtitle file URL
   * @param key Subtitle language
   * @param label Subtitle display label
   */
  private addSubtitleTrack = (
    videoElement: HTMLVideoElement,
    url: string,
    key: string,
    label: string
  ) => {
    const trackElement = document.createElement('track');
    trackElement.src = url;
    trackElement.kind = 'subtitles';
    trackElement.srclang = key;
    trackElement.label = label;
    trackElement.default = false; // Set or not as default subtitle
    videoElement.appendChild(trackElement);
  }

  /**
   * Checks whether the video to be loaded is ABR manifest
   * @returns {boolean}
   */
  private isManifestType = (): boolean => {
    const videoUrl = this.props.lesson.Data.PlaybackUrl;
    const urlObject = new URL(videoUrl);
    const pathname = urlObject.pathname;
    const extension = pathname.substring(pathname.lastIndexOf(".") + 1).toLowerCase();

    // Resolve true if the extension is not "mp4", otherwise false
    return extension !== "mp4";
  }

  /**
   * Save the progress of the video to local storage
   * @param lessonId lesson identifier of the video lesson
   * @returns {void}
   */
  private saveLocalProgress = (lessonId: number): void => {
    const { current: videoRef } = this.videoComponentRef;
    if (!videoRef) return;

    const progress = videoRef.currentTime.toString() || "0";
    const currentProgressFromLocalStorage = localStorage.getItem(lessonId.toString()) || "0";

    if (parseInt(progress, 10) <= parseInt(currentProgressFromLocalStorage, 10)) {
      return;
    }

    localStorage.setItem(lessonId.toString(), progress);
  }

  /**
   * Calculates the current percentage of video completed
   * @returns {number | undefined} completion percentage of the video lesson
   */
  private calculateCurrentVideoTimeCompleted = (): number | undefined => {
    const { current: videoRef } = this.videoComponentRef;
    if (!videoRef) return;

    return ((videoRef.currentTime / videoRef.duration) * 100) || 0
  }

  /**
   * Save the progress of the video to server
   * @param lessonId lesson identifier of the video lesson
   * @returns {Promise<void>}
   */
  private saveProgressAsync = async (
    lessonId: number
  ): Promise<void> => {
    const { lesson, updateCourseStatus, dispatch, courseId } = this.props;

    const { current: videoRef } = this.videoComponentRef;
    if (!videoRef) return;

    try {
      const videoProgressDuration = videoRef.currentTime;
      const completedPercentage = this.calculateCurrentVideoTimeCompleted();

      if (
        (completedPercentage && completedPercentage >= AppConfig.updateCompletionStatusOnPercentage) &&
        (lesson.CompletionPercentage !== 100)
      ) {
        updateCourseStatus(lesson, "completed");
        this.setState(() => ({ isCompleted: true }));
      }

      const courseModuleProgress: any = {
        VideoProgressDuration: Math.floor(videoProgressDuration),
      };

      const action = SaveLessonProgressCheckpointRequest.create({
        courseId: courseId,
        lessonId: lessonId,
        courseModuleProgress: courseModuleProgress,
      });

      dispatch(action);
    } catch (error: any) {
      trackException(error, "SAVE_VIDEO_PROGRESS_ERROR");
    }
  }

  /**
   * Clear all auto-save intervals
   */
  private clearAutoSaveIntervals = async (): Promise<void> => {
    await this.clearIntervalAsync(this.localStorageProgressInterval, this.isLocalStorageProgressRunning);
    await this.clearIntervalAsync(this.serverStorageProgressInterval, this.isServerStorageProgressRunning);
  }

  /**
   * Auto-save progress to local and remote
   * @returns {void}
   */
  private autoSaveProgress = (): void => {
    const { lesson } = this.props;
    if (!lesson) {
      return;
    }

    const lessonId = lesson.CourseItemId;

    // save progress locally every 2 seconds.
    this.startInterval(
      this.localStorageProgressInterval,
      this.isLocalStorageProgressRunning,
      async () => this.saveLocalProgress(lessonId),
      AppConfig.videoAutoSaveLocalStorageFrequency);

    // save progress to server every 20 seconds.
    this.startInterval(
      this.serverStorageProgressInterval,
      this.isServerStorageProgressRunning,
      async () => this.saveProgressAsync(lessonId),
      AppConfig.videoAutoSaveServerStorageFrequency); // call uploadVideoProgressToServer every 20 seconds
  }

  /**
   * Starts an interval with given callback function
   * @param intervalRef Interval ref object
   * @param isRunningRef Running interval ref object
   * @param callback Callback to be run in interval
   * @param delay Interval repeat duration
   */
  private startInterval = (
    intervalRef: React.MutableRefObject<NodeJS.Timeout | null>,
    isRunningRef: React.MutableRefObject<boolean | null>,
    callback: () => Promise<void>,
    delay: number
  ) => {
    if (intervalRef.current) {
      clearInterval(intervalRef.current);
    }

    intervalRef.current = setInterval(async () => {
      if (!isRunningRef.current) {
        isRunningRef.current = true;
        await callback();
        isRunningRef.current = false;
      }
    }, delay);
  }

  /**
   * Clear an interval using the provided ref object
   * @param intervalRef Interval ref object
   * @param isRunningRef Running interval ref object
   * @returns {Promise<void>}
   */
  private clearIntervalAsync = (
    intervalRef: React.MutableRefObject<NodeJS.Timeout | null>,
    isRunningRef: React.MutableRefObject<boolean | null>
  ): Promise<void> => {
    return new Promise<void>((resolve) => {
      if (intervalRef.current) {
        clearInterval(intervalRef.current);
        intervalRef.current = null;
      }

      const checkIfRunning = () => {
        if (!isRunningRef.current) {
          resolve();
        } else {
          setTimeout(checkIfRunning, 50); // Check every 50ms
        }
      };

      checkIfRunning();
    });
  }

  /**
   * Gets the maximum of the progress duration of video between local and remote
   * @returns {number}
   */
  private getVideoMaxProgress = (): number => {
    const { lesson } = this.props;
    if (!lesson) {
      return 0;
    }
    const cloudProgress = lesson.VideoProgressDuration || 0;
    const videoProgressTimeFromLocalStorage = localStorage.getItem(
      lesson.CourseItemId.toString()
    ) || "0";

    const videoProgressTimeFromLocalStorageInSeconds = parseInt(videoProgressTimeFromLocalStorage, 10);
    const maxTime = Math.max(
      cloudProgress,
      videoProgressTimeFromLocalStorageInSeconds
    );
    return maxTime;
  }

  render = () => {
    const { lesson, isLocked } = this.props;
    const isAudio = lesson.Data.LessonType === LessonItemType.Audio;

    return (
      <VideoContainer ref={this.videoContainerRef}>
        <Video
          className="shaka-video"
          ref={this.videoComponentRef}
          poster={this.props.lesson.Data.ThumbnailUrl}
          crossOrigin="anonymous"
          preload="metadata"
        >
          <track kind="captions" />
        </Video>

        {isAudio && (
          <AudioPoster
            id="audio-poster"
            image={require("../../assets/audio_poster.svg")}
            onClick={this.onAudioPosterClick}
          />
        )}

        {isLocked && (
          <Poster
            id="locked-poster"
            image={
              isAudio
                ? require("../../assets/audio_poster.svg")
                : DOMPurify.sanitize(lesson.Data.ThumbnailUrl)
            }
            isMobile={this.props.isMobile}
          />
        )}
      </VideoContainer>
    );
  }
}

const mapStateToProps = (state: IAppState) => ({
  networkStatus: state.ui.networkStatus
})

export default connect(mapStateToProps)(CourseVideoPlayer);