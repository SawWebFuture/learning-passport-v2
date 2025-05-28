// <copyright file="AuthHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper.Alert
{
    using System.Threading.Tasks;
    using Azure.Core;
    using Azure.Identity;

    /// <summary>
    /// AuthHelper contains MSI authentication helper function.
    /// </summary>
    public class AuthHelper
    {
        /// <summary>
        /// Create JWT token for https://management.azure.com/.
        /// </summary>
        /// <returns>Returns jwt token in string.</returns>
        public static async Task<string> GetManagementAzureTokenAsync()
        {
            var credential = new ManagedIdentityCredential(); // Change it to DefaultAzureCredential() when testing locally as the ManagedIdentityCredential will not work outside of Azure environment.
            TokenRequestContext tokenRequestContext = new TokenRequestContext(new[] { Constants.AzureManagementEndpoint });
            AccessToken accessToken = await credential.GetTokenAsync(tokenRequestContext);

            return accessToken.Token;
        }
    }
}
