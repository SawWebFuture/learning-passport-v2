// ***********************************************************************
// <copyright file="CertificateStatus.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System.ComponentModel;

    /// <summary>
    /// Enumeration for Course Certification
    /// </summary>
    public enum CertificateStatus : byte
    {
        /// <summary>
        /// Course certificate not applicable
        /// </summary>
        [Description("No certificate for course")]
        NotApplicable = 0,

        /// <summary>
        /// Course certificate based on course completion status
        /// </summary>
        [Description("Certificate eligibility criteria based on course completion status")]
        CompletionStatus = 1,

        /// <summary>
        /// Course certificate based on certification quiz
        /// </summary>
        [Description("Certificate eligibility criteria based on certification quiz")]
        CertificationQuiz = 2,

        /// <summary>
        /// Course certificate based on combination of course completion status and certification quiz
        /// </summary>
        [Description("Certificate eligibility criteria based on a combination of course completion status and certification quiz")]
        CompletionStatusAndCertificationQuiz = 3
    }
}