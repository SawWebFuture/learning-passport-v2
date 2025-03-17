// ***********************************************************************
// <copyright file="CompensationRanges.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    /// <summary>
    /// Defines the <see cref="CompensationRanges" />
    /// </summary>
    public class CompensationRanges
    {
        /// <summary>
        /// Gets or sets the Period
        /// </summary>
        public string Period { get; set; }

        /// <summary>
        /// Gets or sets the Type
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// Gets or sets the LowEndResult
        /// </summary>
        public LowEnd LowEndResult { get; set; }

        /// <summary>
        /// Gets or sets the HighEndResult
        /// </summary>
        public HighEnd HighEndResult { get; set; }

        /// <summary>
        /// Defines the <see cref="LowEnd" />
        /// </summary>
        public class LowEnd
        {
            /// <summary>
            /// Gets or sets the Amount
            /// </summary>
            public string Amount { get; set; }

            /// <summary>
            /// Gets or sets the Currency
            /// </summary>
            public string Currency { get; set; }
        }

        /// <summary>
        /// Defines the <see cref="HighEnd" />
        /// </summary>
        public class HighEnd
        {
            /// <summary>
            /// Gets or sets the Amount
            /// </summary>
            public string Amount { get; set; }

            /// <summary>
            /// Gets or sets the Currency
            /// </summary>
            public string Currency { get; set; }
        }
    }
}
