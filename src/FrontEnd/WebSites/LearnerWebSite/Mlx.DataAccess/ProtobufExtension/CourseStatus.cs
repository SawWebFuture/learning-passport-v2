// ***********************************************************************
// <copyright file="CourseStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="CourseStatus"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "CourseStatusID")]
    [ProtoPartialMember(2, "CourseStatusName")]
    [ProtoPartialMember(3, "CourseStatusDesc")]
    [ProtoPartialMember(4, "CreateDatetime")]
    [ProtoPartialMember(5, "ChangeDatetime")]
    [ProtoPartialMember(6, "CreatedBy")]
    [ProtoPartialMember(7, "UpdatedBy")]
    public partial class CourseStatus
    {
    }
}
