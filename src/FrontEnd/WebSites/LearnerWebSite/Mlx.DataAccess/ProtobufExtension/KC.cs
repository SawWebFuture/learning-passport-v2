// ***********************************************************************
// <copyright file="KC.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="KC"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "KCId")]
    [ProtoPartialMember(2, "AuthorId")]
    [ProtoPartialMember(3, "TotalScore")]
    [ProtoPartialMember(4, "TotalQuestions")]
    [ProtoPartialMember(5, "CreatedDatetime")]
    [ProtoPartialMember(6, "StartDatetime")]
    [ProtoPartialMember(7, "EndDatetime")]
    [ProtoPartialMember(8, "Title")]
    [ProtoPartialMember(9, "Description")]
    [ProtoPartialMember(10, "IsExamMode")]
    [ProtoPartialMember(11, "IsShuffleQuestions")]
    [ProtoPartialMember(12, "MaxQuestionsOnShuffle")]
    [ProtoPartialMember(13, "IsCertificationKc")]
    [ProtoPartialMember(14, "IsAnswerCorrectnessHidden")]
    [ProtoPartialMember(15, "MessageOnQuizEnd")]
    [ProtoPartialMember(16, "ReminderBeforeDays")]
    [ProtoPartialMember(17, "IsSurvey")]
    [ProtoPartialMember(18, "CourseItemId")]
    [ProtoPartialMember(19, "QuizType")]
    [ProtoPartialMember(20, "PassingPercent")]
    [ProtoPartialMember(21, "NumOfAttempts")]
    [ProtoPartialMember(22, "Uuid")]
    [ProtoPartialMember(23, "KCQuestion")]
    public partial class KC
    {
    }
}
