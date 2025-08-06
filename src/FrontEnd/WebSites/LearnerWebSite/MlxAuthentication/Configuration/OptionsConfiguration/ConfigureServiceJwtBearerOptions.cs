// <copyright file="ConfigureServiceJwtBearerOptions.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System;

using Microsoft.AspNetCore.Authentication.JwtBearer;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

using Microsoft.IdentityModel.Tokens;

using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders;
using Microsoft.Learning.Mlx.Auth.ExternalAuthProviders.ServiceAuthentication;

namespace Microsoft.Learning.Mlx.Auth.Configuration.OptionsConfiguration;

/// <summary>
/// Class for configuring <see cref="JwtBearerOptions"/> for service authentication scheme.
/// </summary>
public class ConfigureServiceJwtBearerOptions : IConfigureNamedOptions<JwtBearerOptions>
{
    private static readonly string AzureADMetadataAddress = "https://login.microsoftonline.com/{0}/v2.0/.well-known/openid-configuration";

    private readonly IConfiguration configuration;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureServiceJwtBearerOptions"/> class.
    /// </summary>
    /// <param name="configuration">IConfiguration injected in ctor.</param>
    public ConfigureServiceJwtBearerOptions(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        this.configuration = configuration;
    }

    /// <inheritdoc />
    public void Configure(string name, JwtBearerOptions options)
    {
        if (!name.Equals(IdpConstants.ServiceTokenAuthenticationScheme))
        {
            return;
        }

        this.Configure(options);
    }

    /// <inheritdoc />
    public void Configure(JwtBearerOptions options)
    {
        options.MetadataAddress = string.Format(AzureADMetadataAddress, this.configuration.GetValue<string>("ServiceAuthTenantName"));
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ValidateAudience = true,
            ValidAudience = this.configuration.GetValue<string>("ServiceAuthAudience"),
            ValidateIssuer = true,
            ValidIssuer = string.Format(this.configuration.GetValue<string>("ServiceAuthIssuer"), this.configuration.GetValue<string>("ServiceAuthTenantId")),
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            AuthenticationType = IdpConstants.ServiceTokenAuthenticationScheme
        };

        var serviceAuthHelper = new ServiceAuthHelper(this.configuration);

        options.TokenHandlers.Clear();
        options.TokenHandlers.Add(new MSITokenValidator(serviceAuthHelper));
        options.TokenHandlers.Add(new ClientCredentialsTokenValidator(serviceAuthHelper, this.configuration));
    }
}
