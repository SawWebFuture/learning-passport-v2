// <copyright file="OrganizationEditModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Models
{
    using System;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Model class for Organization editable fields.This class has all editable fields from organization and organization schema.
    /// </summary>
    public class OrganizationEditModel
    {
        /// <summary>
        /// Gets or sets the Organization Setting
        /// </summary>
        public OrganizationSetting OrganizationSetting { get; set; }

        /// <summary>
        /// Sets the Organization Setting  
        /// </summary>
        public string Settings
        {
            set
            {
                try
                {                   
                    OrganizationSetting = JsonConvert.DeserializeObject<OrganizationSetting>(value, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                }
                catch
                {
                    // Ignore
                }
            }
        }
    }
}