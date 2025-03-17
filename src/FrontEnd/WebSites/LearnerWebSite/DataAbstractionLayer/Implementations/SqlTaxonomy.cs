// ***********************************************************************
// <copyright file="SqlTaxonomy.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implemenation of ITaxonomy</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System.Linq;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// SQL implementation for taxonomy objects
    /// </summary>
    public class SqlTaxonomy : SqlCommonTask, ITaxonomy
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlTaxonomy"/> class.
        /// </summary>
        public SqlTaxonomy()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlTaxonomy"/> class.
        /// </summary>
        /// <param name="context">Container object</param>
        public SqlTaxonomy(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Gets the Taxonomy element for a given Enumeration name and value
        /// </summary>
        /// <param name="enumName">Name of the Enumeration</param>
        /// <param name="enumValue">Value of the Enumeration</param>
        /// <returns>Returns the taxonomy element with given enumerator name and value</returns>
        public Taxonomy GetTaxonomyElement(string enumName, string enumValue)
        {
            return this.DbContext.Taxonomy.Where(t => t.EnumType == enumName && t.EnumValue == enumValue).First();
        }

        /// <summary>
        /// Gets the Taxonomy element for a given Enumeration type and Enumeration value
        /// </summary>
        /// <param name="taxonomyId">Taxonomy identifier</param>
        /// <returns>Returns the taxonomy element for a given taxonomy identifier</returns>
        public Taxonomy GetTaxonomyElement(int taxonomyId)
        {
            return this.DbContext.Taxonomy.Where(t => t.TaxonomyId == taxonomyId).First();
        }
    }
}