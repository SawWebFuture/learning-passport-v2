// ***********************************************************************
// <copyright file="BaseController.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Controllers
{
    using System;
    using System.Net;
    using System.Net.Http;
    using System.Web.Http;
    using CustomerSASTokens.Errors;
    using CustomerSASTokens.Exceptions;
    using CustomerSASTokens.Logging;
    using static CustomerSASTokens.Logging.LoggerHelper;

    /// <summary>
    /// Base controller for all the API controllers
    /// </summary>
    /// <seealso cref="System.Web.Http.ApiController" />
    public class BaseController : ApiController
    {
        /// <summary>
        /// This function can be used to log generic exceptions and respond with a fault object.
        /// </summary>
        /// <param name="e">The e.</param>
        /// <param name="statusCode">Http status code.</param>
        /// <param name="request">Http request</param>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>Http Response Message.</returns>
        internal static HttpResponseMessage HandleFaultResponse(Exception e, HttpStatusCode statusCode, HttpRequestMessage request, params ScenarioTags[] tags)
        {
            Logger.LogException(e, null, tags);
            var fault = GetFaultObject(e, statusCode);
            return request.CreateResponse(statusCode, fault);
        }

        /// <summary>
        /// This function can be used to handle generic exceptions.
        /// </summary>
        /// <param name="e">The e.</param>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>Http Response Message.</returns>
        protected HttpResponseMessage HandleFaultResponse(Exception e, params ScenarioTags[] tags)
        {
            HttpStatusCode statusCode = GetStatusCode(e);
            return this.HandleFaultResponse(e, statusCode, tags);
        }

        /// <summary>
        /// This function can be used to handle generic exceptions.
        /// </summary>
        /// <param name="e">The e.</param>
        /// <param name="statusCode">Http status code.</param>
        /// <param name="tags">Optional set of tags</param>
        /// <returns>Http Response Message.</returns>
        protected HttpResponseMessage HandleFaultResponse(Exception e, HttpStatusCode statusCode, params ScenarioTags[] tags)
        {
            return HandleFaultResponse(e, statusCode, this.Request /*available as part of Base Controller*/, tags);
        }

        /// <summary>
        /// Get status code from exception
        /// </summary>
        /// <param name="ex">Exception object</param>
        /// <returns>status code</returns>
        private static HttpStatusCode GetStatusCode(Exception ex)
        {
            if (ex is SangamException sangamEx)
            {
                return sangamEx.HttpStatusCode;
            }

            return HttpStatusCode.InternalServerError;
        }

        /// <summary>
        /// Get fault object for exception
        /// </summary>
        /// <param name="e">exception occurred</param>
        /// <param name="statusCode">http code</param>
        /// <returns>fault object</returns>
        private static DataContractFault GetFaultObject(Exception e, HttpStatusCode statusCode)
        {
            //// Made a change here in comparison to MlxWebsite. Returning ErrorUnknown instead of errors like "Storage account could not be created"

            var fault = new DataContractFault
            {
                ErrorCode = (int)statusCode,
                Reason = (e is SangamException) ? e.Message : ErrorResources.ErrorUnknown,
                Level = DataContractFaultLevel.Error
            };

            return fault;
        }
    }
}