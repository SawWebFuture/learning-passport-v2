// ***********************************************************************
// <copyright file="ISQLite.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using SQLite;

    /// <summary>
    /// Defines the <see cref="ISQLite" />
    /// </summary>
    public interface ISQLite
    {
        /// <summary>
        /// The GetConnection
        /// </summary>
        /// <returns>The <see cref="SQLiteConnection"/></returns>
        SQLiteConnection GetConnection();

        /// <summary>
        /// The SaveDBFile
        /// </summary>
        void SaveDBFile();
    }
}
