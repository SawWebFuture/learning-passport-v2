// ***********************************************************************
// <copyright file="ObjectType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Object type enum
    /// This enum denotes whether the entity is a user, or an object using Service to service authentication
    /// </summary>
    public enum ObjectType
    {
        /// <summary>
        /// User object type
        /// </summary>
        User = 0,

        /// <summary>
        /// Service object type
        /// </summary>
        Service = 1
    }
}
