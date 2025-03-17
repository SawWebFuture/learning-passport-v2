// ***********************************************************************
// <copyright file="KCQuestion.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="KCQuestion"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "KCQuestionId")]
    [ProtoPartialMember(2, "KCId")]
    [ProtoPartialMember(3, "QuestionId")]
    [ProtoPartialMember(4, "DisplayOrder")]
    [ProtoPartialMember(5, "Question")]
    public partial class KCQuestion
    {
    }
}
