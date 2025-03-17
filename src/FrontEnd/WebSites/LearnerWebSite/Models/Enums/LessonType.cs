// ***********************************************************************
// <copyright file="LessonType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration Lesson Type
    /// </summary>
    public enum LessonType
    {
        /// <summary>
        /// For the lesson types, which are not supported in the platform
        /// </summary>
        Unknown = 0,

        /// <summary>
        /// The portable document format lesson
        /// </summary>
        Pdf = 1,

        /// <summary>
        /// The word document lesson
        /// </summary>
        Doc = 2,

        /// <summary>
        /// The xml word document lesson
        /// </summary>
        Docx = 3,

        /// <summary>
        /// The spreadsheet lesson
        /// </summary>
        Xls = 4,

        /// <summary>
        /// The xml spreadsheet lesson
        /// </summary>
        Xlsx = 5,

        /// <summary>
        /// The power point presentation lesson
        /// </summary>
        Ppt = 6,

        /// <summary>
        /// The xml power point presentation lesson
        /// </summary>
        Pptx = 7,

        /// <summary>
        /// The video lesson
        /// </summary>
        Video = 8,

        /// <summary>
        /// The electronic publication lesson
        /// </summary>
        Epub = 9,

        /// <summary>
        /// The audio lesson
        /// </summary>
        Audio = 10,

        /// <summary>
        /// The External Link
        /// </summary>
        ExternalLink = 11,

        /// <summary>
        /// The HTML document file type
        /// </summary>
        HTML = 12,

        /// <summary>
        /// The SCORM 1.2 lesson type
        /// </summary>
        Scorm1_2 = 13,

        /// <summary>
        /// The summary lesson type
        /// </summary>
        Summary = 14
    }
}