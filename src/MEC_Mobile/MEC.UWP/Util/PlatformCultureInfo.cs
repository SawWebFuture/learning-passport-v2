using MEC.UWP.Util;
using MEC_Mobile.Helpers;
using Windows.Globalization;
using Xamarin.Forms;

[assembly: Dependency(typeof(PlatformCultureInfo))]

namespace MEC.UWP.Util
{
    /// <summary>
    /// Used to change the culture info according to the user selected language
    /// </summary>
    /// <seealso cref="MEC_Mobile.Helpers.ICultureInfo" />
    class PlatformCultureInfo : ICultureInfo
    {
        /// <summary>
        /// Sets the current culture.
        /// </summary>
        /// <param name="languageCulture">The language culture.</param>
        public void SetCurrentCulture(string languageCulture)
        {
            ApplicationLanguages.PrimaryLanguageOverride = languageCulture;
        }

        public CultureInfo GetCurrentCultureInfo()
        {
            return new System.Globalization.CultureInfo(
                Windows.System.UserProfile.GlobalizationPreferences.Languages[0].ToString());
        }
    }
}
