// ***********************************************************************
// <copyright file="Resources.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Collections.Generic;
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Resources
    /// </summary>
    [XmlRoot(ElementName = "resources")]
    public class Resources
    {
        /// <summary>
        /// SCORM Resource
        /// </summary>
        [XmlElement(ElementName = "resource")]
        public List<Resource> ResourceList { get; set; }
    }
}
