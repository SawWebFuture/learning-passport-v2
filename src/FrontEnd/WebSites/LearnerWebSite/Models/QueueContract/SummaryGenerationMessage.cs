// <copyright file="SummaryGenerationMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.Models.QueueContract
{
    /// <summary>
    /// Summary Generation Queue Message Contract
    /// </summary>
    public class SummaryGenerationMessage
    {
        /// <summary>
        /// Gets or Sets Course Id
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or Sets the Content language
        /// </summary>
        public string ContentLanguage { get; set; }

        /// <summary>
        /// Gets or Sets Force Generate flag
        /// </summary>
        public bool ForceGenerate { get; set; }
    }
}
