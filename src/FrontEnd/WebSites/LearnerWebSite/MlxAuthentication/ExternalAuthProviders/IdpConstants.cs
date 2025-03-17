// ***********************************************************************
// <copyright file="IdpConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Auth.ExternalAuthProviders
{
    using System.Collections.Generic;
    using System.Configuration;

    /// <summary>
    /// Defining all authentication middleware related constants here
    /// </summary>
    public class IdpConstants
    {
        /// <summary>
        /// Domain referrer parameter
        /// </summary>
        public const string TruncatedURLForRedirection = "truncatedURLForRedirection";

        /// <summary>
        /// Gets the default authentication type
        /// </summary>
        public const string DefaultAuthenticationType = "PhoneAuth";

        /// <summary>
        /// Gets the custom claim identifier key
        /// </summary>
        public const string CustomClaimAuthIdentifierKey = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/whr";

        /// <summary>
        /// Gets the Phone Authentication Type
        /// </summary>
        public const string PhoneAuthenticationType = "PhoneAuth";

        /// <summary>
        /// Gets the Phone Callback Path
        /// </summary>
        public const string PhoneCallbackPath = "/signin-phone";

        /// <summary>
        /// Gets the Phone Callback Path
        /// </summary>
        public const string PhoneSignoutCallbackPath = "/signout-phone";

        /// <summary>
        /// Gets the <!--AzureADB2C--> Callback Path
        /// </summary>
        public const string AzureADB2CCallbackPath = "/signin-b2c";

        /// <summary>
        /// Gets the <!--AzureADB2C--> Signout Callback Path
        /// </summary>
        public const string AzureADB2CSignoutCallbackPath = "/signout-b2c";

        /// <summary>
        /// Gets the <!--AzureADB2C--> Callback Path for password reset
        /// </summary>
        public const string AzureADB2CPasswordresetCallbackPath = "/signin-b2c-pwd";

        /// <summary>
        /// Gets the <!--AzureAD--> Callback Path
        /// </summary>
        public const string AzureADCallbackPath = "/signin-azureAD";

        /// <summary>
        /// Gets the <!--AzureAD--> Signout Callback Path
        /// </summary>
        public const string AzureADSignoutCallbackPath = "/signout-azureAD";

        /// <summary>
        /// Response type: code
        /// </summary>
        public const string ResponseTypeCode = "code";

        /// <summary>
        /// Defines the back-channel timeout in seconds
        /// </summary>
        public const int BackChannelTimeout = 60;

        /// <summary>
        /// Defines the back-channel buffer size in bytes. Defines the maximum number of bytes to buffer when reading the response.
        /// </summary>
        public const int BackChannelBufferSize = 1024 * 1024 * 10;

        /// <summary>
        /// Gets the key corresponding to Id token
        /// </summary>
        public const string IdTokenKey = "id_token";

        /// <summary>
        /// Gets the key corresponding to Access token
        /// </summary>
        public const string AccessTokenKey = "access_token";

        /// <summary>
        /// Gets the key corresponding to Refresh token
        /// </summary>
        public const string RefreshTokenKey = "refresh_token";

        /// <summary>
        /// Defines the query string key for error
        /// </summary>
        public const string QueryStringErrorName = "error";

        /// <summary>
        /// Defines the query string value for access denied error
        /// </summary>
        public const string QueryStringAccessDeniedError = "Access is denied";

        /// <summary>
        /// Defines error page path
        /// </summary>
        public const string ErrorPagePath = "/Home/Error";

        /// <summary>
        /// Defines the path for phone authentication service audience
        /// </summary>
        public const string PathForPhoneServiceAudience = "/resources";

        /// <summary>
        /// Defines the path for the open identity configuration settings
        /// </summary>
        public const string OpenIdConfigurationPath = "/.well-known/openid-configuration";

        /// <summary>
        /// API endpoints' prefix
        /// </summary>
        public const string APIEndpointsPrefix = "/api/";

        /// <summary>
        /// Cookies authentication scheme
        /// </summary>
        public const string CookiesAuthenticationScheme = "Cookies";

        /// <summary>
        /// Open Id authentication scheme
        /// </summary>
        public const string OpenIdAuthenticationScheme = "OpenId";

        /// <summary>
        /// User token authentications scheme
        /// </summary>
        public const string UserTokenAuthenticationScheme = "UserToken";

        /// <summary>
        /// Service token authentications scheme
        /// </summary>
        public const string ServiceTokenAuthenticationScheme = "ServiceToken";

        /// <summary>
        /// Media token authentication scheme
        /// </summary>
        public const string MediaTokenAuthenticationScheme = "MediaToken";

        /// <summary>
        /// Service to service MSI authentication type
        /// </summary>
        public const string MSIAuthenticationType = "MSIAuth";

        /// <summary>
        /// Service to service MSI authentication type
        /// </summary>
        public const string ClientCredentialsAuthenticationType = "ClientCredentialsAuth";

        /// <summary>
        /// Service object first name
        /// </summary>
        public const string ServiceObjectFirstName = "Service";

        /// <summary>
        /// Service object last name
        /// </summary>
        public const string ServiceObjectLastName = "Object";

        /// <summary>
        /// Application Id claim name
        /// </summary>
        public const string ApplicationIdClaimName = "appid";

        /// <summary>
        /// Azure policy claim name
        /// </summary>
        public const string AzurePolicyClaimName = "azp";

        /// <summary>
        /// Issuer claim name
        /// </summary>
        public const string IssuerClaimName = "iss";

        /// <summary>
        /// Defines the error code for local account password reset
        /// </summary>
        public const string PasswordResetErrorCode = "AADB2C90118";

        /// <summary>
        /// Error code value for AzureAD authentication client secret expiry
        /// </summary>
        public const string AzureADClientSecretExpiryErrorCode = "AADSTS7000222";

        /// <summary>
        /// Error code value for AzureAD authentication client secret expiry
        /// </summary>
        public const string AzureADB2CGenericServerErrorCode = "AADB2C90085";

        /// <summary>
        /// Exception
        /// </summary>
        public const string Exception = "Exception";

        /// <summary>
        /// Defines the error message for options to be selected in application claims
        /// </summary>
        public const string OptionMustBeSelectedInApplicationClaims = "The '{0}' option must be selected in Application Claims.";

        /// <summary>
        /// Defines the constant for Email Addresses
        /// </summary>
        public const string EmailAddresses = "Email Addresses";

        /// <summary>
        /// Client type header key
        /// </summary>
        public const string ClientType = "ClientType";

        /// <summary>
        /// Client type header value for service auth
        /// </summary>
        public const string ClientTypeServer = "Service";

        /// <summary>
        /// The policy
        /// </summary>
        public const string Policy = "policy";

        /// <summary>
        /// The query string
        /// </summary>
        public const string QueryString = "QueryString";

        /// <summary>
        /// The reset password identifier
        /// </summary>
        public const string ResetPasswordIdentifier = "ResetPasswordIdentifier";

        /// <summary>
        /// The sign in endpoint
        /// </summary>
        public const string SignInEndpoint = "/home/defaultsignin";

        /// <summary>
        /// The sign out endpoint.
        /// </summary>
        public const string SignOutEndpoint = "/FederatedSignIn/SignOut";

        /// <summary>
        /// Phone login endpoint
        /// </summary>
        public const string PhoneLoginEndpoint = "{0}/connect/authorize";

        /// <summary>
        /// Phone signout endpoint
        /// </summary>
        public const string PhoneSignoutEndpoint = "{0}/connect/endsession";

        /// <summary>
        /// Phone client creation endpoint
        /// </summary>
        public const string PhoneClientCreationEndpoint = "{0}/api/v1/client";

        /// <summary>
        /// The password reset endpoint
        /// </summary>
        public const string PasswordResetEndpoint = "/FederatedSignIn/ResetPassword";

        /// <summary>
        /// The error query string.
        /// </summary>
        public const string ErrorQueryString = "/?error=";

        /// <summary>
        /// The AzureADB2C password reset policy string
        /// </summary>
        public const string AzureADB2CPasswordResetPolicyString = "idp:AzureADB2CPasswordResetPolicy";

        /// <summary>
        /// The object identifier
        /// </summary>
        public const string ObjectID = "ObjectID";

        /// <summary>
        /// The preferred user name
        /// </summary>
        public const string PreferredUserName = "PreferredUserName";

        /// <summary>
        /// The email
        /// </summary>
        public const string Email = "Email";

        /// <summary>
        /// The alternate email
        /// </summary>
        public const string AlternateEmail = "AlternateEmail";

        /// <summary>
        /// The user name
        /// </summary>
        public const string UserName = "UserName";

        /// <summary>
        /// The name
        /// </summary>
        public const string Name = "Name";

        /// <summary>
        /// prepare fed user
        /// </summary>
        public const string PrepareFedUser = "PrepareFedUser";

        /// <summary>
        /// The identity provider
        /// </summary>
        public const string IdentityProvider = "IdentityProvider";

        /// <summary>
        /// The tenant identifier type
        /// </summary>
        public const string TenantIdType = "TenantIdType";

        /// <summary>
        /// The tenant identifier
        /// </summary>
        public const string TenantId = "TenantId";

        /// <summary>
        /// The PrivatePersonalIdentifier exception message
        /// </summary>
        public const string PrivatePersonalIdentifierException = "PrivatePersonIdentifier cannot be null and it is required element";

        /// <summary>
        /// Phone Auth Claim Mappings
        /// </summary>
        public static readonly Dictionary<string, string> PhoneAuthClaimMappings = new Dictionary<string, string>
        {
            { "Email", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" },
            { "ObjectID", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" }
        };

        /// <summary>
        /// AzureAD Auth Claim Mappings
        /// </summary>
        public static readonly Dictionary<string, string> AzureADClaimMappings = new Dictionary<string, string>
        {
            { "FirstName", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname" },
            { "LastName", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname" },
            { "Email", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn" },
            { "AlternateEmail", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress" },
            { "nameidentifier", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn" },
            { "ObjectID", "http://schemas.microsoft.com/identity/claims/objectidentifier" },
            { "PreferredUserName", "preferred_username" },
            { "TenantIdType", "http://schemas.microsoft.com/identity/claims/tenantid" },
            { "TenantId", "tid" }
        };

        /// <summary>
        /// AzureADB2C Auth Claim Mappings
        /// </summary>
        public static readonly Dictionary<string, string> AzureADB2CClaimMappings = new Dictionary<string, string>
        {
            { "FirstName", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname" },
            { "LastName", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname" },
            { "Email", "emails" },
            { "nameidentifier", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" },
            { "name", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name" },
            { "IdentityProvider", "http://schemas.microsoft.com/identity/claims/identityprovider" },
            { "UserName", "username" },
            { "Name", "name" },
            { "ObjectID", "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier" }
        };
    }
}
