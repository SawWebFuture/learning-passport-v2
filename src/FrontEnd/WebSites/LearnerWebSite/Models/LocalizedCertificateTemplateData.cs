// ***********************************************************************
// <copyright file="LocalizedCertificateTemplateData.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Interface for new LP Names
    /// </summary>
    public class LocalizedCertificateTemplateData
    {
        /// <summary>
        /// Gets or sets the language code.
        /// </summary>
        /// <value>
        /// The language code.
        /// </value>
        public string LanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        /// <value>
        /// The value.
        /// </value>
        public int CertificateTemplateId { get; set; }
    }
}