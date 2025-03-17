// ***********************************************************************
// <copyright file="SqlProduct.cs" company="Microsoft Corporation">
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
    /// Class SQL Product
    /// </summary>
    public class SqlProduct : SqlCommonTask, IProduct
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SqlProduct"/> class.
        /// </summary>
        public SqlProduct()
             : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlProduct"/> class.
        /// </summary>
        /// <param name="context">The context</param>
        public SqlProduct(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Get product
        /// </summary>
        /// <param name="productId">Product Id</param>
        /// <returns>Product instance</returns>
        public Product Get(int productId)
        {
            return this.DbContext.Product.Where(p => (p.ProductID == productId)).FirstOrDefault();
        }

        /// <summary>
        /// Mark product as modified
        /// </summary>
        /// <param name="product">Product to mark</param>
        public void MarkModified(Product product)
        {
            this.DbContext.Entry(product).State = System.Data.Entity.EntityState.Modified;
            this.DbContext.SaveChanges();
        }
    }
}