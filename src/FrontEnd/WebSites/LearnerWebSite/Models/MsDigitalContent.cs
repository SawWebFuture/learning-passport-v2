// ***********************************************************************
// <copyright file="MsDigitalContent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class MsDigitalContent
    /// </summary>
    public class MsDigitalContent
    {
        /// <summary>
        /// Digital content zip URL.
        /// </summary>
        public string DitalContentZipURL { get; set; }

        /// <summary>
        /// Course meta data for the course.
        /// </summary>
        public CourseMetadata CourseMetadata { get; set; }
    }
}