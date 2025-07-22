// ***********************************************************************
// <copyright file="WebjobHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Helpers
{
    using System;
    using System.IO;
    using System.Net;
    using System.Text;
    using global::Azure.Core;
    using global::Azure.Identity;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Diagnostics;

    /// <summary>
    /// The Class <!--WebjobHelper-->.
    /// </summary>
    public class WebjobHelper
    {
        /// <summary>
        /// Increase Media <!--Webjob--> frequency
        /// </summary>
        public static void IncreaseMediaWebjobFrequency()
        {
            ChangeWebjobSchedule(Constants.MediaWebjobEndpoint, Constants.WebjobFrequencyEvery30Seconds);
        }

        /// <summary>
        /// Decrease Media <!--Webjob--> frequency
        /// </summary>
        public static void DecreaseMediaWebjobFrequency()
        {
            ChangeWebjobSchedule(Constants.MediaWebjobEndpoint, Constants.WebjobFrequencyOnceAnYear);
        }

        /// <summary>
        /// Decrease Teams Group synchronize <!--Webjob--> frequency
        /// </summary>
        public static void DecreaseGroupSyncWebjobFrequency()
        {
            ChangeWebjobSchedule(Constants.GroupSyncWebjobEndpoint, Constants.WebjobFrequencyOnceAnYear);
        }

        /// <summary>
        /// Change <!--Webjob--> schedule
        /// </summary>
        /// <param name="webJobEndPoint">The web job end point.</param>
        /// <param name="newSchedule">New schedule</param>
        public static void ChangeWebjobSchedule(string webJobEndPoint, string newSchedule)
        {
            TokenCredential credential = Environment.GetEnvironmentVariable(Constants.ASPNETCoreEnvironmentKey) == Environments.Production ? new ManagedIdentityCredential() : new DefaultAzureCredential(); // CodeQL [SM05137] This is non-production testing code which doesn't get invoked in production.
            string managementScope = "https://management.azure.com/.default";
            var token = credential.GetToken(new TokenRequestContext(new[] { managementScope }), default);
            string authHeader = $"Bearer {token.Token}";

            string body = string.Format(Constants.ScheduleJson, newSchedule);
            byte[] postBytes = Encoding.ASCII.GetBytes(body);

            ServicePointManager.CheckCertificateRevocationList = true;
            WebRequest request = WebRequest.Create(new Uri(string.Format(webJobEndPoint, ConfigHelper.WebsiteName)));
            request.Method = "PUT";
            request.Headers.Add("Authorization", authHeader);
            request.ContentType = "application/json";
            request.ContentLength = postBytes.Length;

            Stream postStream = request.GetRequestStream();
            postStream.Write(postBytes, 0, postBytes.Length);
            postStream.Close();

            HttpWebResponse webResponse = (HttpWebResponse)request.GetResponse();
            if (webResponse.StatusCode != HttpStatusCode.OK)
            {
                throw new SangamException(ErrorResource.ErrorUnableToAcquireLock, ErrorResourceCode.UnableToAcquireLock, HttpStatusCode.InternalServerError);
            }
        }
    }
}