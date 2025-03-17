// ***********************************************************************
// <copyright file="AppInformation_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.AppInformation_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Globalization;
    using System.Net.Http;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Android.Content;
    using Android.Content.PM;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager;

    /// <summary>
    /// Reads the app information from manifest file
    /// </summary>
    public class AppInformation_Android : IAppInformation
    {
        /// <summary>
        /// The package name
        /// </summary>
        private string packageName;

        /// <summary>
        /// The application name
        /// </summary>
        private string appName;

        /// <summary>
        /// The context
        /// </summary>
        private Context context;

        /// <summary>
        /// Gets the version number.
        /// </summary>
        /// <returns>The version number of current app</returns>
        public string GetVersionNumber()
        {
            this.context = global::Android.App.Application.Context;

            if (this.context.PackageManager != null && this.context.PackageName != null)
            {
                PackageManager manager = this.context.PackageManager;
                PackageInfo info = manager.GetPackageInfo(this.context.PackageName, 0);
                this.appName = this.context.ApplicationInfo.LoadLabel(manager);
                this.packageName = info.PackageName;

                return info.VersionName;
            }

            return string.Empty;
        }

        /// <summary>
        /// Checks the update for the app, if available will display dialog to update.
        /// </summary>
        /// <returns>If app update available</returns>
        public async Task<bool> CheckUpdate()
        {
            bool isUpdate = await this.IsUpdateAvailable();

            if (isUpdate)
            {
                Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
                {
                    try
                    {
                        if (MainActivity.Instance != null && !MainActivity.Instance.IsFinishing)
                        {
                            Android.App.AlertDialog.Builder builder = new Android.App.AlertDialog.Builder(MainActivity.Instance);
                            builder.SetTitle(StringConstants.NewUpdate);
                            builder.SetMessage(StringConstants.DownloadNewVersion);
                            builder.SetCancelable(false);
                            builder.SetPositiveButton(StringConstants.YesTitle, new EventHandler<DialogClickEventArgs>((object sender, DialogClickEventArgs e) => this.GetUpdate()));
                            builder.SetNegativeButton(StringConstants.NoTitle, new EventHandler<DialogClickEventArgs>((object sender, DialogClickEventArgs e) => this.CloseApp()));
                            Android.App.AlertDialog alert = builder.Create();
                            alert.Show();
                        }
                    }
                    catch (Exception ex)
                    {
                        AppCenterSDK_Android.Instance.TrackCustomException(ex);
                    }
                });
            }
            return isUpdate;
        }

        /// <summary>
        /// Determines whether new version is available in play store.
        /// </summary>
        /// <returns>Returns the new Version</returns>
        private async Task<bool> IsUpdateAvailable()
        {
            try
            {
                string version = this.GetVersionNumber();
                int curVersion = Convert.ToInt32(version.Replace(".", string.Empty).Trim(), CultureInfo.InvariantCulture);
                int playStoreVersion = curVersion;

                using (HttpClient client = new HttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
                {
                    Uri uri = new Uri(string.Format(DroidConstants.PlaystoreUrl, this.packageName));
                    HttpResponseMessage response = await client.GetAsync(uri);

                    try
                    {
                        string content = response.Content == null ? null : await response.Content.ReadAsStringAsync();

                        if (!string.IsNullOrEmpty(content))
                        {
                            // Fecthing the current version in playstore for the app
                            Group versionMatch = Regex.Match(content, "<div[^>]*>Current Version</div><span[^>]*><div[^>]*><span[^>]*>(.*?)<").Groups[1];

                            if (versionMatch.Success)
                            {
                                playStoreVersion = Convert.ToInt32(versionMatch.Value.Replace(".", string.Empty).Trim(), CultureInfo.InvariantCulture);
                            }
                            else
                            {
                                Exception ex = new Exception(StringConstants.PlayStoreRegexMatchError);
                                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AppCenterSDK_Android.Instance.TrackCustomException(ex);
                        return false;
                    }
                }

                return curVersion < playStoreVersion;
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                return false;
            }
        }

        /// <summary>
        /// Gets the update from play store
        /// Default to the the actual web page in case google play store app is not installed
        /// </summary>
        private void GetUpdate()
        {
            try
            {
                Intent intent = new Intent(Intent.ActionView, Android.Net.Uri.Parse(string.Format(DroidConstants.PlayStoreMarketLink, this.appName)));
                intent.SetPackage(this.packageName);
                intent.SetFlags(ActivityFlags.NewTask);
                Android.App.Activity activity = MainActivity.Instance;
                activity.StartActivity(intent);
                this.CloseApp();
            }
            catch (ActivityNotFoundException)
            {
                Intent intent = new Intent(Intent.ActionView, Android.Net.Uri.Parse(string.Format(DroidConstants.PlaystoreUrl, this.packageName)));
                intent.SetFlags(ActivityFlags.NewTask);
                this.context.StartActivity(intent);
                this.CloseApp();
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }
        }

        /// <summary>
        /// Closes the application.
        /// </summary>
        private void CloseApp()
        {
            MainActivity.Instance.Finish();
        }

        /// <summary>
        /// Determines whether /[is animations enabled].
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        public bool IsAnimationsEnabled()
        {
            float animatorDurationScale = 0;
            try
            {
                if (this.context == null)
                {
                    this.context = global::Android.App.Application.Context;
                }

                animatorDurationScale = Android.Provider.Settings.Global.GetFloat(
                   this.context.ContentResolver,
                   Android.Provider.Settings.Global.AnimatorDurationScale, 0);
            }
            catch (Exception)
            {
                animatorDurationScale = 0;
            }

            return (animatorDurationScale > 0);
        }

        /// <summary>
        ///Exits the application and launches mobile home screen.
        /// </summary>
        /// <returns>The <see cref="void"/></returns>
        public void ExitApp()
        {
            try
            {
                Intent intent = new Intent(Intent.ActionMain);
                intent.AddCategory(Intent.CategoryHome);
                intent.SetFlags(ActivityFlags.NewTask);
                MainActivity.Instance.StartActivity(intent);
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }
        }
    }
}
