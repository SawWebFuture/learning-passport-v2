// ***********************************************************************
// <copyright file="OrganizationValidator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implemenation of ITenantConfig data</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Validators
{
    using System;
    using System.Linq;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Newtonsoft.Json;

    /// <summary>
    /// To validate operation performed on Organization, OrganizationConfig and other organization schema.
    /// </summary>
    public class OrganizationValidator
    {
        /// <summary>
        /// Check can a new organization with given orgData.
        /// </summary>
        /// <param name="context">The MLX container.</param>
        /// <param name="orgData">The organization data.</param>
        /// <returns>true if new organization can be created</returns>
        public static bool CanCreateNewOrganization(MlxContainer context, OrganizationConfig orgData)
        {
            bool result = false;
            if (context != null && orgData != null && orgData.OrganizationCode != null && !string.IsNullOrWhiteSpace(orgData.Idp))
            {
                var tenant = context.OrganizationConfig.Where(
                                                              org => org.OrganizationCode.Equals(
                                                              orgData.OrganizationCode,
                                                              StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault();
                if (tenant == null)
                {
                    result = true;
                }
            }

            return result;
        }
    }
}