// ***********************************************************************
// <copyright file="ExternalAuthHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.ExternalAuthProviders
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;    
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;    
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Helpers for External authentication
    /// </summary>
    public class ExternalAuthHelper
    {
        /// <summary>
        /// The client handler
        /// </summary>
        private static HttpClientHandler clientHandler;
        
        /// <summary>
        /// The HTTP client
        /// </summary>
        private static HttpClient httpClient;

        /// <summary>
        /// Initializes the <see cref="ExternalAuthHelper"/> class.
        /// </summary>
        static ExternalAuthHelper()
        {
            clientHandler = new HttpClientHandler
            {
                CheckCertificateRevocationList = true
            };
            httpClient = new HttpClient(clientHandler);
        }

        /// <summary>
        /// Refresh token
        /// </summary>
        /// <param name="stream">Input stream</param>
        /// <param name="clientId">Client Id</param>
        /// <param name="clientSecret">Authentication client secret</param>
        /// <param name="tokenEndpoint">Token endpoint</param>
        /// <param name="scope">Authorization Scope</param>
        /// <param name="includeIdToken">Include ID Token</param>
        /// <returns>New token acquired</returns>
        public static async Task<TokenResponse> RefreshTokenGenericAsync(
            Stream stream,
            string clientId,
            string clientSecret,
            string tokenEndpoint,
            string scope,
            bool includeIdToken = false)
        {
            string input = string.Empty;
            using (StreamReader reader = new StreamReader(stream))
            {
                input = await reader.ReadToEndAsync();
            }

            JObject jsonInput;

            try
            {
                jsonInput = JObject.Parse(input);
            }
            catch (Exception)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: "Error while parsing the request body");
            }

            string refreshToken = (string)jsonInput["RefreshToken"];

            var body = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("scope", scope),
                    new KeyValuePair<string, string>("client_id", clientId),
                    new KeyValuePair<string, string>("client_secret", clientSecret),
                    new KeyValuePair<string, string>("refresh_token", refreshToken)
                };

            var response = await httpClient.PostAsync(tokenEndpoint, new FormUrlEncodedContent(body));
            var responseBody = await response.Content.ReadAsStringAsync();
            JObject responseJson = JObject.Parse(responseBody);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                TokenResponse tokenResponse = new TokenResponse
                {
                    RefreshToken = (string)responseJson["refresh_token"],
                    AccessToken = includeIdToken ? (string)responseJson["id_token"] : (string)responseJson["access_token"]
                };

                return tokenResponse;
            }
            else
            {
                // for phone auth, in case the request formed is not proper (e.g client secret is incorrect
                // phone auth doesn't return a descriptive error (invalid_client). For AAD and ADB2C
                // the response contains error_description providing exact openIDConnect error code
                var errorDescription = responseJson.ContainsKey("error_description") ? responseJson.SelectToken("error_description").Value<string>()
                    : $"The identity provider returned a non-success http status code: {response.StatusCode}";

                throw new HttpException(
                    httpStatus: HttpStatusCode.Forbidden,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: errorDescription);
            }
        }
    }
}