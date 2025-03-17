// ***********************************************************************
// <copyright file="Resource.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Resource
    /// </summary>
    [XmlRoot(ElementName = "resource")]
    public class Resource
    {
        /// <summary>
        /// SCORM Resource file
        /// </summary>
        [XmlElement(ElementName = "file")]
        public List<File> Files { get; set; }

        /// <summary>
        /// SCORM Resource dependency
        /// </summary>
        [XmlElement(ElementName = "dependency")]
        public List<Dependency> Dependencies { get; set; }

        /// <summary>
        /// SCORM Resource identifier
        /// </summary>
        [XmlAttribute(AttributeName = "identifier")]
        public string Identifier { get; set; }

        /// <summary>
        /// SCORM Resource type
        /// </summary>
        [XmlAttribute(AttributeName = "type")]
        public string Type { get; set; }

        /// <summary>
        /// SCORM Resource link
        /// </summary>
        [XmlAttribute(AttributeName = "href")]
        public string Href { get; set; }

        /// <summary>
        /// SCORM Resource file
        /// </summary>
        public List<File> ExpandedFiles { get; set; }
    }
}
