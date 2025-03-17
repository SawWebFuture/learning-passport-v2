// ***********************************************************************
// <copyright file="ContentProviderEntity.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

using Microsoft.Azure;
using Microsoft.Azure.Cosmos.Table;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Represents a content provider entity stored in Azure Table Storage.
    /// </summary>
    public class ContentProviderEntity : TableEntity
    {
        /// <summary>
        /// Unique identifier for the content provider, stored as an int.
        /// </summary>
        public int ContentProviderId { get; set; }

        /// <summary>
        /// Name of the content provider.
        /// </summary>
        public string ContentProviderName { get; set; }

        /// <summary>
        /// Name of the file containing course offerings for this provider (e.g., CourseOfferingBySKJ.json).
        /// </summary>
        public string CourseOfferingsFileName { get; set; }

        /// <summary>
        /// URL of the content provider's logo.
        /// </summary>
        public string LogoUrl { get; set; }

        /// <summary>
        /// Default constructor for serialization.
        /// </summary>
        public ContentProviderEntity()
        {
        }

        /// <summary>
        /// Constructs a new <see cref="ContentProviderEntity"/> instance from a given provider object.
        /// </summary>
        /// <param name="provider">The content provider object containing details.</param>
        public ContentProviderEntity(ContentProviderDetails provider)
        {
            PartitionKey = "default"; // Use a static partition key
            RowKey = provider.ContentProviderId.ToString(); // Unique ID as RowKey
            ContentProviderId = provider.ContentProviderId;
            ContentProviderName = provider.ContentProviderName;
            CourseOfferingsFileName = provider.CourseOfferingsFileName;
            LogoUrl = provider.LogoUrl;
        }
    }
}