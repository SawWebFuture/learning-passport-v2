// ***********************************************************************
// <copyright file="SangamException.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Diagnostics
{
    using System;
    using System.Collections.Generic;
    using System.Net;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class SANGAM Exception.
    /// DO NOT MODIFY THIS class without being satisfactorily reviewed
    /// </summary>
    /// <seealso cref="System.ApplicationException" />
    [Serializable]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2240:ImplementISerializableCorrectly", Justification = "Suppression is OK")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1126:PrefixCallsCorrectly", Justification = "Reviewed")]
    public class SangamException : ApplicationException
    {              
        /// <summary>
        /// Initializes a new instance of the <see cref="SangamException"/> class.
        /// Message, Error Code, and Http response code are always required (do not modify).
        /// Severity is temporarily kept as optional, until admin side exceptions are tagged. 
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="code">The code.</param>
        /// <param name="statusCode">The status code.</param>
        /// <param name="severity">Severity of exception</param>
        /// <param name="innerEx">Optional inner exception</param>
        public SangamException(string message, int code, HttpStatusCode statusCode, Severity severity = Severity.Missing, Exception innerEx = null)
            : base(message, innerEx)
        {
            this.ErrorCode = code;
            this.HttpStatusCode = statusCode;                                           
            this.Severity = severity;
        }

        /// <summary>
        /// Gets or sets the error code.
        /// </summary>
        /// <value>The error code.</value>
        public int ErrorCode
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the HTTP status code object.
        /// </summary>
        /// <value>The HTTP status code object.</value>
        public HttpStatusCode HttpStatusCode
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets a value indicating the severity of this exception.
        /// </summary>
        /// <value>The severity value of this exception</value>
        public Severity Severity
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets exception details which will not be logged.
        /// </summary>
        public Dictionary<string, string> SensitiveDetails { get; set; }
    }
}