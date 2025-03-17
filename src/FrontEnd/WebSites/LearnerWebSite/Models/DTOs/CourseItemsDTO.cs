//-----------------------------------------------------------------------
// <copyright file="CourseItemsDTO.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;
    using ProtoBuf;

    /// <summary>
    /// The Course Items Data Transfer class
    /// </summary>
    [ProtoContract]
    public class CourseItemsDTO
    {
        /// <summary>
        /// Gets or sets the course item id
        /// </summary>
        public int CourseItemId { get; set; }

        /// <summary>
        /// Gets or sets the course id
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether the item is published
        /// </summary>
        public bool IsPublished { get; set; }

        /// <summary>
        /// Gets or sets the flag indicating whether the item is a child item
        /// </summary>
        public bool IsChild { get; set; }

        /// <summary>
        /// Gets or sets the uuid
        /// </summary>
        public Guid? Uuid { get; set; }

        /// <summary>
        /// Gets or sets the lesson for the item
        /// </summary>
        public ICollection<LessonDTO> Lesson { get; set; }

        /// <summary>
        /// Gets or sets the Kcs for the item
        /// </summary>
        public ICollection<KCDTO> KC { get; set; }
    }
}
