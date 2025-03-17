// ***********************************************************************
// <copyright file="MsLearnContent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class MsLearnContent
    /// </summary>
    public class MsLearnContent
    {
        /// <summary>
        /// Microsoft learn course URL.
        /// </summary>
        public string MsLearnCourseURL { get; set; }

        /// <summary>
        /// Course meta data for the course.
        /// </summary>
        public CourseMetadata CourseMetadata { get; set; }
    }
}