// ***********************************************************************
// <copyright file="LearningPathAdministrator.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Newtonsoft.Json;

    /// <summary>
    /// Learning path Administrator class.
    /// </summary>
    public class LearningPathAdministrator
    {
        /// <summary>
        /// Gets or sets the Learning path Administrator identifier.
        /// </summary>
        /// <value>
        /// The learning path Administrator identifier.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Administrator contact details.
        /// </summary>
        /// <value>
        /// The Administrator contact details.
        /// </value>
        [JsonProperty(PropertyName = "contact", Required = Required.Always)]
        public string Contact { get; set; }

        /// <summary>
        /// Gets or sets the learning path Administrator addition time.
        /// </summary>
        /// <value>
        /// The learning path Administrator addition time.
        /// </value>
        [JsonProperty(Required = Required.Always)]
        public DateTime AddedDateTime { get; set; }

        /// <summary>
        /// Gets or sets the RoleType.
        /// </summary>
        /// <value>
        /// The learning path Administrator RoleType.
        /// </value>
        public string RoleType { get; set; }

        /// <summary>
        /// Gets or sets the RoleName.
        /// </summary>
        /// <value>
        /// The learning path Administrator RoleName.
        /// </value>
        public string RoleName { get; set; }
    }
}