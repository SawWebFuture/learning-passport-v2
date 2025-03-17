// ***********************************************************************
// <copyright file="TriggerObject.cs" company="Microsoft Corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Management.Models.Functions
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class TriggerObject
    /// </summary>
    public class TriggerObject
    {
        /// <summary>
        /// Gets or sets the Object body
        /// </summary>
        [JsonProperty(PropertyName = "input", Required = Required.Always)]
        public string Body { get; set; }
    }
}
