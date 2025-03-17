//-------------------------------------------------------------------------------------
// <copyright file="CourseNotificationGenerationMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// Course notification generation Queue Message model
    /// </summary>
    public class CourseNotificationGenerationMessage
    {
        /// <summary>
        /// Gets or sets the list of courses.
        /// </summary>
        public List<CourseInfo> Courses { get; set; }

        /// <summary>
        /// Gets or sets the calling User Identifier.
        /// </summary>
        public int CallerId { get; set; }

        /// <summary>
        /// Gets or sets the list of user Identifiers.
        /// </summary>
        public List<int> UserIds { get; set; }

        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the type of course registration.
        /// </summary>
        public byte CourseRegistrationFlow { get; set; }
    }
}
