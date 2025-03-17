// ***********************************************************************
// <copyright file="ClearCache_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.ClearData_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.IO;
    using System.Threading.Tasks;
    using Android.Webkit;
    using MEC_Mobile.Droid.Helpers;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Manager.DBManager;
    using Xamarin.Forms.Internals;

    /// <summary>
    /// Clear cache implementation
    /// </summary>
    public class ClearData_Android : IClearData
    {
        /// <summary>
        /// Clears the Cache.
        /// </summary>
        public void ClearCache()
        {
            CookieManager cookieManager = CookieManager.Instance;
            cookieManager.RemoveAllCookie();
        }

        /// <summary>
        /// The ClearDB
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public async Task<bool> ClearDB()
        {
            string sqlFilePath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
            string path = Path.Combine(sqlFilePath, DatabaseConstants.DATABASE_STORAGE_FILE);
            if (File.Exists(path))
            {
                try
                {
                    Android.Content.Context context = Android.App.Application.Context;
                    context.DeleteDatabase(DatabaseConstants.DATABASE_STORAGE_FILE);
                    Directory.GetFiles(sqlFilePath, "*", SearchOption.AllDirectories).ForEach(File.Delete);
                    return true;
                }
                catch (Exception ex)
                {
                    AppCenterSDK_Android.Instance.TrackCustomException(ex);
                }
            }
            return false;
        }

        /// <summary>
        /// The ClearOfflineContent
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public async Task<bool> ClearOfflineContent()
        {
            string documentsPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            string folderPath = Path.Combine(documentsPath, DroidConstants.PrivateFolderName);
            if (Directory.Exists(folderPath))
            {
                try
                {
                    Directory.GetFiles(folderPath, "*", SearchOption.AllDirectories).ForEach(File.Delete);
                    Directory.Delete(folderPath, true);
                    return true;
                }
                catch (Exception ex)
                {
                    AppCenterSDK_Android.Instance.TrackCustomException(ex);
                }
            }
            return false;
        }
    }
}
