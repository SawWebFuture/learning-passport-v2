// <copyright file="EventType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Models.EventType
{
    /// <summary>
    /// Enum for sending events.
    /// </summary>
    public class EventType
    {
        /// <summary>
        /// Course events related enum.
        /// </summary>
        public enum Course
        {
            /// <summary>
            /// The course start enum
            /// </summary>
            COURSE_START = 0,

            /// <summary>
            /// The module completion eum
            /// </summary>
            MODULE_COMPLETION = 1,

            /// <summary>
            /// The course completion enum
            /// </summary>
            COURSE_COMPLETION = 2,
        }

        /// <summary>
        /// User events related enum.
        /// </summary>
        public enum User
        {
            /// <summary>
            /// The login enum
            /// </summary>
            LOGIN = 0,
        }

        /// <summary>
        /// User events related enum.
        /// </summary>
        public enum PageView
        {
            /// <summary>
            /// The home page view enum
            /// </summary>
            HOME_PAGE_VIEW = 0,
        }
    }
}
