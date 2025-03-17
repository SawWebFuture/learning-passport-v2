// ***********************************************************************
// <copyright file="HttpClientHandler_Android.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

[assembly: Xamarin.Forms.Dependency(typeof(MEC_Mobile.Droid.Util.HttpClientHandler_Android))]
namespace MEC_Mobile.Droid.Util
{
    using System;
    using System.Net.Http;
    using System.Threading.Tasks;
    using MEC_Mobile.Manager;
    using Xamarin.Android.Net;

    /// <summary>
    /// Adding Android Client handler for Http Client
    /// </summary>
    public class HttpClientHandler_Android : IHttpClientHandler
    {
        /// <summary>
        /// Gets the HTTP client with Android Client handler.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Http Client</returns>
        public async Task<HttpClient> GetHttpClient(string url)
        {
            HttpClient httpClient = new HttpClient(new AndroidClientHandler())
            {
                BaseAddress = new Uri(url)
            };

            return httpClient;
        }
    }
}
