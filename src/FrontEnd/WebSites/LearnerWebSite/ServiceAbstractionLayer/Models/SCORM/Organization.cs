// ***********************************************************************
// <copyright file="Organization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Manifest organization
    /// </summary>
    [XmlRoot(ElementName = "organization")]
    public class Organization
    {
        /// <summary>
        /// SCORM Organization title
        /// </summary>
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// SCORM Manifest item
        /// </summary>
        [XmlElement(ElementName = "item")]
        public List<Item> Items { get; set; }

        /// <summary>
        /// SCORM Organization identifier
        /// </summary>
        [XmlAttribute(AttributeName = "identifier")]
        public string Identifier { get; set; }

        /// <summary>
        /// SCORM Organization text attribute
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
