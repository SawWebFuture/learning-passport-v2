// ***********************************************************************
// <copyright file="ImportContentType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Import content type enum
    /// This enum represents list of all type of bulk upload we have on MCT. It included different type of external content providers and Bulk upload of the courses by using zip file or json file.
    /// </summary>
    public enum ImportContentType
    {
        /// <summary>
        /// Ms learn content
        /// </summary>
        MsLearn = 1,

        /// <summary>
        /// Microsoft digital content
        /// </summary>
        MsDigitalContent = 2,

        /// <summary>
        /// Bulk Upload Courses by files.
        /// </summary>
        UploadCoursesByFile = 3,
    }
}