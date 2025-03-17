// ***********************************************************************
// <copyright file="CoursePriority.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models.Enums
{
    using System.Xml.Serialization;

    /// <summary>
    /// Enum for the course priority.
    /// </summary>
    public enum CoursePriority
    {
        /// <summary>
        /// Default Priority
        /// </summary>
        [XmlEnum("0")]
        Default,

        /// <summary>
        /// Low priority
        /// </summary>
        [XmlEnum("1")]
        Optional,

        /// <summary>
        /// High priority
        /// </summary>
        [XmlEnum("2")]
        Recommended,

        /// <summary>
        /// Critical priority
        /// </summary>
        [XmlEnum("3")]
        Required
    }
}
