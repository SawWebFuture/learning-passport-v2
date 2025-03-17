//-----------------------------------------------------------------------
// <copyright file="CourseStatusDTO.cs" company="Microsoft Corporation">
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
    /// The Course Status Data Transfer class
    /// </summary>
    [ProtoContract]
    public class CourseStatusDTO
    {
        /// <summary>
        /// Gets or sets the course status id
        /// </summary>
        public short CourseStatusID { get; set; }

        /// <summary>
        /// Gets or sets the course status name
        /// </summary>
        public string CourseStatusName { get; set; }

        /// <summary>
        /// Gets or sets the description of the course status
        /// </summary>
        public string CourseStatusDesc { get; set; }

        /// <summary>
        /// Gets or sets the create date time
        /// </summary>
        public System.DateTime CreateDatetime { get; set; }

        /// <summary>
        /// Gets or sets the changed date time
        /// </summary>
        public System.DateTime ChangeDatetime { get; set; }

        /// <summary>
        /// Gets or sets the user id of the course status creator
        /// </summary>
        public string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the user id of the course status updator
        /// </summary>
        public string UpdatedBy { get; set; }
    }
}
