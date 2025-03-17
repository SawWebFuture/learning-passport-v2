// <copyright file="ExceptionHandlingUtils.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Net;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Util class for ExceptionHandling related methods.
    /// </summary>
    public sealed class ExceptionHandlingUtils
    {
        /// <summary>
        /// Get status code from exception.
        /// </summary>
        /// <param name="ex">Exception object.</param>
        /// <returns>status code</returns>
        public static HttpStatusCode GetStatusCode(Exception ex)
        {
            if (ex is SangamException sangamEx)
            {
                return sangamEx.HttpStatusCode;
            }
            else if (ex is HttpException httpEx)
            {
                return httpEx.HttpStatus;
            }

            return HttpStatusCode.InternalServerError;
        }

        /// <summary>
        /// Get Error code from exception and HTTP Status Code.
        /// </summary>
        /// <param name="ex">Exception object.</param>
        /// <param name="httpStatusCode">HTTP Status Code.</param>
        /// <returns>Error code</returns>
        public static int GetErrorCode(Exception ex, HttpStatusCode httpStatusCode)
        {
            if (ex is SangamException sangamEx)
            {
                return sangamEx.ErrorCode;
            }

            return (int)httpStatusCode;
        }

        /// <summary>
        /// Get fault object for exception
        /// </summary>
        /// <param name="e">exception occurred</param>
        /// <param name="statusCode">http code</param>
        /// <returns>fault object</returns>
        public static DataContractFault GetFaultObject(Exception e, System.Net.HttpStatusCode statusCode)
        {
            var fault = new DataContractFault
            {
                ErrorCode = (int)statusCode,
                Reason = e.Message,
                Level = DataContractFaultLevel.Error
            };

            return fault;
        }
    }
}
