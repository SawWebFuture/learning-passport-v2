// ***********************************************************************
// <copyright file="SecretsHelper.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Helpers
{
    using System;
    using System.Configuration;
    using System.Globalization;
    using System.IO;
    using System.Net;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Class SecretsHelper.
    /// </summary>
    public class SecretsHelper
    {
        /// <summary>
        /// Populate Secrets from Key Vault
        /// </summary>
        public static void PopulateSecrets()
        {
            string accessToken = GetResourceAccessToken(Constants.ResourceType.KeyVault);

            // Call KeyVault endpoint to get secrets
            Secrets.SetStorageConnectionString(GetSecretFromKeyVault(ConfigurationManager.AppSettings["StorageConnectionString"], accessToken));
        }

        /// <summary>
        /// Get resource access token
        /// </summary>
        /// <param name="resourceType">Resource type</param>
        /// <returns>Access token</returns>
        public static string GetResourceAccessToken(Constants.ResourceType resourceType)
        {
            return GetMSITokenTuple(resourceType).Item1;
        }

        /// <summary>
        /// Get MSI token tuple
        /// </summary>
        /// <param name="resourceType">Resource type</param>
        /// <returns>Token tuple</returns>
        public static Tuple<string, DateTimeOffset> GetMSITokenTuple(Constants.ResourceType resourceType)
        {
            string resourceName = string.Empty;

            // Keeping Constants.ResourceType as enum to make up for any future resource additions
            if (resourceType.Equals(Constants.ResourceType.KeyVault))
            {
                resourceName = Constants.KeyVaultResource;
            }

            // Generate token for calling KeyVault endpoint
            string endpoint = Environment.GetEnvironmentVariable("MSI_ENDPOINT");
            string secret = Environment.GetEnvironmentVariable("MSI_SECRET");

            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(string.Format(Constants.MSITokenEndpoint, endpoint, resourceName));
            webRequest.Method = "GET";
            webRequest.Headers.Add("Secret", secret);

            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            Stream responseStream = webResponse.GetResponseStream();
            StreamReader responseStreamReader = new StreamReader(responseStream);
            string response = responseStreamReader.ReadToEnd();

            var jsonObject = JObject.Parse(response);
            string token = jsonObject["access_token"].ToString();

            DateTimeOffset tokenExpiry = new DateTimeOffset(DateTime.Parse(jsonObject["expires_on"].ToString(), CultureInfo.InvariantCulture));
            return new Tuple<string, DateTimeOffset>(token, tokenExpiry);
        }

        /// <summary>
        /// Gets value of secret from Key Vault
        /// </summary>
        /// <param name="secretUri">The value of SecretUri</param>
        /// <param name="accessToken">The value of AccessToken</param>
        /// <returns>Secret value in key Vault</returns>
        public static string GetValueFromKeyVault(string secretUri, string accessToken)
        {
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(string.Format(Constants.KeyVaultSecretsEndpoint, secretUri));
            webRequest.Method = "GET";
            webRequest.ContentType = "application/json";
            webRequest.Headers.Add("Authorization", "Bearer " + accessToken);

            HttpWebResponse webResponse = (HttpWebResponse)webRequest.GetResponse();
            Stream responseStream = webResponse.GetResponseStream();
            StreamReader responseStreamReader = new StreamReader(responseStream);
            return responseStreamReader.ReadToEnd();
        }

        /// <summary>
        /// Get value of a secret from Key Vault
        /// </summary>
        /// <param name="secretUri">Secret's URI</param>
        /// <param name="accessToken">Access token for Key Vault</param>
        /// <returns>Value of secret</returns>
        public static string GetSecretFromKeyVault(string secretUri, string accessToken)
        {
            string apiResponse = GetValueFromKeyVault(secretUri, accessToken);
            var jsonObject = JObject.Parse(apiResponse);
            return jsonObject["value"].ToString();
        }
    }
}