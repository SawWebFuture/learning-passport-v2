// <copyright file="AuthenticationServiceExtensions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Extensions;

using System;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Http;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;

using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
using Microsoft.Learning.Mlx.Commons;
using Microsoft.Learning.Mlx.FrontEnd.Authentication;
using Microsoft.Learning.Mlx.Models;

/// <summary>
/// Extensions for configuration authenticaton identity in Community Training data plane.
/// </summary>
public static class AuthenticationServiceExtensions
{
    /// <summary>
    /// Configure Azure ADB2C authentication.
    /// </summary>
    /// <param name="services">IServiceCollection</param>
    /// <param name="configuration">IConfiguration object.</param>
    public static void ConfigureAzureADB2CAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(ConfigureAuthenticationOptions())
             .AddMicrosoftIdentityWebApp(
             options =>
             {
                 configuration.GetSection("AzureAdb2c").Bind(options);

                 options.Scope.Add(OpenIdConnectScope.OfflineAccess);

                 options.SaveTokens = true;
                 options.ForwardDefaultSelector = IdentityConfiguration.GetForwardDefaultSelector(IdpConstants.OpenIdAuthenticationScheme);

                 options.Events = new OpenIdConnectEvents()
                 {
                     OnRedirectToIdentityProvider = IdentityConfiguration.OnRedirectToIdentityProviderAsync,
                     OnRedirectToIdentityProviderForSignOut = IdentityConfiguration.OnRedirectToIdentityProviderForSignOutAsync,
                     OnRemoteFailure = IdentityConfiguration.OnRemoteFailureAsync,
                     OnTokenValidated = IdentityConfiguration.OnB2cTokenValidatedAsync
                 };
             },
             ConfigureCookieAuthenticationOptions(),
             IdpConstants.OpenIdAuthenticationScheme,
             IdpConstants.CookiesAuthenticationScheme);

        services.AddAuthentication(ConfigureAuthenticationOptions())
            .AddMicrosoftIdentityWebApi(
            options =>
            {
                configuration.GetSection("AzureAdb2c").Bind(options);

                options.TokenValidationParameters.ValidateIssuerSigningKey = true;
                options.TokenValidationParameters.ValidateIssuer = true;
            },
            identityOptions =>
            {
                configuration.GetSection("AzureAdb2c").Bind(identityOptions);
            },
            jwtBearerScheme: IdpConstants.UserTokenAuthenticationScheme,
            subscribeToJwtBearerMiddlewareDiagnosticsEvents: true);
    }

    /// <summary>
    /// Configure Entra ID authentication.
    /// </summary>
    /// <param name="services">IServiceCollection</param>
    /// <param name="configuration">IConfiguration object.</param>
    public static void ConfigureEntraIDAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(ConfigureAuthenticationOptions())
            .AddMicrosoftIdentityWebApp(
            options =>
            {
                configuration.GetSection("AzureAd").Bind(options);

                options.Scope.Add(OpenIdConnectScope.Email);
                options.Scope.Add(OpenIdConnectScope.OfflineAccess);

                options.SaveTokens = true;
                options.ForwardDefaultSelector = IdentityConfiguration.GetForwardDefaultSelector(IdpConstants.OpenIdAuthenticationScheme);

                options.Events = new OpenIdConnectEvents
                {
                    OnRedirectToIdentityProvider = IdentityConfiguration.OnRedirectToIdentityProviderAsync,
                    OnRedirectToIdentityProviderForSignOut = IdentityConfiguration.OnRedirectToIdentityProviderForSignOutAsync,
                    OnRemoteFailure = IdentityConfiguration.OnRemoteFailureAsync,
                    OnTokenValidated = IdentityConfiguration.OnEntraIdTokenValidatedAsync
                };
            },
            ConfigureCookieAuthenticationOptions(),
            IdpConstants.OpenIdAuthenticationScheme,
            IdpConstants.CookiesAuthenticationScheme);

        services.AddAuthentication(ConfigureAuthenticationOptions())
            .AddMicrosoftIdentityWebApi(
            options =>
            {
                configuration.GetSection("AzureAd").Bind(options);

                options.TokenValidationParameters.ValidateIssuerSigningKey = true;
                options.TokenValidationParameters.ValidateIssuer = true;
            },
            identityOptions =>
            {
                configuration.GetSection("AzureAd").Bind(identityOptions);
            },
            jwtBearerScheme: IdpConstants.UserTokenAuthenticationScheme,
            subscribeToJwtBearerMiddlewareDiagnosticsEvents: true);
    }

    /// <summary>
    /// Configure authentication options
    /// </summary>
    /// <returns>Authentication options</returns>
    private static Action<AuthenticationOptions> ConfigureAuthenticationOptions()
    {
        static void authenticationOptions(AuthenticationOptions options)
        {
            options.DefaultAuthenticateScheme = IdpConstants.CookiesAuthenticationScheme;
            options.DefaultChallengeScheme = IdpConstants.OpenIdAuthenticationScheme;
        }

        return authenticationOptions;
    }

    /// <summary>
    /// Configure cookie authentication options
    /// </summary>
    /// <returns>Cookie authentication options</returns>
    private static Action<CookieAuthenticationOptions> ConfigureCookieAuthenticationOptions()
    {
        TimeSpan timeSpan = ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams) ? TimeSpan.FromDays(30)
            : TimeSpan.FromDays(7);

        void cookieAuthenticationOptions(CookieAuthenticationOptions options)
        {
            options.ForwardDefaultSelector = IdentityConfiguration.GetForwardDefaultSelector(IdpConstants.CookiesAuthenticationScheme);
            options.SlidingExpiration = true;
            options.ExpireTimeSpan = timeSpan;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = (ConfigHelper.AllowSiteEmbedding || ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams)) ? SameSiteMode.None : SameSiteMode.Lax;
            options.Cookie.HttpOnly = true;
        }

        return cookieAuthenticationOptions;
    }
}
