// ***********************************************************************
// <copyright file="IDBCertificateManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    /// <summary>
    /// Defines the <see cref="IDBCertificateManager" />
    /// </summary>
    public interface IDBCertificateManager
    {
        /// <summary>
        /// The SaveCertificate
        /// </summary>
        /// <param name="state">The state<see cref="int"/></param>
        /// <param name="certificateUrl">The certificateUrl<see cref="string"/></param>
        void SaveCertificate(int state, string certificateUrl);

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        void GetCertificatesAchieved();
    }
}
