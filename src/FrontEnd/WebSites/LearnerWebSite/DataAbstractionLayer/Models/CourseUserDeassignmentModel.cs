// <copyright file="CourseUserDeassignmentModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Models
{
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.Models.QueueContract;

    /// <summary>
    /// Model class for removal of courses from group.
    /// </summary>
    public class CourseUserDeassignmentModel
    {
        /// <summary>
        /// Gets or sets the message to be input to queue. 
        /// </summary>
        public GroupCourseRemovalMessage Message { get; set; }

        /// <summary>
        /// Gets or sets the message to be input to queue. 
        /// </summary>
        public LearningPathCourseRemovalMessage LPMessage { get; set; }

        /// <summary>
        /// Gets or sets the course deassignment scenario.
        /// </summary>
        public string UserCourseDeassignmentScenario { get; set; }
    }
}
