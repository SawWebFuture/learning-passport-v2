// ***********************************************************************
// <copyright file="CSRFAuthorizeFilter.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth
{
    using System;
    using Microsoft.AspNetCore.Mvc.Filters;
    using Microsoft.AspNetCore.Mvc.ViewFeatures;
    using Microsoft.Learning.Mlx.Commons;

    /// <summary>
    /// Class CSRF Authorize Filter
    /// </summary>
    public class CSRFAuthorizeFilter : IFilterProvider
    {
        /// <summary>
        /// Gets order field from IFilterProvider, Providers are executed in an ordering determined by an ascending sort of the Order property. Currently it is not being used. 
        /// </summary>
        public int Order => 999;

        /// <summary>
        /// This Antiforgery Policy, specify that check for CSRF token or not.
        /// </summary>
        private IAntiforgeryPolicy skipAntiforgeryPolicy { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CSRFAuthorizeFilter" /> class.
        /// </summary>
        /// <param name="skipAntiforgeryPolicy">This Antiforgery Policy, specify that check for CSRF token or not.</param>
        public CSRFAuthorizeFilter(IAntiforgeryPolicy skipAntiforgeryPolicy)
        {
            this.skipAntiforgeryPolicy = skipAntiforgeryPolicy;
        }

        /// <summary>
        /// Default implements the method OnProvidersExecuting.
        /// </summary>
        public void OnProvidersExecuted(FilterProviderContext context)
        {
        }

        /// <summary>
        /// Implements the method OnProvidersExecuting, skip CSRF token if using token based authentication.
        /// </summary>
        /// <param name="filterContext">AuthorizationContext object</param>
        public void OnProvidersExecuting(FilterProviderContext filterContext)
        {
            if (filterContext == null)
            {
                throw new ArgumentNullException(nameof(filterContext));
            }

            if (filterContext.ActionContext.ActionDescriptor.FilterDescriptors != null)
            {
                var headers = filterContext.ActionContext.HttpContext.Request.Headers;
                if (headers != null && headers.ContainsKey(Constants.AuthorizationHeader))
                {
                    var filterDescriptor = new FilterDescriptor(skipAntiforgeryPolicy, FilterScope.Last);
                    var filterItem = new FilterItem(filterDescriptor, skipAntiforgeryPolicy);
                    filterContext.Results.Add(filterItem);
                }
            }
        }
    }
}
