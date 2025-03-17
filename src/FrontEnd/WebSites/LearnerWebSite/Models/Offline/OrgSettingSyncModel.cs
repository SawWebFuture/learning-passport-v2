//-------------------------------------------------------------------------------------
// <copyright file="OrgSettingSyncModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models.Offline
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    /// <summary>
    /// Org setting sync file model
    /// </summary>
    public class OrgSettingSyncModel
    {
        /// <summary>
        /// List of profile fields
        /// </summary>
        public List<ProfileField> profileFields { get; set; }

        /// <summary>
        /// List of certificate templates
        /// </summary>
        public List<CertificateTemplate> certificateTemplates { get; set; }

        /// <summary>
        /// Org setting
        /// </summary>
        public OrganizationSetting organizationSetting { get; set; }
    }
}
