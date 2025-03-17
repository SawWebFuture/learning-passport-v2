// ***********************************************************************
// <copyright file="StringConstants.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using MEC_Mobile.LocResources;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="StringConstants" />
    /// </summary>
    public static class StringConstants
    {
        /// <summary>
        /// The application center application identifier
        /// </summary>
        public static string AppCenterAppId = DeploymentConstants.AppCenterId;

        /// <summary>
        /// The application primary color
        /// </summary>
        public static string AppPrimaryColor = DeploymentConstants.AppPrimaryColor;

        /// <summary>
        /// The application default icon color
        /// </summary>
        public static string AppDefaultIconColor = "#454445";

        /// <summary>
        /// The localizable languages
        /// </summary>
        public static string LocalizableLanguages = DeploymentConstants.LocalizableLanguages?.TrimEnd(';');

        /// <summary>
        /// The localization languages and codes
        /// </summary>
        public static Dictionary<string, string> localizationLanguagesAndCodes = new Dictionary<string, string> {
            { "en-US", "English" },
            { "hi", "हिंदी" },
            { "te", "తెలుగు" },
            { "ar", "عربى" },
            { "vi", "Tiếng Việt" },
            { "ms-rMY", "Melayu" },
            { "es", "Español" },
            { "fr", "Français" },
            { "tet", "Tetum" },
            { "sq-AL", "Shqip" },
            { "uk", "Українська" },
            { "lt-LT", "Lithuanian" },
            { "so", "Afsoomaali" },
            { "pt-BR", "Português" },
            { "lo-LA", "Lao" },
            { "th", "ภาษาไทย" },
            { "bn-IN", "বাংলা" },
            { "fi", "Suomalainen" },
            { "sv", "Svenska" },
            { "zh-CN", "汉语" },
            { "zh-TW", "漢語" },
            { "nl", "Nederlands" },
            { "rw", "ikinyarwaanda" },
            { "id", "Bahasa Indonesia" },
            { "fil", "Tagalog" },
            { "km", "ភាសាខ្មែរ" },
            { "ru", "русский" },
            { "ja", "日本語" },
            { "uz", "Uzbek" },
            { "sr", "Српски" }, // (Serbian Cyrillic)
            { "sr-Latn-BA", "Srpski" }, // (Serbian Latin)
            { "sr-Latn-ME", "Serbian (Latin) (Montenegro)" },
            { "sr-Cyrl-ME", "Serbian (Montenegro)" },
            { "my", "မြန်မာဘာသာ"},
            { "it", "Italiano" },
            { "af", "Afrikaans" },
            { "am", "Amharic" },
            { "he", "Hebrew" },
            { "ps", "Kurdî" },
            { "ky", "Kyrgyz" },
            { "bg", "български" },
            { "ur", "اردو" },
            { "rm", "Romani čhib" }, 
            { "bs", "Bosanski" }, 
            { "ro", "Română" }, 
            { "fo", "Русиньский Язык" },
            { "sk", "Slovenčina" }, 
            { "hr", "Hrvatski" },
            { "be", "ਪੰਜਾਬੀ" },
            { "gu-IN", "ગુજરાતી" },
            { "mr-IN", "मराठी" },
            { "kn-IN", "ಕನ್ನಡ" },
            { "ml-IN", "മലയാളം" },
            { "as-IN", "অসমীয়া" },
			{ "de-DE", "Deutsch" },
			{ "hu-HU", "Magyar" },
			{ "kk-KZ", "Kazakh" },
			{ "lo", "Lao" },
			{ "lt", "Lietuvių kalba" },
			{ "ms", "Malay" },
			{ "or-IN", "Odia" },
			{ "pa-IN", "Punjabi" }, 
			{ "pl-PL", "Polski" },
			{ "sq", "Albanian" },
            { "ta-IN", "Tamil" },
            { "cy-GB", "Welsh" }
        };

        /// <summary>
        /// The scope
        /// </summary>
        public static string Scope = "r_basicprofile r_emailaddress r_JYMBII rw_jobapplications";

        /// <summary>
        /// The authorize URL
        /// </summary>
        public static string AuthorizeUrl = "https://www.linkedin.com/oauth/v2/authorization";

        /// <summary>
        /// The access token URL
        /// </summary>
        public static string AccessTokenUrl = "https://www.linkedin.com/oauth/v2/accessToken";

        /// <summary>
        /// The recommended job URL
        /// </summary>
        public static string RecommendedJobUrl = "https://api.linkedin.com/v2/recommendedJobs?q=byMember&start={0}&count={1}";

        /// <summary>
        /// The linked in redirect URL
        /// </summary>
        public static string LinkedInRedirectUrl = "https://projectsangam.azurewebsites.net/LinkedInRedirect.html";

        /// <summary>
        /// The linked in job view URL
        /// </summary>
        public static string LinkedInJobViewUrl = "https://www.linkedin.com/jobs/view/{0}";

        /// <summary>
        /// The linked in API URL
        /// </summary>
        public static string LinkedInApiUrl = "https://api.linkedin.com/";

        /// <summary>
        /// The linked in register URL
        /// </summary>
        public static string LinkedInRegisterUrl = "https://www.linkedin.com";

        /// <summary>
        /// The login endpoint
        /// </summary>
        public static string LoginEndpoint = "{0}/ExternalAuthentication/Login?language=";

        /// <summary>
        /// The redirect URL
        /// </summary>
        public static string RedirectUrl = "{0}/ExternalAuthentication/Redirect";

        /// <summary>
        /// The start position for jobs
        /// </summary>
        public static int StartPositionForJobs = 0;

        /// <summary>
        /// Defines the NumberOfJobsToFetch
        /// </summary>
        public static int NumberOfJobsToFetch = 20;

        /// <summary>
        /// Defines the AzureMediaPlayerWidthSegment
        /// </summary>
        public const double AzureMediaPlayerWidthSegment = 16;

        /// <summary>
        /// Defines the AzureMediaPlayerHeightSegment
        /// </summary>
        public const double AzureMediaPlayerHeightSegment = 9;

        /// <summary>
        /// Defines the TabletTileSize
        /// </summary>
        public const double TabletTileSize = 200;

        /// <summary>
        /// Defines the Course Item Left Right Margin on Tablet
        /// </summary>
        public const int CourseTileHorizontalMargin = 20;

        /// <summary>
        /// Defines the TabletTileImgSize
        /// </summary>
        public const double TabletTileImgSize = 160;

        /// <summary>
        /// Defines the PhoneTileImgWidth
        /// </summary>
        public const double PhoneTileImgWidth = 105;

        /// <summary>
        /// Defines the PhoneTileImgHeight
        /// </summary>
        public const double PhoneTileImgHeight = 75;

        /// <summary>
        /// Defines the PhoneTileLeftMargin
        /// </summary>
        public const double PhoneTileLeftMargin = 20;

        /// <summary>
        /// Defines the CourseImageHeight
        /// </summary>
        public const double CourseImageHeight = 171;

        /// <summary>
        /// Defines the TabletCourseImageHeight
        /// </summary>
        public const double TabletCourseImageHeight = 113;

        /// <summary>
        /// Defines the ProfileHeaderTitleIconRotation
        /// </summary>
        public const int ProfileHeaderTitleIconRotation = 180;

        /// <summary>
        /// Defines the CertificateTileHeight
        /// </summary>
        public const int CertificateTileHeight = 80;

        /// <summary>
        /// Defines the Category maximum number of characters to display.
        /// </summary>
        public const int CategoryMaxDisplayLength = 30;

        /// <summary>
        /// Defines the courseCompletedStatus
        /// </summary>
        public const string courseCompletedStatus = "Success";

        /// <summary>
        /// Defines the courseCompletedPercentage
        /// </summary>
        public const double courseCompletedPercentage = 100;

        /// <summary>
        /// Defines the ScrollFindCourseBufSize
        /// </summary>
        public const int ScrollFindCourseBufSize = 800;

        /// <summary>
        /// Defines the ResetCourseCounter
        /// </summary>
        public static int ResetCourseCounter = 0;

        /// <summary>
        /// Defines the RetryCounter
        /// </summary>
        public static int RetryCounter = 1;

        /// <summary>
        /// The view animation speed
        /// </summary>
        public static uint ViewAnimationSpeed = 700;

        /// <summary>
        /// The uwp device
        /// </summary>
        public const string UWPDevice = "UWP";

        /// <summary>
        /// The profile string type
        /// </summary>
        public const string ProfileStringType = "String";

        /// <summary>
        /// The profile dropdown type
        /// </summary>
        public const string ProfileDropDownType = "Dropdown";

        /// <summary>
        /// The profile multiselect type
        /// </summary>
        public const string ProfileMultiSelectType = "Multiselect";

        /// <summary>
        /// The flex direction
        /// </summary>
        public static FlowDirection FlexDirection = UtilityHelper.FlexDirection();

        /// <summary>
        /// The API waiting duration
        /// </summary>
        public static int ApiWaitingDuration = 30;

        /// <summary>
        /// Defines the NotificationPageSize
        /// </summary>
        public const int NotificationPageSize = 10;

        /// <summary>
        /// Defines the ServiceCallHoldDuration
        /// </summary>
        public const int ServiceCallHoldDuration = 30;

        /// <summary>
        /// Defines the NewUpdate
        /// </summary>
        public static string NewUpdate = AppResource.NewUpdateText;

        /// <summary>
        /// Defines the DownloadNewVersion
        /// </summary>
        public static string DownloadNewVersion = AppResource.DownloadNewVersionText;

        /// <summary>
        /// Defines the YesTitle
        /// </summary>
        public static string YesTitle = AppResource.YesTitle;

        /// <summary>
        /// Defines the NoTitle
        /// </summary>
        public static string NoTitle = AppResource.NoTitle;

        /// <summary>
        /// Defines the PlayStoreConnectionError
        /// </summary>
        public static string PlayStoreConnectionError = AppResource.PlayStoreConnectionError;

        /// <summary>
        /// Defines the PlayStoreRegexMatchError
        /// </summary>
        public static string PlayStoreRegexMatchError = "Unable to fetch version from playstore due to failure in Regex match";

        /// <summary>
        /// Defines the AppValidationError
        /// </summary>
        public static string AppValidationError = AppResource.AppValidationErrorText;

        /// <summary>
        /// Defines the CultureExceptionMsg
        /// </summary>
        public const string CultureExceptionMsg = "Culture identifier not found";

        /// <summary>
        /// class for holding download lesson result.
        /// </summary>
        public class DownloadResultData
        {
            /// <summary>
            /// Defines the documentPath
            /// </summary>
            public string documentPath;

            /// <summary>
            /// Defines the statusCode
            /// </summary>
            public int statusCode;
        }

        /// <summary>
        /// Defines the IsPhone
        /// </summary>
        public static bool IsPhone = Device.Idiom == TargetIdiom.Phone;

        /// <summary>
        /// Defines the Authority
        /// </summary>
        public static string Authority = "https://login.microsoftonline.com/{0}";

        /// <summary>
        /// Defines the PrivacyUrl
        /// </summary>
        public static string PrivacyUrl = "https://privacy.microsoft.com/en-us/privacystatement";

        /// <summary>
        /// Defines the ViewJobs
        /// </summary>
        public static bool ViewJobs = ConvertValue<bool>(DeploymentConstants.ViewJobs);

        /// <summary>
        /// Defines the ViewLinkedInCourses
        /// </summary>
        public static bool ViewLinkedInCourses = false;

        /// <summary>
        /// Defines the EnableExamAudit
        /// </summary>
        public static bool EnableExamAudit = ConvertValue<bool>(DeploymentConstants.EnableExamAudit);

        /// <summary>
        /// Defines the CoursePageViewEvent
        /// </summary>
        public static string CoursePageViewEvent = "Course";

        /// <summary>
        /// Defines the LessonPageViewEvent
        /// </summary>
        public static string LessonPageViewEvent = "Lesson";

        /// <summary>
        /// Defines the QuizPageViewEvent
        /// </summary>
        public static string QuizPageViewEvent = "Quiz";

        /// <summary>
        /// Defines the NumOfVisit
        /// </summary>
        public static string NumOfVisit = "NumOfVisits";

        /// <summary>
        /// Defines the CourseIdProperty
        /// </summary>
        public static string CourseIdProperty = "CourseId";

        /// <summary>
        /// Defines the CourseItemIdProperty
        /// </summary>
        public static string CourseItemIdProperty = "CourseItemId";

        /// <summary>
        /// Defines the QuizIdProperty
        /// </summary>
        public static string QuizIdProperty = "QuizIdId";

        /// <summary>
        /// Defines the PageVisitDateStamp
        /// </summary>
        public static string PageVisitDateStamp = "Date";

        /// <summary>
        /// Defines the PageVisitTimeSpent
        /// </summary>
        public static string PageVisitTimeSpent = "TimeSpent";

        /// <summary>
        /// Defines the PageViewEventProperty
        /// </summary>
        public static string PageViewEventProperty = "CourseItemType";

        /// <summary>
        /// Defines the PageAnalyticsCurrentDateFormat
        /// </summary>
        public static string PageAnalyticsCurrentDateFormat = "dd-MM-yyyy";

        /// <summary>
        /// Defines the PageTrackingCode
        /// </summary>
        public static string PageTrackingCode = "Page visited";

        /// <summary>
        /// Defines the DocDownloadedTrackingCode
        /// </summary>
        public static string DocDownloadedTrackingCode = "Document downloaded";

        /// <summary>
        /// Defines the DocPageVisitedTrackingCode
        /// </summary>
        public static string DocPageVisitedTrackingCode = "Document opened";

        /// <summary>
        /// Defines the VideoPageVisitedTrackingCode
        /// </summary>
        public static string VideoPageVisitedTrackingCode = "Page viewed";

        /// <summary>
        /// Defines the VideoFilePlayedTrackingCode
        /// </summary>
        public static string VideoFilePlayedTrackingCode = "Video Played";

        /// <summary>
        /// Defines the VideoFilePausedTrackingCode
        /// </summary>
        public static string VideoFilePausedTrackingCode = "Video Paused";

        /// <summary>
        /// Defines the VideoCompletedTrackingCode
        /// </summary>
        public static string VideoCompletedTrackingCode = "Video Completed";

        /// <summary>
        /// Defines the VideoDownloadedTrackingCode
        /// </summary>
        public static string VideoDownloadedTrackingCode = "Video downloaded";

        /// <summary>
        /// Defines the JobsDetailsViewedTrackingCode
        /// </summary>
        public static string JobsDetailsViewedTrackingCode = "Details viewed";

        /// <summary>
        /// Defines the JobsApplyClickedTrackingCode
        /// </summary>
        public static string JobsApplyClickedTrackingCode = "Apply clicked";

        /// <summary>
        /// Defines the JobsKnowMoreClickedTrackingCode
        /// </summary>
        public static string JobsKnowMoreClickedTrackingCode = "Know More clicked";

        /// <summary>
        /// Defines the CourseEventCategory
        /// </summary>
        public static string CourseEventCategory = "Course";

        /// <summary>
        /// Defines the QuizEventCategory
        /// </summary>
        public static string QuizEventCategory = "Quiz";

        /// <summary>
        /// Defines the LessonEventCategory
        /// </summary>
        public static string LessonEventCategory = "Lesson";

        /// <summary>
        /// Defines the DocEventCategory
        /// </summary>
        public static string DocEventCategory = "Document";

        /// <summary>
        /// Defines the VideoEventCategory
        /// </summary>
        public static string VideoEventCategory = "Video";

        /// <summary>
        /// Defines the JobsEventCategory
        /// </summary>
        public static string JobsEventCategory = "Jobs";

        /// <summary>
        /// Defines the AnalyticsTrackingPlay
        /// </summary>
        public static string AnalyticsTrackingPlay = "play";

        /// <summary>
        /// Defines the AnalyticsTrackingPause
        /// </summary>
        public static string AnalyticsTrackingPause = "pause";

        /// <summary>
        /// Defines the AnalyticsTrackingEnded
        /// </summary>
        public static string AnalyticsTrackingEnded = "ended";

        /// <summary>
        /// Defines the VideoFullScreen
        /// </summary>
        public static string VideoFullScreen = "fullscreen";

        /// <summary>
        /// Defines the VideoExitFullScreen
        /// </summary>
        public static string VideoExitFullScreen = "exitfullscreen";

        /// <summary>
        /// Defines the mpegDashFileFormat
        /// </summary>
        public static string mpegDashFileFormat = "ism/manifest(format=mpd-time-csf)";

        /// <summary>
        /// Defines the Key_FirstName
        /// </summary>
        public static string Key_FirstName = "First Name";

        /// <summary>
        /// Defines the Key_ProfilePicURL
        /// </summary>
        public static string Key_ProfilePicURL = "ProfilePicUrl";

        /// <summary>
        /// Defines the Key_PrivacyTermsURL
        /// </summary>
        public static string Key_PrivacyTermsURL = "PrivacyTerms";

        /// <summary>
        /// Defines the Key_LastName
        /// </summary>
        public static string Key_LastName = "Last Name";

        /// <summary>
        /// Defines the Key_IsCompleted
        /// </summary>
        public static string Key_IsCompleted = "IsComplete";

        /// <summary>
        /// Defines the RIN_Player_Error
        /// </summary>
        public static string RIN_Player_Error = AppResource.VideoQuizError;

        /// <summary>
        /// Defines the LessonsStr
        /// </summary>
        public static string LessonsStr = AppResource.Lessons;

        /// <summary>
        /// Defines the TimeStampFormat
        /// </summary>
        public static string TimeStampFormat = "yyyy-MM-ddTHH:mm:ss";

        /// <summary>
        /// Defines the MillSecPrecisionStr
        /// </summary>
        public static string[] MillSecPrecisionStr =
            new string[] { "Z", ".fZ", ".ffZ", ".fffZ", ".ffffZ", ".fffffZ", ".ffffffZ", ".fffffffZ" };

        /// <summary>
        /// Defines the EmailRegex
        /// </summary>
        public static string EmailRegex = @"^(?("")("".+?(?<!\\)""@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))" +
                @"(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$";

        /// <summary>
        /// Defines the PhoneRegex
        /// </summary>
        public static string PhoneRegex = @"\+?[0-9]{10}";

        /// <summary>
        /// The ConvertStrToDateTime
        /// </summary>
        /// <param name="dateStr">The dateStr<see cref="string"/></param>
        /// <param name="dateTime">The dateTime<see cref="DateTime"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool ConvertStrToDateTime(string dateStr, out DateTime dateTime)
        {
            int precMS = dateStr.Substring(dateStr.LastIndexOf(".")).Length - 2;
            string formatDateStr = TimeStampFormat + MillSecPrecisionStr[precMS];

            bool parsed = DateTime.TryParseExact(dateStr, formatDateStr,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out dateTime);

            return parsed;
        }

        /// <summary>
        /// The ConvertDateInMillisToStr
        /// </summary>
        /// <param name="dateMillies">The dateMillies<see cref="long"/></param>
        /// <returns>The <see cref="string"/></returns>
        public static string ConvertDateInMillisToStr(long dateMillies)
        {
            string dateStr = string.Empty;
            DateTime dateTime = new DateTime(dateMillies);
            //dateStr = dateTime.ToString("yyyy-MM-ddTHH:mm:ss");
            dateStr = dateTime.ToString("HH:mm dd-MM-yyyy", CultureInfo.InvariantCulture);
            return dateStr;
        }

        /// <summary>
        /// Defines the AuthError
        /// </summary>
        public const string AuthError = "Authentication Error ";

        /// <summary>
        /// Defines the JSInterface
        /// </summary>
        public const string JSInterface = "jsBridge";

        /// <summary>
        /// Defines the ClearCookies
        /// </summary>
        public const string ClearCookies = "ClearCookies";

        /// <summary>
        /// Defines the StateKey
        /// </summary>
        public const string StateKey = "StateKey";

        /// <summary>
        /// Defines the VideoLessonProtectionType
        /// </summary>
        public static string VideoLessonProtectionType = "AES";

        /// <summary>
        /// Defines the DateTimeFormat
        /// </summary>
        public static string DateTimeFormat = "yyyy-MM-ddTHH:mm:ssZ";

        /// <summary>
        /// Defines the BaseDate
        /// </summary>
        public static DateTime BaseDate = new DateTime(1970, 1, 1);

        /// <summary>
        /// Defines the HourInMillis
        /// </summary>
        public static double HourInMillis = 60 * 60 * 1000;

        /// <summary>
        /// Defines the BufferTimeInMillis
        /// </summary>
        public static double BufferTimeInMillis = 5 * 60 * 1000;

        /// <summary>
        /// Defines the loginFlowType
        /// </summary>
        public static LoginFlowType loginFlowType = !string.IsNullOrEmpty(DeploymentConstants.LoginFlow) ? (LoginFlowType)System.Enum.Parse(typeof(LoginFlowType),
            DeploymentConstants.LoginFlow) : LoginFlowType.B2C;

        /// <summary>
        /// Defines the identityProviders
        /// </summary>
        public static IdentityProvider identityProviders = !string.IsNullOrEmpty(DeploymentConstants.IdentityProviderString) ? (IdentityProvider)System.Enum.Parse(typeof(IdentityProvider), DeploymentConstants.IdentityProviderString.ToUpper()) : IdentityProvider.PHONE;

        /// <summary>
        /// Defines the LanguageSelected
        /// </summary>
        public const string LanguageSelected = "languageSelected";

        /// <summary>
        /// Defines the MessageAuthToken
        /// </summary>
        public const string MessageAuthToken = "messageAuthToken";

        /// <summary>
        /// Defines the ProfileRefreshMsg
        /// </summary>
        public const string ProfileRefreshMsg = "messageRefreshProfileData";

        /// <summary>
        /// Defines the ProfileDropdownValue
        /// </summary>
        public const string ProfileDropdownValue = "messageDropdownData";

        /// <summary>
        /// Defines the ProfilePicUpdateMsg
        /// </summary>
        public const string ProfilePicUpdateMsg = "updateProfilePic";

        /// <summary>
        /// Defines the AllowLandscapePortraitMsg
        /// </summary>
        public const string AllowLandscapePortraitMsg = "allowLandScapePortrait";

        /// <summary>
        /// Defines the FullScreen
        /// </summary>
        public const string FullScreen = "fullscreen";

        /// <summary>
        /// Defines the ExitFullScreen
        /// </summary>
        public const string ExitFullScreen = "exitfullscreen";

        /// <summary>
        /// Defines the Replay
        /// </summary>
        public const string Replay = "replay";

        /// <summary>
        /// Defines the CoursesFetchComplete
        /// </summary>
        public const string CoursesFetchComplete = "fetchCoursesComplete";

        /// <summary>
        /// Defines the Notification_Downloading_msg
        /// </summary>
        public static string NotificationDownloadingMsg = AppResource.NotificationDownloading;

        /// <summary>
        /// Defines the NotificationDownloadDoneMsg
        /// </summary>
        public static string NotificationDownloadDoneMsg = AppResource.NotificationDownloadDone;

        /// <summary>
        /// Defines the NotificationDownloadFailedMsg
        /// </summary>
        public static string NotificationDownloadFailedMsg = AppResource.DownloadFailedTitle;

        /// <summary>
        /// Defines the Notification_Progress
        /// </summary>
        public static int NotificationProgress = 100;

        /// <summary>
        /// Defines the NotificationProgressTag
        /// </summary>
        public static string NotificationProgressTag = "Progress";

        /// <summary>
        /// Defines the NotificationTagUWP
        /// </summary>
        public static string NotificationTagUWP = "Downloads";

        /// <summary>
        /// Defines the LogException_Msg
        /// </summary>
        public static string LogExceptionMsg = "Exception Message: {0}  StackTrace: {1} Source: {2} Inner Exception: {3}";

        /// <summary>
        /// Defines the LogExceptionKey
        /// </summary>
        public static string LogExceptionKey = "ExceptionLogs";

        /// <summary>
        /// Defines the LogException_Measurements
        /// </summary>
        public static string LogExceptionMeasurements = "ExceptionTime";

        /// <summary>
        /// Defines the ExternalLink
        /// </summary>
        public static string ExternalLink = "ExternalLink";

        /// <summary>
        /// Defines the EnrollInCourse
        /// </summary>
        public static string EnrollInCourse = AppResource.EnrollCourse;

        /// <summary>
        /// Defines the SecondaryContentAttributes
        /// </summary>
        public static List<string> SecondaryContentAttributes = new List<string> { "auxVideoUrl", "auxPptUrl", "auxPdfUrl", "auxWordUrl", "auxZipUrl" };

        /// <summary>
        /// Defines the MapJobCourse
        /// </summary>
        public static Dictionary<string, string> MapJobCourse = new Dictionary<string, string>()
        {
            { "Customer care", "BPO" },
            { "Customer Care", "BPO" },
            { "BPO", "BPO" },
            { "Restaurant", "Food and Beverage" },
            { "Food and Beverage", "Food and Beverage"}
        };

        /// <summary>
        /// Defines the JavaNetUnknownHostException
        /// </summary>
        public const string JavaNetUnknownHostException = "Java.Net.UnknownHostException";

        /// <summary>
        /// Defines the DisabledPropertyKey
        /// </summary>
        internal const string DisabledPropertyKey = "AppStatus";

        /// <summary>
        /// Defines the SecurityAlertMessage
        /// </summary>
        public static string SecurityAlertMessage = AppResource.SecurityAlertMessage;

        /// <summary>
        /// Defines the SecurityAlertTitle
        /// </summary>
        public static string SecurityAlertTitle = AppResource.SecurityAlertTitle;

        /// <summary>
        /// Defines the SecurityAlertButtonTitle
        /// </summary>
        public static string SecurityAlertButtonTitle = AppResource.SecurityAlertButtonTitle;

        /// <summary>The course description message</summary>
        public static string CourseDescriptionMessage = AppResource.CourseDescriptionText;

        /// <summary>
        /// The exit application MSG
        /// </summary>
        public const string ExitAppMsg = "ExitAppMsg";

        /// <summary>
        /// The back pressed
        /// </summary>
        public const string BackPressed = "BackPressed";

        /// <summary>
        /// The add course for download
        /// </summary>
        public const string AddCourseForDownload = "AddCourseForDownload";

        /// <summary>
        /// The course download completed
        /// </summary>
        public const string CourseDownloadCompleted = "CourseDownloadCompleted";

        /// <summary>
        /// The show dowload snack bar
        /// </summary>
        public const string ShowDowloadSnackBar = "ShowSnackBar";

        /// <summary>
        /// The hide download snack bar
        /// </summary>
        public const string HideDownloadSnackBar = "HideSnackBar";

        /// <summary>
        /// The show error snack bar
        /// </summary>
        public const string ShowErrorSnackBar = "ShowErrorSnackBar";

        /// <summary>
        /// The show success MSG snack bar
        /// </summary>
        public const string ShowSuccessMsgSnackBar = "ShowSuccessMsgSnackBar";

        /// <summary>
        /// The course progress lesson wise
        /// </summary>
        public const string CourseProgressLessonWise = "CourseProgressLessonWise";

        /// <summary>
        /// The User Id Not White Listed Error Code
        /// </summary>
        public const string UserIdNotWhiteListedErrorCode = "1379";

        /// <summary>
        /// The accessibility help text for profile edit button.
        /// </summary>
        public const string ProfileEditHelpText = "edit button, double tap to edit";

        /// <summary>
        /// The close button help text.
        /// </summary>
        public const string CloseButtonHelpText = "close button";

        /// <summary>
        /// The search image help text.
        /// </summary>
        public const string SearchImageHelpText = "search image";

        /// <summary>
        /// The clear search help text.
        /// </summary>
        public const string ClearSearchHelpText = "clear search text button, double tap to clear search text";

        /// <summary>
        /// Them image name.
        /// </summary>
        public const string ImageName = "image";

        /// <summary>
        /// The course tile name.
        /// </summary>
        public const string CourseTileName = "Course tile";

        /// <summary>
        /// The double tap to activate text.
        /// </summary>
        public const string DoubleTapToActivateText = "double tap to activate";

        /// <summary>
        /// The invalid redirect URI error.
        /// </summary>
        public const string InvalidRedirectUriError = "Invalid Redirect URI";

        /// <summary>
        /// The activity not found error.
        /// </summary>
        public const string ActivityNotFoundError = "The current Activity can not be detected. Ensure that you have called Init in your Activity or Application class.";

        /// <summary>
        /// The AudioPoster URL
        /// </summary>
        public static string AudioPoster = DeploymentConstants.BaseUrl + "/Content/images/audioposter.svg";

        /// <summary>
        /// Html folder to save html file
        /// </summary>
        public const string HtmlFolder = "htmlfolder";

        /// <summary>
        /// Html bold start tag
        /// </summary>
        public const string HtmlBoldStartTag = "<b>";

        /// <summary>
        /// Html bold end tag
        /// </summary>
        public const string HtmlBoldEndTag = "</b>";
    }
}
