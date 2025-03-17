// ***********************************************************************
// <copyright file="SummarizeContentResponse.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    /// <summary>
    /// Summarize Content Response Class
    /// </summary>
    public class SummarizeContentResponse
    {
        /// <summary>
        /// Gets or Sets SummaryGenerationStatus
        /// </summary>
        public string SummaryGenerationStatus { get; set; }

        /// <summary>
        /// Gets or Sets Message
        /// </summary>
        public string Message { get; set; }
    }
}
