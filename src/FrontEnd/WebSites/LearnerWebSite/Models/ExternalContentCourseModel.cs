//-------------------------------------------------------------------------------------
// <copyright file="ExternalContentCourseModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using Microsoft.Azure.Cosmos.Table;
    using ProtoBuf;

    /// <summary>
    /// External digital content course model.
    /// </summary>
    [ProtoContract]
    public class ExternalContentCourseModel : TableEntity
    {
        /// <summary>
        /// Gets or sets the content provider Id.
        /// </summary>
        /// <value>
        /// The external content provider Id.
        /// </value>
        [ProtoMember(1)]
        public int ContentProviderId { get; set; }

        /// <summary>
        /// Gets or sets the course name.
        /// </summary>
        /// <value>
        /// The external content provider name.
        /// </value>
        [ProtoMember(2)]
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the course zip URL.
        /// </summary>
        /// <value>
        /// The course zip URL.
        /// </value>
        [ProtoMember(3)]
        public string CourseURL { get; set; }

        /// <summary>
        /// Gets or sets logo URL.
        /// </summary>
        /// <value>
        /// The logo URL.
        /// </value>
        [ProtoMember(4)]
        public string LogoURL { get; set; }

        /// <summary>
        /// Gets or sets course description.
        /// </summary>
        /// <value>
        /// The course description.
        /// </value>
        [ProtoMember(5)]
        public string CourseDescription { get; set; }

        /// <summary>
        /// Gets or sets duration in minutes for course.
        /// </summary>
        /// <value>
        /// The duration in minutes for course.
        /// </value>
        [ProtoMember(6)]
        public int CourseDuration { get; set; }
    }
}