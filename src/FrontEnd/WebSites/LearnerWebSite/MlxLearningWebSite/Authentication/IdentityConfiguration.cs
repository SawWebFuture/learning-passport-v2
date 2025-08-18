// <copyright file="IdentityConfiguration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Authentication;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

using Microsoft.Learning.Mlx.Auth;
using Microsoft.Learning.Mlx.Auth.Extensions;
using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.DAL;
using Microsoft.Learning.Mlx.DataAccess.Entities;
using Microsoft.Learning.Mlx.MCTEventFramework.Interface;
using Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody;
using Microsoft.Learning.Mlx.Models;

using Microsoft.Net.Http.Headers;

using Constants = Commons.Constants;

/// <summary>
/// Identity configuration methods.
/// </summary>
public class IdentityConfiguration
{
    /// <summary>
    /// OnRedirectToIdentityProvider delegate for user signin.
    /// </summary>
    /// <param name="c">RedirectContext object</param>
    /// <returns>Task</returns>
    public static Task OnRedirectToIdentityProviderAsync(RedirectContext c)
    {
        if (!string.IsNullOrWhiteSpace(ConfigHelper.CustomLoginParameters))
        {
            string[] customParameters = ConfigHelper.CustomLoginParameters.Split(';');
            string modifiedCustomParameter;
            foreach (string customParameter in customParameters)
            {
                modifiedCustomParameter = customParameter.Trim();
                if (!string.IsNullOrWhiteSpace(modifiedCustomParameter)
                    && !c.ProtocolMessage.Parameters.ContainsKey(modifiedCustomParameter)
                    && c.HttpContext.Request.Query.ContainsKey(modifiedCustomParameter))
                {
                    c.ProtocolMessage.Parameters.Add(modifiedCustomParameter, c.HttpContext.Request.Query[modifiedCustomParameter].ToString());
                }
            }
        }

        c.ProtocolMessage.ResponseType = OpenIdConnectResponseType.Code;
        c.Properties.Items[IdpConstants.QueryString] = c.Request.QueryString.ToString();

        return Task.CompletedTask;
    }

    /// <summary>
    /// OnRedirectToIdentityProvider delegate for user signout.
    /// </summary>
    /// <param name="c">RedirectContext object</param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    public static Task OnRedirectToIdentityProviderForSignOutAsync(RedirectContext c)
    {
        c.HttpContext.Response.Headers[Constants.CacheControlHeaderString] = Constants.CacheControlHeaderValue;
        return Task.CompletedTask;
    }

