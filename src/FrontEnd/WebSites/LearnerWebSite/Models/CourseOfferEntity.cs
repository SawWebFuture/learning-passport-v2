// ***********************************************************************
// <copyright file="CourseOfferEntity.cs" company="Microsoft Corporation">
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
    public class CourseOfferEntity
    {
        /// <summary>
        /// Gets or sets the course users model.
        /// </summary>
        /// <value>
        /// The course users model.
        /// </value>
        [JsonProperty(PropertyName = "adminModel", Required = Required.Always)]
        public CourseUsersModel AdminModel { get; set; }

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