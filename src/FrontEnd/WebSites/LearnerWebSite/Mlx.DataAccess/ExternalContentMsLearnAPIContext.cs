// ***********************************************************************
// <copyright file="ExternalContentMsLearnAPIContext.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess
{
    using System.Collections.Generic;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// ExternalContentMsLearnAPIContext class
    /// </summary>
    public class ExternalContentMsLearnAPIContext
    {
        /// <summary>
        /// MS Learn content API URL.
        /// </summary>
        private static string MsLearnContentAPIURL = "https://docs.microsoft.com/api/learn/catalog";

        /// <summary>
        /// Http client.
        /// </summary>
        private HttpClient httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExternalContentMsLearnAPIContext" /> class.
        /// </summary>
        public ExternalContentMsLearnAPIContext()
        {
            HttpClientHandler clientHandler = new HttpClientHandler();
            clientHandler.CheckCertificateRevocationList = true;
            httpClient = new HttpClient(clientHandler);
        }

        /// <summary>
        /// Get content/courses for Microsoft digital content.
        /// </summary>
        /// <returns>List of external digital content course model.</returns>
        public virtual async Task<List<ExternalContentCourseModel>> GetMsLearnContentAsync()
        {
            List<ExternalContentCourseModel> externalDigitalContentCourseModels = new List<ExternalContentCourseModel>();
            JArray mslearnModules;
            HttpResponseMessage response = await httpClient.GetAsync(MsLearnContentAPIURL);
            response.EnsureSuccessStatusCode();
            string responseBody = response.Content.ReadAsStringAsync().ConfigureAwait(false).GetAwaiter().GetResult();
            dynamic mslearnCat = JsonConvert.DeserializeObject(responseBody);
            mslearnModules = mslearnCat["modules"];

            foreach (JToken mslearnModule in mslearnModules)
            {
                string moduleUrl = mslearnModule["url"].Value<string>().Split('?')[0];
                ExternalContentCourseModel externalContentCourseModel = new ExternalContentCourseModel();
                externalContentCourseModel.CourseDescription = mslearnModule["summary"].Value<string>();
                externalContentCourseModel.LogoURL = mslearnModule["icon_url"].Value<string>();
                externalContentCourseModel.CourseName = mslearnModule["title"].Value<string>();
                externalContentCourseModel.CourseURL = moduleUrl;
                externalContentCourseModel.CourseDuration = mslearnModule["duration_in_minutes"].Value<int>();
                externalContentCourseModel.ContentProviderId = (int)ImportContentType.MsLearn;
                externalDigitalContentCourseModels.Add(externalContentCourseModel);
            }

            return externalDigitalContentCourseModels;
        }
    }
}