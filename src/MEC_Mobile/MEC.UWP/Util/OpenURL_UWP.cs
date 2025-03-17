using System;
using System.Net;
using System.Diagnostics;
using System.Threading;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MEC.UWP.Util;
using MEC.UWP.Helpers;
using Windows.UI.Notifications;
using Microsoft.Toolkit.Uwp.Notifications;
using MEC_Mobile.Helpers;
using MEC_Mobile.Manager;
using Windows.Foundation;
using Windows.Storage;
using Windows.Networking.BackgroundTransfer;
using Xamarin.Forms;
using static MEC_Mobile.Helpers.EnumHelper;
using static MEC_Mobile.Helpers.StringConstants;

[assembly: Dependency(typeof(OpenURL_UWP))]
namespace MEC.UWP.Util
{
    class OpenURL_UWP : IOpenUrl
    {
        private string lessonName;
        private LessonMode lessonMode;
        public string PrivateFolderPath(string name)
        {
            StorageFolder rootFolder = ApplicationData.Current.LocalFolder;
            string documentsPath = rootFolder.Path;
            string folderPath = Path.Combine(documentsPath, UWPConstants.PrivateFolderName);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            return Path.Combine(folderPath, name);
        }

        public string TempFolderPath(string name)
        {
            StorageFolder rootFolder = ApplicationData.Current.TemporaryFolder;
            string documentsPath = rootFolder.Path;
            string folderPath = Path.Combine(documentsPath, UWPConstants.PublicFolderName);
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            return Path.Combine(folderPath, name);
        }

        public void SendUpdatableToastWithProgress(string lessonName, int progress)
        {
            // Define a tag (and optionally a group) to uniquely identify the notification, in order update the notification data later;
            string tag = lessonName;
            string group = StringConstants.Notification_Tag_UWP;

            // Construct the toast content with data bound fields
            var content = new ToastContent()
            {
                Visual = new ToastVisual()
                {
                    BindingGeneric = new ToastBindingGeneric()
                    {
                        Children =
                       {
                          new AdaptiveText()
                          {
                             Text = lessonName
                          },

                          new AdaptiveProgressBar()
                          {
                               Value = progress / StringConstants.Notification_Progress,
                               ValueStringOverride = string.Format("{0}", progress),
                               Status = StringConstants.Notification_Download_Done_msg
                          }
                       }
                    }
                }
            };

            // Generate the toast notification
            var toast = new ToastNotification(content.GetXml());

            // Assign the tag and group
            toast.Tag = tag;
            toast.Group = group;

            // Show the toast notification to the user
            ToastNotificationManager.CreateToastNotifier().Show(toast);
        }

        // Helper to download file. Using BackgroundDownloader class as HttpClient in UWP has issues while downloading large files.
        private async Task<string> Download_file(string url, string name, int id, string lessonName)
        {           
            this.lessonName = lessonName;
            string filePath = this.PrivateFolderPath(name);
            StorageFolder rootFolder = ApplicationData.Current.LocalFolder;
            StorageFolder projectFolder = await rootFolder.GetFolderAsync(UWPConstants.PrivateFolderName);

            try
            {
                Uri source = new Uri(url);
                //// Do not download file if it already exists. (Save data)
                Progress<DownloadOperation> progress = new Progress<DownloadOperation>(this.ProgressChanged);
                StorageFile destFile = await projectFolder.CreateFileAsync(name, CreationCollisionOption.FailIfExists);
                BackgroundDownloader downloader = new BackgroundDownloader();
                DownloadOperation downloadOP = downloader.CreateDownload(source, destFile);
                CancellationTokenSource cancellationToken = new CancellationTokenSource();
                await downloadOP.StartAsync().AsTask(cancellationToken.Token, progress);
                return filePath;
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
                return null;
            }
        }

        private void ProgressChanged(DownloadOperation downloadOperation)
        {
            int progress = (int)(StringConstants.Notification_Progress * ((double)downloadOperation.Progress.BytesReceived / (double)downloadOperation.Progress.TotalBytesToReceive));
            if (progress == StringConstants.Notification_Progress && lessonMode == LessonMode.DownloadLesson)
            {
                this.SendUpdatableToastWithProgress(this.lessonName, progress);
            }
        }

        public void DeleteTempFiles()
        {
            Task.Run(() =>
            {
                try
                {
                    string[] files = Directory.GetFiles(TempFolderPath(string.Empty));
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

        public async Task<DownloadResultData> DownloadFile(string url, string name, int id, string lessonName, LessonMode lessonMode)
        {
            DownloadResultData downloadResultData = new DownloadResultData();
            this.lessonMode = lessonMode;
            string filePath = this.PrivateFolderPath(name);
            await this.Download_file(url, name, id, lessonName);
            Debug.WriteLine("File location: " + filePath);
            downloadResultData.documentPath = filePath;
            return downloadResultData;
        }

        public string IsFileExists(string fileName)
        {
            string filePath = this.PrivateFolderPath(fileName);
            if (File.Exists(filePath))
            {
                return filePath;
            }

            return null;
        }

        // View an existing file on Storage.
        // Opens a dialog showing apps for user to choose to open the file with. 
        public async Task<bool> ViewFile(string filePath, string fileType)
        {
            // Getting relative filepath from complete filePath
            string temp = this.PrivateFolderPath("") + "\\";
            string localFilePath = @filePath.Replace(temp, "");
            StorageFolder rootFolder = ApplicationData.Current.LocalFolder;
            StorageFolder projectFolder = await rootFolder.GetFolderAsync(UWPConstants.PrivateFolderName);

            try
            {
                var file = await projectFolder.GetFileAsync(localFilePath);
                if (file != null)
                {
                    bool success = await Windows.System.Launcher.LaunchFileAsync(file);
                    if (success)
                    {
                        return true;
                    }

                    return false;
                }

                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.InnerException);
                return false;
            }
        }

        public Task DeleteLocalFile(string lessonUrl)
        {
            return Task.CompletedTask;
        }

        public void InitiateVideoViewMgr(string source)
        {
            return;
        }

        public void PauseVideo()
        {
            return;
        }
    }
}
