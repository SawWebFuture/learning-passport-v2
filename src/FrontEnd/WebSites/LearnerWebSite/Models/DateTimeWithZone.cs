// ***********************************************************************
// <copyright file="DateTimeWithZone.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;

    /// <summary>
    /// Struct DateTimeWithZone
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1815:OverrideEqualsAndOperatorEqualsOnValueTypes", Justification = "Justified")]
    public struct DateTimeWithZone
    {
        /// <summary>
        /// The UTC date time
        /// </summary>
        private readonly DateTime utcDateTime;

        /// <summary>
        /// The time zone
        /// </summary>
        private readonly TimeZoneInfo timeZone;

        /// <summary>
        /// Initializes a new instance of the <see cref="DateTimeWithZone"/> struct.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <param name="format">The format.</param>
        public DateTimeWithZone(string dateTime, string format)
        {
            this.timeZone = TimeZoneInfo.Local;
            this.utcDateTime = TimeZoneInfo.ConvertTimeToUtc(DateTime.ParseExact(dateTime, format, System.Globalization.CultureInfo.InvariantCulture), this.timeZone);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DateTimeWithZone"/> struct.
        /// </summary>
        /// <param name="localTime">The local time.</param>
        public DateTimeWithZone(DateTime localTime)
        {
            this.timeZone = TimeZoneInfo.Local;
            this.utcDateTime = TimeZoneInfo.ConvertTimeToUtc(localTime, this.timeZone);
        }

        /// <summary>
        /// Gets the UTC time.
        /// </summary>
        /// <value>The UTC time.</value>
        public DateTime UtcTime
        {
            get
            {
                return this.utcDateTime;
            }
        }

        /// <summary>
        /// Gets the local time.
        /// </summary>
        /// <value>The local time.</value>
        public DateTime LocalTime
        {
            get
            {
                return TimeZoneInfo.ConvertTime(this.utcDateTime, this.timeZone);
            }
        }
    }
}
