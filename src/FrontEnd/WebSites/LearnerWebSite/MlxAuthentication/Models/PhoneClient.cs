// ***********************************************************************
// <copyright file="PhoneClient.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Auth.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Class Phone Client
    /// </summary>
    public class PhoneClient
    {
        /// <summary>
        /// Gets or sets the Client name
        /// </summary>
        public string ClientName { get; set; }

        /// <summary>
        /// Gets or sets the Client redirect uris
        /// </summary>
        public List<string> ClientRedirectUris { get; set; }

        /// <summary>
        /// Gets or sets the Client post logout redirect uris
        /// </summary>
        public List<string> ClientPostLogoutRedirectUris { get; set; }
    }
}
