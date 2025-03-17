// ***********************************************************************
// <copyright file="CryptoHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Helpers
{
    using System;
    using System.Security.Cryptography;
    using System.Text;

    /// <summary>
    /// Class CryptoHelper
    /// </summary>
    public class CryptoHelper
    {
        /// <summary>
        /// Calculate row key for storage
        /// </summary>
        /// <param name="input">Input string</param>
        /// <returns>Valid row key</returns>
        public static string CalculateRowKey(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            string a = ComputeHash(input);

            //// Row key does not accept forward slash as a character
            return a.Replace('/', '-');
        }

        /// <summary>
        /// Compute hash of a string
        /// </summary>
        /// <param name="input">Input string</param>
        /// <returns>Computed hash</returns>
        private static string ComputeHash(string input)
        {
            SHA256 sha256 = SHA256.Create();
            byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToBase64String(hashBytes);
        }
    }
}
