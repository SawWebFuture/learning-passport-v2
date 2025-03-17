//-----------------------------------------------------------------------
// <copyright file="CertificateTemplate.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;
    using ProtoBuf;

    /// <summary>
    /// The certificate template fields class
    /// </summary>
    [ProtoContract]
    public class CertificateTemplate
    {
        /// <summary>
        /// Gets or sets the certificate template Id
        /// </summary>
        [ProtoMember(1)]
        [JsonProperty(PropertyName = "templateId")]
        public int TemplateId { get; set; }

        /// <summary>
        /// Gets or sets certificate template name
        /// </summary>
        [ProtoMember(2)]
        [JsonProperty(PropertyName = "name", Required = Required.Always)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets certificate template url
        /// </summary>
        [ProtoMember(3)]
        [JsonProperty(PropertyName = "templateUrl", Required = Required.Always)]
        public string TemplateUrl { get; set; }

        /// <summary>
        /// Gets or sets certificate template language
        /// </summary>
        [ProtoMember(4)]
        [JsonProperty(PropertyName = "language", Required = Required.Always)]
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets certificate template string
        /// </summary>
        [ProtoMember(5)]
        [JsonProperty(PropertyName = "templateString", Required = Required.AllowNull)]
        public string TemplateString { get; set; }

        /// <summary>
        /// Gets or sets value for whether to use certificate template string
        /// </summary>
        [ProtoMember(6)]
        [JsonProperty(PropertyName = "useTemplateString", Required = Required.Always)]
        public bool UseTemplateString { get; set; }
    }
}
