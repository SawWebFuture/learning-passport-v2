// ***********************************************************************
// <copyright file="CertificateListResult.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Microsoft.Azure.KeyVault.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// A response message from the Key vault API containing a list of certificates along with a link to the next page of certificates.
    /// </summary>
    public class CertificateListResult
    {
        /// <summary>
        /// Gets or sets the next batch of certificate version result's link
        /// </summary>
        [JsonProperty(PropertyName = "nextLink")]
        public string NextLink { get; set; }

        /// <summary>
        /// Gets or sets the list of certificate items in the current batch
        /// </summary>
        [JsonProperty(PropertyName = "value")]
        public CertificateItem[] Value { get; set; }
    }
}
