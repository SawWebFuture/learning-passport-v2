// ***********************************************************************
// <copyright file="ServiceAuthHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.ExternalAuthProviders.ServiceAuthentication
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Extensions.Configuration;

    /// <summary>
    /// Class Service <!--Auth--> Helper
    /// </summary>
    public class ServiceAuthHelper
    {
        /// <summary>
        /// Gets or sets the set of Service Object Ids
        /// </summary>
        private readonly HashSet<string> serviceObjectIds = new HashSet<string>();

        /// <summary>
        /// Gets or sets the set of Service Application Ids
        /// </summary>
        private readonly HashSet<string> serviceApplicationIds = new HashSet<string>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceAuthHelper"/> class.
        /// Initializes static members of the <see cref="ServiceAuthHelper"/> class.
        /// </summary>
        public ServiceAuthHelper(IConfiguration configuration)
        {
            // Currently fetching values from Application Settings, this can be customized later to use Database, UI experience etc. 
            // and also integrate any serviceId specific roles.  

            // Fetch valid MSI object Ids
            string objectIds = configuration["ServiceObjectIds"];
            if (!string.IsNullOrWhiteSpace(objectIds))
            {
                string[] serviceObjects = objectIds.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (var serviceObjectId in serviceObjects)
                {
                    serviceObjectIds.Add(serviceObjectId);
                }
            }

            // Fetch valid application Ids for client credentials flow 
            string applicationIds = configuration["ServiceApplicationIds"];
            if (!string.IsNullOrWhiteSpace(applicationIds))
            {
                string[] serviceApplications = applicationIds.Split(';', StringSplitOptions.RemoveEmptyEntries);
                foreach (var serviceApplication in serviceApplications)
                {
                    serviceApplicationIds.Add(serviceApplication);
                }
            }
        }

        /// <summary>
        /// Checks if the service object Id is valid
        /// </summary>
        /// <param name="serviceObjectId">Service Object Id</param>
        /// <returns>Boolean value defining whether the service object Id is valid</returns>
        public bool IsValidServiceObjectId(string serviceObjectId)
        {
            if (string.IsNullOrWhiteSpace(serviceObjectId))
            {
                return false;
            }

            return serviceObjectIds.Contains(serviceObjectId);
        }

        /// <summary>
        /// Checks if the application Id is valid
        /// </summary>
        /// <param name="applicationId">Application Id</param>
        /// <returns>Boolean value defining whether the Application Id is valid</returns>
        public bool IsValidServiceAppId(string applicationId)
        {
            if (string.IsNullOrWhiteSpace(applicationId))
            {
                return false;
            }

            return serviceApplicationIds.Contains(applicationId);
        }
    }
}
