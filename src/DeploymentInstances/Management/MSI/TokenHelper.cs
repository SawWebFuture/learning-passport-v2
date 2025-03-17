// ***********************************************************************
// <copyright file="TokenHelper.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.MSI
{
    using System.Threading.Tasks;
    using Management.MSI;
    using Microsoft.Azure.Services.AppAuthentication;

    /// <summary>
    /// Class TokenHelper
    /// </summary>
    public static class TokenHelper
    {
        /// <summary>
        /// Get MSI token
        /// </summary>
        /// <param name="resourceType">Resource type</param>
        /// <returns>MSI token</returns>
        public static async Task<string> GetMSIToken(ResourceType resourceType)
        {
            AzureServiceTokenProvider tokenPovider = new AzureServiceTokenProvider();
            string resourceName = string.Empty;
            if (resourceType.Equals(ResourceType.ManagementEndpoint))
            {
                resourceName = Constants.ManagementEndpoint;
                return await tokenPovider.GetAccessTokenAsync(resourceName);
            }

            //// Add more if-else conditions when new resourceTypes are defined           

            return null;            
        }
    }
}
