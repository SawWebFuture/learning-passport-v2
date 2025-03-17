// ***********************************************************************
// <copyright file="Dependency.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Manifest resource dependency
    /// </summary>
    [XmlRoot(ElementName = "dependency")]
    public class Dependency
    {
        /// <summary>
        /// Identifier reference
        /// </summary>
        [XmlAttribute(AttributeName = "identifierref")]
        public string Identifierref { get; set; }
    }
}
