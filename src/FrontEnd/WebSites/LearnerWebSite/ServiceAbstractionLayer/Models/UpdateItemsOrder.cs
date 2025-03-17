// ***********************************************************************
// <copyright file="UpdateItemsOrder.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class Update Items order
    /// </summary>
    public class UpdateItemsOrder
    {
        /// <summary>
        /// Gets or sets Course Items order
        /// </summary>
        [JsonProperty(PropertyName = "courseItemIdsCsv", Required = Required.Always)]
        public string CourseItemIdsCsv { get; set; }
    }
}