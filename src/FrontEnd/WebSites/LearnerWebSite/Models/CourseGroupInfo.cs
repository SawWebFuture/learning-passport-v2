//-------------------------------------------------------------------------------------
// <copyright file="CourseGroupInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class CourseGroupInfo
    /// </summary>
    public class CourseGroupInfo
    {
        /// <summary>
        /// Gets or sets the CourseGroupId.
        /// </summary>
        public int CourseGroupId { get; set; }
        
        /// <summary>
        /// Gets or sets the CourseId.
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the GroupId.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the Priority 
        /// </summary>
        public string Priority { get; set; }

        /// <summary>
        /// Gets or sets the GroupInfo 
        /// </summary>
        public GroupInfo GroupInfo { get; set; }
    }
}
