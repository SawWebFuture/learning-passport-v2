// ***********************************************************************
// <copyright file="Lesson.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DataAccess.Entities
{
    using ProtoBuf;

    /// <summary>
    /// Extension for <see cref="Lesson"/> class for protobuf serialization.
    /// </summary>
    [ProtoContract]
    [ProtoPartialMember(1, "LessonId")]
    [ProtoPartialMember(2, "AuthorId")]
    [ProtoPartialMember(3, "Title")]
    [ProtoPartialMember(4, "Description")]
    [ProtoPartialMember(5, "Url")]
    [ProtoPartialMember(6, "DownloadUrl")]
    [ProtoPartialMember(7, "ThumbnailUrl")]
    [ProtoPartialMember(8, "TotalDuration")]
    [ProtoPartialMember(9, "Tags")]
    [ProtoPartialMember(10, "VideoAsset")]
    [ProtoPartialMember(11, "IsProtected")]
    [ProtoPartialMember(12, "RowVersion")]
    [ProtoPartialMember(13, "FileType")]
    [ProtoPartialMember(14, "CourseItemId")]
    [ProtoPartialMember(15, "VideoTextTracks")]
    [ProtoPartialMember(16, "LessonType")]
    [ProtoPartialMember(17, "FileExtension")]
    [ProtoPartialMember(18, "Uuid")]
    [ProtoPartialMember(19, "Metadata")]
    [ProtoPartialMember(20, "AlternativeMediaId")]
    [ProtoPartialMember(21, "SummaryGenerationStatus")]
    [ProtoPartialMember(22, "SummaryUrl")]
    [ProtoPartialMember(23, "VideoIndexerVideoId")]
    [ProtoPartialMember(24, "PlaybackUrl")]
    public partial class Lesson
    {
    }
}
