// ***********************************************************************
// <copyright file="Item.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Manifest item
    /// </summary>
    [XmlRoot(ElementName = "item")]
    public class Item
    {
        /// <summary>
        /// Item title
        /// </summary>
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }

        /// <summary>
        /// Item identifier
        /// </summary>
        [XmlAttribute(AttributeName = "identifier")]
        public string Identifier { get; set; }

        /// <summary>
        /// Item identifier reference
        /// </summary>
        [XmlAttribute(AttributeName = "identifierref")]
        public string Identifierref { get; set; }

        /// <summary>
        /// Item text
        /// </summary>
        [XmlText]
        public string Text { get; set; }

        /// <summary>
        /// Item parameters
        /// </summary>
        [XmlAttribute(AttributeName = "parameters")]
        public string Parameters { get; set; }

        /// <summary>
        /// Child items
        /// </summary>
        [XmlElement(ElementName = "item")]
        public List<Item> ChildItems { get; set; }
    }
}
