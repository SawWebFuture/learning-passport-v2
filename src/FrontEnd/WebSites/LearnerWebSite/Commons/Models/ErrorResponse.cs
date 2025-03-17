// <copyright file="ErrorResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Commons.Models
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// MCT standard error response.
    /// </summary>
    /// <see href="https://github.com/Microsoft/api-guidelines/blob/vNext/Guidelines.md#7102-error-condition-responses">ErrorResponse reference document</see>.
    public class ErrorResponse
    {
        /// <summary>
        /// Standard error.
        /// </summary>
        [JsonProperty(PropertyName = "error", Required = Required.Always)]
        public Error Error { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorResponse"/> class.
        /// </summary>
        public ErrorResponse()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorResponse"/> class.
        /// </summary>
        /// <param name="error">Required. The error.</param>
        public ErrorResponse(Error error)
        {
            this.Error = error;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorResponse"/> class.
        /// </summary>
        /// <param name="code">Required. The code.</param>
        /// <param name="message">Required. The message.</param>
        /// <param name="target">Optional. The target.</param>
        /// <param name="details">Optional. The nested error details.</param>
        /// <param name="innerError">Optional. The additional error information.</param>
        public ErrorResponse(
            string code,
            string message,
            string target = default,
            IList<Error> details = default,
            Error innerError = default)
        {
            this.Error = new Error
            {
                Code = code,
                Message = message,
                Target = target,
                Details = details,
                InnerError = innerError,
            };
        }
    }
}
