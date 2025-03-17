// ***********************************************************************
// <copyright file="VideoTextTracks.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1402:FileMayOnlyContainASingleClass", Justification = "Central module containing data transfer object models")]

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Text tracks for a video
    /// </summary>
    public class VideoTextTracks
    {
        /// <summary>
        /// Gets or sets the text tracks
        /// </summary>
        [JsonProperty(PropertyName = "textTracks", Required = Required.Always)]
        public List<TextTrack> TextTracks { get; set; }
    }

    /// <summary>
    /// Video text track
    /// </summary>
    public class TextTrack
    {
        /// <summary>
        /// Gets or sets the source.
        /// </summary>
        /// <value>
        /// The source.
        /// </value>
        [JsonProperty(PropertyName = "src", Required = Required.Always)]
        public string Source { get; set; }

        /// <summary>
        /// Gets or sets the label.
        /// </summary>
        /// <value>
        /// The label.
        /// </value>
        [JsonProperty(PropertyName = "label", Required = Required.Always)]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the source language.
        /// </summary>
        /// <value>
        /// The source language.
        /// </value>
        [JsonProperty(PropertyName = "srclang")]
        public string Language { get; set; }

        /// <summary>
        /// Gets or sets the kind.
        /// </summary>
        /// <value>
        /// The kind.
        /// </value>
        [JsonProperty(PropertyName = "kind")]
        public string Kind { get; set; }
    }
}