// ***********************************************************************
// <copyright file="IdentityExtensionsConfigurationManager.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth
{
    using System;
    using System.Collections.Generic;
    using System.Configuration;

    #region configuration Manager

    /// <summary>
    /// Class IdentityExtensionsConfigurationManager.
    /// </summary>
    public static class IdentityExtensionsConfigurationManager
    {
        #region private variables

        /// <summary>
        /// The identity ext configuration
        /// </summary>
        private static IdentityExtensionConfiguration identityExtConfiguration;

        /// <summary>
        /// The synchronize root
        /// </summary>
        private static object syncRoot = new object();

        #endregion Private variables

        #region constructors

        /// <summary>
        /// Initializes static members of the <see cref="IdentityExtensionsConfigurationManager"/> class.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "Justified")]
        static IdentityExtensionsConfigurationManager()
        {
            if (identityExtConfiguration == null)
            {
                lock (syncRoot)
                {
                    if (identityExtConfiguration == null)
                    {
                        identityExtConfiguration = (IdentityExtensionConfiguration)ConfigurationManager.GetSection("microsoft.learning.identityModel.extensions");
                    }
                }
            }
        }

        #endregion constructors

        #region Logout URI configuration

        /// <summary>
        /// Gets the logout URI.
        /// </summary>
        /// <value>The logout URI.</value>
        public static string LogoutURI
        {
            get
            {
                return identityExtConfiguration.LogoutURIConfig.URI;
            }
        }

        #endregion Logout URI Methods

        #region Default IDP Methods

        /// <summary>
        /// Gets the default name of the IDP.
        /// </summary>
        /// <value>The default name of the IDP.</value>
        public static string DefaultIDPName
        {
            get
            {
                return identityExtConfiguration.DefaultIDPConfig.Name;
            }
        }

        /// <summary>
        /// Gets the default IDP home realm.
        /// </summary>
        /// <value>The default IDP home realm.</value>
        public static string DefaultIDPHomeRealm
        {
            get
            {
                return identityExtConfiguration.DefaultIDPConfig.HomeRealm;
            }
        }

        /// <summary>
        /// Gets the default IDP URI.
        /// </summary>
        /// <value>The default IDP URI.</value>
        public static string DefaultIDPURI
        {
            get
            {
                return identityExtConfiguration.IssuerConfig[identityExtConfiguration.DefaultIDPConfig.IssuerName].IssuerURI;
            }
        }
        #endregion Default IDP Methods

        #region Issuer IDP mapping Methods

        /// <summary>
        /// Gets the issuer URI for IDP.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>System String.</returns>
        /// <exception cref="IdentityConfigurationException">Get Issuer IDP Mapping</exception>
        public static string GetIssuerURIForIDP(string key)
        {
            try
            {
                return identityExtConfiguration.IssuerConfig[identityExtConfiguration.IssuerIDPMappingsConfig[key].IssuerName].IssuerURI;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetIssuerIDPMapping", key);
            }
        }

        /// <summary>
        /// returns the issuer name for IDP
        /// </summary>
        /// <param name="key">IDP Key</param>
        /// <returns>String value</returns>
        /// <exception cref="IdentityConfigurationException">Get Issuer Name For IDP</exception>
        public static string GetIssuerNameForIDP(string key)
        {
            try
            {
                return identityExtConfiguration.IssuerIDPMappingsConfig[key].IssuerName;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetIssuerNameForIDP", key);
            }
        }

        /// <summary>
        /// returns whether custom sign out is required for an IDP
        /// </summary>
        /// <param name="key">IDP Key</param>
        /// <returns><c>true</c> if [is custom sign out required] [the specified key]; otherwise, <c>false</c>.</returns>
        /// <exception cref="IdentityConfigurationException">Get Issuer Name For IDP</exception>
        public static bool IsCustomSignOutRequired(string key)
        {
            bool isCustomSignout = false;
            try
            {
                if (identityExtConfiguration.IssuerIDPMappingsConfig[key].CustomSignout.HasValue)
                {
                    isCustomSignout = identityExtConfiguration.IssuerIDPMappingsConfig[key].CustomSignout.Value;
                }
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetIssuerNameForIDP", key);
            }

            return isCustomSignout;
        }

        /// <summary>
        /// returns the whether parameter IDP
        /// </summary>
        /// <param name="key">IDP Key</param>
        /// <returns>String value</returns>
        /// <exception cref="IdentityConfigurationException">Get Home Realm For IDP</exception>
        public static string GetHomeRealmForIDP(string key)
        {
            try
            {
                return identityExtConfiguration.IssuerIDPMappingsConfig[key].HomeRealm;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetHomeRealmForIDP", key);
            }
        }

        /// <summary>
        /// Returns whether w reply to be added for the issuer
        /// </summary>
        /// <param name="key">IDP key</param>
        /// <returns>Boolean value</returns>
        /// <exception cref="IdentityConfigurationException">Is W reply Required For IDP</exception>
        public static bool IsWreplyRequiredForIDP(string key)
        {
            try
            {
                if (identityExtConfiguration.IssuerIDPMappingsConfig[key] == null)
                {
                    return false;
                }

                return identityExtConfiguration.IssuerConfig[identityExtConfiguration.IssuerIDPMappingsConfig[key].IssuerName].IsWreplyRequired;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "IsWreplyRequiredForIDP", key);
            }
        }

        /// <summary>
        /// Gets the realm for IDP.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>System String.</returns>
        /// <exception cref="IdentityConfigurationException">Get Realm For IDP</exception>
        public static string GetRealmForIDP(string key)
        {
            try
            {
                if (identityExtConfiguration.IssuerIDPMappingsConfig[key] != null)
                {
                    return identityExtConfiguration.IssuerIDPMappingsConfig[key].Realm;
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetRealmForIDP", key);
            }
        }

        /// <summary>
        /// Gets all issuers.
        /// </summary>
        /// <returns>Dictionary&lt;System.String, System.String&gt;.</returns>
        /// <exception cref="IdentityConfigurationException">GetAllIssuers - All Keys</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Justified")]
        public static Dictionary<string, string> GetAllIssuers()
        {
            Dictionary<string, string> issuers = new Dictionary<string, string>();
            try
            {
                foreach (Issuer issuer in identityExtConfiguration.IssuerConfig)
                {
                    issuers.Add(issuer.Name, issuer.IssuerURI);
                }

                return issuers;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetAllIssuers", "All Keys");
            }
        }

        #endregion Issuer IDP mapping Methods

        #region Profile config Methods

        /// <summary>
        /// Returns the profile uriToRedirect of an IDP.
        /// Ex: <defaultIDP idpWHR="Federation:Corp" uriToRedirect="profile.aspx" />
        /// Key = Federation.Corp Return Value is the profile.ASPX.
        /// </summary>
        /// <param name="key">IDP value</param>
        /// <returns>string value of profile URI</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2200:RethrowToPreserveStackDetails", Justification = "Justified")]
        public static string GetProfileRedirectionURI(string key)
        {
            try
            {
                if (identityExtConfiguration.ProfileMapConfig.ProfileRedirections[key] != null)
                {
                    return identityExtConfiguration.ProfileMapConfig.ProfileRedirections[key].URIToRedirect;
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Gets all profile redirections.
        /// </summary>
        /// <returns>Dictionary&lt;System.String, System.String&gt;.</returns>
        /// <exception cref="IdentityConfigurationException">GetAllProfileRedirections - All Keys</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "Justified")]
        public static Dictionary<string, string> GetAllProfileRedirections()
        {
            Dictionary<string, string> redirectoins = new Dictionary<string, string>();
            try
            {
                foreach (Redirection profile in identityExtConfiguration.ProfileMapConfig.ProfileRedirections)
                {
                    redirectoins.Add(profile.Name, profile.URIToRedirect);
                }

                return redirectoins;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetAllProfileRedirections", "All Keys");
            }
        }

        #endregion Profile Config Methods

        #region AppData Claims mapping Methods

        /// <summary>
        /// Provides the claim name of the user object property or additional mappings configured.
        /// </summary>
        /// <param name="key">User object Property</param>
        /// <param name="issuerName">Name of the issuer.</param>
        /// <returns>Claim Name or Path</returns>
        /// <exception cref="IdentityConfigurationException">Get Claim For Property</exception>
        public static string GetClaimForProperty(string key, string issuerName)
        {
            string claimName = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(key))
                {
                    if (identityExtConfiguration.AppDataClaimsMapConfig[issuerName].FedUserObjectMappings[key] != null)
                    {
                        claimName = identityExtConfiguration.AppDataClaimsMapConfig[issuerName].FedUserObjectMappings[key].ClaimName;
                    }
                    else if (identityExtConfiguration.AppDataClaimsMapConfig[issuerName].AdditionalMappings[key] != null)
                    {
                        claimName = identityExtConfiguration.AppDataClaimsMapConfig[issuerName].AdditionalMappings[key].ClaimName;
                    }
                }
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetClaimForProperty", key);
            }

            return claimName;
        }

        /// <summary>
        /// Gets all the profile properties and their claim paths
        /// </summary>
        /// <param name="issuerName">Name of the issuer.</param>
        /// <returns>Key value pair of Property and ClaimName</returns>
        /// <exception cref="IdentityConfigurationException">GetAllClaimsForFedUserProperties - All Keys</exception>
        public static Dictionary<string, string> GetAllClaimsForFedUserProperties(string issuerName)
        {
            Dictionary<string, string> fedUserProperties = new Dictionary<string, string>();
            try
            {
                foreach (FedUserObjectMapping fedUser in identityExtConfiguration.AppDataClaimsMapConfig[issuerName].FedUserObjectMappings)
                {
                    fedUserProperties.Add(fedUser.Name, fedUser.ClaimName);
                }

                return fedUserProperties;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetAllClaimsForFedUserProperties", "All Keys");
            }
        }

        /// <summary>
        /// Gets all the profile additional properties and their claim paths
        /// </summary>
        /// <param name="issuerName">Name of the issuer.</param>
        /// <returns>Key value pair of appKey and ClaimName</returns>
        /// <exception cref="IdentityConfigurationException">GetAllClaimsForAdditionalProperties - All Keys</exception>
        public static Dictionary<string, string> GetAllClaimsForAdditionalProperties(string issuerName)
        {
            Dictionary<string, string> additionalProperties = new Dictionary<string, string>();
            try
            {
                foreach (AdditionalMapping additionalProperty in identityExtConfiguration.AppDataClaimsMapConfig[issuerName].AdditionalMappings)
                {
                    additionalProperties.Add(additionalProperty.Name, additionalProperty.ClaimName);
                }

                return additionalProperties;
            }
            catch (Exception e)
            {
                throw new IdentityConfigurationException(e.Message, "GetAllClaimsForAdditionalProperties", "All Keys");
            }
        }

        #endregion Profile Config Methods
    }
    #endregion configuration Manager
}
