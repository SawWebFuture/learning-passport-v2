// ***********************************************************************
// <copyright file="IHttpClientHandler.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager
{
    using System.Net.Http;
    using System.Threading.Tasks;

    /// <summary>
    /// Interface for HttpClient
    /// </summary>
    public interface IHttpClientHandler
    {
        /// <summary>
        /// Gets the HTTP client.
        /// </summary>
        /// <param name="url">The URL.</param>
        /// <returns>Http Client</returns>
        Task<HttpClient> GetHttpClient(string url);
    }
}
