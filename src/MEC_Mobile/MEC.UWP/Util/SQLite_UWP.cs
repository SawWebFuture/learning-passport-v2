using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SQLite;
using Windows.Storage;
using MEC.UWP.Util;
using Xamarin.Forms;
using MEC_Mobile.Manager.DBManager;
using System.IO;
using SQLite.Net;
using System.Diagnostics;
[assembly: Dependency( typeof(SQLite_UWP))]
namespace MEC.UWP.Util
{
    
    public class SQLite_UWP : ISQLite
    {
        //implements the ISQLite Interface.
        public SQLiteConnection GetConnection()
        {
            var fileName = DatabaseConstants.DATABASE_STORAGE_FILE;
            var path = Path.Combine(ApplicationData.Current.LocalFolder.Path, fileName);
            SQLite.Net.Interop.ISQLitePlatform platform = new SQLite.Net.Platform.WinRT.SQLitePlatformWinRT();
            var connection = new SQLiteConnection(platform,path);
            return connection;
        }

        public void SaveDBFile()
        {
            // TODO: Figure out why this method is required.
            throw new NotImplementedException();
        }
    }
}