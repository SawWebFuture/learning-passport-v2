//-------------------------------------------------------------------------------------
// <copyright file="OrganizationEntity.cs" company="Microsoft Corporation">           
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
    /// Organization Entity class
    /// </summary>
    public class OrganizationEntity
    {
        /// <summary>
        /// Gets or sets the organization Id
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the Name
        /// </summary>
        public string OrganizationName { get; set; }

        /// <summary>
        /// Gets or sets the icon Url
        /// </summary>
        public string IconUrl { get; set; }
    }
}
