// ***********************************************************************
// <copyright file="LearningPath.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="LearningPath"/> class for protobuf serealization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "LearningPathID")]
    [ProtoPartialMember(2, "Name")]
    [ProtoPartialMember(3, "Description")]
    [ProtoPartialMember(4, "IconFileURL")]
    [ProtoPartialMember(5, "OrderRestrictionEnabled")]
    [ProtoPartialMember(6, "CertificateStatus")]
    [ProtoPartialMember(7, "CertificateTemplateId")]
    [ProtoPartialMember(8, "OrgId")]
    [ProtoPartialMember(9, "EnrollmentType")]
    [ProtoPartialMember(10, "CreateDatetime")]
    [ProtoPartialMember(11, "ChangeDatetime")]
    [ProtoPartialMember(12, "CreatedBy")]
    [ProtoPartialMember(13, "UpdatedBy")]
    public partial class LearningPath
    {
    }
}
