// ***********************************************************************
// <copyright file="VideoTextTracks.cs" 
//    company="Microsoft Corporation">
//    (c) © 2020 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using Newtonsoft.Json;

    /// <summary>
    /// Defines the <see cref="TextTrack" />
    /// </summary>
    public class TextTrack
    {
        /// <summary>
        /// Gets or sets the Src
        /// </summary>
        [JsonProperty("src")]
        public string Src { get; set; }

        /// <summary>
        /// Gets or sets the Label
        /// </summary>
        [JsonProperty("label")]
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the SrcLang
        /// </summary>
        [JsonProperty("srclang")]
        public string SrcLang { get; set; }

        /// <summary>
        /// Gets or sets the Kind
        /// </summary>
        [JsonProperty("kind")]
        public string Kind { get; set; }
    }
}
