// ***********************************************************************
// <copyright file="NotificationStatusUpdateResponse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    /// <summary>
    /// Defines the <see cref="NotificationStatusUpdateResponse" />
    /// </summary>
    public class NotificationStatusUpdateResponse
    {
        /// <summary>
        /// Gets or sets the local notification ID corresponding to the status update service call
        /// </summary>
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the Notification ID corresponding to the status update service call
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Status
        /// Gets or sets the Status string received from service call response
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        /// Gets or sets the Error Message received from service call response
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets the Error Code receiced from the service call response
        /// </summary>
        public int ErrorCode { get; set; }
    }
}
