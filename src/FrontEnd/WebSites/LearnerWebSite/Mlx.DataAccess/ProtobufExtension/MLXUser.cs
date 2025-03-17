// ***********************************************************************
// <copyright file="MLXUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="MLXUser"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "UserID")]
    [ProtoPartialMember(2, "SignInName")]
    [ProtoPartialMember(3, "CreateDatetime")]
    [ProtoPartialMember(4, "ChangeDatetime")]
    [ProtoPartialMember(5, "CreatedBy")]
    [ProtoPartialMember(6, "UpdatedBy")]
    [ProtoPartialMember(7, "UserToken")]
    [ProtoPartialMember(8, "EmailAddress")]
    [ProtoPartialMember(9, "FirstName")]
    [ProtoPartialMember(10, "LastName")]
    [ProtoPartialMember(11, "College")]
    [ProtoPartialMember(12, "IsActive")]
    [ProtoPartialMember(13, "OrganizationID")]
    [ProtoPartialMember(14, "RoleTypeBitMaskList")]
    [ProtoPartialMember(15, "Points")]
    [ProtoPartialMember(16, "AccessToken")]
    [ProtoPartialMember(17, "IsReferrer")]
    [ProtoPartialMember(18, "Phone")]
    [ProtoPartialMember(19, "StateName")]
    [ProtoPartialMember(20, "CityName")]
    [ProtoPartialMember(21, "CollegeId")]
    [ProtoPartialMember(22, "ProfilePicUrl")]
    [ProtoPartialMember(23, "IsComplete")]
    [ProtoPartialMember(24, "CustomProfileFields")]
    [ProtoPartialMember(25, "ObjectID")]
    [ProtoPartialMember(26, "ObjectType")]
    [ProtoPartialMember(27, "Uuid")]
    public partial class MLXUser
    {
    }
}
