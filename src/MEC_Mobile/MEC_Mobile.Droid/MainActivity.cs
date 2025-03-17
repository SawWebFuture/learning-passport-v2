// ***********************************************************************
// <copyright file="MainActivity.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Android.Accounts;
    using Android.App;
    using Android.App.Job;
    using Android.Content;
    using Android.Content.PM;
    using Android.Content.Res;
    using Android.OS;
    using Android.Support.V4.App;
    using Android.Support.V4.Content;
    using CarouselView.FormsPlugin.Android;
    using FFImageLoading.Forms.Droid;
    using LabelHtml.Forms.Plugin.Droid;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Droid.Util;
    using MEC_Mobile.Helpers;
    using Plugin.CurrentActivity;
    using Plugin.Media;
    using Plugin.Permissions;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;
    using Xamarin.Essentials;
    using MEC_Mobile.Model.Enums;

    /// <summary>
    /// Defines the <see cref="MainActivity" />
    /// </summary>
    [Android.Runtime.Preserve(AllMembers = true)]
    [Activity(Theme = "@style/MainTheme", MainLauncher = false, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation)]
    public class MainActivity : global::Xamarin.Forms.Platform.Android.FormsAppCompatActivity, ActivityCompat.IOnRequestPermissionsResultCallback
    {
        /// <summary>
        /// The permissions Array
        /// </summary>
        private static readonly string[] Permissions =
       {
            Android.Manifest.Permission.WriteExternalStorage,
            Android.Manifest.Permission.Camera
        };

        /// <summary>
        /// Defines the receiver
        /// </summary>
        private AlarmManager_Android_BroadCastReceiver receiver;

        /// <summary>
        /// Defines the jobScheduler
        /// </summary>
        public JobScheduler jobScheduler;

        /// <summary>
        /// The twenty four hours millisec
        /// </summary>
        private static readonly int TwentyFourHoursMilliSec = 24 * 60 * 60 * 1000;

        /// <summary>
        /// The one hours millisec
        /// </summary>
        private static readonly int OneHoursMilliSec = 30 * 60 * 1000;

        /// <summary>
        /// The fifteen minimum millisec
        /// </summary>
        private static readonly int FifteenMinMilliSec = 15 * 60 * 1000;

        /// <summary>
        /// Defines the PermissonRequestId
        /// </summary>
        private static readonly int PermissonRequestId = 1;

        /// <summary>
        /// Defines the context
        /// </summary>
        internal Context context;

        /// <summary>
        /// Gets the Instance
        /// </summary>
        internal static MainActivity Instance { get; private set; }

        //Sync the data periodically for API level more than 24 standard time is 15 minute and for below that it is 1 Hr
        //Time is in seconds
        /// <summary>
        /// Defines the SYNC_INTERVAL for 24 hours.
        /// </summary>
        public static long SYNC_INTERVAL = (60 * 24) * 60L;

        /// <summary>
        /// The synchronize account
        /// </summary>
        public static Account SyncAccount;

        /// <summary>
        /// Defines the app
        /// </summary>
        private App app;

        /// <summary>
        /// Called when [create].
        /// </summary>
        /// <param name="bundle">The bundle.</param>
        protected override void OnCreate(Bundle bundle)
        {
            TabLayoutResource = Resource.Layout.Tabbar;
            ToolbarResource = Resource.Layout.Toolbar;
            SyncAccount = null;

            base.OnCreate(bundle);

            global::Xamarin.Forms.Forms.Init(this, bundle);
            CrossCurrentActivity.Current.Init(this, bundle);

            Instance = this;
#if (DEBUG)
            global::Android.Webkit.WebView.SetWebContentsDebuggingEnabled(true);
#endif
            this.receiver = new AlarmManager_Android_BroadCastReceiver(this);
            this.jobScheduler = (JobScheduler)this.GetSystemService(JobSchedulerService);

            Rg.Plugins.Popup.Popup.Init(this, bundle);
            CarouselViewRenderer.Init();
            CachedImageRenderer.Init(enableFastRenderer: true);
            HtmlLabelRenderer.Initialize();
            CrossMedia.Current.Initialize();

            Xamarin.Auth.Presenters.OAuthLoginPresenter.PlatformLogin = (authenticator) =>
            {
                OAuthLoginPresenter oAuthLogin = new OAuthLoginPresenter();
                oAuthLogin.Login(authenticator);
            };

            this.context = this.ApplicationContext;

            this.app = new App();
            this.LoadApplication(this.app);

            MessagingCenter.Unsubscribe<string>(this, StringConstants.AllowLandscapePortraitMsg);
            // allowing the device to change the screen orientation based on the rotation or loc the screen to landscape
            MessagingCenter.Subscribe<string>(this, StringConstants.AllowLandscapePortraitMsg, sender =>
             {
                 this.RequestedOrientation = (!string.IsNullOrEmpty(sender) && sender.Equals(StringConstants.FullScreen, StringComparison.InvariantCultureIgnoreCase)) ? ScreenOrientation.Landscape : ScreenOrientation.Unspecified;
             });

            SyncAccount = CreateSyncAccount(this);
            // Set the app auto sync On
            ContentResolver.SetSyncAutomatically(SyncAccount, AUTHORITY, true);
            ContentResolver.AddPeriodicSync(SyncAccount, AUTHORITY, Bundle.Empty, SYNC_INTERVAL);

            this.InitializeAnalytics();

            if ((IdentityProvider)System.Enum.Parse(typeof(IdentityProvider), DeploymentConstants.IdentityProviderString.ToUpper()) == IdentityProvider.EMAIL)
            {
                Util.Platform.Init(this.Application);
            }

#if (!DEBUG)
            Task.Run(async () =>
            {
                if (await DeviceUtil.IsDeviceRootedAsync(this))
                {
                    ShowAlertDialog();
                    return;
                }
            });
#endif
        }

        /// <summary>
        /// Initializes the analytics.
        /// </summary>
        private void InitializeAnalytics()
        {
            //This line has been brought down as the core files 
            //need to initialized before analytics for App center can use the core file values
            AppCenterAnalyticsService.GetAppCenterInstance().InitializeAnalytics(this);
        }

        /// <summary>
        /// Called when [request permissions result].
        /// </summary>
        /// <param name="requestCode">The request code.</param>
        /// <param name="permissions">The permissions.</param>
        /// <param name="grantResults">The grant results.</param>
        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
        {
            bool permissonGranted = true;
            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            PermissionsImplementation.Current.OnRequestPermissionsResult(requestCode, permissions, grantResults);
            try
            {
                if (requestCode == PermissonRequestId)
                {
                    for (int index = 0; index < grantResults.Length; index++)
                    {
                        if (grantResults[index] != Permission.Granted)
                        {
                            permissonGranted = false;
                            break;
                        }
                    }
                    /*if (permissonGranted)
                     {*/
                    /**
                     * Irrespective of grant permission from user, load application
                     * is called. When the user denies permission corresponding permission
                     * would be asked at runtime by Android system as per usage.
                     */
                    this.app = new App();
                    this.LoadApplication(this.app);
                    this.InitializeAnalytics();
                    //}
                }
                else if (requestCode == Helpers.DroidConstants.ReqCode_PermissionStatus)
                {
                    for (int index = 0; index < grantResults.Length; index++)
                    {
                        if (grantResults[index] != Permission.Granted)
                        {
                            permissonGranted = false;
                            break;
                        }
                    }
                    LocalBroadcastManager localBroadcastManager = LocalBroadcastManager.GetInstance(this.context);
                    if (permissonGranted)
                    {
                        Intent intent = new Intent(Helpers.DroidConstants.BoardReceiver_PermissionStatus);
                        intent.PutStringArrayListExtra(DroidConstants.Key_PermissionStatus, new List<string>(permissions));
                        localBroadcastManager.SendBroadcast(intent);
                    }
                    else
                    {
                        string[] noPermissions = new string[0];
                        Intent intent = new Intent(Helpers.DroidConstants.BoardReceiver_PermissionStatus);
                        intent.PutStringArrayListExtra(DroidConstants.Key_PermissionStatus, new List<string>(noPermissions));
                        localBroadcastManager.SendBroadcast(intent);
                    }
                }
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }
        }

        /// <summary>
        /// Called when [activity result].
        /// </summary>
        /// <param name="requestCode">The request code.</param>
        /// <param name="resultCode">The result code.</param>
        /// <param name="data">The data.</param>
        protected override async void OnActivityResult(int requestCode, Result resultCode, Intent data)
        {
            base.OnActivityResult(requestCode, resultCode, data);

            try
            {
                switch (requestCode)
                {
                    case DroidConstants.ReqCode_ViewLessonActivity:
                        OpenUrl_Android openurl = new OpenUrl_Android();
                        openurl.DeleteTempFiles();
                        break;

                    case (int)ActivityRequestCode.DownloadFileRequest:
                        {
                            if (resultCode == Result.Ok)
                            {
                                // fetch caller intent data from shared preferences
                                string fileName = Preferences.Get(SharedPreferenceKey.FileNamePreferenceKey.ToString(), "");
                                string url = Preferences.Get(SharedPreferenceKey.DownloadUrlPreferenceKey.ToString(), "");
                                int courseId = Preferences.Get(SharedPreferenceKey.CourseIdPreferenceKey.ToString(), -1);

                                if (data.Data != null && courseId != -1 && !string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(url))
                                {
                                    // initiate file download and write to selected file using file OStream
                                    FileDownloadService fileDownloadService = new FileDownloadService();
                                    _ = await fileDownloadService.DownloadFileToSharedStorage(data.Data, url, fileName, courseId);
                                }
                            }
                        }
                        break;

                    default:
                        data ??= new Intent();
                        LoginHelper.SetAuthenticationAgentContinuationEventArgs(requestCode, resultCode, data);
                        break;
                }
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }
        }

        /// <summary>
        /// Determines whether the specified context is tablet.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>The <see cref="bool"/></returns>
        private bool IsTablet(Context context)
        {
            return (context.Resources.Configuration.ScreenLayout & ScreenLayout.SizeMask) >= ScreenLayout.SizeLarge;
        }

        /// <summary>
        /// Gets the device idiom.
        /// </summary>
        /// <returns></returns>
        [Java.Interop.Export("GetDeviceIdiom")]
        public string GetDeviceIdiom()
        {
            return Device.Idiom.ToString();
        }

        /// <summary>
        /// Called when [new intent].
        /// </summary>
        /// <param name="intent">The intent.</param>
        protected override void OnNewIntent(Intent intent)
        {
            try
            {
                if (intent.HasExtra(StringConstants.NotificationProgressTag))
                {
                    int progress = intent.GetIntExtra(StringConstants.NotificationProgressTag, 0);
                    NotificationManager notificationManager = (NotificationManager)Android.App.Application.Context.GetSystemService(Context.NotificationService);
                    notificationManager?.CancelAll();
                    this.app.MoveToViewWhenUserClickedOnNotification(progress);
                }
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }

            base.OnNewIntent(intent);
        }

        /// <summary>
        /// Called when [resume] Of Activity.
        /// </summary>
        protected override void OnResume()
        {
            base.OnResume();
            this.BaseContext.RegisterReceiver(this.receiver, new IntentFilter(DroidConstants.JobSchedulerResultKey));

            IntentFilter filter = new IntentFilter();
            filter.AddAction(DroidConstants.JobSchedulerActionKey);
            this.RegisterReceiver(this.receiver, filter);
        }

        /// <summary>
        /// Called when [pause] of Activity.
        /// </summary>
        protected override void OnPause()
        {
            this.BaseContext.UnregisterReceiver(this.receiver);
            base.OnPause();
        }

        /// <summary>
        /// Job scheduler Offline.
        /// </summary>
        public void OfflineJobScheduler()
        {
            JobInfo.Builder builder = this.CreateJobInfoBuilderForOfflineScheduler(DroidConstants.JobSchedulerJobId)
                .SetPersisted(false)
                .SetPeriodic(TwentyFourHoursMilliSec)
                .SetRequiredNetworkType(NetworkType.Any);

            int result = this.jobScheduler.Schedule(builder.Build());
        }

        /// <summary>
        /// Job retry scheduler Offline.
        /// </summary>
        public void OfflineJobRetryScheduler()
        {
            JobInfo.Builder builder = this.CreateJobInfoBuilderForOfflineScheduler(DroidConstants.JobSchedulerJobId)
                .SetMinimumLatency(OneHoursMilliSec)   // Wait at least 1 hour
                .SetOverrideDeadline(FifteenMinMilliSec) // But no longer than 15 minute
                .SetRequiredNetworkType(NetworkType.Any);

            int result = this.jobScheduler.Schedule(builder.Build());
        }

        /// <summary>
        /// Shows the alert dialog.
        /// </summary>
        private void ShowAlertDialog()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                AlertDialog.Builder dialog = new AlertDialog.Builder(this);
                AlertDialog alert = dialog.Create();
                alert.SetCancelable(false);
                alert.SetTitle(StringConstants.SecurityAlertTitle);
                alert.SetMessage(StringConstants.SecurityAlertMessage);
                alert.SetButton(StringConstants.SecurityAlertButtonTitle, (c, ev) =>
                {
                    Process.KillProcess(Process.MyPid());
                });
                alert.Show();
            });
        }

        /// <summary>
        /// Defines the AUTHORITY
        /// </summary>
        public static string AUTHORITY;

        /// <summary>
        /// Defines the ACCOUNT_TYPE
        /// </summary>
        public static string ACCOUNT_TYPE;

        /// <summary>
        /// Defines the ACCOUNT
        /// </summary>
        public static string ACCOUNT;

        /// <summary>
        /// Creates the synchronize account.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>The <see cref="Account"/></returns>
        public static Account CreateSyncAccount(Context context)
        {
            AUTHORITY = context.Resources.GetString(Resource.String.content_provider);
            ACCOUNT_TYPE = context.Resources.GetString(Resource.String.account_type);
            ACCOUNT = DeploymentConstants.AppTitle;
            Account newAccount = new Account(ACCOUNT, ACCOUNT_TYPE);
            AccountManager accountManager = (AccountManager)context.GetSystemService(Context.AccountService);
            accountManager.AddAccountExplicitly(newAccount, null, null);
            return newAccount;
        }
    }


}
