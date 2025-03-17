// ***********************************************************************
// <copyright file="BulkUpdateStatus.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Deployment
{
    using Management.Deployment;

    /// <summary>
    /// Class BulkUpdateStatus
    /// </summary>
    public class BulkUpdateStatus
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BulkUpdateStatus" /> class
        /// </summary>
        /// <param name="status">Bulk update status</param>
        /// <param name="customMessage">Custom message to add in response</param>
        public BulkUpdateStatus(Status status, string customMessage = null)
        {
            this.Status = status;
            this.CustomMessage = customMessage;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the bulk update was successfully triggered
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// Gets or sets the custom message
        /// </summary>
        public string CustomMessage { get; set; }
    }
}
