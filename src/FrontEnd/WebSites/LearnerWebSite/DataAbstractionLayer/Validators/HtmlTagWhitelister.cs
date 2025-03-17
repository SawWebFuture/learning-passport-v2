// ***********************************************************************
// <copyright file="HtmlTagWhitelister.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Validators
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Class used for whitelisting html tags. It is singleton class
    /// </summary>
    public class HtmlTagWhitelister
    {
        /// <summary>
        /// Single object of this class.
        /// </summary>
        private static readonly Lazy<HtmlTagWhitelister> HTMLTagInstance = new Lazy<HtmlTagWhitelister>(() => new HtmlTagWhitelister());

        /// <summary>
        /// List of all whitelisted HTML tags.
        /// </summary>
        private Dictionary<string, List<HtmlTagMapper>> htmlWhitelistedTags;

        /// <summary>
        /// Prevents a default instance of the <see cref="HtmlTagWhitelister"/> class from being created
        /// </summary>
        private HtmlTagWhitelister()
        {
            this.htmlWhitelistedTags = new Dictionary<string, List<HtmlTagMapper>>();
            this.SetBasicHtmlTagMapper();
        }

        /// <summary>
        /// Gets the Instance of the class.
        /// </summary>
        public static HtmlTagWhitelister Instance
        {
            get
            {
                return HTMLTagInstance.Value;
            }
        }

        /// <summary>
        /// Replace all the white listed tags".
        /// </summary>
        /// <param name="input">Input data</param>
        /// <param name="tagKey">Tag which need to be white listed</param>
        /// <returns>Returns new string with white listed tags without encoding</returns>
        public string ReplaceWhitelistedTags(string input, string tagKey)
        {
            if (input != null && !string.IsNullOrWhiteSpace(tagKey))
            {
                if (this.htmlWhitelistedTags.ContainsKey(tagKey))
                {
                    var tagMapperList = this.htmlWhitelistedTags[tagKey];
                    foreach (var tagMapper in tagMapperList)
                    {
                        input = input.Replace(tagMapper.Source, tagMapper.Destination);
                    }
                }
            }

            return input;
        }

        /// <summary>
        /// Fills the dictionary of combination of all tags which need to be whitelisted".
        /// </summary>
        private void SetBasicHtmlTagMapper()
        {
            //// Add the source tag and actual destination tag which need to be whitelisted for line break
            List<HtmlTagMapper> listLineBreak = new List<HtmlTagMapper>();
            listLineBreak.Add(new HtmlTagMapper("&lt;br /&gt;", "<br/>"));
            listLineBreak.Add(new HtmlTagMapper("&lt;br/&gt;", "<br/>"));
            this.htmlWhitelistedTags.Add(HtmlTagKey.LineBreak, listLineBreak);

            //// Add the source tag and actual destination tag which need to be whitelisted for Bold
            List<HtmlTagMapper> listBold = new List<HtmlTagMapper>();
            listBold.Add(new HtmlTagMapper("&lt;b&gt;", "<b>"));
            listBold.Add(new HtmlTagMapper("&lt;/b&gt;", "</b>"));
            this.htmlWhitelistedTags.Add(HtmlTagKey.Bold, listBold);

            //// Add the source tag and actual destination tag which need to be whitelisted for Italic
            List<HtmlTagMapper> listItalic = new List<HtmlTagMapper>();
            listItalic.Add(new HtmlTagMapper("&lt;i&gt;", "<i>"));
            listItalic.Add(new HtmlTagMapper("&lt;/i&gt;", "</i>"));
            this.htmlWhitelistedTags.Add(HtmlTagKey.Italic, listItalic);
        }

        /// <summary>
        /// Class used for whitelisting html tags with source and destination value
        /// </summary>
        protected class HtmlTagMapper
        {
            /// <summary>
            /// Initializes a new instance of the <see cref="HtmlTagMapper"/> class
            /// </summary>
            /// <param name="source">Encoded HTML tag</param>
            /// <param name="destination">Actual HTML tag</param>
            public HtmlTagMapper(string source, string destination)
            {
                this.Source = source;
                this.Destination = destination;
            }

            /// <summary>
            /// Gets the name of the Source HTML tag.
            /// </summary>
            public string Source { get; }

            /// <summary>
            /// Gets the name of the Destination HTML tag.
            /// </summary>
            public string Destination { get; }
        }
    }
}