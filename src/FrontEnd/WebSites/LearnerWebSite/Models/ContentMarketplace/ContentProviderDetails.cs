// <copyright file="ContentProviderDetails.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents a content provider that offers various courses.
    /// </summary>
    public class ContentProviderDetails
    {
        /// <summary>
        /// Unique identifier for the content provider.
        /// </summary>
        public int ContentProviderId { get; set; }

        /// <summary>
        /// Name of the content provider.
        /// </summary>
        public string ContentProviderName { get; set; }

        /// <summary>
        /// URL pointing to the file containing course offerings for this provider.
        /// </summary>
        public string CourseOfferingsFileName { get; set; }

        /// <summary>
        /// URL of the content provider's logo.
        /// </summary>
        public string LogoUrl { get; set; }
    }
}
