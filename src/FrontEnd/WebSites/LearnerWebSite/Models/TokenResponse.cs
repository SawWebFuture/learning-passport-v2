// ***********************************************************************
// <copyright file="TokenResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// Class Token Response
    /// </summary>
    public class TokenResponse
    {
        /// <summary>
        /// Gets or sets the Access Token
        /// </summary>
        public string AccessToken { get; set; }

        /// <summary>
        /// Gets or sets the Refresh Token
        /// </summary>
        public string RefreshToken { get; set; }
    }
}