// ***********************************************************************
// <copyright file="Manifest.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Manifest
    /// </summary>
    [XmlRoot(ElementName = "manifest")]
    public class Manifest
    {
        /// <summary>
        /// SCORM manifest meta data
        /// </summary>
        [XmlElement(ElementName = "metadata")]
        public Metadata Metadata { get; set; }

        /// <summary>
        /// SCORM Manifest organizations
        /// </summary>
        [XmlElement(ElementName = "organizations")]
        public Organizations Organizations { get; set; }

        /// <summary>
        /// SCORM Manifest Resources
        /// </summary>
        [XmlElement(ElementName = "resources")]
        public Resources Resources { get; set; }

        /// <summary>
        /// SCORM Manifest identifier
        /// </summary>
        [XmlAttribute(AttributeName = "identifier")]
        public string Identifier { get; set; }

        /// <summary>
        /// SCORM Version
        /// </summary>
        [XmlAttribute(AttributeName = "version")]
        public string Version { get; set; }

        /// <summary>
        /// SCORM Manifest text attribute
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
