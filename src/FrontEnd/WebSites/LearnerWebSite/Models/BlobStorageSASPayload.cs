// ***********************************************************************
// <copyright file="BlobStorageSASPayload.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Post request payload to fetch blob SAS
    /// </summary>
    public class BlobStorageSASPayload
    {
        /// <summary>
        /// Gets or sets the algorithm for signature
        /// </summary>
        public string CanonicalizedResource { get; set; }

        /// <summary>
        /// Gets or sets the value to be signed
        /// </summary>
        public string SignedResource { get; set; }

        /// <summary>
        /// Gets or sets the algorithm for signature
        /// </summary>
        public string SignedPermission { get; set; }

        /// <summary>
        /// Gets or sets the value to be signed
        /// </summary>
        public string SignedExpiry { get; set; }
    }
}
