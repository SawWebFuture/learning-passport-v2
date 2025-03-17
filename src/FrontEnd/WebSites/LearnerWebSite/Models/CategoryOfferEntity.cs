// ***********************************************************************
// <copyright file="CategoryOfferEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// category Offer Model
    /// </summary>
    public class CategoryOfferEntity
    {
        /// <summary>
        /// Gets or sets the admin model.
        /// </summary>
        /// <value>
        /// The admin model.
        /// </value>
        [JsonProperty(PropertyName = "adminModel", Required = Required.Always)]
        public CoursesModel AdminModel { get; set; }

        /// <summary>
        /// Gets or sets the current user role.
        /// </summary>
        /// <value>
        /// The current user role.
        /// </value>
        [JsonProperty(PropertyName = "currentUserRole", Required = Required.Always)]
        public string CurrentUserRole { get; set; }
    }
}