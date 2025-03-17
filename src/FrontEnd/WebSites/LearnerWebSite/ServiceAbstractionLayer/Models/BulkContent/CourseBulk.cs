//-----------// ***********************************************************************
// <copyright file="CourseBulk.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models.BulkContent
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Newtonsoft.Json;

    /// <summary>
    /// Inheriting the CourseMetadata model and adding lists of lessons and quizzes
    /// </summary>
    public class CourseBulk : CourseMetadata
    {
        /// <summary>
        /// Gets or sets the content source type
        /// </summary>
        [DefaultValue(SourceType.Json)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate)]
        public SourceType ContentSource { get; set; }

        /// <summary>
        /// Gets or sets a List of all lesson objects containing required fields for adding a new lesson
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<LessonBulk> Lessons { get; set; }

        /// <summary>
        /// Gets or sets a List of all quiz objects containing required fields for adding a new quiz
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<KCBulk> Quizzes { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseBulk"/> class.
        /// $Parameterless$ Constructor for default instance creation
        /// </summary>
        public CourseBulk()
        {
            this.Lessons = new List<LessonBulk>();
            this.Quizzes = new List<KCBulk>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseBulk"/> class.
        /// Generic copy constructor for using values from Course entity.
        /// </summary>
        /// <param name="course">Course object of base class</param>
        /// <param name="includeUuid">If uuid field should be included in the CourseBulk object.</param>
        public CourseBulk(CourseDTO course, bool includeUuid = false)
        {
            // Replace semicolon with underscore, as its not supported for windows folder nameds
            this.CourseName = course.CourseName ?? course.CourseName.Replace(';', '_');
            this.CourseDesc = course.Description;
            this.ImgUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(course.CourseIconFileURL);
            this.CourseRegistrationFlow = (CourseRegistrationFlow)course.CourseRegistrationFlow;
            this.CertificateStatus = (CertificateStatus)course.CertificateStatus;

            // TODO, update the below 2 lines once we support bulk download of courses with translations
            if (ConfigHelper.OfflineCloud)
            {
                if (Enum.TryParse<ContentLanguage>(course.ContentLanguage.ToString(), out ContentLanguage contentLanguage))
                {
                    this.ContentLanguage = contentLanguage.ToString().Replace("_", "-");
                }
            }
            else
            {
                this.ContentLanguage = Commons.Constants.DefaultLanguage.Replace("_", "-");
            }

            this.ParentCourseId = 0;
            this.LearningFlowType = ((byte)course.LearningFlowType) == 0 ? LearningFlowType.LearningFlowUnorderedType : LearningFlowType.LearningFlowOrderedType;

            // this is only included for content sync flow where we need uuid of course and parent to be present on the edge devices as well.
            this.Uuid = includeUuid ? course.Uuid?.ToString() : null;
            this.ParentCourseUUId = includeUuid ? course.ParentCourseUUId?.ToString() : null;
        }

        /// <summary>
        /// Creates shallow copy of current object.
        /// </summary>
        /// <returns>Cloned CourseBulk object.</returns>
        public CourseBulk ShallowCopy()
        {
            return (CourseBulk)this.MemberwiseClone();
        }
    }
}