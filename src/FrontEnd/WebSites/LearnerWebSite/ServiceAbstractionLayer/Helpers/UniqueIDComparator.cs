// ***********************************************************************
// <copyright file="UniqueIDComparator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// UniqueIDComparator to compare two class objects
    /// </summary>
    public class UniqueIDComparator : IEqualityComparer<CommonModel>
    {
        /// <summary>
        /// Equals method for comparing class objects based on unique identifier
        /// </summary>
        /// <param name="x">First object</param>
        /// <param name="y">Second Object</param>
        /// <returns>Whether equal or not</returns>
        [ExcludeFromCodeCoverage]
        public bool Equals(CommonModel x, CommonModel y)
        {
            return x.Id == y.Id;
        }

        /// <summary>
        /// GetHashCode method to generate HashCode for unique class identifier 
        /// </summary>
        /// <param name="obj">Object of class</param>
        /// <returns>HashCode of unique class identifier</returns>
        [ExcludeFromCodeCoverage]
        public int GetHashCode(CommonModel obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}