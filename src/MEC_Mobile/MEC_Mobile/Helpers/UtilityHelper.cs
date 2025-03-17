// ***********************************************************************
// <copyright file="UtilityHelper.cs" 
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
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Model;
    using Newtonsoft.Json.Linq;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.StringConstants;

    /// <summary>
    /// Class UtilityHelper
    /// </summary>
    public static class UtilityHelper
    {
        /// <summary>
        /// The animations enabled
        /// </summary>
        private static readonly bool AnimationsEnabled;

        /// <summary>
        /// Initializes static members of the <see cref="UtilityHelper"/> class.
        /// </summary>
        static UtilityHelper()
        {
            AnimationsEnabled = DependencyService.Get<IAppInformation>().IsAnimationsEnabled();
        }

        /// <summary>
        /// Gets the file type for lesson.
        /// </summary>
        /// <param name="fileType">Type of the file.</param>
        /// <returns>File Type</returns>
        public static FileType GetFileTypeForLesson(string fileType)
        {
            Enum.TryParse(fileType, out FileType fileTypeResult);
            return fileTypeResult;
        }

        /// <summary>
        /// Parses the file type enum.
        /// </summary>
        /// <param name="fileType">Type of the file.</param>
        /// <returns></returns>
        public static object ParseFileTypeEnum(string fileType)
        {
            try
            {
                object enumFileType = Enum.Parse(typeof(FileType), fileType);
                return enumFileType;
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Calculates the height as per aspect ratio.
        /// </summary>
        /// <param name="deviceWidth">Width of the device.</param>
        /// <param name="deviceHeight">Height of the device.</param>
        /// <param name="azureMediaPlayerWidthSegment">The azure media player width segment.</param>
        /// <param name="azureMediaPlayerHeightSegment">The azure media player height segment.</param>
        /// <param name="padding">The padding.</param>
        /// <returns>Height value</returns>
        public static double CalculateHeightAsPerAspectRatio(double deviceWidth, double deviceHeight, double azureMediaPlayerWidthSegment, double azureMediaPlayerHeightSegment, out double padding)
        {
            double widthRatio = deviceWidth / azureMediaPlayerWidthSegment;
            double height = widthRatio * azureMediaPlayerHeightSegment;
            padding = 0;
            if (height > deviceHeight)
            {
                padding = (height - deviceHeight) / 2;
                padding += 10;
                height = deviceHeight;
            }

            return height;
        }

        /// <summary>
        /// Calculates the height as per aspect ratio.
        /// </summary>
        /// <param name="deviceWidth">Width of the device.</param>
        /// <param name="azureMediaPlayerWidthSegment">The azure media player width segment.</param>
        /// <param name="azureMediaPlayerHeightSegment">The azure media player height segment.</param>
        /// <returns>Height Value</returns>
        public static double CalculateHeightAsPerAspectRatio(double deviceWidth, double azureMediaPlayerWidthSegment, double azureMediaPlayerHeightSegment)
        {
            double widthRatio = deviceWidth / azureMediaPlayerWidthSegment;
            double height = widthRatio * azureMediaPlayerHeightSegment;
            return height;
        }

        /// <summary>
        /// Checks the file format.
        /// </summary>
        /// <param name="fileType">Type of the file.</param>
        /// <returns>Boolean value</returns>
        public static bool CheckFileFormat(string fileType)
        {
            if (Enum.IsDefined(typeof(FileType), fileType.ToLower()))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// check is secure url function checks if the url given is secure
        /// </summary>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <returns>success: index of '?' failure: -1   </returns>
        public static int CheckIsSecureUrl(string lessonUrl)
        {
            int index = -1;
            if (lessonUrl == null || lessonUrl == string.Empty)
            {
                return index;
            }

            index = lessonUrl.IndexOf('?');
            return index;
        }

        /// <summary>
        /// Gets the filename.
        /// </summary>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <returns>File name</returns>
        public static string GetFilename(string lessonUrl)
        {
            string filename = string.Empty;
            try
            {
                // check for secure url
                int index = CheckIsSecureUrl(lessonUrl);
                if (index != -1)
                {
                    // secure url
                    int startIndexFilename = lessonUrl.LastIndexOf('/');
                    int length = index - startIndexFilename;

                    // the Substring method throws System.ArgumentOutOfRangeException: Length cannot be less than zero, to avoid that added Max method.
                    filename = lessonUrl.Substring(startIndexFilename + 1, Math.Max(length - 1, 0));
                }
                else
                { 
                    // not a secure url
                    filename = lessonUrl.Substring(lessonUrl.LastIndexOf("/") + 1);
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on UtilityHelper.GetFilename ", ex);
            }
            return filename;
        }

        /// <summary>
        /// Gets the localization languages.
        /// </summary>
        /// <returns>List of Languages</returns>
        public static List<string> GetLocalizationLanguages()
        {
            if (string.IsNullOrWhiteSpace(LocalizableLanguages))
            {
                LocalizableLanguages = "en-US";
            }

            List<string> languagesList = new List<string>(LocalizableLanguages.Split(';'));
            return languagesList.Select(language => localizationLanguagesAndCodes[language]).ToList();
        }

        /// <summary>
        /// Retrieves the elapse time of url from given URL. 
        /// This function is required to be called to verify secure url.
        /// </summary>
        /// <param name="lessonUrl">Content/Download url</param>
        /// <returns>Time in milliseconds on success, 0 otherwise</returns>
        public static double GetElapseTimeOfUrl(string lessonUrl)
        {
            string urlTimeStartToken = "se=";

            string queryUrl = lessonUrl.Substring(lessonUrl.LastIndexOf("?") + 1);
            string[] queryArray = queryUrl.Split('&');

            foreach (string queryStr in queryArray)
            {
                int index = queryStr.IndexOf(urlTimeStartToken);
                if (index != -1)
                {
                    string[] subQueryStr = queryStr.Split('=');
                    DateTime dateTime = DateTime.ParseExact(subQueryStr[1], DateTimeFormat, CultureInfo.InvariantCulture).ToUniversalTime();
                    TimeSpan timeSpan = dateTime - BaseDate;
                    return timeSpan.TotalMilliseconds;
                }
            }

            return 0;
        }

        /// <summary>
        /// Gets the current time in millis.
        /// </summary>
        /// <returns>Time in milli seconds</returns>
        public static double GetCurrentTimeInMillis()
        {
            return (DateTime.UtcNow - BaseDate).TotalMilliseconds;
        }

        /// <summary>
        /// Gets the current date.
        /// </summary>
        /// <param name="dateFormat">The date format.</param>
        /// <returns>Date time</returns>
        public static string GetCurrentDate(string dateFormat)
        {
            return DateTime.UtcNow.Date.ToString(dateFormat, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Checks if blob url is a secure blob url and validates  
        /// the url.
        /// </summary>
        /// <param name="lessonUrl">Content/Download url</param>
        /// <returns>true: refresh required, false: otherwise</returns>
        public static bool CheckRefreshBlobUrl(string lessonUrl)
        {
            string filename = GetFilename(lessonUrl);
            string fileType = filename.Substring(filename.LastIndexOf(".") + 1);
            if (fileType != null && CheckFileFormat(fileType) == false)
            {
                return false;
            }

            int index = CheckIsSecureUrl(lessonUrl);
            if (index != -1)
            {
                double urlTimeOffset = GetElapseTimeOfUrl(System.Net.WebUtility.UrlDecode(lessonUrl));
                double currentTimeOffset = GetCurrentTimeInMillis() - urlTimeOffset;
                if (currentTimeOffset >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks for empty/null user values.
        /// </summary>
        /// <param name="item">User Profile Item</param>
        /// <returns>true; if null or empty. false; otherwise</returns>
        public static bool ProfileFieldTypeHelper(UserProfileItem item)
        {
            if (item.Type != StringConstants.ProfileMultiSelectType)
            {
                return string.IsNullOrWhiteSpace(item.Value?.ToString());
            }
            else
            {
                JArray arr = item.Value != null ? JArray.FromObject(item.Value) : new JArray();
                if (arr.Count() == 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks if Video lesson secure token is valid
        /// </summary>
        /// <param name="tokenValidUpto">Token valid up to time</param>
        /// <returns>true: refresh required, false: otherwise</returns>
        public static bool IsValidCourseVideoLessonToken(double tokenValidUpto)
        {
            double tokenValidMillis = tokenValidUpto - BufferTimeInMillis;
            double currentTimeOffset = GetCurrentTimeInMillis() - tokenValidMillis;
            if (currentTimeOffset >= 0)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Returns the Flow direction.
        /// </summary>
        /// <returns>Flow Direction</returns>
        public static FlowDirection FlexDirection()
        {
            if (!string.IsNullOrEmpty(Settings.LocalizedLanguage))
            {
                string selectedLanguage = Settings.LocalizedLanguage;
                string languageCode = StringConstants.localizationLanguagesAndCodes.FirstOrDefault(language => language.Value == selectedLanguage).Key;

                if (Enum.TryParse(languageCode, out RTLLocalizationLanguages languageCultureResult))
                {
                    if (RTLLocalizationLanguages.ar == languageCultureResult)
                    {
                        return FlowDirection.RightToLeft;
                    }
                    else if (RTLLocalizationLanguages.ps == languageCultureResult)
                    {
                        return FlowDirection.RightToLeft;
                    }
                }
            }

            return FlowDirection.LeftToRight;
        }

        /// <summary>
        /// Comparator for notification status
        /// </summary>
        /// <param name="status1">Notification status first element</param>
        /// <param name="status2">Notification status second element</param>
        /// <returns>Returns 0 if equal, 1 is first greater than second, else -1</returns>
        public static int NotificationStatusComparator(EnumHelper.NotificationStatus status1, EnumHelper.NotificationStatus status2)
        {
            int result = 0;

            if (!((int)status1 == (int)status2))
            {
                if ((status1 == NotificationStatus.ActionPerformed && status2 != NotificationStatus.ActionPerformed) || (status1 == NotificationStatus.Read && status2 == NotificationStatus.Unread))
                {
                    result = 1;
                }
                else
                {
                    result = -1;
                }
            }

            return result;
        }

        /// <summary>
        /// Extracts the time stamp from paginated object.
        /// </summary>
        /// <param name="nextPageLink">The next page link.</param>
        /// <returns>Date Time</returns>
        public static DateTime ExtractTimeStampFromPaginatedObject(string nextPageLink)
        {
            if (string.IsNullOrWhiteSpace(nextPageLink))
            {
                return new DateTime(2018, 1, 1);
            }

            string time = nextPageLink.Substring(nextPageLink.IndexOf('=') + 1, nextPageLink.IndexOf('&') - nextPageLink.IndexOf('=') - 1);
            return DateTime.Parse(time, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Generics the date time converter.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns>message value</returns>
        public static string GenericDateTimeConverter(DateTime dateTime)
        {
            const int MINUTE = 60;
            const int HOUR = 60 * MINUTE;
            const int DAY = 24 * HOUR;
            const int MONTH = 30 * DAY;

            DateTime current_day = DateTime.Today;

            DateTime postedDataUtc = dateTime;
            DateTime postedData = postedDataUtc.ToLocalTime();

            TimeSpan ts = new TimeSpan(DateTime.Now.Ticks - postedData.Ticks);
            double delta = Math.Abs(ts.TotalSeconds);

            if (delta < 1 * MINUTE)
            {
                if (ts.Seconds < 0)
                {
                    return AppResource.DateTimeDefaultMessage;
                }

                return ts.Seconds == 1 ? AppResource.DateTimeSecondAgoMessage : string.Format("{0} {1}", ts.Seconds, AppResource.DateTimeSecondsAgoMessage);
            }

            if (delta < 2 * MINUTE)
            {
                return AppResource.DateTimeMinuteAgoMessage;
            }

            if (delta < 45 * MINUTE)
            {
                if (ts.Seconds < 0)
                {
                    return AppResource.DateTimeDefaultMessage;
                }

                return string.Format("{0} {1}", ts.Minutes, AppResource.DateTimeMinutesAgoMessage);
            }

            if (delta <= 90 * MINUTE)
            {
                return AppResource.DateTimeHourAgoMessage;
            }

            if (delta < 24 * HOUR)
            {
                if (ts.Hours < 0)
                {
                    return AppResource.DateTimeDefaultMessage;
                }

                if (ts.Hours == 1)
                {
                    return AppResource.DateTimeHourAgoMessage;
                }

                return string.Format("{0} {1}", ts.Hours, AppResource.DateTimeHoursAgoMessage);
            }

            if (delta < 48 * HOUR)
            {
                return AppResource.DateTimeYesterday;
            }

            if (delta < 30 * DAY)
            {
                if (ts.Days == 1)
                {
                    return AppResource.DateTimeDayAgoMessage;
                }

                return string.Format("{0} {1}", ts.Days, AppResource.DateTimeDaysAgoMessage);
            }

            if (delta < 12 * MONTH)
            {
                int months = (int)Math.Floor((double)ts.Days / 30);
                return months <= 1 ? AppResource.DateTimeMonthAgoMessage : string.Format("{0} {1}", months, AppResource.DateTimeMonthsAgoMessage);
            }
            else
            {
                int years = (int)Math.Floor((double)ts.Days / 365);
                return years <= 1 ? AppResource.DateTimeYearAgoMessage : string.Format("{0} {1}", years, AppResource.DateTimeYearsAgoMessage);
            }
        }

        /// <summary>
        /// Gets the color from resource key.
        /// </summary>
        /// <param name="key">The resource key.</param>
        /// <returns>Color value</returns>
        public static Color GetColorFromKey(string key)
        {
            Color color = Color.Default;
            if (Application.Current.Resources.ContainsKey(key))
            {
                color = (Color)Application.Current.Resources[key];
            }

            return color;
        }

        /// <summary>
        /// Animates the view.
        /// </summary>
        /// <param name="view">The view.</param>
        /// <param name="flowDirection">The flow direction.</param>
        public static async void AnimateView(View view, FlowDirection flowDirection)
        {
            if (AnimationsEnabled)
            {
                if (flowDirection == FlowDirection.RightToLeft)
                {
                    await view.TranslateTo(-App.Current.MainPage.Width, 0, 0, Easing.Linear).ContinueWith(async (c) =>
                    {
                        await view.TranslateTo(0, 0, ViewAnimationSpeed, Easing.Linear);
                    });
                }
                else
                {
                    await view.TranslateTo(App.Current.MainPage.Width, 0, 0, Easing.Linear).ContinueWith(async (c) =>
                    {
                        await view.TranslateTo(0, 0, ViewAnimationSpeed, Easing.Linear);
                    });
                }
            }
        }

        /// <summary>
        /// Changes the line break mode.
        /// </summary>
        /// <param name="label">The label.</param>
        /// <returns>Line Break Mode</returns>
        public static LineBreakMode SwitchLineBreakMode(Label label)
        {
            return (label.LineBreakMode == LineBreakMode.TailTruncation) ? LineBreakMode.WordWrap : LineBreakMode.TailTruncation;
        }

        /// <summary>
        /// Shows the error alert.
        /// </summary>
        /// <param name="title">The title.</param>
        /// <param name="message">The message.</param>
        /// <param name="positiveBtnText">The positive BTN text.</param>
        /// <param name="negativeBtnText">The negative BTN text.</param>
        /// <returns>Bool value</returns>
        internal static async Task<bool> ShowErrorAlert(string title, string message, string positiveBtnText, string negativeBtnText = null)
        {
            if (!string.IsNullOrEmpty(positiveBtnText) && string.IsNullOrEmpty(negativeBtnText))
            {
                await App.Current.MainPage.DisplayAlert(title, message, positiveBtnText);
            }
            else if (!string.IsNullOrEmpty(positiveBtnText) && !string.IsNullOrEmpty(negativeBtnText))
            {
                await App.Current.MainPage.DisplayAlert(title, message, positiveBtnText, negativeBtnText);
            }

            return true;
        }

        /// <summary>
        /// Accessibilities the focus on control.
        /// </summary>
        /// <param name="view">The view.</param>
        public static void SetAccessibilityFocusToControl(View view)
        {
            view.Effects.Clear();
            view.Effects.Add(Effect.Resolve(AutomationConstants.FocusEffectGroupName));
        }
    }
}
