// ***********************************************************************
// <copyright file="IFileManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2021 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Interface IFileManager for file management tasks</summary>
// ***********************************************************************;


namespace MEC_Mobile.Manager
{
    /// <summary>
    /// Interface for file management related native functions
    /// </summary>
    public interface IFileManager
    {
        /// <summary>
        /// Download certificate pdf file to shared downloads directory
        /// (Compliant with Android Storage Access Framework)
        /// </summary>
        /// <param name="url">The blob url of the certificate file</param>
        /// <param name="fileName">The display name of the file in storage</param>
        /// <param name="courseId">The course identifier</param>
        void DownloadCertificate(string url, string fileName, int courseId);
    }
}
