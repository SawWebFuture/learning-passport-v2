// ***********************************************************************
// <copyright file="AdditionalInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Additional Information.
    /// </summary>
    public class AdditionalInfo
    {
        /// <summary>
        /// Gets or sets the additional information.
        /// </summary>
        /// <value>The additional information.</value>
        [JsonProperty(PropertyName = "fillBlankInfo")]
        public List<BlankInfo> FillBlankInfo { get; set; }
    }
}