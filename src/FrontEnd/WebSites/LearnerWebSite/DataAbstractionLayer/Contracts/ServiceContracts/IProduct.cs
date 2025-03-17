// ***********************************************************************
// <copyright file="IProduct.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Contracts
{
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Interface for Product
    /// </summary>
    public interface IProduct
    {
        /// <summary>
        /// Get product
        /// </summary>
        /// <param name="productId">Product Id</param>
        /// <returns>Product instance</returns>
        Product Get(int productId);

        /// <summary>
        /// Mark product as modified
        /// </summary>
        /// <param name="product">Product to mark</param>
        void MarkModified(Product product);
    }
}