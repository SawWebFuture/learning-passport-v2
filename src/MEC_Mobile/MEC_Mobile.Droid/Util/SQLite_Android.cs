// ***********************************************************************
// <copyright file="SQLite_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.SQLite_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System.IO;
    using MEC_Mobile.Manager.DBManager;
    using SQLite;

    /// <summary>
    /// Defines the <see cref="SQLite_Android" />
    /// </summary>
    internal class SQLite_Android : ISQLite
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SQLite_Android"/> class.
        /// </summary>
        public SQLite_Android()
        {
        }

        /// <summary>
        /// The GetConnection
        /// </summary>
        /// <returns>The <see cref="SQLiteConnection"/></returns>
        public SQLiteConnection GetConnection()
        {
            /* string sqlLiteDBName = DatabaseConstants.DATABASE_STORAGE_FILE;
             string sqlFilePath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
           //  string sqlFilePath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures);
             var path = Path.Combine(sqlFilePath, sqlLiteDBName);
             ISQLitePlatform platform = new SQLite.Net.Platform.XamarinAndroid.SQLitePlatformAndroid();
             var conn = new Func<SQLiteConnectionWithLock>(() =>                    
                     new SQLiteConnectionWithLock
                     (
                         platform,
                         new SQLiteConnectionString(path, false)
                     )
             );*/
            SQLiteConnection conn = null;
            conn = this.OpenConnection();
            // await Task.Run(() => { conn = OpenAsyncConnection(); });
            return conn;
        }

        /// <summary>
        /// The OpenConnection
        /// </summary>
        /// <returns>The <see cref="SQLiteConnection"/></returns>
        internal SQLiteConnection OpenConnection()
        {
            string sqlLiteDBName = DatabaseConstants.DATABASE_STORAGE_FILE;
            string sqlFilePath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
            //  string sqlFilePath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures);
            string path = Path.Combine(sqlFilePath, sqlLiteDBName);

            SQLiteConnection syncConn = new SQLiteConnection(path, SQLite.SQLiteOpenFlags.ReadWrite | SQLite.SQLiteOpenFlags.Create | SQLite.SQLiteOpenFlags.FullMutex);

            return syncConn;
        }

        /// <summary>
        /// The SaveDBFile
        /// </summary>
        public void SaveDBFile()
        {
            string sqlFilePath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Personal);
            string path = Path.Combine(sqlFilePath, DatabaseConstants.DATABASE_STORAGE_FILE);
            if (System.IO.File.Exists(path))
            {
                string destDirPath = Path.Combine(Android.OS.Environment.GetExternalStoragePublicDirectory("").Path, "MEC_Mobile");
                if (!System.IO.Directory.Exists(destDirPath))
                {
                    System.IO.Directory.CreateDirectory(destDirPath);
                }
                string destpath = Path.Combine(destDirPath, DatabaseConstants.DATABASE_STORAGE_FILE);
                System.IO.File.Copy(path, destpath, true);
            }
        }
    }
}
