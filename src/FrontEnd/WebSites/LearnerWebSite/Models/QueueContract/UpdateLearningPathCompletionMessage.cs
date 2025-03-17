//-------------------------------------------------------------------------------------
// <copyright file="UpdateLearningPathCompletionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    /// <summary>
    /// Learning Path Completion Update Queue Message model
    /// </summary>
    public class UpdateLearningPathCompletionMessage
    {
        /// <summary>
        /// Gets or sets the user Id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the user's email address.
        /// </summary>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id.
        /// </summary>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the current language code
        /// </summary>
        public string CurrentLanguageCode { get; set; }
    }
}
