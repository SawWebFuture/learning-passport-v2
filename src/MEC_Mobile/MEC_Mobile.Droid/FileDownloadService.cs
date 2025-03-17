// ***********************************************************************
// <copyright file="FileDownloadService.cs" 
//    company="Microsoft Corporation">
//    (c) © 2021 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>The file downloader activity</summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid
{
    using System;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Android.App;
    using Android.Content;
    using Android.Content.PM;
    using Android.OS;
    using Android.Provider;
    using Android.Support.V4.App;
    using Java.IO;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Droid.Util;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using static MEC_Mobile.Helpers.StringConstants;

    /// <summary>
    /// Class for managing external public directory file downloads
    /// </summary>
    internal class FileDownloadService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FileDownloadService"/> class.
        /// </summary>
        public FileDownloadService()
        {
            toastManager = new ToastImpl();
        }

        /// <summary>
        /// Function to download file to shared storage
        /// </summary>
        /// <param name="fileUri">The content Uri selected by the user</param>
        /// <returns>Download status of the download task</returns>
        public async Task<bool> DownloadFileToSharedStorage(Android.Net.Uri fileUri, string url, string fileName, int courseId)
        {
            bool completedDownload = false;
            this.progress = 0;

            if (fileUri != null && courseId != -1)
            {
                // create notification utilities
                this.CreateNotificationChannel();
                this.notificationManager = NotificationManagerCompat.From(this.context);
                this.builder = new NotificationCompat.Builder(this.context, this.channelId);
                this.builder.SetAutoCancel(true);
                this.builder.SetSmallIcon(Resource.Drawable.appicon);
                this.builder.SetOnlyAlertOnce(true);
                this.notificationManager.Notify(courseId, this.builder.Build());

                try
                {
                    // Once user selects location for downloading file, the activity returns a content uri
                    // The content uri is not the absolute path in the system storage but rather a pointer to the file
                    // e.g (content://com.android.downloads/documents/123)
                    // the recommended way to modify these files is by opening the file output stream using content resolver
                    // and writing the bytes to the output stream
                    byte[] data = null;
                    WebClient client = new WebClient();

                    client.DownloadDataCompleted += new DownloadDataCompletedEventHandler((object sender, DownloadDataCompletedEventArgs e) =>
                    {
                        if (e.Cancelled || e.Error != null)
                        {
                            completedDownload = false;
                            this.UpdateDownloadFailedNotification(courseId);
                        }
                        else
                        {
                            data = e.Result;
                            completedDownload = true;
                        }
                    });

                    client.DownloadProgressChanged += new DownloadProgressChangedEventHandler((object sender, DownloadProgressChangedEventArgs e) =>
                    {
                        WebHeaderCollection collection = client.ResponseHeaders;
                        if (collection.AllKeys.Contains("Content-Length"))
                        {
                            double contentLength = ConversionHelper.ConvertValue<double>(collection.Get("Content-Length"));
                            double bytesReceived = e.BytesReceived;
                            this.progress = contentLength != 0 ? Convert.ToInt32((bytesReceived / contentLength) * 100) : 0;
                        }
                        this.UpdateNotification(courseId, this.progress, fileName, fileUri);
                    });

                    // Download the bytes to local data variable
                    await client.DownloadDataTaskAsync(url);

                    // open the file descriptor for the file in write mode to modify the contents
                    var contentResolver = MainActivity.Instance.ContentResolver;
                    using var parcelFileDescriptor = contentResolver.OpenFileDescriptor(fileUri, "w");
                    using var fileOutputStream = new FileOutputStream(parcelFileDescriptor.FileDescriptor);

                    // write the downloaded bytes to the file OStream
                    // Note: this might not work correctly for larger files as file contents are downloaded into memory
                    await fileOutputStream.WriteAsync(data);

                    if (completedDownload)
                    {
                        toastManager.ShowToast(AppResource.CertificateDownloadDone, true);
                        this.UpdateProgressCompletedNotification(courseId);
                    }

                }
                catch (Exception ex)
                {
                    if (ex is WebException exception && (exception.Status == WebExceptionStatus.ConnectFailure || exception.Status == WebExceptionStatus.NameResolutionFailure))
                    {
                        toastManager.ShowToast(ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.GetCertificate, ErrorHelper.StatusCodes.No_Internet_Connectivity));
                    }
                    else
                    {
                        toastManager.ShowToast(ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.GetCertificate, ErrorHelper.StatusCodes.Data_Fetch_Error));
                    }

                    AppCenterSDK_Android.Instance.TrackCustomException(ex);

                    /* The ACTION_CREATE_DOCUMENT creates a file object in the system
                       regardless of the fact that the operations after the intent returned the uri succeeded or not.
                       Hence we need to delete the file
                    */
                    DocumentsContract.DeleteDocument(MainActivity.Instance.ContentResolver, fileUri);
                }
            }

            if (completedDownload) return true;

            return false;
        }

        /// <summary>
        /// Creates the notification channel.
        /// </summary>
        public void CreateNotificationChannel()
        {
            if (Build.VERSION.SdkInt < BuildVersionCodes.O)
            {
                // Notification channels are new in API 26 (and not a part of the
                // support library). There is no need to create a notification 
                // channel on older versions of Android.
                return;
            }

            string name = this.context.GetString(Resource.String.certificate_channel_name);
            string description = this.context.GetString(Resource.String.certificate_channel_description);
            NotificationChannel channel = new NotificationChannel(this.channelId, name, NotificationImportance.Default)
            {
                Description = description
            };

            NotificationManager notificationManager = (NotificationManager)this.context.GetSystemService(Service.NotificationService);
            notificationManager.CreateNotificationChannel(channel);
        }

        /// <summary>
        /// The channel identifier
        /// </summary>
        private readonly string channelId = "certificate_notification";

        /// <summary>
        /// The context
        /// </summary>
        private readonly Context context = Application.Context;

        /// <summary>
        /// The toast manager android implementation intance
        /// </summary>
        private readonly ToastImpl toastManager;

        /// <summary>
        /// The notification manager
        /// </summary>
        private NotificationManagerCompat notificationManager;

        /// <summary>
        /// The builder
        /// </summary>
        private NotificationCompat.Builder builder;

        /// <summary>
        /// The progress
        /// </summary>
        private int progress;

        /// <summary>
        /// Updates the notification.
        /// </summary>
        /// <param name="id">The course identifier</param>
        /// <param name="progress">The progress</param>
        /// <param name="certificateName">Name of the certificate</param>
        private void UpdateNotification(int id, int progress, string certificateName, Android.Net.Uri fileUri)
        {
            Intent intent = new Intent();
            intent.SetAction(Intent.ActionView);
            intent.SetFlags(ActivityFlags.GrantReadUriPermission);
            intent.SetDataAndType(fileUri, MimeTypeHelper.GetMimeTypeFromFileName(certificateName));

            PendingIntent pendingIntent = PendingIntent.GetActivity(this.context, 0, intent, PendingIntentFlags.UpdateCurrent);

            this.builder.SetContentTitle(certificateName);
            this.builder.SetContentText(string.Format("{0} : {1}%", NotificationDownloadingMsg, progress));
            this.builder.SetProgress(NotificationProgress, progress, false);
            this.builder.SetContentIntent(pendingIntent);
            this.notificationManager.Notify(id, this.builder.Build());
        }

        /// <summary>
        /// Updates the download failed notification.
        /// </summary>
        /// <param name="id">The course identifier</param>
        private void UpdateDownloadFailedNotification(int id)
        {
            this.notificationManager.Cancel(id);
            this.builder.SetContentText(NotificationDownloadFailedMsg);
            this.builder.SetProgress(0, 0, false);
            this.notificationManager.Notify(id, this.builder.Build());
        }

        /// <summary>
        /// Updates the progress completed notification.
        /// </summary>
        /// <param name="id">The course identifier</param>
        private void UpdateProgressCompletedNotification(int id)
        {
            this.notificationManager.Cancel(id);
            this.builder.SetContentText(StringConstants.NotificationDownloadDoneMsg);
            this.builder.SetProgress(0, 0, false);
            this.notificationManager.Notify(id, this.builder.Build());
        }
    }
}