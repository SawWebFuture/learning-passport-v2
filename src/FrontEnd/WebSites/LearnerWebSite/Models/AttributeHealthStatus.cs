//-------------------------------------------------------------------------------------
// <copyright file="AttributeHealthStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Health attribute Model
    /// </summary>
    public class AttributeHealthStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AttributeHealthStatus"/> class with default values for thread timeout.
        /// </summary>
        /// <param name="status">health status</param>
        /// <param name="errorString">error string</param>
        /// <param name="responseTime">response time in milliseconds</param>
        public AttributeHealthStatus(HealthStatus status, string errorString, double responseTime)
        {
            this.Status = status;
            this.Error = errorString;
            this.ResponseTimeInMillis = responseTime;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AttributeHealthStatus"/> class with default values.
        /// </summary>
        public AttributeHealthStatus()
        {
        }

        /// <summary>
        /// Gets or sets the status of the health attribute
        /// </summary>
        public HealthStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the error received to get data for the health attribute
        /// </summary>
        public string Error { get; set; }

        /// <summary>
        /// Gets or sets the time taken to get data for the health attribute in milliseconds
        /// </summary>
        public double ResponseTimeInMillis { get; set; }
    }
}