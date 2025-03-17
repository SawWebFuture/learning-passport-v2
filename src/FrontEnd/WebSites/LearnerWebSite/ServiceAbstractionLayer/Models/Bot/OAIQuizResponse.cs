// ***********************************************************************
// <copyright file="OAIQuizResponse.cs" company="Microsoft Corporation">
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
    /// Data holder for parsing the quiz response
    /// </summary>
    public class OAIQuizResponse
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        /// <value>
        /// The id
        /// </value>
        [JsonProperty(PropertyName = "id", Required = Required.Always)]
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the object.
        /// </summary>
        /// <value>
        /// The object
        /// </value>
        [JsonProperty(PropertyName = "object", Required = Required.Always)]
        public string Object { get; set; }

        /// <summary>
        /// Gets or sets the created parameter.
        /// </summary>
        /// <value>
        /// The created parameter
        /// </value>
        [JsonProperty(PropertyName = "created", Required = Required.Always)]
        public int Created { get; set; }

        /// <summary>
        /// Gets or sets the model.
        /// </summary>
        /// <value>
        /// The model
        /// </value>
        [JsonProperty(PropertyName = "model", Required = Required.Always)]
        public string Model { get; set; }

        /// <summary>
        /// Gets or sets the choices.
        /// </summary>
        /// <value>
        /// The choices
        /// </value>
        [JsonProperty(PropertyName = "choices", Required = Required.Always)]
        public List<OAIResponseChoices> Choices { get; set; }

        /// <summary>
        /// Gets or sets the usage parameter.
        /// </summary>
        /// <value>
        /// The usage parameter
        /// </value>
        [JsonProperty(PropertyName = "usage", Required = Required.Always)]
        public OAIResponseUsage Usage { get; set; }
    }
}