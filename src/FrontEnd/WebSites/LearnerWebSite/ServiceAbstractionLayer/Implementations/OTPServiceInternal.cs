// ***********************************************************************
// <copyright file="OTPServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Net.Http;
    using System.Net.Mime;
    using System.Text;
    using System.Threading.Tasks;

    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Newtonsoft.Json;

    /// <summary>
    /// Class OTPServiceInternal
    /// </summary>
    /// <seealso cref="IOTPServiceInternal" />
    public sealed class OTPServiceInternal : IOTPServiceInternal
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<OTPServiceInternal> logger;

        /// <summary>
        /// Website Configuration
        /// </summary>
        private readonly IConfiguration configuration;

        /// <summary>
        /// HttpClientFactory to make requests to otp service endpoint.
        /// </summary>
        private readonly IHttpClientFactory httpClientFactory;

        /// <summary>
        /// Constructor for OTPServiceInternal
        /// </summary>
        /// <param name="logger">Logger</param>
        /// <param name="configuration">Configuration</param>
        /// <param name="httpClientFactory">HttpClientFactory</param>
        public OTPServiceInternal(ILogger<OTPServiceInternal> logger, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            this.logger = logger;
            this.configuration = configuration;
            this.httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Generate OTP for given payload.
        /// </summary>
        /// <param name="payload">Payload containg user contact for which OTP will be generated</param>
        /// <returns>OTP Generation response</returns>
        public async Task<OTPResponse> GenerateOtpAsync(OTPPayload payload)
        {
            payload.ClientId = ConfigHelper.PhoneAuthClientId;
            string phoneBaseEndpoint = ConfigHelper.PhoneBaseEndpoint;
            string otpToken = await GetEncryptionKeyAsync();
            var jsonContent = JsonConvert.SerializeObject(payload);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, MediaTypeNames.Application.Json);
            HttpClient httpClient = this.httpClientFactory.CreateClient(Constants.SummaryGenerationHttpClient);
            httpClient.DefaultRequestHeaders.Add("Authorization-Token", otpToken);
            HttpResponseMessage httpResponse = await httpClient.PostAsync(phoneBaseEndpoint + "/api/v1/generateotp", httpContent);

            string content = await httpResponse.Content.ReadAsStringAsync();
            OTPResponse response = JsonConvert.DeserializeObject<OTPResponse>(content);
            return response;
        }

        /// <summary>
        /// Validate the OTP submitted by the user.
        /// </summary>
        /// <param name="payload">Payload containing OTP and user contact info.</param>
        /// <returns>OTP Valdation response</returns>
        public async Task<OTPResponse> ValidateOtpAsync(OTPValidate payload)
        {
            payload.ClientId = ConfigHelper.PhoneAuthClientId;
            string phoneBaseEndpoint = ConfigHelper.PhoneBaseEndpoint;
            string otpToken = await GetEncryptionKeyAsync();
            var formContent = new FormUrlEncodedContent(new[]
            {
                    new KeyValuePair<string, string>("ClientId", payload.ClientId),
                    new KeyValuePair<string, string>("OTP", payload.OTP),
                    new KeyValuePair<string, string>("PhoneNumber", payload.PhoneNumber)
            });
            HttpClient httpClient = this.httpClientFactory.CreateClient(Constants.SummaryGenerationHttpClient);
            httpClient.DefaultRequestHeaders.Add("Authorization-Token", otpToken);
            HttpResponseMessage httpResponse = await httpClient.PostAsync(phoneBaseEndpoint + "/api/v1/validateotp", formContent);
            string content = await httpResponse.Content.ReadAsStringAsync();
            OTPResponse response = JsonConvert.DeserializeObject<OTPResponse>(content);
            return response;
        }

        /// <summary>
        /// Gets encrypted token for sending otp request
        /// </summary>
        /// <returns>Encrypted Token</returns>
        private async Task<string> GetEncryptionKeyAsync()
        {
            string phoneBaseEndpoint = ConfigHelper.PhoneBaseEndpoint;
            string validBaseKey = ConfigHelper.ValidBaseKey;
            var httpContent = new StringContent("\"" + validBaseKey + "\"", Encoding.UTF8, "application/json");
            HttpClient httpClient = this.httpClientFactory.CreateClient(Constants.SummaryGenerationHttpClient);
            HttpResponseMessage httpResponse = await httpClient.PostAsync(phoneBaseEndpoint + "/api/v1/token", httpContent);
            string response = await httpResponse.Content.ReadAsStringAsync();
            return response.Replace("\"", string.Empty);
        }
    }
}
