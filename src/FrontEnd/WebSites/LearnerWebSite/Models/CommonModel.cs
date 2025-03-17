// <copyright file="CommonModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using Microsoft.Learning.Mlx.Models.Enums;
    using ProtoBuf;

    /// <summary>
    /// Common Model class.
    /// </summary>
    [ProtoContract]
    public class CommonModel
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        [ProtoMember(1)]
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the parent identifier.
        /// </summary>
        /// <value>The parent identifier.</value>
        [ProtoMember(2)]
        public int ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Parent Name.
        /// </summary>
        /// <value>The Parent Name.</value>
        [ProtoMember(3)]
        public string ParentName { get; set; }

        /// <summary>
        /// Gets or sets the Parent description.
        /// </summary>
        /// <value>
        /// The Parent description.
        /// </value>
        [ProtoMember(4)]
        public string ParentDescription { get; set; }

        /// <summary>
        /// Gets or sets the Parent logo.
        /// </summary>
        /// <value>
        /// The Parent logo.
        /// </value>
        [ProtoMember(5)]
        public string ParentLogo { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>The name.</value>
        [ProtoMember(6)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        /// <value>
        /// The description.
        /// </value>
        [ProtoMember(7)]
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the logo.
        /// </summary>
        /// <value>
        /// The logo.
        /// </value>
        [ProtoMember(8)]
        public string Logo { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is registered.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is registered; otherwise, <c>false</c>.
        /// </value>
        [ProtoMember(9)]
        public bool IsRegistered { get; set; }

        /// <summary>
        /// Gets or sets the completion percentage.
        /// </summary>
        /// <value>
        /// The completion percentage.
        /// </value>
        [ProtoMember(10)]
        public double CompletionPercentage { get; set; }

        /// <summary>
        /// Gets or sets the Enrollment Type.
        /// </summary>
        /// <value>
        /// The Enrollment Type.
        /// </value>
        [ProtoMember(11)]
        public int EnrollmentType { get; set; }

        /// <summary>
        /// Gets or sets the number of child items
        /// </summary>
        /// <value>
        /// Number of course items in the course
        /// </value>
        [ProtoMember(12)]
        public int ChildCount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is certificate.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is certificate; otherwise, <c>false</c>.
        /// </value>
        [ProtoMember(13)]
        public bool IsCertificate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is Sequence Learning.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is Sequence Learning; otherwise, <c>false</c>.
        /// </value>
        [ProtoMember(14)]
        public bool LearningFlowType { get; set; }

        /// <summary>
        /// Gets or sets the custom certificate template data
        /// </summary>
        [ProtoMember(15)]
        public int CertificateTemplateId { get; set; }

        /// <summary>
        /// Gets or sets the id of last seen lesson.
        /// </summary>
        /// <value>The id of the last seen lesson in the course</value>
        [ProtoMember(16)]
        public int? LastLessonID { get; set; }

        /// <summary>
        /// Gets or sets the certificate status.
        /// </summary>
        /// <value>The Certificate Status.</value>
        [ProtoMember(17)]
        public int CertificateStatus { get; set; }

        /// <summary>
        /// Gets or sets the date of completion of course.
        /// </summary>
        /// <value>The date of completion of course</value>
        [ProtoMember(18)]
        public DateTime? CourseEndDateTime { get; set; }

        /// <summary>
        /// Gets or sets the priority of course.
        /// </summary>
        /// <value>The priority of course</value>
        [ProtoMember(19)]
        public CoursePriority Priority { get; set; }

        /// <summary>
        /// Gets or sets the parent course Id of course.
        /// </summary>
        /// <value>The parent course Id of course</value>
        [ProtoMember(20)]
        public int ParentCourseId { get; set; }

        /// <summary>
        /// Gets or sets the content language of course.
        /// </summary>
        /// <value>The content language of course</value>
        [ProtoMember(21)]
        public string ContentLanguage { get; set; }

        /// <summary>
        /// Gets or sets the number of published lessons of a course.
        /// </summary>
        /// <value>The  number of published lessons of a course.</value>
        [ProtoMember(22)]
        public int NumPublishedLessons { get; set; }

        /// <summary>
        /// Gets or sets the number of published quizes of a course.
        /// </summary>
        /// <value>The number of published quizes of a course.</value>
        [ProtoMember(23)]
        public int NumPublishedKCs { get; set; }

        /// <summary>
        /// Gets or sets the URL for the feedback form.
        /// </summary>
        /// <value>
        /// URL of the feedback form
        /// </value>
        [ProtoMember(24)]
        public string FeedbackFormURL { get; set; }

        /// <summary>
        /// Gets or sets The Import content type, this indicates if course is imported from the external content provider or not, if yes 
        /// then which content provider.
        /// </summary>
        /// <value>
        /// Import content type
        /// </value>
        [ProtoMember(25)]
        public ImportContentType ImportContentType { get; set; }

        /// <summary>
        /// Gets or sets The Import content URL, if course is imported from the external content provider and content provider 
        /// supports course URL then this field will be populated for the course.
        /// </summary>
        /// <value>
        /// Import content URL.
        /// </value>
        [ProtoMember(26)]
        public string ImportContentURL { get; set; }

        /// <summary>
        /// Gets or sets the learning path name.
        /// </summary>
        /// <value>
        /// learning path name
        /// </value>
        [ProtoMember(27)]
        public string LearningPathName { get; set; }

        /// <summary>
        /// Gets or sets the learning path description.
        /// </summary>
        /// <value>
        /// learning path description
        /// </value>
        [ProtoMember(28)]
        public string LearningPathDescription { get; set; }

        /// <summary>
        /// Gets or sets the learning path logo.
        /// </summary>
        /// <value>
        /// learning path logo
        /// </value>
        [ProtoMember(29)]
        public string LearningPathLogo { get; set; }

        /// <summary>
        /// Gets or sets the learning order resriction.
        /// </summary>
        /// <value>
        /// learning path order restriction
        /// </value>
        [ProtoMember(30)]
        public bool LearningPathOrderRestricted { get; set; }

        /// <summary>
        /// Gets or sets the learning path course display order.
        /// </summary>
        /// <value>
        /// learning path course display order
        /// </value>
        [ProtoMember(31)]
        public int CourseDisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the course icon file url.
        /// </summary>
        /// <value>
        /// Course icon file url
        /// </value>
        [ProtoMember(32)]
        public string CourseIconFileURL { get; set; }

        /// <summary>
        /// Gets or sets the localized parent names.
        /// </summary>
        /// <value>
        /// The localized parent names.
        /// </value>
        [ProtoMember(33)]
        public string LocalizedParentNames { get; set; }

        /// <summary>
        /// Gets or sets the parent default language code.
        /// </summary>
        /// <value>
        /// The parent default language code.
        /// </value>
        [ProtoMember(34)]
        public string ParentDefaultLanguageCode { get; set; }

        /// <summary>
        /// Overridden equals method for object comparison.
        /// </summary>
        /// <param name="obj">The second object.</param>
        /// <returns>Returns true if both the object are equal</returns>
        public override bool Equals(object obj)
        {
            var model = obj as CommonModel;
            return model != null && this.Id == model.Id;
        }

        /// <summary>
        /// Overridden HashCode method for object comparison.
        /// </summary>
        /// <returns>Returns the hash code of the object</returns>
        public override int GetHashCode()
        {
            return this.Id.GetHashCode();
        }
    }
}
