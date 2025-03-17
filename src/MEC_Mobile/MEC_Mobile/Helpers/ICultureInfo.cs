// ***********************************************************************
// <copyright file="ICultureInfo.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Interface to set the culture info
    /// </summary>
    public interface ICultureInfo
    {
        /// <summary>
        /// Sets the current culture.
        /// </summary>
        /// <param name="languageCulture">The language culture.</param>
        void SetCurrentCulture(string languageCulture);

        /// <summary>
        /// This method must evaluate platform-specific locale settings and convert them (when necessary) to a valid .NET locale.
        /// </summary>
        /// <returns>Culture Information</returns>
        CultureInfo GetCurrentCultureInfo();
    }

    /// <summary>
    /// Helper class for splitting locales like iOS: ms_MY, gsw_CH Android: in-ID into parts so we can create a .NET culture (or fallback culture)
    /// </summary>
    public class PlatformCulture
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformCulture"/> class.
        /// </summary>
        /// <param name="platformCultureString">The platform culture string.</param>
        public PlatformCulture(string platformCultureString)
        {
            if (string.IsNullOrEmpty(platformCultureString))
            {
                throw new Exception(StringConstants.CultureExceptionMsg);
            }

            this.SetPlatformCulture(platformCultureString);
        }

        /// <summary>
        /// Gets the platform string.
        /// </summary>
        public string PlatformString { get; private set; }

        /// <summary>
        /// Gets the language code.
        /// </summary>
        public string LanguageCode { get; private set; }

        /// <summary>
        /// Gets the locale code.
        /// </summary>
        public string LocaleCode { get; private set; }

        /// <summary>
        /// Returns a <see cref="System.String" /> that represents this instance.
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public override string ToString()
        {
            return this.PlatformString;
        }

        /// <summary>
        /// Sets the platform culture.
        /// </summary>
        /// <param name="platformCultureString">The platform culture string.</param>
        private void SetPlatformCulture(string platformCultureString)
        {
            this.PlatformString = platformCultureString.Replace("_", "-");
            int dashIndex = this.PlatformString.IndexOf("-", StringComparison.Ordinal);
            if (dashIndex > 0)
            {
                string[] parts = this.PlatformString.Split('-');
                this.LanguageCode = parts[0];
                this.LocaleCode = parts[1];
            }
            else
            {
                this.LanguageCode = this.PlatformString;
                this.LocaleCode = string.Empty;
            }
        }
    }
}
