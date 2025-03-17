// <copyright file="ActiveMediaJobEncodingStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
using System.Runtime.Serialization;

namespace Microsoft.Learning.Mlx.Models.Enums
{
    /// <summary>
    /// Active media job encoding status enum.
    /// </summary>
    public enum ActiveMediaJobEncodingStatus
    {
        /// <summary>
        /// The creation of the encoding job has been queued, but there is no instance yet
        /// </summary>
        [EnumMember(Value = "QUEUED")]
        QUEUED,
        
        /// <summary>
        /// The encoding job is running
        /// </summary>
        [EnumMember(Value = "RUNNING")]
        RUNNING,

        /// <summary>
        /// The encoding job has finished
        /// </summary>
        [EnumMember(Value = "FINISHED")]
        FINISHED,

        /// <summary>
        /// The encoding job has finished with error
        /// </summary>
        [EnumMember(Value = "ERROR")]
        ERROR,

        /// <summary>
        /// The encoding job has failed but is pending retry
        /// </summary>
        [EnumMember(Value = "PENDING_RETRY")]
        PENDING_RETRY,
    }
}
