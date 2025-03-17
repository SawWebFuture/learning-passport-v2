// ***********************************************************************
// <copyright file="AuthenticationIdentity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration AuthenticationIdentity
    /// </summary>
    public enum AuthenticationIdentity
    {
        /// <summary>
        /// The email
        /// </summary>
        Email = 1,

        /// <summary>
        /// The phone
        /// </summary>
        Phone = 2,

        /// <summary>
        /// The azure ad
        /// </summary>
        AzureAD = 4,

        /// <summary>
        /// The Offline
        /// </summary>
        Offline = 6
    }
}