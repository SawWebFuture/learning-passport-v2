// ***********************************************************************
// <copyright file="OrganizationConfigNew.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="OrganizationConfigNew"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "OrganizationID")]
    [ProtoPartialMember(2, "CustomProfileFields")]
    [ProtoPartialMember(3, "CustomProfileFieldsV3")]
    public partial class OrganizationConfigNew
    {
    }
}
