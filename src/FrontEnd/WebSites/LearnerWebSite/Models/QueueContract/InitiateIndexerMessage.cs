// <copyright file="InitiateIndexerMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    /// <summary>
    /// Indexing Summarizable Documents Queue Message Contract
    /// </summary>
    public class InitiateIndexerMessage
    {
        /// <summary>
        /// Gets or Sets message creation date time
        /// </summary>
        public DateTimeOffset MessageCreationDateTime { get; set; }
    }
}
