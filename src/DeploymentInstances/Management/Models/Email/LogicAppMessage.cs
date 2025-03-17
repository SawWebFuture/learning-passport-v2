// ***********************************************************************
// <copyright file="LogicAppMessage.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Email
{
    /// <summary>
    /// Class LogicAppMessage
    /// </summary>
    public class LogicAppMessage
    {
        /// <summary>
        /// Gets or sets the recipients
        /// </summary>
        public string Recipients { get; set; }

        /// <summary>
        /// Gets or sets the message subject
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the message body
        /// </summary>
        public string Body { get; set; }
    }
}
