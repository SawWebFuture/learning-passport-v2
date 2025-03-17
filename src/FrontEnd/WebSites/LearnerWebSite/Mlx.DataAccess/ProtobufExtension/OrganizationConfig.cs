// ***********************************************************************
// <copyright file="OrganizationConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="OrganizationConfig"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "OrganizationID")]
    [ProtoPartialMember(2, "OrganizationCode")]
    [ProtoPartialMember(3, "Settings")]
    [ProtoPartialMember(4, "Idp")]
    [ProtoPartialMember(5, "CustomProfileFields")]
    [ProtoPartialMember(6, "CustomProfileFieldMigrated")]
    [ProtoPartialMember(7, "Version")]
    [ProtoPartialMember(8, "Organization")]
    public partial class OrganizationConfig
    {
    }
}
