// ***********************************************************************
// <copyright file="OpenUrl_Android.cs" 
//    company="Microsoft Corporation">
//    (c) � 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.OpenUrl_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using System.Threading.Tasks;
    using Android.App;
    using Android.Content;
    using Android.Content.PM;
    using Android.OS;
    using Android.Support.V4.App;
    using Android.Support.V4.Content;
    using Android.Webkit;
    using ICSharpCode.SharpZipLib.Zip;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.StringConstants;
    using static MEC_Mobile.Helpers.UtilityHelper;
    using AndroidPermission = Android.Content.PM.Permission;
    using NotificationCompat = Android.Support.V4.App.NotificationCompat;
    using PluginPermission = Plugin.Permissions.Abstractions.Permission;

    /// <summary>
    /// OpenUrl_Android is a class to manage view and download lessons
    /// </summary>
    internal class OpenUrl_Android : IOpenUrl
    {
        /// <summary>
        /// Defines the Locker
        /// </summary>
        private static readonly object Locker = new object();

        /// <summary>
        /// The context
        /// </summary>
        private readonly Context context = MainActivity.Instance;

        /// <summary>
        /// The channel identifier
        /// </summary>
        private readonly string channelId = "lessons_notification";

        /// <summary>
        /// The permission monitor
        /// </summary>
        private readonly object permissionMonitor = new object();

        /// <summary>
        /// The notification manager
        /// </summary>
        private NotificationManagerCompat notificationManager;

        /// <summary>
        /// The builder
        /// </summary>
        private NotificationCompat.Builder builder;

        /// <summary>
        /// The view download progress listener
        /// </summary>
        private ClientConstants.LessonDownloadProgressListener ViewDownloadProgressListener;

        /// <summary>
        /// The client
        /// </summary>
        private WebClient client;

        /// <summary>
        /// Initializes a new instance of the <see cref="OpenUrl_Android"/> class.
        /// </summary>
        public OpenUrl_Android()
        {
        }

        /// <summary>
        /// Determines whether [is file exists] [the specified file name].
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns> returns document path if file exists else null</returns>
        public string IsFileExists(string fileName)
        {
            string documentsPath = this.GetPrivateStorageFolderPath(fileName);
            if (File.Exists(documentsPath))
            {
                return documentsPath;
            }

            return null;
        }

        /// <summary>
        /// Deletes the local file.
        /// </summary>
        /// <param name="lessonUrl">The lesson URL.</param>
        /// <returns>Returns the task</returns>
        public Task DeleteLocalFile(string lessonUrl)
        {
            string fileName = lessonUrl.Substring(lessonUrl.LastIndexOf("/") + 1);

            if (fileName.IndexOf("?") > -1)
            {
                // Removing url query parameters
                fileName = fileName.Substring(0, fileName.IndexOf("?"));
            }

            if (fileName.ToLower().EndsWith("html") || fileName.ToLower().EndsWith("htm"))
            {
                string folderPath = lessonUrl.Substring(0, lessonUrl.LastIndexOf("/"));
                DeleteLocalFolder(folderPath);
                return Task.Run(() =>
                {
                });
            }


            string documentsPath = this.GetPrivateStorageFolderPath(fileName);


            try
            {
                if (File.Exists(documentsPath))
                {
                    File.Delete(documentsPath);
                }

                ////else No need to do anything if file does not exist.

                return Task.Run(() =>
                {
                });
            }
            catch (IOException)
            {
                throw new IOException();
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }

        /// <summary>
        /// The DeleteLocalFolder
        /// </summary>
        /// <param name="folderPath">The folderPath<see cref="string"/></param>
        public void DeleteLocalFolder(string folderPath)
        {
            try
            {
                if (Directory.Exists(folderPath))
                {
                    Directory.Delete(folderPath, true);
                }
            }
            catch
            {
                throw new Exception();
            }
        }

        /// <summary>
        /// Deletes the temporary files.
        /// </summary>
        public void DeleteTempFiles()
        {
            Task.Run(() =>
            {
                try
                {
                    string[] files = Directory.GetFiles(this.GetPublicStorageFolderPath(string.Empty));
                    foreach (string filePath in files)
                    {
                        File.Delete(filePath);
                    }
                }
                catch (Exception)
                {
                    throw new Exception();
                }
            });
        }

        /// <summary>
        /// Create and return the private folder path
        /// </summary>
        /// <param name="name">Lesson name.</param>
        /// <param name="extraFolder">The extraFolder<see cref="string"/></param>
        /// <returns>returns the android application data folder path</returns>
        public string GetPrivateStorageFolderPath(string name, string extraFolder = "")
        {
            string fileType = name[(name.LastIndexOf(".") + 1)..];
            if (fileType != null)
            {
                name = GetFormattedFileName(name, fileType);
            }

            string documentsPath = context.FilesDir.AbsolutePath;
            string folderPath = string.IsNullOrEmpty(extraFolder) ? documentsPath : Path.Combine(documentsPath, extraFolder);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            return Path.Combine(folderPath, name);
        }

        /// <summary>
        /// Gets the PDF file name with valid characters.
        /// </summary>
        /// <param name="fileName">Name of the file.</param>
        /// <returns>Updated File Name string</returns>
        private string GetPdfFileNameWithValidCharacters(string fileName)
        {
            string updatedFileName = Regex.Replace(fileName, @"[^a-zA-Z 0-9-_@$^.()]+", "");
            return updatedFileName;
        }

        /// <summary>
        /// Create and return the temporary folder path
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>returns the android public storage data folder path</returns>
        public string GetPublicStorageFolderPath(string name)
        {
            string fileType = name.Substring(name.LastIndexOf(".") + 1);
            if (fileType != null)
            {
                name = this.GetFormattedFileName(name, fileType);
            }

            string tempPath = Path.Combine(Android.OS.Environment.GetExternalStoragePublicDirectory(string.Empty).Path, DroidConstants.PublicFolderName);
            if (!Directory.Exists(tempPath))
            {
                Directory.CreateDirectory(tempPath);
            }

            return Path.Combine(tempPath, name);
        }

        /// <summary>
        /// Gets the formatted file name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="fileType">The fileType.</param>
        /// <returns>Formatted File Name</returns>
        private string GetFormattedFileName(string name, string fileType)
        {
            name = System.Net.WebUtility.UrlDecode(name);
            if (GetFileTypeForLesson(fileType) == FileType.pdf)
            {
                return this.GetPdfFileNameWithValidCharacters(name);
            }

            return name;
        }

        /// <summary>
        /// Downloads the file and Checks the permission status and downloads the file
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <param name="name">The name.</param>
        /// <param name="id">The identifier.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <param name="lessonMode">The lesson mode.</param>
        /// <param name="ViewDownloadProgressListener">The ViewDownloadProgressListener<see cref="ClientConstants.LessonDownloadProgressListener"/></param>
        /// <returns>returns the file path of the downloaded lesson</returns>
        public async Task<DownloadResultData> DownloadFile(string url, string name, int id, string lessonName, LessonMode lessonMode, ClientConstants.LessonDownloadProgressListener ViewDownloadProgressListener)
        {
            StringConstants.DownloadResultData downloadResultData = new StringConstants.DownloadResultData();
            try
            {
                string permission = Android.Manifest.Permission.WriteExternalStorage;

                if ((int)Build.VERSION.SdkInt >= (int)Android.OS.BuildVersionCodes.M)
                {
                    if (this.context.CheckSelfPermission(permission) ==
                         AndroidPermission.Granted)
                    {
                        downloadResultData = await this.DownloadFileToLocalStorage(url, name, id, lessonName, lessonMode, ViewDownloadProgressListener);
                    }
                    else
                    {
                        bool storagePermission = await PermissionsUtil.CheckPermissionAsync(PluginPermission.Storage);
                        if (storagePermission)
                        {
                            // Permission granted downloading file
                            downloadResultData = await this.DownloadFileToLocalStorage(url, name, id, lessonName, lessonMode, ViewDownloadProgressListener);
                        }
                    }
                }
                else
                {
                    downloadResultData = await this.DownloadFileToLocalStorage(url, name, id, lessonName, lessonMode, ViewDownloadProgressListener);
                }
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error;
                return downloadResultData;
            }

            return downloadResultData;
        }

        /// <summary>
        /// Views the file.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <param name="fileType">Type of the file.</param>
        /// <returns>returns true after transferring control to third party app to view file</returns>
        public async Task<bool> ViewFile(string filePath, string fileType)
        {
            try
            {
                PackageManager manager = context.PackageManager;
                PackageInfo info = manager.GetPackageInfo(context.PackageName, 0);
                string packageName = info.PackageName;
                string authority = string.Format("{0}.fileprovider", packageName);

                Java.IO.File targetFile = new Java.IO.File(filePath);
                Android.Net.Uri targetUri = FileProvider.GetUriForFile(this.context, authority, targetFile);

                string type = MimeTypeMap.Singleton.GetMimeTypeFromExtension(fileType);
                Intent intent = new Intent(Intent.ActionView);

                // for android version 5, getting mimetype as null hence adding explicitly
                intent.SetFlags(ActivityFlags.GrantReadUriPermission)
                      .SetDataAndType(targetUri, type ?? "application/" + fileType.ToLower());

                Activity activity = MainActivity.Instance;

                // Check if any app can handle the intent and if safe then only fire the intent
                IList<ResolveInfo> activities = activity.PackageManager.QueryIntentActivities(intent, PackageInfoFlags.MatchDefaultOnly);
                bool isIntentSafe = activities.Count() > 0;
                if (isIntentSafe)
                {
                    activity.StartActivityForResult(Intent.CreateChooser(intent, AppResource.ChooseAnApplicationText), DroidConstants.ReqCode_ViewLessonActivity);
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Initiates the video view MGR.
        /// </summary>
        /// <param name="source">The source.</param>
        public void InitiateVideoViewMgr(string source)
        {
            WebViewMgr.GetInstance(MainActivity.Instance, source);
        }

        /// <summary>
        /// Pauses the video.
        /// </summary>
        public void PauseVideo()
        {
            Android.Webkit.WebView webview = WebViewMgr.GetInstance(MainActivity.Instance, string.Empty);
            string functionInvokeStr = string.Format("javascript:pausePlayer()");
            webview.LoadUrl(functionInvokeStr);
        }

        /// <summary>
        /// Creates the notification channel.
        /// </summary>
        public void CreateNotificationChannel()
        {
            if (Build.VERSION.SdkInt < BuildVersionCodes.O)
            {
                //// Notification channels are new in API 26 (and not a part of the
                //// support library). There is no need to create a notification 
                //// channel on older versions of Android.
                return;
            }

            string name = this.context.GetString(Resource.String.lessons_channel_name);
            string description = this.context.GetString(Resource.String.lessons_channel_description);
            NotificationChannel channel = new NotificationChannel(this.channelId, name, NotificationImportance.Default)
            {
                Description = description
            };

            NotificationManager notificationManager = (NotificationManager)this.context.GetSystemService(Service.NotificationService);
            notificationManager.CreateNotificationChannel(channel);
        }

        /// <summary>
        /// Downloads the file to local storage.
        /// </summary>
        /// <param name="urlAddress">The blob url of the lesson data</param>
        /// <param name="name">The file name</param>
        /// <param name="id">The lesson identifier</param>
        /// <param name="lessonName">Name of the lesson.</param>
        /// <param name="lessonMode">The lesson mode.</param>
        /// <param name="ViewDownloadProgressListener">The ViewDownloadProgressListener<see cref="ClientConstants.LessonDownloadProgressListener"/></param>
        /// <returns>documentPath on success and empty on failure</returns>
        private async Task<DownloadResultData> DownloadFileToLocalStorage(string urlAddress, string name, int id, string lessonName, LessonMode lessonMode, ClientConstants.LessonDownloadProgressListener ViewDownloadProgressListener)
        {
            this.ViewDownloadProgressListener = ViewDownloadProgressListener;
            StringConstants.DownloadResultData downloadResultData = new StringConstants.DownloadResultData
            {
                statusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Success
            };

            // lesson data to be downloaded and stored in app scoped storage (internal)
            string documentsPath = GetPrivateStorageFolderPath(name);
            if (lessonMode == LessonMode.DownloadLesson)
            {
                this.CreateNotificationChannel();
                this.notificationManager = NotificationManagerCompat.From(this.context);
                this.builder = new NotificationCompat.Builder(this.context, this.channelId);
                this.builder.SetAutoCancel(true);
                this.builder.SetSmallIcon(Resource.Drawable.appsplashscreen);

                // add extra folder for html lessons so that while deleting we delete folder of html lesson(s)
                string fileType = name[(name.LastIndexOf(".") + 1)..];
                string htmlFolder = (!string.IsNullOrEmpty(fileType) && (fileType.ToLower() == "html" || fileType.ToLower() == "htm")) ? (HtmlFolder + id) : string.Empty;

                documentsPath = GetPrivateStorageFolderPath(name, htmlFolder);
            }

            if (string.IsNullOrEmpty(name))
            {
                downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error;
                return downloadResultData;
            }

            Uri url = DroidConstants.ValidateCreateUri(urlAddress);
            if (url == null)
            {
                downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error;
                return downloadResultData;
            }

            bool completedDownload = false;
            bool downloadStarted = true;
            int progress = 0;

            if (documentsPath != null && !File.Exists(documentsPath))
            {
                try
                {
                    this.client = new WebClient();
                    this.client.DownloadFileCompleted += new AsyncCompletedEventHandler((object sender, AsyncCompletedEventArgs e) =>
                    {
                        try
                        {
                            lock (Locker)
                            {
                                string uniqueId = string.Format(CultureInfo.InvariantCulture, "{0}{1}", id, lessonName);

                                if (e.Cancelled || e.Error != null)
                                {
                                    // check if the lesson is already downloaded and based on which skip the lesson download in course download process
                                    var lessons = SyncManager.GetLessonDetails(id);
                                    if (lessons != null && lessons.FirstOrDefault().isLocal == ConversionHelper.ConvertValue<int>(LessonStatus.Local))
                                    {
                                        if (e.Cancelled && File.Exists(documentsPath))
                                        {
                                            completedDownload = true;
                                            this.UpdateProgressCompletedNotification(uniqueId, id, lessonName);
                                        }
                                    }
                                    else
                                    {
                                        completedDownload = false;

                                        if (lessonMode == LessonMode.DownloadLesson)
                                        {
                                            this.UpdateDownloadFailedNotification(uniqueId, id, lessonName);

                                            if (e.Cancelled != true)
                                            {
                                                // if download failed show the error snackbar
                                                MessagingCenter.Send(ShowErrorSnackBar, AddCourseForDownload);
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    completedDownload = true;
                                    downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Success;
                                }

                                if (progress == NotificationProgress && lessonMode == LessonMode.DownloadLesson)
                                {
                                    this.UpdateProgressCompletedNotification(uniqueId, id, lessonName);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            AppCenterSDK_Android.Instance.TrackCustomException(ex);
                        }

                    });

                    this.client.DownloadProgressChanged += new DownloadProgressChangedEventHandler((object sender, DownloadProgressChangedEventArgs e) =>
                    {
                        if (Settings.IsLoggedIn)
                        {
                            lock (Locker)
                            {
                                if (lessonMode == LessonMode.DownloadLesson)
                                {
                                    WebClient clientObj = (WebClient)sender;
                                    WebHeaderCollection collection = clientObj.ResponseHeaders;
                                    if (collection.AllKeys.Contains("Content-Length"))
                                    {
                                        double contentLength = ConversionHelper.ConvertValue<double>(collection.Get("Content-Length"));
                                        double bytesReceived = e.BytesReceived;
                                        int progressValue = contentLength != 0 ? Convert.ToInt32((bytesReceived / contentLength) * 100, CultureInfo.InvariantCulture) : 0;
                                        if (progressValue < progress)
                                        {
                                            return;
                                        }
                                        progress = progressValue;

                                        ViewerEventArgs viewerEventArgs = new ViewerEventArgs
                                        {
                                            Id = id,
                                            Progress = progress
                                        };
                                        this.ViewDownloadProgressListener?.Invoke(this, viewerEventArgs);

                                    }
                                    string uniqueId = string.Format(CultureInfo.InvariantCulture, "{0}{1}", id, lessonName);

                                    if (downloadStarted && progress < 100)
                                    {
                                        downloadStarted = false;
                                        progress = 0;
                                        this.notificationManager.Notify(uniqueId, id, this.builder.Build());
                                    }

                                    this.UpdateNotification(uniqueId, id, progress, lessonName);

                                    if (completedDownload && progress == NotificationProgress)
                                    {
                                        this.UpdateProgressCompletedNotification(uniqueId, id, lessonName);
                                    }
                                }
                            }
                        }
                        else
                        {
                            // Cancel the existing download
                            if (this.client != null)
                            {
                                this.client.CancelAsync();
                            }
                        }
                    });

                    await this.client.DownloadFileTaskAsync(url, documentsPath);

                    if (!completedDownload)
                    {
                        /**
                         * Download cancelled, deleting file to avoid
                         * partial downloaded or corrupted file.
                         */
                        if (File.Exists(documentsPath))
                        {
                            File.Delete(documentsPath);
                        }

                        downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error;
                        documentsPath = null;
                    }
                    else if (documentsPath.ToLower().EndsWith(".zip"))
                    {
                        string appDataPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);

                        // create new folder with lesson name and id to unzip all files of the zip file into it.
                        string folderPath = Path.Combine(appDataPath, DroidConstants.PrivateFolderName, lessonName + id);
                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        string outputFolder = await UnzipFileAsync(documentsPath, folderPath);
                        if (!string.IsNullOrEmpty(outputFolder))
                        {
                            // delete the zip file once unzipping is done.
                            await DeleteLocalFile(documentsPath);
                            documentsPath = outputFolder;
                        }
                        else
                        {
                            throw new Exception();
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (ex is WebException && ((WebException)ex).Status == WebExceptionStatus.ConnectFailure || ((WebException)ex).Status == WebExceptionStatus.NameResolutionFailure)
                    {
                        downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.No_Internet_Connectivity;
                    }
                    else if (ex is WebException && ((WebException)ex).Status == WebExceptionStatus.RequestCanceled)
                    {
                        downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.Request_Cancelled_Error;
                    }
                    else
                    {
                        downloadResultData.statusCode = (int)ErrorHelper.StatusCodes.Data_Fetch_Error;
                    }

                    /**
                     * Exception raised while downloading the file
                     * File can be corrupted, hence deleting 
                     * partial or corrupted file.
                     */
                    if (File.Exists(documentsPath) && !completedDownload)
                    {
                        File.Delete(documentsPath);
                    }

                    /**
                     * Indicates download failure
                     */
                    documentsPath = !completedDownload ? null : documentsPath;
                }
            }

            downloadResultData.documentPath = documentsPath;
            return downloadResultData;
        }

        /// <summary>
        /// The UnzipFileAsync
        /// </summary>
        /// <param name="zipFilePath">The zipFilePath<see cref="string"/></param>
        /// <param name="unzipFolderPath">The unzipFolderPath<see cref="string"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        private async Task<string> UnzipFileAsync(string zipFilePath, string unzipFolderPath)
        {
            try
            {
                int fileCountInZip = 0;
                ZipEntry currentEntry;
                string indexFileName = string.Empty;
                var entry = new ZipEntry(Path.GetFileNameWithoutExtension(zipFilePath));
                var fileStreamIn = new FileStream(zipFilePath, FileMode.Open, FileAccess.Read);
                var zipInStream = new ZipInputStream(fileStreamIn);
                currentEntry = entry = zipInStream.GetNextEntry();
                while (entry != null && entry.CanDecompress)
                {
                    fileCountInZip++;
                    var outputFile = unzipFolderPath + @"/" + entry.Name;

                    //Find the first index.html file in the zipped folder
                    if (string.IsNullOrEmpty(indexFileName) && (entry.Name.ToLower().Contains("index.html") || entry.Name.ToLower().Contains("index.htm") || entry.Name.ToLower().Contains("home.html") || entry.Name.ToLower().Contains("home.htm")))
                    {
                        indexFileName = entry.Name;
                    }

                    var outputDirectory = Path.GetDirectoryName(outputFile);
                    if (!Directory.Exists(outputDirectory))
                    {
                        Directory.CreateDirectory(outputDirectory);
                    }

                    if (entry.IsFile)
                    {
                        var fileStreamOut = new FileStream(outputFile, FileMode.Create, FileAccess.Write);
                        int size;
                        byte[] buffer = new byte[4096];
                        do
                        {
                            size = await zipInStream.ReadAsync(buffer, 0, buffer.Length);
                            await fileStreamOut.WriteAsync(buffer, 0, size);
                        } while (size > 0);
                        fileStreamOut.Close();
                    }

                    entry = zipInStream.GetNextEntry();
                }
                zipInStream.Close();
                fileStreamIn.Close();

                unzipFolderPath = Path.Combine(unzipFolderPath, (fileCountInZip == 1) ? currentEntry.Name : indexFileName);
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
                return string.Empty;
            }

            return unzipFolderPath;
        }

        /// <summary>
        /// Creates the notification with and displayed in the notification tray
        /// Notification contains LessonName and progress
        /// Adding intent to open the app when user click on notification
        /// </summary>
        /// <param name="uniqueId">The uniqueId<see cref="string"/></param>
        /// <param name="id">The identifier.</param>
        /// <param name="progress">The progress.</param>
        /// <param name="lessonName">Name of the lesson.</param>
        private void UpdateNotification(string uniqueId, int id, int progress, string lessonName)
        {
            lock (Locker)
            {
                if (this.builder != null && this.notificationManager != null)
                {
                    Intent intent = new Intent(this.context, typeof(MainActivity));
                    intent.AddFlags(ActivityFlags.ClearTop);
                    intent.PutExtra(StringConstants.NotificationProgressTag, progress);
                    PendingIntent pendingIntent = PendingIntent.GetActivity(this.context, id, intent, PendingIntentFlags.UpdateCurrent);

                    this.builder.SetContentTitle(lessonName);
                    this.builder.SetSmallIcon(Resource.Drawable.appsplashscreen);
                    this.builder.SetColor(ContextCompat.GetColor(this.context, Resource.Color.colorPrimary));
                    this.builder.SetLargeIcon(Android.Graphics.BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.appicon));
                    this.builder.SetContentText(string.Format("{0} : {1}%", StringConstants.NotificationDownloadingMsg, progress));
                    this.builder.SetProgress(StringConstants.NotificationProgress, progress, false);
                    this.builder.SetContentIntent(pendingIntent);
                    this.builder.SetOnlyAlertOnce(true);
                    this.notificationManager.Notify(uniqueId, id, this.builder.Build());
                }
            }
        }

        /// <summary>
        /// Updates the progress completed notification.
        /// </summary>
        /// <param name="uniqueId">The uniqueId<see cref="string"/></param>
        /// <param name="id">The identifier.</param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        private void UpdateProgressCompletedNotification(string uniqueId, int id, string lessonName)
        {
            lock (Locker)
            {
                if (this.builder != null && this.notificationManager != null)
                {
                    this.notificationManager.Cancel(uniqueId, id);
                    this.builder.SetContentTitle(lessonName);
                    this.builder.SetSmallIcon(Resource.Drawable.appsplashscreen);
                    this.builder.SetColor(ContextCompat.GetColor(this.context, Resource.Color.colorPrimary));
                    this.builder.SetLargeIcon(Android.Graphics.BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.appicon));
                    this.builder.SetContentText(StringConstants.NotificationDownloadDoneMsg);
                    this.builder.SetProgress(0, 0, false);
                    this.notificationManager.Notify(uniqueId, id, this.builder.Build());
                }
            }
        }

        /// <summary>
        /// Updates the download failed notification.
        /// </summary>
        /// <param name="uniqueId">The uniqueId<see cref="string"/></param>
        /// <param name="id">The identifier.</param>
        /// <param name="lessonName">The lessonName<see cref="string"/></param>
        private void UpdateDownloadFailedNotification(string uniqueId, int id, string lessonName)
        {
            lock (Locker)
            {
                if (this.builder != null && this.notificationManager != null)
                {
                    this.notificationManager.Cancel(uniqueId, id);
                    this.builder.SetContentTitle(lessonName);
                    this.builder.SetSmallIcon(Resource.Drawable.appsplashscreen);
                    this.builder.SetColor(ContextCompat.GetColor(this.context, Resource.Color.colorPrimary));
                    this.builder.SetLargeIcon(Android.Graphics.BitmapFactory.DecodeResource(context.Resources, Resource.Drawable.appicon));
                    this.builder.SetContentText(StringConstants.NotificationDownloadFailedMsg);
                    this.builder.SetProgress(0, 0, false);
                    this.notificationManager.Notify(uniqueId, id, this.builder.Build());
                }
            }
        }

        /// <summary>
        /// Gets the private storage folder path for camera.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>Folder Path for Camera</returns>
        public string GetPrivateStorageFolderPathForCamera(string name)
        {
            string fileType = name.Substring(name.LastIndexOf(".") + 1);
            if (fileType != null)
            {
                name = this.GetFormattedFileName(name, fileType);
            }

            string documentsPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            string folderPath = Path.Combine(documentsPath, DroidConstants.PrivateFolderName, "camerapics");
            if (!System.IO.Directory.Exists(folderPath))
            {
                System.IO.Directory.CreateDirectory(folderPath);
            }

            return Path.Combine(folderPath, name);
        }

        /// <summary>
        /// Reads the user exam take images from local.
        /// </summary>
        /// <returns>List of Stream</returns>
        public List<Stream> ReadUserExamTakeImagesFromLocal()
        {
            List<Stream> imageDataStreamList = new List<Stream>();
            try
            {
                string tempPath = this.GetPrivateStorageFolderPathForCamera(string.Empty);
                string[] files = Directory.GetFiles(tempPath);

                foreach (string filePath in files)
                {
                    byte[] bytes = File.ReadAllBytes(filePath);
                    using (Stream stream = new MemoryStream(bytes))
                    {
                        imageDataStreamList.Add(stream);
                    }
                }

                return imageDataStreamList;
            }
            catch (IOException)
            {
                throw new IOException();
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }

        /// <summary>
        /// Deletes the temporary files for camera images.
        /// </summary>
        public void DeleteTempFilesForCameraImages()
        {
            Task.Run(() =>
            {
                try
                {
                    string[] files = Directory.GetFiles(this.GetPrivateStorageFolderPathForCamera(string.Empty));
                    foreach (string filePath in files)
                    {
                        File.Delete(filePath);
                    }
                }
                catch (IOException)
                {
                    throw new IOException();
                }
                catch (Exception)
                {
                    throw new Exception();
                }
            });
        }

        /// <summary>
        /// Updates the download progress listener.
        /// </summary>
        /// <param name="ViewDownloadProgressListener">The view download progress listener.</param>
        public void UpdateDownloadProgressListener(ClientConstants.LessonDownloadProgressListener ViewDownloadProgressListener)
        {
            this.ViewDownloadProgressListener = ViewDownloadProgressListener;
        }

        /// <summary>
        /// The ReadAllBytes
        /// </summary>
        /// <param name="fileName">The fileName<see cref="string"/></param>
        /// <returns>The <see cref="byte[]"/></returns>
        public byte[] ReadAllBytes(string fileName)
        {
            byte[] buffer = null;
            using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                buffer = new byte[fs.Length];
                fs.Read(buffer, 0, (int)fs.Length);
            }

            return buffer;
        }

        /// <summary>
        /// Checks the type of if any application can handle file.
        /// </summary>
        /// <param name="filePath">The filePath<see cref="string"/></param>
        /// <param name="fileType">Type of the file.</param>
        /// <returns></returns>
        public bool IsFileTypeSupported(string filePath, string fileType)
        {
            try
            {
                string externalFolderPath = this.GetPublicStorageFolderPath(string.Empty);
                string externalPath = filePath;

                string[] tempFiles = Directory.GetFiles(externalFolderPath);

                if (Array.IndexOf(tempFiles, filePath) < 0)
                {
                    byte[] bytes = this.ReadAllBytes(filePath);
                    externalPath = externalFolderPath + "/" + DeploymentConstants.AppTitle + "_lesson." + fileType;
                    File.Delete(externalPath);
                    File.WriteAllBytes(externalPath, bytes);
                }

                PackageManager manager = this.context.PackageManager;
                PackageInfo info = manager.GetPackageInfo(this.context.PackageName, 0);
                string packageName = info.PackageName;
                string authority = string.Format("{0}.fileprovider", packageName);

                Java.IO.File targetFile = new Java.IO.File(externalPath);
                Android.Net.Uri targetUri = FileProvider.GetUriForFile(this.context, authority, targetFile);
                Intent intent = new Intent(Intent.ActionView);
                intent.SetFlags(Android.Content.ActivityFlags.GrantReadUriPermission);
                intent.SetDataAndType(targetUri, MimeTypeMap.Singleton.GetMimeTypeFromExtension(fileType));
                Activity activity = MainActivity.Instance;

                // Check if any app can handle the intent and if safe then only fire the intent
                IList<ResolveInfo> activities = activity.PackageManager.QueryIntentActivities(intent, PackageInfoFlags.MatchDefaultOnly);
                return activities.Count() > 0;
            }
            catch (Exception)
            {

            }

            return false;
        }

        /// <summary>
        /// Cancels the download task.
        /// </summary>
        public void CancelDownloadingTask()
        {
            if (this.client != null)
            {
                this.client.CancelAsync();
            }
        }
    }
}
