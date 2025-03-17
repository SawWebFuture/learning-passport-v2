// ***********************************************************************
// <copyright file="PhoneClientCreation.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Functions
{
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Azure.WebJobs;
    using Microsoft.Azure.WebJobs.Extensions.Http;
    using Microsoft.Extensions.Logging;

    /// <summary>
    /// Class PhoneClientCreation
    /// </summary>
    public static class PhoneClientCreation
    {
        /// <summary>
        /// Create new client for phone authentication
        /// </summary>
        /// <param name="req">HTTP Request</param>
        /// <param name="log">Logger instance</param>
        /// <returns>Action Result</returns>
        [FunctionName("PhoneAuthClientCreation")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "v1/phoneclient")] HttpRequest req,
            ILogger log)
        {
            //// [ToDo] Validate the request and thereafrer, make a service to service call to phone auth server to generate a phone auth client

            return new OkResult();
        }
    }
}
