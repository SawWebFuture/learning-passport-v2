// ***********************************************************************
// <copyright file="AuthResult.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model.ExternalAuthentication
{
    using System;
    using System.Collections.Generic;
    using MEC_Mobile.Helpers;

    /// <summary>
    /// Defines the <see cref="AuthResult" />
    /// </summary>
    public class AuthResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AuthResult"/> class.
        /// </summary>
        public AuthResult()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthResult"/> class.
        /// </summary>
        /// <param name="properties">The properties<see cref="IDictionary{string, string}"/></param>
        public AuthResult(IDictionary<string, string> properties)
        {
            foreach (KeyValuePair<string, string> kvp in properties)
            {
                this.Properties[kvp.Key] = kvp.Value;
            }
        }        

        /// <summary>
        /// Gets or sets the Timestamp
        /// </summary>
        public DateTimeOffset Timestamp { get; set; } = new DateTimeOffset(DateTime.UtcNow);

        /// <summary>
        /// Gets or sets the Properties
        /// </summary>
        public Dictionary<string, string> Properties { get; set; } = new Dictionary<string, string>();

        /// <summary>
        /// Gets the AccessToken
        /// </summary>
        public virtual string AccessToken => this.Get("access_token");

        /// <summary>
        /// Gets the TokenType
        /// </summary>
        public string TokenType => this.Get("token_type");

        /// <summary>
        /// Gets the RefreshToken
        /// </summary>
        public string RefreshToken => this.Get("refresh_token");

        /// <summary>
        /// The FromUri
        /// </summary>
        /// <param name="uri">The uri<see cref="Uri"/></param>
        /// <returns>The <see cref="AuthResult"/></returns>
        public static AuthResult FromUri(Uri uri)
        {
            return new AuthResult(WebUtils.ParseQueryString(uri.ToString()));
        }

        /// <summary>
        /// The Put
        /// </summary>
        /// <param name="key">The key<see cref="string"/></param>
        /// <param name="value">The value<see cref="object"/></param>
        public void Put(string key, object value)
        {
            this.Properties[key] = value.ToString();
        }

        /// <summary>
        /// The Get
        /// </summary>
        /// <param name="key">The key<see cref="string"/></param>
        /// <returns>The <see cref="string"/></returns>
        public string Get(string key)
        {
            if (this.Properties.TryGetValue(key, out string v))
            {
                return v;
            }

            return string.Empty;
        }        

        /// <summary>
        /// The GetInt
        /// </summary>
        /// <param name="key">The key<see cref="string"/></param>
        /// <param name="defaultValue">The defaultValue<see cref="int"/></param>
        /// <returns>The <see cref="int"/></returns>
        public int GetInt(string key, int defaultValue = 0)
        {
            if (this.Properties.TryGetValue(key, out string v))
            {
                if (int.TryParse(v, out int i))
                {
                    return i;
                }
            }

            return defaultValue;
        }
    }
}