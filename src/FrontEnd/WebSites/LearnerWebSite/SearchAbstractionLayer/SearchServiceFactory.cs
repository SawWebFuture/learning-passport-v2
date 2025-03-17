// ***********************************************************************
// <copyright file="SearchServiceFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SeAL
{
    using System;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
   
    /// <summary>
    /// Static factory class to get instances of other classes in the project
    /// It's primary purpose is cleaner calling code and flexible lifetime management
    /// </summary>
    public static class SearchServiceFactory
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private static readonly ILogger<ContentKnowledgeBase> Logger = LoggerHelper.LoggerFactory.CreateLogger<ContentKnowledgeBase>();

        /// <summary>
        /// Lazily initialized singleton instance of the content knowledge base class
        /// </summary>
        private static readonly Lazy<ContentKnowledgeBase> ContentKnowledgeBase = new Lazy<ContentKnowledgeBase>(() => new ContentKnowledgeBase(Logger));

        /// <summary>
        /// Gets an instance of the <see cref="SeAL.ContentKnowledgeBase"/> class.
        /// </summary>
        /// <returns>An instance of the <see cref="SeAL.ContentKnowledgeBase"/> class.</returns>
        public static ContentKnowledgeBase GetContentKnowledgeBase()
        {
            return ContentKnowledgeBase.Value;
        }
    }
}
