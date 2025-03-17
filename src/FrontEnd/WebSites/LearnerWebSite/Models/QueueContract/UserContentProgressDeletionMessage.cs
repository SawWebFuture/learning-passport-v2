//-------------------------------------------------------------------------------------
// <copyright file="UserContentProgressDeletionMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    using System.Collections.Generic;

    /// <summary>
    /// User Content Progress deletion Queue Message model
    /// </summary>
    public class UserContentProgressDeletionMessage
    {
        /// <summary>
        /// Gets or sets the learning path/ course identifier.
        /// </summary>
        public int ContentId { get; set; }

        /// <summary>
        /// Gets or sets the user contact.
        /// </summary>
        public string UserContact { get; set; }

        /// <summary>
        /// True, if the content is learning path, false otherwise.
        /// </summary>
        public bool IsLearningPath { get; set; }

        /// <summary>
        /// Gets or sets the current user identifier.
        /// </summary>
        public int CurrentUserId { get; set; }
    }
}