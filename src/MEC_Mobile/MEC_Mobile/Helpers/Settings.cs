// ***********************************************************************
// <copyright file="Settings.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using Plugin.Settings;
    using Plugin.Settings.Abstractions;

    /// <summary>
    /// This is the Settings static class that can be used in your Core solution or in any
    /// of your client applications. All settings are laid out the same exact way with getters
    /// and setters.
    /// </summary>
    public static class Settings
    {
        /// <summary>
        /// Defines the SettingsKey
        /// </summary>
        private const string SettingsKey = "settings_key";

        /// <summary>
        /// Defines the AnalyticsEventFileName
        /// </summary>
        private const string AnalyticsEventFileName = "vieweventsfile";

        /// <summary>
        /// Defines the SettingsDefault
        /// </summary>
        private static readonly string SettingsDefault = string.Empty;

        /// <summary>
        /// Gets or sets the GeneralSettings
        /// </summary>
        public static string GeneralSettings { get => AppSettings.GetValueOrDefault(SettingsKey, SettingsDefault); set => AppSettings.AddOrUpdateValue(SettingsKey, value); }

        /// <summary>
        /// Gets or sets the LocalizedLanguage
        /// </summary>
        public static string LocalizedLanguage { get => AppSettings.GetValueOrDefault(nameof(LocalizedLanguage), string.Empty); set => AppSettings.AddOrUpdateValue(nameof(LocalizedLanguage), value); }

        /// <summary>
        /// Gets or sets a value indicating whether IsProfileCompleted
        /// </summary>
        public static bool IsProfileCompleted { get => AppSettings.GetValueOrDefault(nameof(IsProfileCompleted), false); set => AppSettings.AddOrUpdateValue(nameof(IsProfileCompleted), value); }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is logged in.
        /// </summary>
        public static bool IsLoggedIn { get => AppSettings.GetValueOrDefault(nameof(IsLoggedIn), false); set => AppSettings.AddOrUpdateValue(nameof(IsLoggedIn), value); }

        /// <summary>
        /// Gets the AuthData
        /// </summary>
        public static string AuthData => AccountStoreHelper.GetAccountStoreHelper().GetUserTokenFromAccount();

        /// <summary>
        /// Gets the AppSettings
        /// </summary>
        private static ISettings AppSettings => CrossSettings.Current;

        /// <summary>
        /// The GetPageViewEventData
        /// </summary>
        /// <param name="key">The key<see cref="string"/></param>
        /// <returns>The <see cref="string"/></returns>
        public static string GetPageViewEventData(string key)
        {
            return AppSettings.GetValueOrDefault(key, string.Empty, AnalyticsEventFileName);
        }

        /// <summary>
        /// The SavePageViewEventData
        /// </summary>
        /// <param name="key">The key<see cref="string"/></param>
        /// <param name="val">The val<see cref="string"/></param>
        public static void SavePageViewEventData(string key, string val)
        {
            AppSettings.AddOrUpdateValue(key, val, AnalyticsEventFileName);
        }

        /// <summary>
        /// The IsContainsAnalyticsEventKey
        /// </summary>
        /// <param name="key">The key<see cref="string"/></param>
        /// <returns>The <see cref="bool"/></returns>
        public static bool IsContainsAnalyticsEventKey(string key)
        {
            return AppSettings.Contains(key, AnalyticsEventFileName);
        }

        /// <summary>
        /// The DeleteAnalyticsEventKeyData
        /// </summary>
        /// <param name="key">The key<see cref="string"/></param>
        public static void DeleteAnalyticsEventKeyData(string key)
        {
            AppSettings.Remove(key, AnalyticsEventFileName);
        }

        /// <summary>
        /// The ClearSettings
        /// </summary>
        public static void ClearSettings()
        {
            AppSettings.Clear();
        }
    }
}
