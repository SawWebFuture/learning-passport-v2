// ***********************************************************************
// <copyright file="MimeTypeHelper.cs" 
//    company="Microsoft Corporation">
//    (c) © 2021 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Helper class to determine the MIME type from file name.</summary>
// ***********************************************************************;

namespace MEC_Mobile.Droid.Helpers
{
    using Android.Webkit;

    /// <summary>
    /// Helper class to determine the MIME type of a file using the file extension
    /// </summary>
    public static class MimeTypeHelper
    {
        /// <summary>
        /// Get MIME type from file extension
        /// </summary>
        /// <param name="fileName">The file name (including the extension)</param>
        /// <returns>The MIME type</returns>
        public static string GetMimeTypeFromFileName(string fileName)
        {
            string fileExtension = fileName[(fileName.LastIndexOf(".") + 1)..];
            return MimeTypeMap.Singleton.GetMimeTypeFromExtension(fileExtension);
        }
    }
}