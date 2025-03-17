//-----------------------------------------------------------------------
// <copyright file="CertificateText.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// The certificate text details class
    /// </summary>
    public class CertificateText
    {
        /// <summary>
        /// Gets or sets the text to be displayed in the certificate
        /// </summary>
        /// <value>
        /// The text to be displayed in the certificate
        /// </value>
        public string DisplayText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets the font style as bold or regular
        /// </summary>
        /// <value>
        /// Font style as bold or regular
        /// </value>
        public bool BoldFont { get; set; }

        /// <summary>
        /// Gets or sets the font size
        /// </summary>
        /// <value>
        /// The font size
        /// </value>
        public int FontSize { get; set; }

        /// <summary>
        /// Gets or sets the line spacing
        /// </summary>
        /// <value>
        /// The line spacing
        /// </value>
        public int LineSpace { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether gets or sets whether the text size calculation is to be cached
        /// </summary>
        /// <value>
        /// The Cache text size flag
        /// </value>
        public bool MemoizeTextSize { get; set; } = true;
    }
}