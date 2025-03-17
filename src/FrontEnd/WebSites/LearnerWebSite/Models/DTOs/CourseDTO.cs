//-----------------------------------------------------------------------
// <copyright file="CourseDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using ProtoBuf;

    /// <summary>
    /// The Course Data Transfer class
    /// </summary>
    [ProtoContract]
    public class CourseDTO : BaseDTO
    {
        /// <summary>
        /// Gets or sets the course status id
        /// </summary>
        public short? CourseStatusID { get; set; }

        /// <summary>
        /// Gets or sets the Url of the course icon
        /// </summary>
        public string CourseIconFileURL { get; set; }

        /// <summary>
        /// Gets or sets the course id
        /// </summary>
        public int CourseID { get; set; }

        /// <summary>
        /// Gets or sets the master course id
        /// </summary>
        public int? MasterCourseID { get; set; }

        /// <summary>
        /// Gets or sets the description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the course start date
        /// </summary>
        public DateTime? CourseStartDate { get; set; }

        /// <summary>
        /// Gets or sets the course end date
        /// </summary>
        public DateTime? CourseEndDate { get; set; }

        /// <summary>
        /// Gets or sets the course name
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the reg code
        /// </summary>
        public string RegCode { get; set; }

        /// <summary>
        /// Gets or sets the course registration flow
        /// </summary>
        public byte CourseRegistrationFlow { get; set; }

        /// <summary>
        /// Gets or sets the certificate status
        /// </summary>
        public byte CertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets a flag indicating whether the course is published
        /// </summary>
        public bool IsPublished { get; set; }

        /// <summary>
        /// Gets or sets the number of published lessons
        /// </summary>
        public short NumPublishedLessons { get; set; }

        /// <summary>
        /// Gets or sets the number of published KCs
        /// </summary>
        public short NumPublishedKCs { get; set; }

        /// <summary>
        /// Gets or sets the number of course enrollments
        /// </summary>
        public int NumCourseEnrollments { get; set; }

        /// <summary>
        /// Gets or sets the number of course completions
        /// </summary>
        public int NumCourseCompletions { get; set; }

        /// <summary>
        /// Gets or sets the learning flow type
        /// </summary>
        public byte LearningFlowType { get; set; }

        /// <summary>
        /// Gets or sets the row version
        /// </summary>
        public byte[] RowVersion { get; set; }

        /// <summary>
        /// Gets or sets the certificate template id
        /// </summary>
        public int CertificateTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the Organization Id
        /// </summary>
        public int OrgId { get; set; }

        /// <summary>
        /// Gets or sets the feedback form Url
        /// </summary>
        public string FeedbackFormURL { get; set; }

        /// <summary>
        /// Gets or sets the content language
        /// </summary>
        public int ContentLanguage { get; set; }

        /// <summary>
        /// Gets or sets the parent course id
        /// </summary>
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the parent course UUId
        /// </summary>
        public Guid? ParentCourseUUId { get; set; }

        /// <summary>
        /// Gets or sets the content type of the imported course
        /// </summary>
        public int ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets the Url of the imported course
        /// </summary>
        public string ImportContentURL { get; set; }

        /// <summary>
        /// Gets or sets the uuid
        /// </summary>
        public Guid? Uuid { get; set; }

        /// <summary>
        /// Gets or sets the course items
        /// </summary>
        public ICollection<CourseItemsDTO> CourseItems { get; set; }

        /// <summary>
        /// Gets or sets the course status
        /// </summary>
        public CourseStatusDTO CourseStatus { get; set; }

        /// <summary>
        /// Gets or sets the flag for offline synchronization
        /// </summary>
        public bool OfflineSync { get; set; }

        /// <summary>
        /// Gets or Sets the Summary Progress
        /// </summary>
        public int SummaryGenerationStatus { get; set; }
    }
}
