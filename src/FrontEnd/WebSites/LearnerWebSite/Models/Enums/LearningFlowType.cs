// ***********************************************************************
// <copyright file="LearningFlowType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Enumeration for Course Learning Flow Type
    /// </summary>
    public enum LearningFlowType : byte
    {
        /// <summary>
        /// Force Ordering disabled
        /// </summary>
        [Description("Force Ordering disabled for course")]
        LearningFlowUnorderedType = 0,

        /// <summary>
        /// Force Ordering enabled
        /// </summary>
        [Description("Force Ordering enabled for course")]
        LearningFlowOrderedType = 1,
    }
}