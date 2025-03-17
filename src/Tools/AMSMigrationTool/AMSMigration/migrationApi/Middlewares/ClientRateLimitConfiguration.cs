// ***********************************************************************
// <copyright file="ClientRateLimitConfiguration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace migrationApi
{
    using AspNetCoreRateLimit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Options;
    using shared;

    /// <summary>
    /// Middleware for rate limiting.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ClientRateLimitConfiguration"/> class.
    /// </remarks>
    /// <param name="httpContextAccessor">Http Context Accessor</param>
    /// <param name="ipOptions">Rate limit options for IP</param>
    /// <param name="clientOptions">Rate limit options for client</param>
    public class ClientRateLimitConfiguration(
        IHttpContextAccessor httpContextAccessor,
        IOptions<IpRateLimitOptions> ipOptions,
        IOptions<ClientRateLimitOptions> clientOptions) : RateLimitConfiguration(httpContextAccessor, ipOptions, clientOptions)
    {

        /// <inheritdoc/>
        protected override void RegisterResolvers()
        {
            base.RegisterResolvers();

            ClientResolvers.Add(new ClientHeaderResolveContributor(HttpContextAccessor));
        }
    }

    /// <summary>
    /// Resolver for rate limting via header
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ClientHeaderResolveContributor"/> class.
    /// </remarks>
    public class ClientHeaderResolveContributor(IHttpContextAccessor httpContextAccessor) : IClientResolveContributor
    {
        /// <summary>
        /// Instance of IHttpContextAccessor
        /// </summary>
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        /// <inheritdoc/>
        public string? ResolveClient()
        {
            string? clientType;
            if (!string.IsNullOrWhiteSpace(_httpContextAccessor.HttpContext?.Request.Headers["ClientType"]))
            {
                clientType = _httpContextAccessor.HttpContext?.Request.Headers["ClientType"];
            }
            else
            {
                clientType = Constants.RateLimiting.UnknownClientType;
            }

            return clientType;
        }
    }
}