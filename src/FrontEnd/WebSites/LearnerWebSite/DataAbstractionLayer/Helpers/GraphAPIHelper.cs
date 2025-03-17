// ***********************************************************************
// <copyright file="GraphAPIHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IdentityModel.Tokens.Jwt;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json.Linq;
    using Serilog.Core;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// GraphAPIHelper Class
    /// </summary>
    /// <seealso cref="System.IDisposable" />
    public sealed class GraphAPIHelper : IDisposable
    {
        /// <summary>
        /// External user identifier 
        /// </summary>
        private const string ExternalUserIdentifier = "#EXT#@";

        /// <summary>
        /// Class instance
        /// </summary>
        private static Lazy<GraphAPIHelper> instance =
            new Lazy<GraphAPIHelper>(() => new GraphAPIHelper());

        /// <summary>
        /// The Http client
        /// </summary>
        private readonly HttpClient httpClient;

        /// <summary>
        /// The tenant
        /// </summary>
        private readonly string tenant = string.Empty;

        /// <summary>
        /// The client identifier
        /// </summary>
        private readonly string clientId = string.Empty;

        /// <summary>
        /// The client secret
        /// </summary>
        private readonly string clientSecret = string.Empty;

        /// <summary>
        /// Dictionary to store map of TenantId and AccessToken
        /// </summary>
        private readonly ConcurrentDictionary<string, string> tenantIdAccessTokenMap = new ConcurrentDictionary<string, string>();

        /// <summary>
        /// Prevents a default instance of the <see cref="GraphAPIHelper"/> class from being created.
        /// </summary>
        private GraphAPIHelper()
        {
            HttpClientHandler clientHandler = new HttpClientHandler();
            clientHandler.CheckCertificateRevocationList = true;
            this.httpClient = new HttpClient(clientHandler);
            this.tenant = ConfigHelper.AzureADTenant;
            this.clientId = ConfigHelper.AzureADClientId;
            this.clientSecret = Secrets.GetAzureADAuthClientSecret();
        }

        /// <summary>
        /// Gets the class instance.
        /// </summary>
        /// <returns>Instance of GraphAPIHelper</returns>
        public static GraphAPIHelper GetInstance()
        {
            return instance.Value;
        }

        /// <summary>
        /// Releases unmanaged and - optionally - managed resources.
        /// </summary>
        public void Dispose()
        {
            if (this.httpClient != null)
            {
                this.httpClient.Dispose();
            }
        }

        /// <summary>
        /// Populates the access token in header asynchronous.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <param name="forceGenerateNewToken">if set to <c>true</c> [force generate new token].</param>
        public async Task PopulateAccessTokenInHeaderAsync(ILogger logger, string tenantId = null, bool forceGenerateNewToken = false)
        {
            this.httpClient.DefaultRequestHeaders.Authorization = null;
            try
            {
                string accessToken;
                tenantId = string.IsNullOrWhiteSpace(tenantId) ? this.tenant : tenantId;
                if (!forceGenerateNewToken && tenantIdAccessTokenMap.ContainsKey(tenantId))
                {
                    bool accessTokenPresent = tenantIdAccessTokenMap.TryGetValue(tenantId, out accessToken);
                    var jwtToken = accessTokenPresent ? new JwtSecurityToken(accessToken) : null;
                    bool isValidToken = (jwtToken != null) && (jwtToken.ValidFrom < DateTime.UtcNow) && (jwtToken.ValidTo > DateTime.UtcNow);
                    if (!isValidToken)
                    {
                        accessToken = await GetAccessTokenAsync(logger, tenantId);
                        tenantIdAccessTokenMap.AddOrUpdate(tenantId, accessToken, (key, value) => accessToken);
                    }
                }
                else
                {
                    accessToken = await GetAccessTokenAsync(logger, tenantId);
                    tenantIdAccessTokenMap.AddOrUpdate(tenantId, accessToken, (key, value) => accessToken);
                }

                this.httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }
            catch (Exception e)
            {
                this.httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", string.Empty);
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.GraphAPI));
            }
        }

        /// <summary>
        /// Gets the AD groups owned by user.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="userObjectId">The user object identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>User Owned AD Groups Response Model</returns>
        public async Task<UserOwnedADGroupsResponseModel> GetADGroupsOwnedByUserAsync(ILogger logger, string userObjectId, string tenantId)
        {
            List<MappingGroupInfo> groups = new List<MappingGroupInfo>();

            string uri = string.Format(Commons.Constants.GetOwnedObjectsGraphAPI, userObjectId);

            while (!string.IsNullOrEmpty(uri))
            {
                var response = await this.CallGraphApiAsync(logger, uri, tenantId);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return new UserOwnedADGroupsResponseModel()
                    {
                        Status = Status.NotFound
                    };
                }
                else if (!response.IsSuccessStatusCode)
                {
                    logger.LogInformation(LoggerHelper.PrepareLogMessage(response.StatusCode, "Graph API call to get AD groups owned by a user failed with error : " + response.ReasonPhrase));
                    return new UserOwnedADGroupsResponseModel()
                    {
                        Status = Status.Error
                    };
                }

                var responseString = await response.Content.ReadAsStringAsync();

                JObject responseData = JObject.Parse(responseString);

                // Fitler the teams groups out of the response and add to the list of groups
                groups.AddRange(((JArray)responseData["value"]).Where(x =>
                                        ((string)x["@odata.type"]).Equals("#microsoft.graph.group")
                                        && x["resourceProvisioningOptions"] != null
                                        && ((JArray)x["resourceProvisioningOptions"]).ToObject<List<string>>().Contains("Team"))
                                        .Select(x => new MappingGroupInfo
                                        {
                                            GroupName = (string)x["displayName"],
                                            GroupDescription = (string)x["description"],
                                            ObjectId = (string)x["id"],
                                            TenantId = tenantId
                                        }));

                uri = responseData["@odata.nextLink"] == null ? null : (string)responseData["@odata.nextLink"];
            }

            return new UserOwnedADGroupsResponseModel()
            {
                Status = Status.Success,
                Groups = groups
            };
        }

        /// <summary>
        /// Gets the AD group members.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="groupObjectId">The group object identifier.</param>
        /// <param name="tenantId">The tenant Id of the group.</param>
        /// <returns>AD Group Members Response Model</returns>
        public async Task<ADGroupMembersResponseModel> GetADGroupMembersAsync(ILogger logger, string groupObjectId, string tenantId)
        {
            List<CsvUserData> users = new List<CsvUserData>();

            string uri = string.Format(Commons.Constants.GetGroupMembersGraphAPI, groupObjectId);

            while (!string.IsNullOrEmpty(uri))
            {
                var response = await this.CallGraphApiAsync(logger, uri, tenantId);

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return new ADGroupMembersResponseModel()
                    {
                        Status = Status.NotFound
                    };
                }
                else if (!response.IsSuccessStatusCode)
                {
                    logger.LogInformation(LoggerHelper.PrepareLogMessage(response.StatusCode, "Graph API call to get AD group members failed with error : " + response.ReasonPhrase));
                    return new ADGroupMembersResponseModel()
                    {
                        Status = Status.Error
                    };
                }

                var responseString = await response.Content.ReadAsStringAsync();

                JObject responseData = JObject.Parse(responseString);

                // Fitler the users out of the group members response and add to the list of users
                users.AddRange(((JArray)responseData["value"]).Where(x =>
                                        ((string)x["@odata.type"]).Equals("#microsoft.graph.user"))
                                        .Select(x => new CsvUserData
                                        {
                                            FirstName = (string)x["givenName"],
                                            LastName = (string)x["surname"],
                                            Contact = GetUserIdentifierForTeams(x)
                                        }));

                uri = responseData["@odata.nextLink"] == null ? null : (string)responseData["@odata.nextLink"];
            }

            return new ADGroupMembersResponseModel()
            {
                Status = Status.Success,
                Users = users
            };
        }

        /// <summary>
        /// Calls the graph API.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="uri">The URI.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Response message</returns>
        private async Task<HttpResponseMessage> CallGraphApiAsync(ILogger logger, string uri, string tenantId)
        {
            var response = await this.httpClient.GetAsync(uri);

            // Retry once again by getting new access token in case of unauthorized response code
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await this.PopulateAccessTokenInHeaderAsync(logger, tenantId, true);
                response = await this.httpClient.GetAsync(uri);
            }

            // Handle trottling
            while (response.StatusCode == (HttpStatusCode)Commons.Constants.HttpThrottlingStatusCode)
            {
                int retryAfterSeconds = int.Parse(response.Headers.GetValues("Retry-After").FirstOrDefault()) + 1;

                await Task.Delay(retryAfterSeconds * 1000);

                response = await this.httpClient.GetAsync(uri);

                // Retry once again by getting new access token in case of unauthorized response code
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    await this.PopulateAccessTokenInHeaderAsync(logger, tenantId, true);
                    response = await this.httpClient.GetAsync(uri);
                }
            }

            return response;
        }

        /// <summary>
        /// Get user identifier for Teams
        /// </summary>
        /// <param name="user">User object</param>
        /// <returns>User identifier</returns>
        private string GetUserIdentifierForTeams(JToken user)
        {
            string email = (string)user["mail"];
            string upn = (string)user["userPrincipalName"];

            if (string.IsNullOrWhiteSpace(upn))
            {
                return email;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return upn;
            }

            if (upn.Contains(ExternalUserIdentifier))
            {
                return email;
            }

            return upn;
        }

        /// <summary>
        /// Gets the access token asynchronous.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Access token for a token</returns>
        private async Task<string> GetAccessTokenAsync(ILogger logger, string tenantId)
        {
            try
            {
                var requestParams = new Dictionary<string, string>
                {
                    { "client_id", this.clientId },
                    { "resource", Commons.Constants.GraphUri },
                    { "client_secret", this.clientSecret },
                    { "grant_type", "client_credentials" }
                };

                var content = new FormUrlEncodedContent(requestParams);
                string uri = string.Format(Commons.Constants.AccessTokenRequestUri, tenantId);
                var tokenResponse = await this.httpClient.PostAsync(uri, content);
                tokenResponse.EnsureSuccessStatusCode();

                var tokenResponseString = await tokenResponse.Content.ReadAsStringAsync();
                return (string)JObject.Parse(tokenResponseString)["access_token"];
            }
            catch (Exception e)
            {
                logger.LogError(e, LoggerHelper.PrepareLogMessage(e, null, ScenarioTags.GraphAPI));
                return string.Empty;
            }
        }
    }
}