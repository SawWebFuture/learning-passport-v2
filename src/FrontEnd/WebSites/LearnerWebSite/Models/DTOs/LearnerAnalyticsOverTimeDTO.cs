//-----------------------------------------------------------------------
// <copyright file="LearnerAnalyticsOverTimeDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// The Learner analytics timeseries Data Transfer class
    /// </summary>
    public class LearnerAnalyticsOverTimeDTO
    {            
        /// <summary>
        /// Gets or sets the count of enrolled learners
        /// </summary>
        public int LearnersEnrolled { get; set; }

        /// <summary>
        /// Gets or sets the serialized object for containing learner enrollment over time
        /// </summary>
        public string LearnersEnrolledOverTimeData { get; set; }
    }
}
