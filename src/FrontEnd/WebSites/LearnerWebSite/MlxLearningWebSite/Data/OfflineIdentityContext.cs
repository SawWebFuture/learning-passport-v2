// *****************************************************************************
// <copyright file="OfflineIdentityContext.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// *****************************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Data
{
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Learning.Mlx.Auth.Models;

    /// <summary>
    /// Offline Identity  db context
    /// </summary>
    public class OfflineIdentityContext : IdentityDbContext<OfflineApplicationUser>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="options">Dboptions</param>
        public OfflineIdentityContext(DbContextOptions<OfflineIdentityContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Override for model creation
        /// </summary>
        /// <param name="builder">Model builder</param>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
        }
    }
}
