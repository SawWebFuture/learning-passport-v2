// ***********************************************************************
// <copyright file="ImportContent.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Class Content Import
    /// </summary>
    public class ImportContent
    {
        /// <summary>
        /// Import type, this include external content providers and bulk upload of the courses using zip or json file.
        /// </summary>
        [JsonProperty(PropertyName = "importType")]
        public ImportContentType ImportType { get; set; }

        /// <summary>
        /// Import body, keeping this as string as body of the import content will be different for each import type, body can be transformed to the appropriate POJO using import type.
        /// </summary>
        [JsonProperty(PropertyName = "content")]
        public string ContentBody { get; set; }
    }
}