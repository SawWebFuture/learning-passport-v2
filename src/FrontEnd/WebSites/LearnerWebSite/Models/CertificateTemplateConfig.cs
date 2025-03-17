//-----------------------------------------------------------------------
// <copyright file="CertificateTemplateConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// The certificate text details class
    /// </summary>
    public class CertificateTemplateConfig
    {
        /// <summary>
        /// Gets or sets the url of the certificate template
        /// </summary>
        /// <value>
        /// The url of the certificate template
        /// </value>
        public string URL { get; set; }

        /// <summary>
        /// Gets or sets the language of the certificate template
        /// </summary>
        /// <value>
        /// The language of the certificate template
        /// </value>
        public string Language { get; set; }

        /// <summary>
        /// Overrides equals method
        /// </summary>
        /// <param name="obj"> The compared to object</param>
        /// <returns>If both equal - returns true; else false;</returns>
        public override bool Equals(object obj)
        {
            CertificateTemplateConfig object2 = obj as CertificateTemplateConfig;
            if (object.ReferenceEquals(null, object2))
            {
                return false;
            }

            return string.Equals(this.URL, object2.URL) && string.Equals(this.Language, object2.Language);
        }

        /// <summary>
        /// Overrides equals method
        /// </summary>
        /// <returns>The hash code of the object</returns>
        public override int GetHashCode()
        {
            return this.GetHashCode();
        }
    }
}