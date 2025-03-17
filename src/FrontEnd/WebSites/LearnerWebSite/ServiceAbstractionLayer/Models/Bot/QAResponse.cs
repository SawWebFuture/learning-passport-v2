// ***********************************************************************
// <copyright file="QAResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// Data holder for sending the API response
    /// </summary>
    public class QAResponse 
    {
        /// <summary>
        /// Gets or sets the questions.
        /// </summary>
        /// <value>
        /// The user contact
        /// </value>
        [JsonProperty(PropertyName = "questions", Required = Required.Always)]
        public List<QA> Questions { get; set; }
    }
}