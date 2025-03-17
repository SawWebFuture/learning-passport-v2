// ***********************************************************************
// <copyright file="SqlTags.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL Implementation of ITags interface
    /// </summary>
    public class SqlTags : SqlCommonTask, ITags
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlTags"/> class.
        /// </summary>
        public SqlTags()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlTags"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlTags(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Adds new tags
        /// </summary>
        /// <param name="tagName">name of tag</param>
        /// <returns>int value for add</returns>
        public int AddTags(string tagName)
        {
            this.DbContext.Tags.Add(new Tags { Name = tagName });
            return this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Removes existing tags if any
        /// </summary>
        /// <param name="tagName">name of tag</param>
        /// <returns>int value for remove</returns>
        public int RemoveTags(string tagName)
        {
            Tags tag = this.DbContext.Tags.Where(t => t.Name == tagName).FirstOrDefault();
            this.DbContext.Tags.Remove(tag);
            return this.DbContext.SaveChanges();
        }
    }
}