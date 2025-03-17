// ***********************************************************************
// <copyright file="Metadata.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.SCORM
{
    using System;
    using System.Xml.Serialization;

    /// <summary>
    /// SCORM Manifest meta data
    /// </summary>
    [XmlRoot(ElementName = "metadata")]
    public class Metadata
    {
        /// <summary>
        /// SCORM Manifest meta data schema
        /// </summary>
        [XmlElement(ElementName = "schema")]
        public string Schema { get; set; }

        /// <summary>
        /// SCORM Manifest meta data schema version
        /// </summary>
        [XmlElement(ElementName = "schemaversion")]
        public string Schemaversion { get; set; }
    }
}
