// ***********************************************************************
// <copyright file="FileManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2021 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Android implementation class for file management</summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.FileManager))]
namespace MEC_Mobile.Droid.Util
{
    using Android.Content;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Model.Enums;
    using Xamarin.Essentials;

    /// <summary>
    /// File manager implementation class for storage access framework compatible tasks
    /// </summary>
    internal class FileManager : IFileManager
    {
        /// <summary>
        /// Download certificate pdf file to shared downloads directory
        /// (Compliant with Android Storage Access Framework)
        /// </summary>
        /// <param name="url">The blob url of the certificate file</param>
        /// <param name="fileName">The display name of the file in storage</param>
        /// <param name="courseId">The course identifier</param>
        public void DownloadCertificate(string url, string fileName, int courseId)
        {
            var context = MainActivity.Instance;

            Intent fileLocationPickerIntent = new Intent(Intent.ActionCreateDocument);
            fileLocationPickerIntent.PutExtra(Intent.ExtraTitle, fileName);
            fileLocationPickerIntent.AddCategory(Intent.CategoryOpenable);
            fileLocationPickerIntent.SetType(MimeTypeHelper.GetMimeTypeFromFileName(fileName));

            // set the data in shared preferences to fetch when the ACTION_CREATE_DOCUMENT intent returns
            Preferences.Set(SharedPreferenceKey.DownloadUrlPreferenceKey.ToString(), url);
            Preferences.Set(SharedPreferenceKey.FileNamePreferenceKey.ToString(), fileName);
            Preferences.Set(SharedPreferenceKey.CourseIdPreferenceKey.ToString(), courseId);            
            
            // Start the intent for getting a result
            context.StartActivityForResult(fileLocationPickerIntent, (int)EnumHelper.ActivityRequestCode.DownloadFileRequest);
        }
    }
}