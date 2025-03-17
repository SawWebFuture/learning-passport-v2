// ***********************************************************************
// <copyright file="PlatformCultureInfo .cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.PlatformCultureInfo))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Globalization;
    using System.Threading;
    using MEC_Mobile.Helpers;

    /// <summary>
    /// Used to change the culture info according to the user selected language
    /// </summary>
    internal class PlatformCultureInfo : ICultureInfo
    {
        /// <summary>
        /// Sets the current culture.
        /// </summary>
        /// <param name="languageCulture">The language culture.</param>
        public void SetCurrentCulture(string languageCulture)
        {
            string netLanguage = this.AndroidToDotnetLanguage(languageCulture.ToString().Replace("_", "-"));
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo(netLanguage);
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo(netLanguage);
        }

        /// <summary>
        /// The GetCurrentCultureInfo
        /// </summary>
        /// <returns>The <see cref="CultureInfo"/></returns>
        public CultureInfo GetCurrentCultureInfo()
        {
            string netLanguage = "en";
            Java.Util.Locale androidLocale = Java.Util.Locale.Default;
            netLanguage = this.AndroidToDotnetLanguage(androidLocale.ToString().Replace("_", "-"));

            // this gets called a lot - try/catch can be expensive so consider caching or something
            System.Globalization.CultureInfo ci = null;
            try
            {
                ci = new System.Globalization.CultureInfo(netLanguage);
            }
            catch (CultureNotFoundException e)
            {
                // Android locale not valid .NET culture (eg. "en-ES" : English in Spain)
                // fallback to first characters, in this case "en"
                try
                {
                    AppCenterSDK_Android.Instance.TrackCustomException(e);
                    string fallback = this.ToDotnetFallbackLanguage(new PlatformCulture(netLanguage));
                    ci = new System.Globalization.CultureInfo(fallback);
                }
                catch (CultureNotFoundException ex)
                {
                    AppCenterSDK_Android.Instance.TrackCustomException(ex);
                    // Android language not valid .NET culture, falling back to English
                    ci = new System.Globalization.CultureInfo("en");
                }
                catch (Exception ex)
                {
                    AppCenterSDK_Android.Instance.TrackCustomException(ex);
                }
            }
            catch (Exception ex)
            {
                AppCenterSDK_Android.Instance.TrackCustomException(ex);
            }

            return ci;
        }

        /// <summary>
        /// The AndroidToDotnetLanguage
        /// </summary>
        /// <param name="androidLanguage">The androidLanguage<see cref="string"/></param>
        /// <returns>The <see cref="string"/></returns>
        internal string AndroidToDotnetLanguage(string androidLanguage)
        {
            string netLanguage = androidLanguage;

            //certain languages need to be converted to CultureInfo equivalent
            switch (androidLanguage)
            {
                case "ms-BN":   // "Malaysian (Brunei)" not supported .NET culture
                case "ms-rMY":   // "Malaysian (Malaysia)" not supported .NET culture
                case "ms-SG":   // "Malaysian (Singapore)" not supported .NET culture
                    netLanguage = "ms"; // closest supported
                    break;
                case "in-ID":  // "Indonesian (Indonesia)" has different code in  .NET 
                    netLanguage = "id-ID"; // correct code for .NET
                    break;
                case "gsw-CH":  // "Schwiizertüütsch (Swiss German)" not supported .NET culture
                    netLanguage = "de-CH"; // closest supported
                    break;
                case "tet":  // "Tetum (East Timor)" not supported .NET culture
                    netLanguage = "kok-IN"; // Using Konkani language culture
                    break;
                    // add more application-specific cases here (if required)
                    // ONLY use cultures that have been tested and known to work
            }

            return netLanguage;
        }

        /// <summary>
        /// The ToDotnetFallbackLanguage
        /// </summary>
        /// <param name="platCulture">The platCulture<see cref="PlatformCulture"/></param>
        /// <returns>The <see cref="string"/></returns>
        internal string ToDotnetFallbackLanguage(PlatformCulture platCulture)
        {
            string netLanguage = platCulture.LanguageCode; // use the first part of the identifier (two chars, usually);

            switch (platCulture.LanguageCode)
            {
                case "gsw":
                    netLanguage = "de-CH"; // equivalent to German (Switzerland) for this app
                    break;
                    // add more application-specific cases here (if required)
                    // ONLY use cultures that have been tested and known to work
            }

            return netLanguage;
        }
    }
}
