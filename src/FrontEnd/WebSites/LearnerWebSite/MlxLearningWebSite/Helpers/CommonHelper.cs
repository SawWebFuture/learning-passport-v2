// ***********************************************************************
// <copyright file="CommonHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For all generic helper functions</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Helpers
{
    /// <summary>
    /// Common utility methods
    /// </summary>
    public static class CommonHelper
    {
        /// <summary>
        /// Gets the langauge code from request header.
        /// </summary>
        /// <param name="acceptedLanguage">The acceptedLanguage header value.</param>
        /// <returns>Current Language Code from request header</returns>
        public static string GetLangaugeCodeFromRequestHeader(string acceptedLanguage)
        {
            return string.IsNullOrWhiteSpace(acceptedLanguage) ? string.Empty : acceptedLanguage.ToString();
        }
    }
}
