// ***********************************************************************
// <copyright file="StandardisedTokenHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Security.Cryptography;
    using System.Text;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.IdentityModel.Tokens;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Cache;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.MCTMediaServices;
    using Microsoft.Learning.Mlx.SAL.Helpers.Entities;

    /// <summary>
    /// Class for getting a Standard Token
    /// </summary>
    public class StandardisedTokenHelper
    {
        /// <summary>
        /// Get Seconds passed
        /// </summary>
        /// <param name="dateTime">DateTime to retrieve seconds passed</param>
        /// <returns>Seconds passed</returns>
        private static long GetSecondsPassed(DateTime dateTime)
        {
            TimeSpan differenceInDateTime = dateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (long)differenceInDateTime.TotalSeconds;
        }

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<StandardisedTokenHelper> logger;

        /// <summary>
        /// Instance of VideoCeritificateHelper.
        /// </summary>
        private readonly VideoCertificateHelper videoCertificateHelper;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly ICache cacheService;

        /// <summary>
        /// Initializes a new instance of the <see cref="StandardisedTokenHelper"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="videoCertificateHelper">VideoCertificateHelper class for fetching video cert details.</param>
        public StandardisedTokenHelper(ILogger<StandardisedTokenHelper> logger, VideoCertificateHelper videoCertificateHelper)
        {
            this.logger = logger;
            this.videoCertificateHelper = videoCertificateHelper;
            this.cacheService = CacheFactory.GetCacheInstance();
        }

        /// <summary>
        /// Create Token
        /// </summary>
        /// <param name="courseId">Course ID</param>
        /// <returns>Token to access lesson content</returns>
        public async Task<MediaServicesToken> CreateTokenAsync(int courseId)
        {
            return new MediaServicesToken()
            {
                Token = await CreateTokenWithCourseIdClaimAsync(courseId, DateTime.UtcNow)
            };
        }

        /// <summary>
        /// Create token using course ID
        /// </summary>
        /// <param name="courseId">Course ID</param>
        /// <param name="requestTime">Datetime when the token was requested.</param>
        /// <returns>Token to access lesson content</returns>
        /// [TODO]:: kinsingh remove the public access to method once CreateToken is testable and also fix the time parameter.
        public async Task<string> CreateTokenWithCourseIdClaimAsync(int courseId, DateTime requestTime)
        {
            // there is a race condition here, but in the worse case it will lead to creation of extra tokens which will discarded and should not have any major impact.
            string courseTokenKey = string.Concat(CacheConstants.MediaTokenPrefix, CacheConstants.CacheKeyNameDelimiter, courseId);
            Tuple<string, long> cachedToken = this.cacheService.Get<Tuple<string, long>>(logger, courseTokenKey);

            if (cachedToken == null || IsTokenExpired(cachedToken.Item2))
            {
                string x5t = Secrets.GetCertificateThumbprint();
                if (string.IsNullOrWhiteSpace(x5t))
                {
                    Secrets.SetCertificateThumbprint(await this.videoCertificateHelper.GetX5TFromKeyVaultAsync());
                    x5t = Secrets.GetCertificateThumbprint();
                }

                // Create JWT's header
                string header = string.Format(Constants.TokenHeader, x5t);

                // Create JWT's payload
                long currentTime = GetSecondsPassed(requestTime);
                string payload = string.Format(Constants.TokenPayload, MediaConstants.TokenMCTIssuer, ConfigHelper.MediaServicesTokenAudience, currentTime, GetSecondsPassed(DateTime.UtcNow.AddSeconds(Constants.SASTokenExpiryDuration)).ToString(), currentTime.ToString(), courseId.ToString());

                // Create JWT's signature.
                string signature = await GetTokenSignatureAsync(header, payload);

                string tokenValue = string.Format("{0}.{1}.{2}", Base64UrlEncoder.Encode(header), Base64UrlEncoder.Encode(payload), signature);

                // add the token to cache.
                cacheService.Add(logger, courseTokenKey, new Tuple<string, long>(tokenValue, currentTime));

                return tokenValue;
            }

            return cachedToken.Item1;
        }

        /// <summary>
        /// Checks if the cached token can be reused. 
        /// Tokens are generated with an expiry time of 24 hours and can be reused for 20 hours which is determined by MediaTokenExpiryBuffer which is set as 4 hr currently.
        /// </summary>
        /// <param name="tokenCreationEpoch">Epoch when the token was created</param>
        /// <returns>true if token can be reused, false otherwise.</returns>
        [ExcludeFromCodeCoverage]
        private bool IsTokenExpired(long tokenCreationEpoch)
        {
            return tokenCreationEpoch + Constants.SASTokenExpiryDuration - GetSecondsPassed(DateTime.UtcNow) < Constants.MediaTokenExpiryBuffer;
        }

        /// <summary>
        /// Get Token Signature
        /// </summary>
        /// <param name="header">Token header</param>
        /// <param name="payload">Token payload</param>
        /// <returns>Token's signature</returns>
        private async Task<string> GetTokenSignatureAsync(string header, string payload)
        {
            // Calculate string to be signed using the private key
            SHA256 sha256 = SHA256.Create();
            string dataToBeHashed = string.Format("{0}.{1}", Base64UrlEncoder.Encode(header), Base64UrlEncoder.Encode(payload));

            byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(dataToBeHashed));
            string res = Convert.ToBase64String(hash);

            return await videoCertificateHelper.SignUsingKeyVaultAsync(res);
        }
    }
}