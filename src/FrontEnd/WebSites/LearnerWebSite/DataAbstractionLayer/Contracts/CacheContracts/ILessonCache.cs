// <copyright file="ILessonCache.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.DAL.Contracts.CacheContracts
{
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Interface for lesson cache service
    /// </summary>
    public interface ILessonCache
    {
        /// <summary>
        /// Gets the lesson course item entity identified by the alternative media Id
        /// </summary>        
        CourseItems GetByAlternativeMediaId(string alternativeMediaId);

        /// <summary>
        /// Set the lesson course item entity in cache identified by alternative media Id
        /// </summary>        
        void SetByAlternativeMediaId(string alternativeMediaId, CourseItems courseItem);

        /// <summary>
        /// Remove the lesson course item entity from cache identified by alternative media Id
        /// </summary>        
        void RemoveByAlternativeMediaId(string alternativeMediaId);

        /// <summary>
        /// Get the media content decryption key
        /// </summary>
        string GetMediaContentKey(string contentKeyId);

        /// <summary>
        /// Set the media content decryption key
        /// </summary>
        void SetMediaContentKey(string contentKeyId, string contentKey);

        /// <summary>
        /// Remove the media content decryption key
        /// </summary>
        void RemoveMediaContentKey(string contentKeyId);
    }
}
