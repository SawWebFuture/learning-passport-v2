// ***********************************************************************
// <copyright file="Course.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="Course"/> class for protobuf serealization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "CreateDatetime")]
    [ProtoPartialMember(2, "ChangeDatetime")]
    [ProtoPartialMember(3, "CreatedBy")]
    [ProtoPartialMember(4, "UpdatedBy")]
    [ProtoPartialMember(5, "CourseStatusID")]
    [ProtoPartialMember(6, "CourseIconFileURL")]
    [ProtoPartialMember(7, "CourseID")]
    [ProtoPartialMember(8, "Description")]
    [ProtoPartialMember(9, "CourseStartDate")]
    [ProtoPartialMember(10, "CourseEndDate")]
    [ProtoPartialMember(11, "CourseName")]
    [ProtoPartialMember(12, "RegCode")]
    [ProtoPartialMember(13, "CourseRegistrationFlow")]
    [ProtoPartialMember(14, "CertificateStatus")]
    [ProtoPartialMember(15, "IsPublished")]
    [ProtoPartialMember(16, "NumPublishedLessons")]
    [ProtoPartialMember(17, "NumPublishedKCs")]
    [ProtoPartialMember(18, "NumCourseEnrollments")]
    [ProtoPartialMember(19, "NumCourseCompletions")]
    [ProtoPartialMember(20, "LearningFlowType")]
    [ProtoPartialMember(21, "RowVersion")]
    [ProtoPartialMember(22, "CertificateTemplateId")]
    [ProtoPartialMember(23, "OrgId")]
    [ProtoPartialMember(24, "FeedbackFormURL")]
    [ProtoPartialMember(25, "ContentLanguage")]
    [ProtoPartialMember(26, "ParentCourseId")]
    [ProtoPartialMember(27, "CourseItems")]
    [ProtoPartialMember(28, "CourseStatus")]
    [ProtoPartialMember(29, "ImportContentType")]
    [ProtoPartialMember(30, "ImportContentURL")]
    [ProtoPartialMember(31, "Uuid")]
    [ProtoPartialMember(32, "OfflineSync")]
    [ProtoPartialMember(33, "SummaryGenerationStatus")]
    public partial class Course
    {
    }
}
