// ***********************************************************************
// <copyright file="SwaggerAttributesFilter.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Swagger
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.OpenApi.Models;
    using Swashbuckle.AspNetCore.SwaggerGen;

    /// <summary>
    /// Filter class to search for swagger consumes attribute and insert into swagger docs
    /// </summary>
    /// <seealso cref="IOperationFilter" />
    public class SwaggerAttributesFilter : IOperationFilter
    {
        /// <summary>
        /// Add ContentTypes to produces list
        /// </summary>
        /// <param name="operation">Operation (HTTP methods)</param>
        /// <param name="context">Operation context</param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // If multiple authorize attributes are present, the code requires all of them to succeed in order to allow the request

            // Get authorize attributes on action
            List<AuthorizeAttribute> authorizeAttributes = ((AuthorizeAttribute[])context.MethodInfo.GetCustomAttributes(typeof(AuthorizeAttribute), true)).ToList();

            // Add authorize attributes on controller
            authorizeAttributes.AddRange(((AuthorizeAttribute[])context.MethodInfo.DeclaringType.GetCustomAttributes(typeof(AuthorizeAttribute), true)).ToList());

            if (authorizeAttributes.Count != 0)
            {
                string unauthorizedResponseKey = StatusCodes.Status401Unauthorized.ToString();
                string invalidPermissionsResponseKey = StatusCodes.Status403Forbidden.ToString();

                if (!operation.Responses.Any(r => r.Key.Equals(unauthorizedResponseKey)))
                {
                    operation.Responses.Add(unauthorizedResponseKey, new OpenApiResponse()
                    {
                        Description = SwaggerConstants.UnauthenticatedRequest
                    });
                }

                var allowedRoles = Roles.AllRoles.ToList();
                List<string> rolesInCurrentAttribute = null;
                foreach (var authorizeAttributeInformation in authorizeAttributes)
                {
                    if (string.IsNullOrWhiteSpace(authorizeAttributeInformation.Roles))
                    {
                        continue;
                    }

                    rolesInCurrentAttribute = authorizeAttributeInformation.Roles.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();

                    allowedRoles = allowedRoles.Intersect(rolesInCurrentAttribute).ToList();
                }

                string headerDescription = string.Empty;
                if (allowedRoles.Distinct().ToList().Count.Equals(Roles.AllRoles.Length))
                {
                    headerDescription = string.Format(SwaggerConstants.AuthorizationHeaderDescription, SwaggerConstants.AllUserTypesAllowed, StringComparison.InvariantCultureIgnoreCase);
                }
                else
                {
                    headerDescription = string.Format(SwaggerConstants.AuthorizationHeaderDescription, string.Join(',', allowedRoles), StringComparison.InvariantCultureIgnoreCase);
                    if (!operation.Responses.Any(r => r.Key.Equals(invalidPermissionsResponseKey)))
                    {
                        operation.Responses.Add(invalidPermissionsResponseKey, new OpenApiResponse()
                        {
                            Description = string.Format(SwaggerConstants.RequestPermissionsMissing, string.Join(',', allowedRoles))
                        });
                    }
                }

                operation.Parameters.Add(new OpenApiParameter
                {
                    In = ParameterLocation.Header,
                    Name = Mlx.Commons.Constants.AuthorizationHeader,
                    Description = headerDescription,
                    Required = true
                });
            }
        }
    }
}