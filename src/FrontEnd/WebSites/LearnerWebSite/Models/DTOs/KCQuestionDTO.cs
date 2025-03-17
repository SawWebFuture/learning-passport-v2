//-----------------------------------------------------------------------
// <copyright file="KCQuestionDTO.cs" company="Microsoft Corporation">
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
    /// The KC Question Data Transfer class
    /// </summary>
    [ProtoContract]
    public class KCQuestionDTO
    {
        /// <summary>
        /// Gets or sets the KC Question id
        /// </summary>
        public int KCQuestionId { get; set; }

        /// <summary>
        /// Gets or sets the KC id
        /// </summary>
        public int KCId { get; set; }

        /// <summary>
        /// Gets or sets the question id
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the questions for the KC
        /// </summary>
        public QuestionDTO Question { get; set; }
    }
}
