// ***********************************************************************
// <copyright file="CourseCategoryLocalizedInfo.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Course Information with Parent metadata.
    /// </summary>
    public class CourseCategoryLocalizedInfo
    {
        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        /// <value>The course identifier.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the parent category identifier.
        /// </summary>
        /// <value>The parent category identifier.</value>
        public int ParentId { get; set; }

        /// <summary>
        /// Gets or sets the language of the course content.
        /// </summary>
        /// <value>The language of the course content.</value>
        public string ContentLanguage { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id of the course.
        /// </summary>
        /// <value>The parent course Id of the course.</value>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the course name.
        /// </summary>
        /// <value>The course name.</value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the course description.
        /// </summary>
        /// <value>The course description.</value>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the course thumbnail URL.
        /// </summary>
        /// <value>The course thumbnail URL.</value>
        public string Logo { get; set; }

        /// <summary>
        /// Gets or sets the parent category name.
        /// </summary>
        /// <value>The parent category name.</value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ParentName { get; set; }

        /// <summary>
        /// Gets or sets the localized parent category names.
        /// </summary>
        /// <value>
        /// The localized parent category names.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string LocalizedParentNames { get; set; }

        /// <summary>
        /// Gets or sets the default language code of parent category.
        /// </summary>
        /// <value>
        /// The default language code of parent category.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ParentDefaultLanguageCode { get; set; }

        /// <summary>
        /// Gets or sets the course enrollment type.
        /// </summary>
        /// <value>The course enrollment type.</value>
        public int EnrollmentType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether certificate is enabled for this course.
        /// </summary>
        /// <value>The flag indicating whether certificate is enabled for this course.</value>
        public bool IsCertificate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether Order restriction is enabled or not.
        /// </summary>
        /// <value>The flag indicating learning flow type.</value>
        public bool LearningFlowType { get; set; }

        /// <summary>
        /// Gets or sets the course certificate template identifier.
        /// </summary>
        /// <value>The course certificate template identifier.</value>
        public int CertificateTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the number of published lessons of the course.
        /// </summary>
        /// <value>The number of published lessons.</value>
        public int NumPublishedLessons { get; set; }

        /// <summary>
        /// Gets or sets the number of published quizes of the course.
        /// </summary>
        /// <value>The number of published quizes.</value>
        public int NumPublishedKCs { get; set; }

        /// <summary>
        /// Gets or sets the Course Organization Identifier.
        /// </summary>
        /// <value>The Organization Identifier.</value>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the Course Organization Name
        /// </summary>
        /// <value>
        /// The Course Organization Name
        /// </value>
        public string OrganizationName { get; set; }

        /// <summary>
        /// Gets or sets the import content type
        /// </summary>
        /// <value>
        /// The import course content type, it is used to define if course is imported from the external content provider or not,
        /// if course it imported then from which content provider it is imported.
        /// </value>
        public ImportContentType ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets the import content URL.
        /// </summary>
        /// <value>
        /// The import content URl, if import content type value is set to the external content provider and there if that external course provider provides course in form of URL then 
        /// this field will be holding that URL.
        /// </value>
        public string ImportContentURL { get; set; }

        /// <summary>
        /// Gets or sets the URL of the feedback form
        /// </summary>
        /// <value>
        /// Feedback form URL
        /// </value>
        [JsonProperty(PropertyName = "FeedbackFormUrl", NullValueHandling = NullValueHandling.Ignore)]
        public string FeedbackFormUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has edit access.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance has edit access; otherwise, <c>false</c>.
        /// </value>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool HasEditAccess { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether Offline Sync is enabled for this course
        /// </summary>
        /// <value>
        /// <c>true</c> if OfflineSync is enabled; otherwise, <c>false</c>
        /// </value>
        [JsonProperty(PropertyName="OfflineSync")]
        public bool OfflineSync { get; set; }

        /// <summary>
        /// Gets or Sets the Summary Progress of the Course
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SummaryGenerationStatus { get; set; }
    }
}