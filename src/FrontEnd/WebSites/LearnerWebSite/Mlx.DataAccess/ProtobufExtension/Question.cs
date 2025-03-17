// ***********************************************************************
// <copyright file="Question.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="Question"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "QuestionId")]
    [ProtoPartialMember(2, "AuthorId")]
    [ProtoPartialMember(3, "QuestionTypeId")]
    [ProtoPartialMember(4, "CreateDatetime")]
    [ProtoPartialMember(5, "QuestionContent")]
    [ProtoPartialMember(6, "Answer")]
    [ProtoPartialMember(7, "AnswerOptions")]
    [ProtoPartialMember(8, "AnswerComments")]
    [ProtoPartialMember(9, "UsageCount")]
    [ProtoPartialMember(10, "IsShuffleAnswers")]
    [ProtoPartialMember(11, "Weightage")]
    [ProtoPartialMember(12, "Uuid")]
    [ProtoPartialMember(13, "AdditionalInfo")]
    public partial class Question
    {
    }
}
