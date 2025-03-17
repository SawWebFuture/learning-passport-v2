// ***********************************************************************
// <copyright file="ICUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Interface ICUser
    /// </summary>
    public interface ICUser
    {
        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="uniqueIdentifier">Unique identifier</param>
        /// <returns>MLX User object</returns>
        MLXUser GetUserBasedOnContact(string uniqueIdentifier);

        /// <summary>
        /// Sets an instance of the MLX User in cache
        /// </summary>
        /// <param name="uniqueIdentifier">The Unique identifier</param>
        /// <param name="user">The MLX User object</param>
        void SetUserBasedOnContact(string uniqueIdentifier, MLXUser user);

        /// <summary>
        /// Removes an instance of the MLX User in cache
        /// </summary>
        /// <param name="uniqueIdentifier">The Unique identifier</param>
        void RemoveUserBasedOnContact(string uniqueIdentifier);
    }
}
