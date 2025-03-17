// ***********************************************************************
// <copyright file="File.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Manifest File tag
    /// </summary>
    [XmlRoot(ElementName = "file")]
    public class File
    {
        /// <summary>
        /// link of the file
        /// </summary>
        [XmlAttribute(AttributeName = "href")]
        public string Href { get; set; }
    }
}
