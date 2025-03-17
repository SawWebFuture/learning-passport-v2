// <copyright file="ServiceEventType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.Enums
{
    /// <summary>
    /// Enumeration for service level events that need to be
    /// tracked within application insights
    /// </summary>
    public enum ServiceEventType
    {
        /// <summary>
        /// Telemetry event for signalling completion of
        /// List My Enrolled Courses action
        /// </summary>
        ListEnrolledCourses = 0
    }
}
