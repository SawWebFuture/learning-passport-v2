//-------------------------------------------------------------------------------------
// <copyright file="OfferEntity.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper.Entities
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    /// <summary>
    /// Offer Entity class
    /// </summary>
    public class OfferEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OfferEntity"/> class.
        /// </summary>
        public OfferEntity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OfferEntity"/> class.
        /// </summary>
        /// <param name="organizationId">The organization identifier.</param>
        /// <param name="offerName">Name of the offer.</param>
        /// <param name="logoUrl">The logo URL.</param>
        public OfferEntity(int organizationId, string offerName, string logoUrl)
        {
            this.OrganizationId = organizationId;
            this.OfferName = offerName;
            this.LogoUrl = logoUrl;
        }

        /// <summary>
        /// Gets or sets Offer Id
        /// </summary>
        public int OfferId { get; set; }

        /// <summary>
        /// Gets or sets the organization Id
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets Offer Name
        /// </summary>
        public string OfferName { get; set; }

        /// <summary>
        /// Gets or sets Logo Url
        /// </summary>
        public string LogoUrl { get; set; }
    }
}
