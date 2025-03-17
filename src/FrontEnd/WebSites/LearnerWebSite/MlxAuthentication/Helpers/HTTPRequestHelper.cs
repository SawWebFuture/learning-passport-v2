// ***********************************************************************
// <copyright file="HTTPRequestHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.Helpers
{
    using System.IO;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using Newtonsoft.Json;

    /// <summary>
    /// Class HTTP request helper
    /// </summary>
    public class HTTPRequestHelper
    {
        /// <summary>
        /// Create a HTTP POST request
        /// </summary>
        /// <param name="url">URL to make the request to</param>
        /// <param name="contentType">Content type</param>
        /// <param name="postBody">Request body for the POST request</param>
        /// <returns>Response for the POST request</returns>
        public virtual async Task<string> PostRequestAsync(string url, string contentType, object postBody)
        {
            ServicePointManager.CheckCertificateRevocationList = true;
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
            webRequest.Method = "POST";
            webRequest.ContentType = contentType;

            string body = JsonConvert.SerializeObject(postBody);
            byte[] postBytes = Encoding.ASCII.GetBytes(body);
            webRequest.ContentLength = postBytes.Length;

            Stream postStream = await webRequest.GetRequestStreamAsync();
            await postStream.WriteAsync(postBytes, 0, postBytes.Length);
            postStream.Close();

            HttpWebResponse webResponse = (HttpWebResponse)await webRequest.GetResponseAsync();
            Stream responseStream = webResponse.GetResponseStream();
            StreamReader responseStreamReader = new StreamReader(responseStream);
            string response = await responseStreamReader.ReadToEndAsync();

            return response;
        }
    }
}
