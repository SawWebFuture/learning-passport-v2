// ***********************************************************************
// <copyright file="CourseAndLearningPathDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Course and learning path DTO.
    /// </summary>
    public class CourseAndLearningPathDTO
    {
        /// <summary>
        /// Gets or sets the learning path idenifier.
        /// </summary>
        public int LearningPathID { get; set; }

        /// <summary>
        /// Gets or sets the course ID indentifier.
        /// </summary>
        public int CourseID { get; set; }

        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id.
        /// </summary>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the Completion status.
        /// </summary>
        public byte CompletionStatus { get; set; }
    }
}
