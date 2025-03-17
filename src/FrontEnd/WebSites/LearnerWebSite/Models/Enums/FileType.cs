// ***********************************************************************
// <copyright file="FileType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration File Type. 
    /// Keeping this along with Lesson type for ease of migration. Need to remove during te later cleanup of cleanup.
    /// </summary>
    public enum FileType
    {
        /// <summary>
        /// The portable document format
        /// </summary>
        Pdf = 0,

        /// <summary>
        /// The word document file
        /// </summary>
        Doc = 1,

        /// <summary>
        /// The xml word document file
        /// </summary>
        Docx = 2,

        /// <summary>
        /// The spreadsheet file
        /// </summary>
        Xls = 3,

        /// <summary>
        /// The xml spreadsheet file
        /// </summary>
        Xlsx = 4,

        /// <summary>
        /// The power point presentation file
        /// </summary>
        Ppt = 5,

        /// <summary>
        /// The xml power point presentation file
        /// </summary>
        Pptx = 6,

        /// <summary>
        /// The electronic publication file
        /// </summary>
        Epub = 7,

        /// <summary>
        /// The video file
        /// </summary>
        Video = 8,

        /// <summary>
        /// The virtual reality video file
        /// </summary>
        VRVideo = 9,

        /// <summary>
        /// The External Link
        /// </summary>
        ExternalLink = 10,

        /// <summary>
        /// The audio file
        /// </summary>
        Audio = 11,

        /// <summary>
        /// The HTML document file type
        /// </summary>
        HTML = 12,

        /// <summary>
        /// The Zip file type
        /// </summary>
        Zip = 13
    }
}