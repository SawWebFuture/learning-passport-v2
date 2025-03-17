// ***********************************************************************
// <copyright file="IdentityExtensionConfiguration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "*", Justification = "Suppression is OK here.")]
[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "*", Justification = "Suppression is OK here.")]
[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.Auth
{
    using System;
    using System.Configuration;

    /// <summary>
    /// This interface provides the unique property name that
    /// would be used in all element configurations.
    /// </summary>
    public interface IUniqueConfigName
    {
        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>The name.</value>
        string Name { get; }
    }

    #region Configuration Module

    /// <summary>
    /// Class IdentityExtensionConfiguration.
    /// </summary>
    /// <seealso cref="System.Configuration.ConfigurationSection" />
    internal class IdentityExtensionConfiguration : ConfigurationSection
    {
        /// <summary>
        /// Gets the issuer IDP mappings configuration.
        /// </summary>
        /// <value>The issuer IDP mappings configuration.</value>
        [ConfigurationProperty("issuerIDPMappings", IsRequired = false)]
        [ConfigurationCollection(typeof(IssuerIDPMapping), AddItemName = "mapping")]
        public IdentityExtConfigCollection<IssuerIDPMapping> IssuerIDPMappingsConfig
        {
            get
            {
                return this["issuerIDPMappings"] as IdentityExtConfigCollection<IssuerIDPMapping>;
            }
        }

        /// <summary>
        /// Gets the issuer configuration.
        /// </summary>
        /// <value>The issuer configuration.</value>
        [ConfigurationProperty("issuers", IsRequired = false)]
        [ConfigurationCollection(typeof(Issuer), AddItemName = "issuer")]
        public IdentityExtConfigCollection<Issuer> IssuerConfig
        {
            get
            {
                return this["issuers"] as IdentityExtConfigCollection<Issuer>;
            }
        }

        /// <summary>
        /// Gets the default IDP configuration.
        /// </summary>
        /// <value>The default IDP configuration.</value>
        [ConfigurationProperty("defaultIDP", IsRequired = false)]
        public DefaultIDP DefaultIDPConfig
        {
            get
            {
                return this["defaultIDP"] as DefaultIDP;
            }
        }

        /// <summary>
        /// Gets the logout URI configuration.
        /// </summary>
        /// <value>The logout URI configuration.</value>
        [ConfigurationProperty("logoutURI", IsRequired = false)]
        public LogoutURIConfig LogoutURIConfig
        {
            get
            {
                return this["logoutURI"] as LogoutURIConfig;
            }
        }

        /// <summary>
        /// Gets the profile map configuration.
        /// </summary>
        /// <value>The profile map configuration.</value>
        [ConfigurationProperty("profileConfig", IsRequired = false)]
        public ProfileConfig ProfileMapConfig
        {
            get
            {
                return this["profileConfig"] as ProfileConfig;
            }
        }

        /// <summary>
        /// Gets the application data claims map configuration.
        /// </summary>
        /// <value>The application data claims map configuration.</value>
        [ConfigurationProperty("appDataClaimsMappings", IsRequired = false)]
        [ConfigurationCollection(typeof(IssuerIDPMapping), AddItemName = "issuerClaimMapping")]
        public IdentityExtConfigCollection<IssuerClaimMapping> AppDataClaimsMapConfig
        {
            get
            {
                return this["appDataClaimsMappings"] as IdentityExtConfigCollection<IssuerClaimMapping>;
            }
        }
    }

    #endregion Configuration Module

    #region Generic configuration collection

    /// <summary>
    /// Class IdentityExtConfigCollection.
    /// </summary>
    /// <typeparam name="T">Type parameter</typeparam>
    /// <seealso cref="System.Configuration.ConfigurationElementCollection" />
    internal class IdentityExtConfigCollection<T> : ConfigurationElementCollection
        where T : ConfigurationElement, IUniqueConfigName, new()
    {
        /// <summary>
        /// Gets or sets the <see typeparamref="T"/> at the specified index.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns>Type value.</returns>
        public T this[int index]
        {
            get
            {
                return base.BaseGet(index) as T;
            }

            set
            {
                if (base.BaseGet(index) != null)
                {
                    base.BaseRemoveAt(index);
                }

                this.BaseAdd(index, value);
            }
        }

        /// <summary>
        /// Gets or sets the <see typeparamref="T"/> with the specified key.
        /// </summary>
        /// <param name="key">The key.</param>
        /// <returns>Type value.</returns>
        public T this[object key]
        {
            get
            {
                return base.BaseGet(key) as T;
            }

            set
            {
                if (base.BaseGet(key) != null)
                {
                    base.BaseRemove(key);
                }

                this.BaseAdd(value);
            }
        }

        /// <summary>
        /// When overridden in a derived class, creates a new <see cref="T:System.Configuration.ConfigurationElement" />.
        /// </summary>
        /// <returns>A newly created <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
        protected override ConfigurationElement CreateNewElement()
        {
            return new T();
        }

        /// <summary>
        /// Gets the element key for a specified configuration element when overridden in a derived class.
        /// </summary>
        /// <param name="element">The <see cref="T:System.Configuration.ConfigurationElement" /> to return the key for.</param>
        /// <returns>An <see cref="T:System.Object" /> that acts as the key for the specified <see cref="T:System.Configuration.ConfigurationElement" />.</returns>
        protected override object GetElementKey(ConfigurationElement element)
        {
            return ((T)element).Name;
        }
    }

    #endregion Generic configuration collection

    #region configuration elements

    /// <summary>
    /// Class ProfileConfig.
    /// </summary>
    /// <seealso cref="System.Configuration.ConfigurationElement" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "Justified")]
    internal class ProfileConfig : ConfigurationElement
    {
        /// <summary>
        /// Gets the profile redirections.
        /// </summary>
        /// <value>The profile redirections.</value>
        [ConfigurationProperty("redirections", IsRequired = false)]
        [ConfigurationCollection(typeof(Redirection), AddItemName = "redirection")]
        public IdentityExtConfigCollection<Redirection> ProfileRedirections
        {
            get
            {
                return this["redirections"] as IdentityExtConfigCollection<Redirection>;
            }
        }
    }

    /// <summary>
    /// Class IssuerClaimMapping.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    /// <seealso cref="IUniqueConfigName" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "Justified")]
    internal class IssuerClaimMapping : ConfigurationElement, IUniqueConfigName
    {
        /// <summary>
        /// Gets This is a unique property to be used to identify the element key in a configuration collection
        /// </summary>
        /// <value>The name.</value>
        [ConfigurationProperty("issuerName", IsRequired = true, IsKey = true)]
        [StringValidator(InvalidCharacters = @"!@#$%^&*()=+\|/?<>")]
        public string Name
        {
            get
            {
                return this["issuerName"] as string;
            }
        }

        /// <summary>
        /// Gets the fed user object mappings.
        /// </summary>
        /// <value>The fed user object mappings.</value>
        [ConfigurationProperty("fedUserobjectMappings", IsRequired = false)]
        [ConfigurationCollection(typeof(FedUserObjectMapping), AddItemName = "dataMember")]
        public IdentityExtConfigCollection<FedUserObjectMapping> FedUserObjectMappings
        {
            get
            {
                return this["fedUserobjectMappings"] as IdentityExtConfigCollection<FedUserObjectMapping>;
            }
        }

        /// <summary>
        /// Gets the additional mappings.
        /// </summary>
        /// <value>The additional mappings.</value>
        [ConfigurationProperty("additionalMappings", IsRequired = false)]
        [ConfigurationCollection(typeof(AdditionalMapping), AddItemName = "add")]
        public IdentityExtConfigCollection<AdditionalMapping> AdditionalMappings
        {
            get
            {
                return this["additionalMappings"] as IdentityExtConfigCollection<AdditionalMapping>;
            }
        }
    }

    /// <summary>
    /// Class LogoutURIConfig.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "Justified")]
    internal class LogoutURIConfig : ConfigurationElement
    {
        /// <summary>
        /// Gets the URI.
        /// </summary>
        /// <value>The URI.</value>
        [ConfigurationProperty("URI", IsRequired = true)]

        public string URI
        {
            get
            {
                return this["URI"] as string;
            }
        }
    }

    /// <summary>
    /// Class DefaultIDP.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    /// <seealso cref="IUniqueConfigName" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1812:AvoidUninstantiatedInternalClasses", Justification = "Justified")]
    internal class DefaultIDP : ConfigurationElement, IUniqueConfigName
    {
        /// <summary>
        /// Gets This is a unique property to be used to identify the element key in a configuration collection
        /// </summary>
        /// <value>The name.</value>
        [ConfigurationProperty("idpWHR", IsRequired = true, IsKey = true)]
        public string Name
        {
            get
            {
                return this["idpWHR"] as string;
            }
        }

        /// <summary>
        /// Gets the name of the issuer.
        /// </summary>
        /// <value>The name of the issuer.</value>
        [ConfigurationProperty("issuerName", IsRequired = true)]
        public string IssuerName
        {
            get
            {
                return this["issuerName"] as string;
            }
        }

        /// <summary>
        /// Gets the realm.
        /// </summary>
        /// <value>The realm.</value>
        [ConfigurationProperty("realm", IsRequired = false)]
        public string Realm
        {
            get
            {
                return this["realm"] as string;
            }
        }

        /// <summary>
        /// Gets the home realm.
        /// </summary>
        /// <value>The home realm.</value>
        [ConfigurationProperty("homeRealm", IsRequired = true)]
        public string HomeRealm
        {
            get
            {
                return this["homeRealm"] as string;
            }
        }

        /// <summary>
        /// Gets the custom sign out.
        /// </summary>
        /// <value>The custom sign out.</value>
        [ConfigurationProperty("customSignout", IsRequired = false)]
        public string CustomSignout
        {
            get
            {
                return this["customSignout"] as string;
            }
        }
    }

    /// <summary>
    /// Class IssuerIDPMapping.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    /// <seealso cref="IUniqueConfigName" />
    internal class IssuerIDPMapping : ConfigurationElement, IUniqueConfigName
    {
        /// <summary>
        /// Gets This is a unique property to be used to identify the element key in a configuration collection
        /// </summary>
        /// <value>The name.</value>
        [ConfigurationProperty("identityKey", IsRequired = true, IsKey = true)]
        public string Name
        {
            get
            {
                return this["identityKey"] as string;
            }
        }

        /// <summary>
        /// Gets the name of the issuer.
        /// </summary>
        /// <value>The name of the issuer.</value>
        [ConfigurationProperty("issuerName", IsRequired = true)]
        public string IssuerName
        {
            get
            {
                return this["issuerName"] as string;
            }
        }

        /// <summary>
        /// Gets the realm.
        /// </summary>
        /// <value>The realm.</value>
        [ConfigurationProperty("realm", IsRequired = false)]
        public string Realm
        {
            get
            {
                return this["realm"] as string;
            }
        }

        /// <summary>
        /// Gets the home realm.
        /// </summary>
        /// <value>The home realm.</value>
        [ConfigurationProperty("homeRealm", IsRequired = true)]
        public string HomeRealm
        {
            get
            {
                return this["homeRealm"] as string;
            }
        }

        /// <summary>
        /// Gets a value indicating whether [custom sign out].
        /// </summary>
        /// <value><c>null</c> if [custom sign out] contains no value, <c>true</c> if [custom sign out]; otherwise, <c>false</c>.</value>
        [ConfigurationProperty("customSignout", IsRequired = false)]
        public bool? CustomSignout
        {
            get
            {
                return this["customSignout"] as bool?;
            }
        }
    }

    /// <summary>
    /// Class IssuerName.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    /// <seealso cref="IUniqueConfigName" />
    internal class IssuerName : ConfigurationElement, IUniqueConfigName
    {
        /// <summary>
        /// Gets This is a unique property to be used to identify the element key in a configuration collection
        /// </summary>
        /// <value>The name.</value>
        [ConfigurationProperty("issuerName", IsRequired = true, IsKey = true)]
        [StringValidator(InvalidCharacters = @"!@#$%^&*()=+\|/?<>")]
        public string Name
        {
            get
            {
                return this["issuerName"] as string;
            }
        }
    }

    /// <summary>
    /// Class Issuer.
    /// </summary>
    /// <seealso cref="IssuerName" />
    internal class Issuer : IssuerName
    {
        /// <summary>
        /// Gets the issuer URI.
        /// </summary>
        /// <value>The issuer URI.</value>
        [ConfigurationProperty("issuerURI", IsRequired = true)]
        public string IssuerURI
        {
            get
            {
                return this["issuerURI"] as string;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this instance is reply required.
        /// </summary>
        /// <value><c>true</c> if this instance is reply required; otherwise, <c>false</c>.</value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.Convert.ToBoolean(System.Object)", Justification = "Justified")]
        [ConfigurationProperty("wreplyRequired", IsRequired = true)]
        public bool IsWreplyRequired
        {
            get
            {
                return Convert.ToBoolean(this["wreplyRequired"]);
            }
        }
    }

    /// <summary>
    /// Class Redirection.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    /// <seealso cref="IUniqueConfigName" />
    internal class Redirection : ConfigurationElement, IUniqueConfigName
    {
        /// <summary>
        /// Gets This is a unique property to be used to identify the element key in a configuration collection
        /// </summary>
        /// <value>The name.</value>
        [ConfigurationProperty("idp", IsRequired = true)]
        [StringValidator(InvalidCharacters = @"!@#$%^&*()=+\|/?<>")]
        public string Name
        {
            get
            {
                return this["idp"] as string;
            }
        }

        /// <summary>
        /// Gets the URI to redirect.
        /// </summary>
        /// <value>The URI to redirect.</value>
        [ConfigurationProperty("uriToRedirect", IsRequired = true)]
        public string URIToRedirect
        {
            get
            {
                return this["uriToRedirect"] as string;
            }
        }
    }

    /// <summary>
    /// Class FedUserObjectMapping.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    /// <seealso cref="IUniqueConfigName" />
    internal class FedUserObjectMapping : ConfigurationElement, IUniqueConfigName
    {
        /// <summary>
        /// Gets This is a unique property to be used to identify the element key in a configuration collection
        /// </summary>
        /// <value>The name.</value>
        [ConfigurationProperty("name", IsRequired = true)]
        [StringValidator(InvalidCharacters = @"!@#$%^&*()=+\|/?<>")]
        public string Name
        {
            get
            {
                return this["name"] as string;
            }
        }

        /// <summary>
        /// Gets the name of the claim.
        /// </summary>
        /// <value>The name of the claim.</value>
        [ConfigurationProperty("claimName", IsRequired = true)]
        public string ClaimName
        {
            get
            {
                return this["claimName"] as string;
            }
        }
    }

    /// <summary>
    /// Class AdditionalMapping.
    /// </summary>
    /// <seealso cref="ConfigurationElement" />
    /// <seealso cref="IUniqueConfigName" />
    internal class AdditionalMapping : ConfigurationElement, IUniqueConfigName
    {
        /// <summary>
        /// Gets This is a unique property to be used to identify the element key in a configuration collection
        /// </summary>
        /// <value>The name.</value>
        [ConfigurationProperty("appKey", IsRequired = true)]
        [StringValidator(InvalidCharacters = @"!@#$%^&*()=+\|/?<>")]
        public string Name
        {
            get
            {
                return this["appKey"] as string;
            }
        }

        /// <summary>
        /// Gets the name of the claim.
        /// </summary>
        /// <value>The name of the claim.</value>
        [ConfigurationProperty("claimName", IsRequired = true)]
        public string ClaimName
        {
            get
            {
                return this["claimName"] as string;
            }
        }
    }

    #endregion configuration elements
}