    /// <summary>
    /// OnRemoteFailure delegate for user signin.
    /// </summary>
    /// <param name="c">RemoteFailureContext object</param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    public static Task OnRemoteFailureAsync(RemoteFailureContext c)
    {
        var logger = c.HttpContext.RequestServices.GetRequiredService<ILogger<IdentityConfiguration>>();
        logger.LogError(c.Failure, "Remote failure during user sign-in");

        if (c.Failure is OpenIdConnectProtocolException)
        {
            if (c.Failure.Message.Contains(IdpConstants.PasswordResetErrorCode))
            {
                // If the user clicked the reset password link, redirect to the reset password route
                c.Response.Redirect(string.Concat(IdpConstants.PasswordResetEndpoint, c.Properties.Items.TryGetValue(IdpConstants.QueryString, out string queryString) ? queryString : string.Empty));
            }

            // AAD sends specific error code for client secret expiry
            // whereas ADB2C sends generic server error code for the same.
            if (c.Failure.Message.Contains(IdpConstants.AzureADClientSecretExpiryErrorCode)
                || c.Failure.Message.Contains(IdpConstants.AzureADB2CGenericServerErrorCode))
            {
                c.Response.Redirect("/identity/configurationError");
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// OnTokenValidated delegate for B2C signin.
    /// </summary>
    /// <param name="context">TokenValidatedContext object.</param>
    /// <returns>Task.</returns>
    public static async Task OnB2cTokenValidatedAsync(TokenValidatedContext context)
    {
        var fedUser = BuildFederatedUser(context.Principal);

        var dataAccessFactory = context.HttpContext.RequestServices.GetRequiredService<IDataAccessFactory>();

        var userDataObj = dataAccessFactory.GetUserInstance();
        var user = await userDataObj.GetUserBasedOnObjectIDorContactAsync(fedUser.ObjectID, fedUser.Email);
        var globalSettings = await dataAccessFactory.GetGlobalConfigInstance().GetGlobalSettingsAsync();

        // check is allowlisting is enabled in the instance
        // and log if the conditions are met.
        if (globalSettings.Whitelist && user is null)
        {
            LogRestrictedUserAccess(context.HttpContext);
            return;
        }

        // ensure that the user is added to the database
        userDataObj.AddUpdateUser(
            email: fedUser.Email,
            firstName: fedUser.FirstName,
            lastName: fedUser.LastName,
            objectID: fedUser.ObjectID,
            profileImage: fedUser.ProfileImage,
            updateIfExists: false,
            objectType: ObjectType.User);

        GenerateLoginEvent(context.HttpContext, user?.FirstName, user?.LastName, user?.UserID, fedUser.Email);

        return;
    }

    /// <summary>
    /// OnTokenValidated delegate for Entra ID signin.
    /// </summary>
    /// <param name="context">TokenValidatedContext object.</param>
    /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
    public static async Task OnEntraIdTokenValidatedAsync(TokenValidatedContext context)
    {
        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        ValidateTenantId(configuration, context.SecurityToken.Claims);

        var fedUser = BuildFederatedUser(context.Principal);

        var dataAccessFactory = context.HttpContext.RequestServices.GetRequiredService<IDataAccessFactory>();

        var userDataObj = dataAccessFactory.GetUserInstance();
        var user = await userDataObj.GetUserBasedOnObjectIDorContactAsync(fedUser.ObjectID, fedUser.Email);
        var globalSettings = await dataAccessFactory.GetGlobalConfigInstance().GetGlobalSettingsAsync();

        if (globalSettings.Whitelist && user is null)
        {
            LogRestrictedUserAccess(context.HttpContext);
            return;
        }

        // for multi-tenant teams configuration, ensure tenant to organization mapping is created before creating valid authentication ticket.
        if (IsMultiTenantTeamsConfiguration() && fedUser.TenantId is not null)
        {
            var organization = await CreateTenantOrganizationAsync(context.HttpContext, user, fedUser.TenantId);

            // ensure that the user is added to the database
            userDataObj.AddUpdateUser(
                email: fedUser.Email,
                firstName: fedUser.FirstName,
                lastName: fedUser.LastName,
                objectID: fedUser.ObjectID,
                profileImage: fedUser.ProfileImage,
                updateIfExists: false,
                objectType: ObjectType.User);

            user = await userDataObj.GetUserBasedOnObjectIDorContactAsync(fedUser.ObjectID, fedUser.Email);

            // add/update the user's org if it is different.
            if (user.OrganizationID != organization.OrganizationID)
            {
                await UpdateUserOrganizationAsync(context.HttpContext, user.UserID, user.EmailAddress, organization.OrganizationID, user.CustomProfileFields);
            }
        }
        else
        {
            // ensure that the user is added to the database
            userDataObj.AddUpdateUser(
                email: fedUser.Email,
                firstName: fedUser.FirstName,
                lastName: fedUser.LastName,
                objectID: fedUser.ObjectID,
                profileImage: fedUser.ProfileImage,
                updateIfExists: false,
                objectType: ObjectType.User);
        }

        GenerateLoginEvent(context.HttpContext, user?.FirstName, user?.LastName, user?.UserID, fedUser.Email);

        return;
    }

    /// <summary>
    /// Configure the Web application to forward the authentication to appropriate scheme based on the request
    /// </summary>
    /// <returns>Authentication scheme to forward to</returns>
    public static Func<HttpContext, string> GetForwardDefaultSelector(string defaultAuthenticationType)
    {
        Func<HttpContext, string> forwardSelector = default;

        if (ConfigHelper.ServiceAuthEnabled)
        {
            forwardSelector = context =>
            {
                /*
                 * This would be called while a Challenge/Authenticate is called.
                 * [Authenticate] If bearer token call, validate the request using the token authentication logic. Otherwise, validate using default authentication type.
                 * [Challenge] If bearer token call, return 401. Otherwise, return a 302 to login screen.
                */
                if (IsBearerTokenCall(context))
                {
                    if (context.Request.Headers.TryGetValue(IdpConstants.ClientType, out var value)
                        && value.ToString().Equals(IdpConstants.ClientTypeServer, StringComparison.InvariantCultureIgnoreCase))
                    {
                        return IdpConstants.ServiceTokenAuthenticationScheme;
                    }

                    return IdpConstants.UserTokenAuthenticationScheme;
                }

                return defaultAuthenticationType;
            };
        }
        else
        {
            forwardSelector = context =>
            {
                /*
                 * This would be called while a Authenticate is called. If the endpoint is an API endpoint, and also the header
                 * contains Authorization key, then validate the request using the token. Otherwise, validate using request cookies.
                */
                if (IsBearerTokenCall(context))
                {
                    return IdpConstants.UserTokenAuthenticationScheme;
                }

                return defaultAuthenticationType;
            };
        }

        return forwardSelector;
    }

    /// <summary>
    /// Constructs a <see cref="FederatedUser"/> instance from the specified <see cref="ClaimsPrincipal"/>.
    /// </summary>
    /// <remarks>The method extracts user identity details such as Object ID and contact information from the
    /// provided <see cref="ClaimsPrincipal"/>. If the identity type is Azure AD, the Tenant ID is also
    /// extracted.</remarks>
    /// <param name="userClaimsPrincipal">The claims principal containing user identity information.</param>
    /// <returns>A <see cref="FederatedUser"/> object populated with identity and contact details from the claims principal.</returns>
    /// <exception cref="IdentityConfigurationException">Thrown if the contact identifier cannot be retrieved from the claims principal.</exception>
    public static FederatedUser BuildFederatedUser(ClaimsPrincipal userClaimsPrincipal)
    {
        var identityType = (AuthenticationIdentity)ConfigHelper.IdpSelection;
        var federatedUser = new FederatedUser
        {
            FirstName = string.Empty,
            LastName = string.Empty,
            ProfileImage = string.Empty,
            ObjectID = userClaimsPrincipal.GetObjectId(),
        };

        var userContact = userClaimsPrincipal.GetUserContact(identityType);
        if (string.IsNullOrWhiteSpace(userContact))
        {
            throw new IdentityConfigurationException(ErrorResource.ContactIdentifierException, IdpConstants.PrepareFedUser, IdpConstants.Email, ErrorResourceCode.ErrorInvalidContactIdentifier);
        }

        if (identityType == AuthenticationIdentity.AzureAD)
        {
            federatedUser.TenantId = userClaimsPrincipal.GetTenantId();
        }

        federatedUser.Email = userContact;
        return federatedUser;
    }

    /// <summary>
    /// Checks whether the platform configuration is set to multi-tenant Microsoft Teams.
    /// </summary>
    /// <returns>Value indicating whether the platform is configured for Microsoft Teams multi-tenant login.</returns>
    private static bool IsMultiTenantTeamsConfiguration()
    {
        return ConfigHelper.DeploymentType == DeploymentType.MicrosoftTeams && ConfigHelper.IsMultiOrgDeployment;
    }

    /// <summary>
    /// Validates the tenantId of the current context user against the configured
    /// tenantIds.
    /// </summary>
    /// <param name="configuration">IConfiguration object.</param>
    /// <param name="securityTokenClaims">Security token claims from the TokenValidatedContext.</param>
    /// <exception cref="UnauthorizedAccessException">When tenantId is not a valid guid.</exception>
    /// <exception cref="UnauthorizedAccessException">When tenantId is not authorized.</exception>
    /// <exception cref="ArgumentException">When no tenantIds are specified in configuration.</exception>
    private static void ValidateTenantId(
        IConfiguration configuration,
        IEnumerable<Claim> securityTokenClaims)
    {
        var allowedTenantIds = configuration.GetSection("AzureAd")
            .GetValue<string>("AllowedTenantIds")?.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .ToList() ??
                [];

        // In case of multiple entries in 'AzureADExternalAuthTenantIds' we can validate the tenant here.
        if (allowedTenantIds.Count > 0)
        {
            string tenantId = securityTokenClaims.FirstOrDefault(x => x.Type == "tid")?.Value;
            if (string.IsNullOrWhiteSpace(tenantId))
            {
                // This case should never happen.
                throw new UnauthorizedAccessException("Unable to get tenantId from token.");
            }

            // Check if the issuer in the bearer token is one of the authorized tenant.
            if (!allowedTenantIds.Contains(tenantId))
            {
                throw new UnauthorizedAccessException("This tenant is not authorized");
            }
        }
        else
        {
            throw new ArgumentException("Please configure atleast one tenantId.");
        }
    }

    /// <summary>
    /// Creates tenant to organization mapping for multi-tenant teams deployments.
    /// </summary>
    /// <param name="context">HttpContext object.</param>
    /// <param name="user">Current user.</param>
    /// <param name="tenantId">Current user's tenant identifier.</param>
    /// <returns>Task. The result of the task contains the organization data entity.</returns>
    private static Task<Organization> CreateTenantOrganizationAsync(
        HttpContext context,
        MLXUser user,
        string tenantId)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<IdentityConfiguration>>();
        var dataAccessFactory = context.RequestServices.GetRequiredService<IDataAccessFactory>();

        var organizationDataObj = dataAccessFactory.GetOrganizationInstance();
        var organization = organizationDataObj.GetOrganizationByTenantId(tenantId);

        // Migration : If the user already exist, and the org is not present, we will create a new org and add the user to the org
        if (organization is null && user is not null)
        {
            if (ConfigHelper.VerboseAuthenticationLoggingEnabled)
            {
                logger.LogInformation("Mapping user's tenant to organization");
            }

            int orgId = organizationDataObj.AddOrgTenantMapping(user.UserID, tenantId);
            organization = organizationDataObj.GetOrganizationById(orgId);
        }

        if (organization is null)
        {
            // this will redirect the user to /MicrsoftIdentity/Account/Error as the authentication middleware
            // will detect non-successful authenticationContext
            // returning void from here merely redirects the user directly back to homepage
            // thus creating confusion that the app is not behaving the way it is intended.
            // this will also log the exception which helps in diagnosis
            throw new UnauthorizedAccessException("The tenant to organization mapping does not exist");
        }

        return Task.FromResult(organization);
    }

    /// <summary>
    /// Updates the organization of the user and triggers addition to smart groups.
    /// </summary>
    /// <param name="context">HttpContext object.</param>
    /// <param name="userId">Current context user identifier.</param>
    /// <param name="userContact">Current context user contact.</param>
    /// <param name="organizationId">Current context user's tenant mapped organization identifier.</param>
    /// <param name="customProfileFields">Current context user's custom profile fields.</param>
    /// <returns>Task.</returns>
    private static Task UpdateUserOrganizationAsync(
        HttpContext context,
        int userId,
        string userContact,
        int organizationId,
        string customProfileFields)
    {
        var dataAccessFactory = context.RequestServices.GetRequiredService<IDataAccessFactory>();

        // [note]: this is exact copy of logic from userService.UpdateUserOrganizationAsync method
        // since current project structuring is causing circular dependency when adding reference to SAL
        // in MlxAuthentication, hence adding duplication here.
        // [todo]: refactor MlxAuthentication and SAL to have one way dependency.
        var userDataObj = dataAccessFactory.GetUserInstance();
        userDataObj.UpdateUserOrganization(userId, organizationId, userContact);

        var groupDataObj = dataAccessFactory.GetGroupInstance();
        var ruleBasedGroupsInOrg = groupDataObj.GetAllRuleBasedGroups(organizationId);
        var eligibleSmartGroups = userDataObj.FilterSmartGroupsForUser(ruleBasedGroupsInOrg, customProfileFields);

        if (eligibleSmartGroups.Count > 0)
        {
            string groupIds = string.Join<int>(',', eligibleSmartGroups);
            groupDataObj.ImportUserIntoGroups(-1, groupIds, userId);
        }

        return Task.CompletedTask;
    }

    private static void LogRestrictedUserAccess(HttpContext context)
    {
        if (ConfigHelper.VerboseAuthenticationLoggingEnabled)
        {
            var logger = context.RequestServices.GetRequiredService<ILogger<IdentityConfiguration>>();
            logger.LogInformation("User access restricted. The user does not have access to the learning portal.");
        }
    }

    private static void GenerateLoginEvent(
        HttpContext context,
        string firstName,
        string lastName,
        int? userId,
        string userContact)
    {
        if (ConfigHelper.SendLoginEvent)
        {
            var eventProcessorClient = context.RequestServices.GetRequiredService<IEventProcessorClient>();
            eventProcessorClient.SendLoginEvent(new LoginEvent(firstName, lastName, userId, userContact, DateTime.UtcNow));
        }
    }

    private static bool IsBearerTokenCall(HttpContext context)
    {
        return context.Request.Path.Value.StartsWith(IdpConstants.APIEndpointsPrefix, StringComparison.InvariantCultureIgnoreCase)
            && context.Request.Headers.ContainsKey(HeaderNames.Authorization);
    }
}
