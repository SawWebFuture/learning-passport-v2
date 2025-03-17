// <copyright file="DataExplorerTransientException.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// MaxRetriesAttemptedException exception is thrown when maximum number of retires have been exceeded.
    /// </summary>
    [Serializable]
    public class DataExplorerTransientException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataExplorerTransientException"/> class.
        /// </summary>
        public DataExplorerTransientException()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataExplorerTransientException"/> class.
        /// </summary>
        /// <param name="message">Exception message.</param>
        public DataExplorerTransientException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataExplorerTransientException"/> class.
        /// </summary>
        /// <param name="message">Exception message.</param>
        /// <param name="inner">Inner exception.</param>
        public DataExplorerTransientException(string message, Exception inner)
            : base(message, inner)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataExplorerTransientException"/> class.
        /// A constructor is needed for serialization when an exception propagates from a remote server to the client.
        /// </summary>
        /// <param name="info">SerializationInfo.</param>
        /// <param name="context">StreamingContext.</param>
        protected DataExplorerTransientException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
