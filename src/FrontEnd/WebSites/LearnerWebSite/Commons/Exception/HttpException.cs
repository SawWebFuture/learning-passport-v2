// <copyright file="HttpException.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Commons.Exception
{
    using System;
    using System.Collections.Generic;
    using System.Net;

    using Microsoft.Learning.Mlx.Commons.Helpers;

    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Generic MCT exception.
    /// </summary>
    public class HttpException : Exception
    {
        /// <summary>
        /// Gets or sets the http status code.
        /// </summary>
        public HttpStatusCode HttpStatus { get; set; }

        /// <summary>
        /// Gets or sets the error response code.
        /// Note: For now we are keeping it as int to match the current implementation.
        /// Ideally we should move to a enum.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the error target.
        /// </summary>
        public string Target { get; set; }

        /// <summary>
        /// Gets or sets the additional error information.
        /// </summary>
        public JObject AdditionalInfo { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="HttpException" /> class.
        /// </summary>
        /// <param name="httpStatus">Required. The http status code.</param>
        /// <param name="code">Required.The error response code.</param>
        /// <param name="message">Required.The error response message.</param>
        /// <param name="target">Optional. The target.</param>
        /// <param name="additionalInfo">Optional. The additional error information.</param>
        /// <param name="innerException">Optional. The inner exception.</param>
        public HttpException(
            HttpStatusCode httpStatus,
            string code,
            string message,
            string target = null,
            JObject additionalInfo = null,
            Exception innerException = null)
            : base(message, innerException)
        {
            if (HttpHelper.IsSuccessfulRequest(httpStatus))
            {
                throw new ArgumentException(
                    message: "The error response message exception should not be used for successful http response messages.",
                    paramName: "httpStatus");
            }

            this.HttpStatus = httpStatus;
            this.Code = code;
            this.Target = target;
            this.AdditionalInfo = additionalInfo;
        }
    }
}
