// ***********************************************************************
// <copyright file="ITags.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    /// <summary>
    /// Interface for tags related functions
    /// </summary>
    public interface ITags
    {
        /// <summary>
        /// Adds new tags
        /// </summary>
        /// <param name="tagName">name of tag</param>
        /// <returns>int value for add</returns>
        int AddTags(string tagName);

        /// <summary>
        /// Removes existing tags if any
        /// </summary>
        /// <param name="tagName">name of tag</param>
        /// <returns>int value for remove</returns>
        int RemoveTags(string tagName);
    }
}