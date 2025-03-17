// ***********************************************************************
// <copyright file="Organizations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Organizations
    /// </summary>
    [XmlRoot(ElementName = "organizations")]
    public class Organizations
    {
        /// <summary>
        /// SCORM Organization
        /// </summary>
        [XmlElement(ElementName = "organization")]
        public List<Organization> OrganizationList { get; set; }

        /// <summary>
        /// Default Organization
        /// </summary>
        [XmlAttribute(AttributeName = "default")]
        public string Default { get; set; }

        /// <summary>
        /// SCORM Organization text attribute
        /// </summary>
        [XmlText]
        public string Text { get; set; }
    }
}
