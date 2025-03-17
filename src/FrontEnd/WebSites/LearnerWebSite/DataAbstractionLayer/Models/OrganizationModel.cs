// <copyright file="OrganizationModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Models
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// Model class for all Organization fields. This class has all fields from organization and organization schema.
    /// </summary>
    public class OrganizationModel : OrganizationEditModel
    {
        /// <summary>
        /// Gets or sets the OrganizationId. 
        /// </summary>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the Identity Provider. The identity provider will be a string of integers delimited by semicolon
        /// </summary>
        public string Idp { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationCode.
        /// </summary>
        public string OrganizationCode { get; set; }
    }
}