// ***********************************************************************
// <copyright file="DroidConstants.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Helpers
{
    using System;
    using Android.Content;

    /// <summary>
    /// Defines the <see cref="DroidConstants" />
    /// </summary>
    public static class DroidConstants
    {
        /// <summary>
        /// Defines the Key_PermissionStatus
        /// </summary>
        public const string Key_PermissionStatus = "permissionstatus";

        /// <summary>
        /// Defines the BoardReceiver_PermissionStatus
        /// </summary>
        public const string BoardReceiver_PermissionStatus = "com.microsoft.skillzen.permissionstatus";

        /// <summary>
        /// Defines the ReqCode_PermissionStatus
        /// </summary>
        public const int ReqCode_PermissionStatus = 100;

        /// <summary>
        /// Defines the PrivateFolderName
        /// </summary>
        public const string PrivateFolderName = "SkillZen";

        /// <summary>
        /// Defines the PublicFolderName
        /// </summary>
        public const string PublicFolderName = ".SkillZen";

        /// <summary>
        /// Defines the ReqCode_ViewLessonActivity
        /// </summary>
        public const int ReqCode_ViewLessonActivity = 10;

        /// <summary>
        /// Defines the PdfJsFilePath
        /// </summary>
        public const string PdfJsFilePath = "file:///android_asset/pdfjs/web/viewer.html?file={0}";

        /// <summary>
        /// The office files path
        /// </summary>
        public const string OfficeFilesPath = "file:///android_asset/pdfjs/web/docViewer.html?file={0}";

        /// <summary>
        /// Defines the PlaystoreUrl
        /// </summary>
        public const string PlaystoreUrl = "https://play.google.com/store/apps/details?id={0}&hl=en";

        /// <summary>
        /// Defines the PlayStoreMarketLink
        /// </summary>
        public const string PlayStoreMarketLink = "market://details?id={0}";

        /// <summary>
        /// Defines the PhotoSizePercent
        /// </summary>
        public const double PhotoSizePercent = 0.25;

        /// <summary>
        /// Defines the CompressionQuality
        /// </summary>
        public const int CompressionQuality = 25;

        /// <summary>
        /// The chrome package name
        /// </summary>
        public const string ChromePackageName = "com.android.chrome";

        /// <summary>
        /// Defines the JobSchedulerJobId
        /// </summary>
        public static readonly int JobSchedulerJobId = 1200;

        /// <summary>
        /// Defines the JobSchedulerValueKey
        /// </summary>
        public static readonly string JobSchedulerValueKey = "jobscheduler_value";

        /// <summary>
        /// Defines the JobSchedulerResultKey
        /// </summary>
        public static readonly string JobSchedulerResultKey = "offlinesync_result";

        /// <summary>
        /// Defines the JobSchedulerActionKey
        /// </summary>
        public static readonly string JobSchedulerActionKey = "offline_job_action";

        /// <summary>
        /// Creates and validates URL
        /// </summary>
        /// <param name="urlAddress"></param>
        /// <returns></returns>
        public static Uri ValidateCreateUri(string urlAddress)
        {
            if (string.IsNullOrEmpty(urlAddress))
            {
                return null;
            }

            Uri.TryCreate(urlAddress, UriKind.RelativeOrAbsolute, out Uri URL);
            if (!ValidateUri(URL))
            {
                return null;
            }
            return URL;
        }

        /// <summary>
        /// The ValidateUri
        /// </summary>
        /// <param name="URL">The URL<see cref="Uri"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool ValidateUri(Uri URL)
        {
            if (URL == null)
            {
                return false;
            }
            return URL.IsWellFormedOriginalString();
        }

        /// <summary>
        /// The IsNetworkAvailable
        /// </summary>
        /// <param name="context">The context<see cref="Context"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool IsNetworkAvailable(Context context)
        {
            Android.Net.ConnectivityManager connectivityManager = (Android.Net.ConnectivityManager)context.GetSystemService(Context.ConnectivityService);
            Android.Net.NetworkInfo networkInfo = connectivityManager.ActiveNetworkInfo;
            return networkInfo != null && networkInfo.IsConnected;
        }
    }
}
