// ***********************************************************************
// <copyright file="Organization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="Organization"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "OrganizationID")]
    [ProtoPartialMember(2, "OrganizationName")]
    [ProtoPartialMember(3, "OrganizationDesc")]
    [ProtoPartialMember(4, "CreateDatetime")]
    [ProtoPartialMember(5, "ChangeDatetime")]
    [ProtoPartialMember(6, "CreatedBy")]
    [ProtoPartialMember(7, "UpdatedBy")]
    [ProtoPartialMember(8, "Url")]
    [ProtoPartialMember(9, "Logo")]
    public partial class Organization
    {
    }
}
