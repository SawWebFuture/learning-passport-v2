// ***********************************************************************
// <copyright file="DBCertificateManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System;

    /// <summary>
    /// Defines the <see cref="DBCertificateManager" />
    /// </summary>
    internal class DBCertificateManager : IDBCertificateManager
    {
        /// <summary>
        /// Defines the DBCertificate
        /// </summary>
        private static readonly Lazy<DBCertificateManager> DBCertificate =
            new Lazy<DBCertificateManager>(() => new DBCertificateManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="DBCertificateManager"/> class from being created.
        /// </summary>
        private DBCertificateManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static DBCertificateManager Instance => DBCertificate.Value;

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        public void GetCertificatesAchieved()
        {
        }

        /// <summary>
        /// The SaveCertificate
        /// </summary>
        /// <param name="state">The state<see cref="int"/></param>
        /// <param name="certificateUrl">The certificateUrl<see cref="string"/></param>
        public void SaveCertificate(int state, string certificateUrl)
        {
        }
    }
}
