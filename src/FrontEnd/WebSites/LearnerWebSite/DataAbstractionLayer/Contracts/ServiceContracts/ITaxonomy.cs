// ***********************************************************************
// <copyright file="ITaxonomy.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Taxonomy data access methods</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Contract for taxonomy Enumeration related functionality. To be called from DAL Layer only
    /// </summary>
    public interface ITaxonomy
    {
        /// <summary>
        /// Gets the Taxonomy element for a given Enumeration type and Enumeration value
        /// </summary>
        /// <param name="enumName">Enumeration Type</param>
        /// <param name="enumValue">Enumeration Value</param>
        /// <returns>Returns the Taxonomy element corresponding to the Enumeration name and Enumeration value if exists, else null</returns>
        Taxonomy GetTaxonomyElement(string enumName, string enumValue);

        /// <summary>
        /// Gets the Taxonomy element for a given Enumeration type and Enumeration value
        /// </summary>
        /// <param name="taxonomyId">Taxonomy identifier</param>
        /// <returns>Returns the taxonomy element for a given taxonomy identifier</returns>
        Taxonomy GetTaxonomyElement(int taxonomyId);
    }
}
