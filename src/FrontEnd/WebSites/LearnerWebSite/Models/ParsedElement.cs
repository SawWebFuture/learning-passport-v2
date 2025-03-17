// -----------------------------------------------------------------------
// <copyright file="ParsedElement.cs" company="Microsoft Corporation">
//     Copyright Microsoft. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using System.Drawing;

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Class Parsed Element
    /// </summary>
    public class ParsedElement
    {
        /// <summary>
        /// Gets or Sets the text of the HTML element.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets or Sets the font size of the text.
        /// </summary>
        public float FontSize { get; set; }

        /// <summary>
        /// Gets or Sets the line height of the text.
        /// </summary>
        public float LineHeight { get; set; }

        /// <summary>
        /// Gets or Sets the text alignment (e.g., left, right, center, justify).
        /// </summary>
        public string TextAlign { get; set; }

        /// <summary>
        /// Gets or Sets the top margin of the element.
        /// </summary>
        public float MarginTop { get; set; }

        /// <summary>
        /// Gets or Sets the text color of the element.
        /// </summary>
        public Color TextColor { get; set; }

        /// <summary>
        /// Gets or Sets the background color of the element.
        /// </summary>
        public Color BackgroundColor { get; set; }

        /// <summary>
        /// Gets or Sets if text is bold
        /// </summary>
        public bool IsBold { get; set; }
    }
}
