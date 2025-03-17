// ***********************************************************************
// <copyright file="DeploymentConstants.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MEC_Mobile.Helpers
{
    using System;
    using PCLAppConfig;

    /// <summary>
    /// The Deployment Constants File
    /// </summary>
    public static class DeploymentConstants
    {
        /// <summary>
        /// Gets the base URL.
        /// </summary>
        public static string BaseUrl => (ConfigurationManager.AppSettings == null) ? string.Empty : ConfigurationManager.AppSettings["BaseURL"];

        /// <summary>
        /// Gets the login flow.
        /// </summary>
        public static string LoginFlow => (ConfigurationManager.AppSettings == null) ? string.Empty : ConfigurationManager.AppSettings["LoginFlow"];

        /// <summary>
        /// Gets the AppTitle
        /// Gets The application title
        /// </summary>
        public static string AppTitle => (ConfigurationManager.AppSettings == null) ? string.Empty : ConfigurationManager.AppSettings["AppTitle"];

        /// <summary>
        /// Gets the ViewJobs
        /// Gets The view jobs
        /// </summary>
        public static string ViewJobs => (ConfigurationManager.AppSettings == null) ? "false" : ConfigurationManager.AppSettings["ViewJobs"];

        /// <summary>
        /// Gets the AppCenterId
        /// Gets The Application Center identifier
        /// </summary>
        public static string AppCenterId => (ConfigurationManager.AppSettings == null) ? string.Empty : ConfigurationManager.AppSettings["AppCenterId"];

        /// <summary>
        /// Gets the IdentityProviderString
        /// Gets The identity provider string
        /// </summary>
        public static string IdentityProviderString => (ConfigurationManager.AppSettings == null) ? string.Empty : ConfigurationManager.AppSettings["IdentityProvider"];

        /// <summary>
        /// Gets the LocalizableLanguages
        /// Gets The Localizable Languages
        /// </summary>
        public static string LocalizableLanguages => (ConfigurationManager.AppSettings == null) ? "en-US" : ConfigurationManager.AppSettings["LocalizableLanguages"];

        /// <summary>
        /// Gets the enable exam audit.
        /// </summary>
        public static string EnableExamAudit => (ConfigurationManager.AppSettings == null) ? "false" : ConfigurationManager.AppSettings["EnableExamAudit"];

        /// <summary>
        /// Gets the AppPrimaryColor
        /// Gets The App Color
        /// </summary>
        public static string AppPrimaryColor => (ConfigurationManager.AppSettings == null) ? "#766397" : ConfigurationManager.AppSettings["AppPrimaryColor"];

        /// <summary>
        /// Gets The IsExitEnable
        /// </summary>
        public static string IsExitEnable => (ConfigurationManager.AppSettings == null) ? "false" : ConfigurationManager.AppSettings["IsExitEnable"];

        /// <summary>
        /// Gets The AndroidScheme
        /// </summary>
        public static string AndroidScheme => (ConfigurationManager.AppSettings == null) ? "defaultScheme" : ConfigurationManager.AppSettings["AndroidScheme"];

        /// <summary>
        /// Represents if the comment feature is disbled for MCT deployment.
        /// </summary>
        public static bool IsCommentDisabled => (ConfigurationManager.AppSettings == null) ? false : Convert.ToBoolean(ConfigurationManager.AppSettings["IsCommentDisabled"]);

        /// <summary>
        /// Represents if the seeking videos feature is enabled for MCT deployment.
        /// </summary>
        public static bool EnableSeekVideo => (ConfigurationManager.AppSettings == null || string.IsNullOrWhiteSpace(ConfigurationManager.AppSettings["EnableSeekingInVideos"])) ? false : Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSeekingInVideos"]);

        /// <summary>
        /// Checks the deployment strings.
        /// </summary>
        public static void CheckDeploymentStrings()
        {
            if (string.IsNullOrEmpty(BaseUrl))
            {
                throw new Exception("Url not found " + BaseUrl);
            }

            if (string.IsNullOrEmpty(ViewJobs))
            {
                throw new Exception("Jobs Flag not set " + ViewJobs);
            }

            if (string.IsNullOrEmpty(AppTitle))
            {
                throw new Exception("AppTitle not found " + AppTitle);
            }

            if (string.IsNullOrEmpty(AppCenterId))
            {
                throw new Exception("AppCenterId not found " + AppCenterId);
            }

            if (string.IsNullOrEmpty(IdentityProviderString))
            {
                throw new Exception("IdentityProvider not found " + IdentityProviderString);
            }

            if (string.IsNullOrEmpty(LoginFlow))
            {
                throw new Exception("LoginFlow not found " + LoginFlow);
            }

            if (string.IsNullOrEmpty(LocalizableLanguages))
            {
                // throw new MECErrorHandler("Localizable Languages not found " + LocalizableLanguages);
            }

            if (string.IsNullOrEmpty(EnableExamAudit))
            {
                throw new Exception("EnableExamAuditvalue not found " + EnableExamAudit);
            }

            if (string.IsNullOrEmpty(AppPrimaryColor))
            {
                throw new Exception("AppPrimaryColor not found " + AppPrimaryColor);
            }
        }
    }
}
