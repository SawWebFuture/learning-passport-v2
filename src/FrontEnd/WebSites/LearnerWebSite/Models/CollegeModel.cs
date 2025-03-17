// <copyright file="CollegeModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Collage Model class
    /// </summary>
    public class CollegeModel
    {
        /// <summary>
        /// Gets or sets the offer identifier.
        /// </summary>
        /// <value>
        /// The offer identifier.
        /// </value>
        public int OfferId { get; set; }

        /// <summary>
        /// Gets or sets the name of the offer.
        /// </summary>
        /// <value>
        /// The name of the offer.
        /// </value>
        public string OfferName { get; set; }

        /// <summary>
        /// Gets or sets the offer description.
        /// </summary>
        /// <value>
        /// The offer description.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Desc", Justification = "Name can not be changed ")]
        public string OfferDesc { get; set; }

        /// <summary>
        /// Gets or sets the image URL.
        /// </summary>
        /// <value>
        /// The image URL.
        /// </value>
        public string ImageUrl { get; set; }

        /// <summary>
        /// Gets the offer name part1.
        /// </summary>
        /// <value>
        /// The offer name part1.
        /// </value>
        public string OfferNamePart1
        {
            get
            {
                var delim = this.OfferName.IndexOf(':');
                return delim >= 0 ? this.OfferName.Substring(0, delim).Trim() : this.OfferName;
            }
        }

        /// <summary>
        /// Gets the offer name part2.
        /// </summary>
        /// <value>
        /// The offer name part2.
        /// </value>
        public string OfferNamePart2
        {
            get
            {
                var delim = this.OfferName.IndexOf(':');
                return delim > 0 && delim + 1 < this.OfferName.Length ? this.OfferName.Substring(delim + 1).Trim() : this.OfferName;
            }
        }
    }
}