// <copyright file="Error.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Commons.Models
{
    using System.Collections.Generic;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// MCT error response message.
    /// <see href="https://github.com/Microsoft/api-guidelines/blob/vNext/Guidelines.md#7102-error-condition-responses">ErrorResponse reference document</see>.
    /// Example of "inner error": In this example, the most basic error code is "InvalidRequest", but for clients that are interested,
    /// there are more specific error codes in "innererror." The "PasswordReuseNotAllowed" code may have been added by the service 
    /// at a later date, having previously only returned "PasswordDoesNotMeetPolicy." Existing clients do not break when the new 
    /// error code is added, but new clients MAY take advantage of it. The "PasswordDoesNotMeetPolicy" error also includes additional
    /// name/value pairs that allow the client to determine the server's configuration, validate the user's input programmatically, 
    /// or present the server's constraints to the user within the client's own localized messaging.
    /// {
    ///   "error": {
    ///     "code": "InvalidRequest",
    ///     "message": "Previous passwords may not be reused",
    ///     "target": "password",
    ///     "innererror": {
    ///       "code": "PasswordError",
    ///       "innererror": {
    ///         "code": "PasswordDoesNotMeetPolicy",
    ///         "minLength": "6",
    ///         "maxLength": "64",
    ///         "characterTypes": ["lowerCase","upperCase","number","symbol"],
    ///         "minDistinctCharacterTypes": "2",
    ///         "innererror": {
    ///           "code": "PasswordReuseNotAllowed"
    ///         }
    ///       }
    ///     }
    ///   }
    /// }
    /// Example of "details": In this example there were multiple problems with the request, with each individual error listed in "details."
    /// {
    ///   "error": {
    ///     "code": "InvalidRequest",
    ///     "message": "Multiple errors in ContactInfo data",
    ///     "target": "ContactInfo",
    ///     "details": [
    ///       {
    ///         "code": "NullValue",
    ///         "target": "PhoneNumber",
    ///         "message": "Phone number must not be null"
    ///       },
    ///       {
    ///         "code": "NullValue",
    ///         "target": "LastName",
    ///         "message": "Last name must not be null"
    ///       },
    ///       {
    ///         "code": "MalformedValue",
    ///         "target": "Address",
    ///         "message": "Address is not valid"
    ///       }
    ///     ]
    ///   }
    /// }
    /// </summary>
    public class Error
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Error"/> class.
        /// </summary>
        public Error()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Error"/> class.
        /// </summary>
        /// <param name="code">Required. One of a server-defined set of error codes.</param>
        /// <param name="message">Required. A human-readable representation of the error.</param>
        /// <param name="target">Optional. The target of the error.</param>
        /// <param name="details">Optional. An array of details about specific errors that led to this reported error.</param>
        /// <param name="innerError">Optional. The additional error information.</param>
        public Error(
            string code,
            string message,
            string target = default,
            IList<Error> details = default,
            Error innerError = default)
        {
            this.Code = code;
            this.Message = message;
            this.Target = target;
            this.Details = details;
            this.InnerError = innerError;
        }

        /// <summary>
        /// Server-defined set of error codes.
        /// </summary>
        [JsonProperty(PropertyName = "code", Required = Required.Always)]
        public string Code { get; set; }

        /// <summary>
        /// Human-readable representation of the error.
        /// </summary>
        [JsonProperty(PropertyName = "message", Required = Required.Always)]
        public string Message { get; set; }

        /// <summary>
        /// Target of the error.
        /// </summary>
        [JsonProperty(PropertyName = "target", NullValueHandling = NullValueHandling.Ignore)]
        public string Target { get; set; }

        /// <summary>
        /// List of details about specific errors that led to this reported error.
        /// </summary>
        [JsonProperty(PropertyName = "details", NullValueHandling = NullValueHandling.Ignore)]
        public IList<Error> Details { get; set; }

        /// <summary>
        /// Gets or sets the additional error information.
        /// </summary>
        [JsonProperty(PropertyName = "innererror", NullValueHandling = NullValueHandling.Ignore)]
        public Error InnerError { get; set; }

        /// <summary>
        /// Gets or sets the additional error information.
        /// </summary>
        [JsonProperty(PropertyName = "additionalInfo", NullValueHandling = NullValueHandling.Ignore)]
        public JObject AdditionalInfo { get; set; }
    }
}
