// ***********************************************************************
// <copyright file="SecretsHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security.Cryptography.X509Certificates;
    using System.Text;
    using System.Threading.Tasks;

    using global::Azure.Core;
    using global::Azure.Identity;

    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Models;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using Polly;

    using static System.Net.Mime.MediaTypeNames;

    using ResourceType = Microsoft.Learning.Mlx.Models.ResourceType;

    /// <summary>
    /// Class SecretsHelper.
    /// </summary>
    public class SecretsHelper
    {
        /// <summary>
        /// The allowed buffer duration for which cached tokens can be returned.
        /// </summary>
        private static readonly TimeSpan MSITokenRefreshBuffer = TimeSpan.FromMinutes(5);

        /// <summary>
        /// The MSI token cache for different audiences.
        /// </summary>
        private static readonly Dictionary<string, AccessToken> MSITokenCache = new Dictionary<string, AccessToken>();

        /// <summary>
        /// HttpClient for making key-vault requests.
        /// [TODO]:: add retry logic for transient failures from key-vault.
        /// </summary>
        private static readonly HttpClient KeyVaultClient;

        /// <summary>
        /// Number of retry attempts in case of key vault http client request failure.
        /// </summary>
        private static readonly int RetryAttempts = 3;

        /// <summary>
        /// Static initializer block for <see cref="SecretsHelper"/>
        /// </summary>
        static SecretsHelper()
        {
            var httpMessageHandler = new StandardSocketsHttpHandler
            {
                MaxConnectionsPerServer = Constants.KeyVaultClientMaxConnections,
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(Constants.PooledConnectionTimeout),
            };
            httpMessageHandler.SslOptions.CertificateRevocationCheckMode = X509RevocationMode.Online;
            KeyVaultClient = new HttpClient(httpMessageHandler); // lgtm [cs/httpclient-checkcertrevlist-disabled] This is a false positive test case the changes are made according to recommendation https://1es.lgtm.microsoft.com/rules/1000837/ 
        }

        /// <summary>
        /// Populate Secrets from Key Vault
        /// </summary>
        public static void PopulateSecrets(IConfiguration configuration)
        {
            if ((AuthenticationIdentity)ConfigHelper.IdpSelection == AuthenticationIdentity.AzureAD)
            {
                Secrets.SetAzureADAuthClientSecret(configuration.GetSection("AzureAd").GetValue<string>("ClientSecret"));
            }

            if (ConfigHelper.KeyVaultIntegrated)
            {
                // Call KeyVault endpoint to get secrets
                string accessToken = GetResourceAccessToken(ResourceType.KeyVault);
                if (ConfigHelper.DistributedCacheEnabled)
                {
                    Secrets.SetCacheConnectionString(GetSecretFromKeyVault(configuration.GetConnectionString("CacheConnectionString"), accessToken, "CacheConnectionString"));
                }

                Secrets.SetDatabaseConnectionString(GetSecretFromKeyVault(configuration.GetConnectionString("MlxContainer"), accessToken, "MlxContainer"));
                Secrets.SetStorageConnectionString(GetSecretFromKeyVault(configuration["MlxStorageConnectionString"], accessToken, "MlxStorageConnectionString"));

                if (ConfigHelper.IsContentSummarizationEnabled || ConfigHelper.OpenAIChatBotEnabled)
                {
                    Secrets.SetOpenAIAPIKey(GetSecretFromKeyVault(configuration["OpenAI:APIKey"], accessToken, "OpenAIAPIKey"));
                    Secrets.SetCognitiveSearchAdminApiKey(GetSecretFromKeyVault(configuration["CognitiveSearch:AdminApiKey"], accessToken, "CognitiveSearchAdminApiKey"));
                }

                if (ConfigHelper.OfflineCloud)
                {
                    string iotHubConnectionString = configuration["IotHubConnectionString"];
                    if (!string.IsNullOrEmpty(iotHubConnectionString))
                    {
                        Secrets.SetIotHubConnectionString(GetSecretFromKeyVault(iotHubConnectionString, accessToken, "IotHubConnectionString"));
                    }
                }
            }
            else
            {
                Secrets.SetCacheConnectionString(configuration.GetConnectionString("CacheConnectionString"));
                Secrets.SetDatabaseConnectionString(configuration.GetConnectionString("MlxContainer"));
                Secrets.SetStorageConnectionString(configuration["MlxStorageConnectionString"]);
                Secrets.SetIotHubDeviceConnectionString(configuration["IotHubDeviceConnectionString"]);
                Secrets.SetIotHubConnectionString(configuration["IotHubConnectionString"]);
                Secrets.SetOpenAIAPIKey(configuration["OpenAI:APIKey"]);
                Secrets.SetCognitiveSearchAdminApiKey(configuration["CognitiveSearch:AdminApiKey"]);
            }
        }

        /// <summary>
        /// Get resource access token
        /// </summary>
        /// <param name="resourceType">Resource type</param>
        /// <returns>Access token</returns>
        public static string GetResourceAccessToken(ResourceType resourceType)
        {
            string resourceName;

            switch (resourceType)
            {
                case ResourceType.KeyVault:
                    resourceName = Constants.KeyVaultResource;
                    break;
                case ResourceType.ManagementResource:
                    resourceName = Constants.ManagementResourceEndPoint;
                    break;
                default:
                    throw new HttpException(
                        httpStatus: HttpStatusCode.Forbidden,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: $"The resource scope {resourceType} is invalid");
            }

            if (!MSITokenCache.ContainsKey(resourceName)
                || string.IsNullOrWhiteSpace(MSITokenCache[resourceName].Token)
                || MSITokenCache[resourceName].ExpiresOn <= DateTimeOffset.UtcNow.Add(MSITokenRefreshBuffer))
            {
                // Keeping this as commented as we mark local deployment also as development.
                // Below lines of code are used to fetch auth token for the logged in user in visual studio.
                // Along with changing the server to IISExpress in visual studio profile.
                var environment = Environment.GetEnvironmentVariable(Constants.ASPNETCoreEnvironmentKey);
                TokenCredential tokenCredential = environment == Environments.Production ? new ManagedIdentityCredential() : new DefaultAzureCredential(); // CodeQL [SM05137] This is non-production testing code which doesn't get invoked in production.
                MSITokenCache[resourceName] = tokenCredential.GetToken(new TokenRequestContext(new string[] { resourceName }), default);
            }

            return MSITokenCache[resourceName].Token;
        }

        /// <summary>
        /// Gets value of secret from Key Vault
        /// </summary>
        /// <param name="secretUri">The value of SecretUri</param>
        /// <param name="accessToken">The value of AccessToken</param>
        /// <returns>Secret value in key Vault</returns>
        public static async Task<string> GetValueFromKeyVaultAsync(string secretUri, string accessToken)
        {
            KeyVaultClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(Constants.BearerTokenAuthenticationScheme, accessToken);
            var retryPolicy = Policy
                .Handle<HttpRequestException>()
                .WaitAndRetryAsync(RetryAttempts, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));

            var secret = string.Empty;
            await retryPolicy.ExecuteAsync(async () =>
            {
                HttpResponseMessage response = await KeyVaultClient.GetAsync(string.Format(Constants.KeyVaultSecretsEndpoint, secretUri));
                response.EnsureSuccessStatusCode();
                secret = await response.Content.ReadAsStringAsync();
            });

            return secret;
        }

        /// <summary>
        /// Sign a string using keys in Key Vault
        /// </summary>
        /// <param name="valueToSign">String to be signed</param>
        /// <param name="videoCertificateKeyId">The video certificate key identifier.</param>
        /// <returns>Signature of input string</returns>
        public static async Task<string> SignUsingKeyVaultAsync(string valueToSign, string videoCertificateKeyId)
        {
            if (string.IsNullOrWhiteSpace(valueToSign))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "The value to sign cannot be empty");
            }

            PostBodyForGeneratingSignature postBody = new PostBodyForGeneratingSignature
            {
                Alg = Constants.RSA256Algorithm,
                Value = valueToSign
            };

            // setup HTTP body and headers
            string body = JsonConvert.SerializeObject(postBody, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            var content = new StringContent(body, Encoding.ASCII, Application.Json);
            KeyVaultClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", GetResourceAccessToken(ResourceType.KeyVault));

            var response = await KeyVaultClient.PostAsync(string.Format(Constants.KeyVaultSigningEndpoint, videoCertificateKeyId), content);
            var responseContent = JObject.Parse(await response.Content.ReadAsStringAsync());

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpException(
                    httpStatus: response.StatusCode,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: responseContent.SelectToken("error.message").Value<string>());
            }

            return responseContent.SelectToken("value").Value<string>();
        }

        /// <summary>
        /// Get value of a secret from Key Vault -
        /// </summary>
        /// <param name="secretUri">Secret's URI</param>
        /// <param name="accessToken">Access token for Key Vault</param>
        /// <param name="secretName">Name of the key vault secret.</param>
        /// <returns>Value of secret</returns>
        private static string GetSecretFromKeyVault(string secretUri, string accessToken, string secretName = null)
        {
            try
            {
                string apiResponse = GetValueFromKeyVaultAsync(secretUri, accessToken).GetAwaiter().GetResult();
                var jsonObject = JObject.Parse(apiResponse);
                return jsonObject["value"].ToString();
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }
    }
}
