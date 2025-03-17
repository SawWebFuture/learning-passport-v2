// ***********************************************************************
// <copyright file="CourseMetadata.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;
    using Newtonsoft.Json;

    /// <summary>
    /// Class Course Meta data.
    /// </summary>
    public class CourseMetadata
    {
        /// <summary>
        /// Gets or sets the name of the course.
        /// </summary>
        /// <value>The name of the course.</value>
        [JsonProperty(Required = Required.Always)]
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the language of the course content.
        /// </summary>
        /// <value>The language of the course content.</value>
        [JsonProperty(Required = Required.Always)]
        public string ContentLanguage { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id of the course.
        /// </summary>
        /// <value>The parent course Id of the course.</value>
        [JsonProperty(Required = Required.Always)]
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the course DESC.
        /// </summary>
        /// <value>The course DESC.</value>
        [DefaultValue("")]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public string CourseDesc { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Parent Course UUID.
        /// </summary>
        /// <value>The parent course UUID.</value>
        public string ParentCourseUUId { get; set; }

        /// <summary>
        /// Gets or sets the authors.
        /// </summary>
        /// <value>The authors.</value>
        public string Authors { get; set; }

        /// <summary>
        /// Gets or sets the LYNC.
        /// </summary>
        /// <value>The LYNC.</value>
        public string Lync { get; set; }

        /// <summary>
        /// Gets or sets the skype.
        /// </summary>
        /// <value>The skype.</value>
        public string Skype { get; set; }

        /// <summary>
        /// Gets or sets the start date.
        /// </summary>
        /// <value>The start date.</value>
        public string StartDate { get; set; }

        /// <summary>
        /// Gets or sets the end date.
        /// </summary>
        /// <value>The end date.</value>
        public string EndDate { get; set; }

        /// <summary>
        /// Gets or sets the IMG URL.
        /// </summary>
        /// <value>The IMG URL.</value>
        public string ImgUrl { get; set; }

        /// <summary>
        /// Gets or sets the REG code.
        /// </summary>
        /// <value>The REG code.</value>
        public string RegCode { get; set; }

        /// <summary>
        /// Gets or sets the tags.
        /// </summary>
        /// <value>The tags.</value>
        public string Tags { get; set; }

        /// <summary>
        /// Gets or sets the CourseRegistrationFlow.
        /// </summary>
        /// <value>The CourseRegistrationFlow.</value>
        [DefaultValue(CourseRegistrationFlow.SelfSignup)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public CourseRegistrationFlow CourseRegistrationFlow { get; set; } = CourseRegistrationFlow.SelfSignup;

        /// <summary>
        /// Gets or sets a value indicating whether [certificate status].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [certificate status]; otherwise, <c>false</c>.
        /// </value>
        [DefaultValue(CertificateStatus.NotApplicable)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public CertificateStatus CertificateStatus { get; set; } = CertificateStatus.NotApplicable;

        /// <summary>
        /// Gets or sets a value indicating whether [LearningFlowType status].
        /// </summary>
        /// <value>
        ///   <c>LearningFlowOrderedType</c> if [LearningFlowType status]; otherwise, <c>LearningFlowUnorderedType</c>.
        /// </value>
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public LearningFlowType LearningFlowType { get; set; } = LearningFlowType.LearningFlowUnorderedType;

        /// <summary>
        /// Gets or sets the certificate template Id for the course.
        /// </summary>
        /// <value>
        /// The certificate template identifier.
        /// </value>
        public int CertificateTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the organization id for the course.
        /// </summary>
        /// <value>
        /// The organization identifier.
        /// </value>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the imported content type, this indicates if course was imported from the external content provider or course was uploaded by administrator
        /// , default value of the imported content type is Upload by file. Same enum is used for making decision of how course should be imported, which course import handler should be called etc.
        /// </summary>
        /// <value>
        /// Import content type.
        /// </value>
        public ImportContentType ImportContentType { get; set; } = ImportContentType.UploadCoursesByFile;

        /// <summary>
        /// Gets or sets the imported content url, field will be empty or null for the courses uploaded by administrator.
        /// There will be URL of external content, if course is imported from the external content provider. For now we just have one external content provider who will be using this field.
        /// </summary>
        /// <value>
        /// Imported content URL.
        /// </value>
        public string ImportContentURL { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the URL of the feedback form
        /// </summary>
        /// <value>
        /// Feedback form URL
        /// </value>
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
        public string FeedbackFormUrl { get; set; }

        /// <summary>
        /// Universal GUID for the course, used when the content is re-uploaded on the edge device.
        /// </summary>
        public string Uuid { get; set; }

        /// <summary>
        /// Flag indicating whether course is to be synchronized on edge devices. Default value is true
        /// </summary>
        public bool OfflineSync { get; set; }
    }
}