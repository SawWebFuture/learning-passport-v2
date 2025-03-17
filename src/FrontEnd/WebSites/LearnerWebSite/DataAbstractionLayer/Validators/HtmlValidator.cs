// ***********************************************************************
// <copyright file="HtmlValidator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Validators
{
    using System.Collections.Generic;
    using System.Web;

    /// <summary>
    /// Class for sanitizing/encoding html input content from untrusted sources
    /// </summary>
    //// suppressing complier warning for commented code
    #pragma warning disable 1587
    public class HtmlValidator
    {
        /*
        /// <summary>
        /// Encode the HTML/script tags like script/image. You can whitelist tags like bold, line break.
        /// </summary>
        /// <param name="input">Input string data to be encoded</param>
        /// <param name="whiteListedTags">List of all tags which need to be whitelisted</param>
        /// <returns>Returns new string with encoded data</returns>
        public static string Encode(string input, List<string> whiteListedTags = null)
        {
            string outData = EncodeAll(input);
            HtmlTagWhitelister instance = HtmlTagWhitelister.Instance;
            if (!string.IsNullOrWhiteSpace(outData))
            {
                if (whiteListedTags != null)
                {
                    //// Decode back the whitelisted tags
                    foreach (var key in whiteListedTags)
                    {
                        outData = instance.ReplaceWhitelistedTags(outData, key);
                    }
                }
            }

            return outData;
        }*/

        /// <summary>
        /// Encode the HTML/script tags like script/image".
        /// </summary>
        /// <param name="input">Input string data to be encoded</param>
        /// <returns>Returns new string with encoded data</returns>
        public static string Encode(string input)
        {
            if (!string.IsNullOrWhiteSpace(input))
            {
                return HttpUtility.HtmlEncode(input).Replace("'", "\'");
            }

            return string.Empty;
        }

        /// <summary>
        /// Decode the HTML/script tags like script/image".
        /// </summary>
        /// <param name="input">Input string data to be decoded</param>
        /// <returns>Returns new string with encoded data</returns>
        public static string Decode(string input)
        {
            if (!string.IsNullOrWhiteSpace(input))
            {
                return HttpUtility.HtmlDecode(input);
            }

            return string.Empty;
        }
    }
}