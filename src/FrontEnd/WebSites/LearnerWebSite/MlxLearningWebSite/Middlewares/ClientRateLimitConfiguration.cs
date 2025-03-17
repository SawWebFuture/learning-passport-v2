// ***********************************************************************
// <copyright file="ClientRateLimitConfiguration.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Middlewares
{
    using System;
    using System.Threading.Tasks;
    using AspNetCoreRateLimit;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Options;

    /// <summary>
    /// Middleware for rate limiting.
    /// </summary>
    public class ClientRateLimitConfiguration : RateLimitConfiguration
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClientRateLimitConfiguration"/> class.
        /// </summary>
        /// <param name="httpContextAccessor">Http Context Accessor</param>
        /// <param name="ipOptions">Rate limit options for IP</param>
        /// <param name="clientOptions">Rate limit options for client</param>
        public ClientRateLimitConfiguration(
            IHttpContextAccessor httpContextAccessor,
            IOptions<IpRateLimitOptions> ipOptions,
            IOptions<ClientRateLimitOptions> clientOptions)
                : base(httpContextAccessor, ipOptions, clientOptions)
        {
        }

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
    public class ClientHeaderResolveContributor : IClientResolveContributor
    {
        /// <summary>
        /// Instance of IHttpContextAccessor
        /// </summary>
        private IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientHeaderResolveContributor"/> class.
        /// </summary>
        public ClientHeaderResolveContributor(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        /// <inheritdoc/>
        public string ResolveClient()
        {       
            string clientType = null;

            if (!string.IsNullOrWhiteSpace(httpContextAccessor.HttpContext?.Request.Headers["ClientType"]))
            {
                clientType = httpContextAccessor.HttpContext?.Request.Headers["ClientType"];
            }
            else
            {
                clientType = Commons.Constants.UnknownClientType;
            }

            return clientType;
        }
    }
}