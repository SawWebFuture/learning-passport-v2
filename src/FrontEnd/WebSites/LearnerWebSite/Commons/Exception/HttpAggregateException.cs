// <copyright file="HttpAggregateException.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Commons.Exception
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Mct aggregate exception.
    /// </summary>
    public class HttpAggregateException : AggregateException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HttpAggregateException"/> class.
        /// </summary>
        /// <param name="innerExceptions">Inner exceptions.</param>
        public HttpAggregateException(IEnumerable<Exception> innerExceptions)
            : base(innerExceptions)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="HttpAggregateException"/> class.
        /// </summary>
        /// <param name="message">Error message.</param>
        /// <param name="innerExceptions">Inner exceptions.</param>
        public HttpAggregateException(string message, IEnumerable<Exception> innerExceptions)
            : base(innerExceptions)
        {
            ErrorMessage = message;
        }

        /// <summary>
        /// Get error message.
        /// </summary>
        public string ErrorMessage { get; }
    }
}
