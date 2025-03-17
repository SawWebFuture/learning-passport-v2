// ***********************************************************************
// <copyright file="CourseItems.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="CourseItems"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "CourseItemId")]
    [ProtoPartialMember(2, "CourseId")]
    [ProtoPartialMember(3, "DisplayOrder")]
    [ProtoPartialMember(4, "IsPublished")]
    [ProtoPartialMember(5, "IsChild")]
    [ProtoPartialMember(6, "Lesson")]
    [ProtoPartialMember(7, "KC")]
    [ProtoPartialMember(8, "Uuid")]
    public partial class CourseItems
    {
    }
}
