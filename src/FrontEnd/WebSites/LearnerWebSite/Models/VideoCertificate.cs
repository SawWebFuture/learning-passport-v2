// <copyright file="VideoCertificate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Model class for video certificate version
    /// </summary>
    public class VideoCertificate
    {
        /// <summary>
        /// Gets or sets the video certificate id.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the video certificate key id.
        /// </summary>
        public string KeyId { get; set; }

        /// <summary>
        /// Gets or sets the video certificate secret id.
        /// </summary>
        public string SecretId { get; set; }
    }
}
