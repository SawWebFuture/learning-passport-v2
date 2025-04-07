import { IUser } from '../redux/user/models';
import { ICourseImageSizes } from '../utils/ImageURLParse';

interface AppSettings {
  logo: string;
  appTitle: string;
  defaultCourseImagesize: ICourseImageSizes;
  colorTheme: string;
  deploymentName: string;
  bannerTitle: string;
  bannerImage: string;
  footerTitle: string;
  footerText: string;
  idpType: string;
  LanguagesSupported: string;
  IsTeamsDeployment: string;
  IsTeamsWindow: boolean;
  appInsightsConnectionString: string;
  isHubDevice: boolean;
  isZeroRating: boolean;
  PhoneSignOut: string;
  isNotificationDisabled: boolean;
  isAppInsightEnabled: boolean;
  isCommentDisabled: boolean;
  allowEmbedDomains: string;
  IsCertificatesEarnedMetricsEnabled: boolean;
  IsCourseCompletionsTodayMetricsEnabled: boolean;
  isPriorityViewForLearnerEnabled: boolean;
  hideTopNavBar: boolean;
  externalWebsiteURL: string;
  externalWebsiteName: string;
  enableSeekVideo: boolean;
  hideCourseLibraryFlag: boolean;
  hideDefaultFooterInLearner: boolean;
  hideBrandingInLearner: boolean;
  enableCustomNavbar: boolean;
  enableNavbarLogo: boolean;
  enableNavbarSearch: boolean;
  enableNavbarLanguageSelection: boolean;
  enableNavbarNoticeBoard: boolean;
  enableNavbarNotification: boolean;
  enableNavbarProfile: boolean;
  enableNavbarInfo: boolean;
  enableCustomNavbarProfile: boolean;
  enablePDFLessonDownload: boolean;
  enableVariableHeightPDFViewer: boolean;
  maxFileSizeForOfflineDownloads: number;
  videoTraceLevel: number;
  defaultLanguage: string;
  OpenAIChatBotEnabled: boolean;
  PhoneAuthenticationIdpEndpoint : boolean;
  authMigrationStatus : number;
  PhoneAuthMigrationEnabledDate : Date | null;
  enableCustomScreenSizeRestrictions: boolean;
  maxBandwidth: number;
  enableAdaptationMetrics: boolean;
}

declare global {
  function GetUserInfo(): IUser;
  function GetAppSettings(): AppSettings;
  interface Window {
    API: {}
  }
}
