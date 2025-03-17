// <copyright file="OrganizationSetting.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// OrganizationSetting for OrganizationConfig schema Settings JSON field.
    /// </summary>
    public class OrganizationSetting
    {
        /// <summary>
        /// Gets or sets a value indicating whether Whitelisting is enabled or not.
        /// </summary>
        [DefaultValue(false)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public bool Whitelist { get; set; }

        /// <summary>
        /// Gets or sets the Application Title
        /// </summary>
        public string AppTitle { get; set; }

        /// <summary>
        /// Gets or sets the mobile application name
        /// </summary>
        public string MobileAppName { get; set; }

        /// <summary>
        /// Gets or sets the short mobile application name
        /// </summary>
        public string MobileAppShortName { get; set; }

        /// <summary>
        /// Gets or sets the Banner Background Image
        /// </summary>
        public string BannerBgImage { get; set; }

        /// <summary>
        /// Gets or sets the Banner Title
        /// </summary>
        public string BannerTitle { get; set; }

        /// <summary>
        /// Gets or sets the LogoUrl.
        /// </summary>
        public string LogoUrl { get; set; }

        /// <summary>
        /// Gets or sets the Square Logo Url of dimension 512X512 for mobile.
        /// </summary>
        public string MobileLogoUrl { get; set; }

        /// <summary>
        /// Gets or sets the Square Logo Url of various dimensions for mobile.
        /// </summary>
        public Dictionary<string, string> MobileLogoUrlCollection { get; set; }

        /// <summary>
        /// Gets or sets the Organization name.
        /// </summary>
        public string OrganizationName { get; set; }

        /// <summary>
        /// Gets or sets the FooterTitle.
        /// </summary>
        public string FooterTitle { get; set; }

        /// <summary>
        /// Gets or sets the FooterText.
        /// </summary>
        public string FooterText { get; set; }

        /// <summary>
        /// Gets or sets the Color Theme.
        /// </summary>
        public string PrimaryColourTheme { get; set; }

        /// <summary>
        /// Gets or sets the Color Theme for mobile application.
        /// </summary>
        public string MobileBackgroundColour { get; set; }

        /// <summary>
        /// Gets or sets the PrivacyTerms.
        /// </summary>
        public string PrivacyTerms { get; set; }

        /// <summary>
        /// Gets or sets the LanguagesEnabled.
        /// </summary>
        [DefaultValue("")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public string LanguagesEnabled { get; set; }

        /// <summary>
        /// Gets or sets the CertificateTemplateURL
        /// This can be removed once all the customer have migrated to version 1.7.0
        /// </summary>
        [DefaultValue("")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public string CertificateTemplateURL { get; set; }

        /// <summary>
        /// Gets or sets the CertificateTemplateConfig
        /// </summary>
        [DefaultValue(null)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public CertificateTemplateConfig CertificateTemplateConfig { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether RestrictedGroup is enabled or not.
        /// </summary>
        [DefaultValue(false)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public bool RestrictedGroup { get; set; }
    }
}