// ***********************************************************************
// <copyright file="Secrets.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Helpers
{
    /// <summary>
    /// Class Secrets
    /// </summary>
    public class Secrets
    {
        /// <summary>
        /// The storage connection string
        /// </summary>
        private static string storageConnectionString = string.Empty;

        /// <summary>
        /// Get Storage Account's connection string
        /// </summary>
        /// <returns>Storage Account's connection string</returns>
        public static string GetStorageConnectionString()
        {
            return storageConnectionString;
        }

        /// <summary>
        /// Set storage connection string
        /// </summary>
        /// <param name="storageConnectionString">The connection string of storage</param>
        public static void SetStorageConnectionString(string storageConnectionString)
        {
            Secrets.storageConnectionString = storageConnectionString;
        }
    }
}