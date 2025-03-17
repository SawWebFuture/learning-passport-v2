//-----------------------------------------------------------------------
// <copyright file="BaseDTO.cs" company="Microsoft Corporation">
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
    /// The Base Data Transfer class
    /// </summary>
    [ProtoContract]
    public class BaseDTO
    {
        /// <summary>
        /// Gets or sets the create date time
        /// </summary>
        public System.DateTime CreateDatetime { get; set; }

        /// <summary>
        /// Gets or sets the changed date time
        /// </summary>
        public System.DateTime ChangeDatetime { get; set; }

        /// <summary>
        /// Gets or sets the user id of the creator
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the user id of the updator
        /// </summary>
        [ProtoMember(4)]
        public int UpdatedBy { get; set; }
    }
}
