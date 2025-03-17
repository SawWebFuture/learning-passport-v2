// ***********************************************************************
// <copyright file="HTMLParser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons.Helpers
{
    using System.Collections.Generic;
    using System.Drawing;
    using System.Globalization;
    using System.Text.RegularExpressions;
    using HtmlAgilityPack;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Parses HTML content and extracts style properties such as font size, line height, text alignment, and colors.
    /// </summary>
    public class HTMLParser
    {
        // Default style values
        private const float DefaultFontSize = 18f;
        private const float DefaultLineHeight = 1.6f;
        private const string DefaultTextAlign = "center";
        private const float DefaultMarginTop = 0f;

        // Regular expressions to extract style attributes from inline styles
        private static readonly Regex FontSizeRegex = new (@"font-size:\s*([\d.]+)(px|em|%)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex LineHeightRegex = new (@"line-height:\s*([\d.]+)(px|em|%)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex TextAlignRegex = new (@"text-align:\s*(left|right|center|justify)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex BGColorRegex = new (@"(background-color):\s*([^;]+);?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex TextColorRegex = new (@"\b(?<!background-)(color|font-color|text-color):\s*([^;]+);?", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex MarginRegex = new (@"(margin|margin-top):\s*([\d.]+)(px|em|%)?", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private Color DefaultTextColor = Color.Black;
        private Color DefaultBackgroundColor = Color.Transparent;
        
        /// <summary>
        /// Parses the given HTML string and extracts structured elements with styles.
        /// </summary>
        /// <param name="html">The HTML content to parse.</param>
        /// <returns>A list of parsed elements containing text and style properties.</returns>
        public List<ParsedElement> ParseHtml(string html)
        {
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var parsedElements = new List<ParsedElement>();
            var bodyNode = doc.DocumentNode.SelectSingleNode("//body") ?? doc.DocumentNode.SelectSingleNode("//div");

            if (bodyNode != null)
            {
                foreach (var node in bodyNode.ChildNodes)
                {
                    ParseHtmlNode(node, parsedElements, DefaultFontSize, DefaultLineHeight, DefaultTextAlign, DefaultTextColor, DefaultBackgroundColor, DefaultMarginTop);
                }
            }

            return parsedElements;
        }

        /// <summary>
        /// Recursively processes an HTML node, extracts its styles, and adds it to the parsed elements list.
        /// </summary>
        /// <param name="node">The HTML node to process.</param>
        /// <param name="parsedElements">The list where parsed elements will be added.</param>
        /// <param name="parentFontSize">The font size inherited from the parent node.</param>
        /// <param name="parentLineHeight">The line height inherited from the parent node.</param>
        /// <param name="parentTextAlign">The text alignment inherited from the parent node.</param>
        /// <param name="parentTextColor">The text color inherited from the parent node.</param>
        /// <param name="parentBackgroundColor">The background color inherited from the parent node.</param>
        /// <param name="parentMarginTop">The top margin inherited from the parent node.</param>
        private void ParseHtmlNode(HtmlNode node, List<ParsedElement> parsedElements, float parentFontSize, float parentLineHeight, string parentTextAlign, Color parentTextColor, Color parentBackgroundColor, float parentMarginTop)
        {
            if (node == null || parsedElements == null)
            {
                return;
            }

            // Extract inline styles from the node
            string style = node.GetAttributeValue("style", string.Empty);

            float fontSize = ExtractFontSize(style) ?? parentFontSize;
            float lineHeight = ExtractLineHeight(style) ?? parentLineHeight;
            string textAlign = ExtractTextAlign(style) ?? parentTextAlign;
            Color textColor = ExtractTextColor(style);
            if (textColor == Color.Black)
            {
                textColor = parentTextColor;
            }

            Color backgroundColor = ExtractBackgroundColor(style);
            if (backgroundColor == Color.Transparent)
            {
                backgroundColor = parentBackgroundColor;
            }

            float marginTop = ExtractMargin(style);

            if (marginTop == 0f)
            {
                marginTop = parentMarginTop;
            }

            // Process text nodes
            if (node.NodeType == HtmlNodeType.Text)
            {
                string text = node.InnerText.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    parsedElements.Add(new ParsedElement
                    {
                        Text = text,
                        FontSize = fontSize,
                        LineHeight = lineHeight,
                        TextAlign = textAlign,
                        TextColor = textColor,
                        BackgroundColor = backgroundColor,
                        MarginTop = marginTop
                    });
                }
            }

            // Handle header elements
            else if (node.Name.StartsWith("h") && int.TryParse(node.Name.Substring(1), out int headerLevel) && headerLevel >= 1 && headerLevel <= 6)
            {
                string text = node.InnerText.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    // Define font sizes for headers (adjust as needed)
                    float headerFontSize = DefaultFontSize * (1.5f - ((headerLevel - 1) * 0.15f)); // e.g., h1 = 1.5x, h6 = 1x

                    parsedElements.Add(new ParsedElement
                    {
                        Text = text,
                        FontSize = headerFontSize,
                        LineHeight = lineHeight,
                        TextAlign = textAlign,
                        TextColor = textColor,
                        BackgroundColor = backgroundColor,
                        IsBold = true, // Headers are bold
                    });
                }
            }

            // Handle bold text elements
            else if (node.Name is "b" or "strong")
            {
                string text = node.InnerText.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    parsedElements.Add(new ParsedElement
                    {
                        Text = text,
                        FontSize = fontSize,
                        LineHeight = DefaultLineHeight,
                        TextAlign = textAlign,
                        TextColor = textColor,
                        BackgroundColor = backgroundColor,
                        IsBold = true,
                        MarginTop = marginTop
                    });
                }
            }

            // Recursively process container elements (e.g., div, span, p)
            else if (node.Name is "div" or "span" or "p")
            {
                foreach (var childNode in node.ChildNodes)
                {
                    ParseHtmlNode(childNode, parsedElements, fontSize, lineHeight, textAlign, textColor, backgroundColor, marginTop);
                }
            }
        }

        /// <summary>
        /// Extracts the font size from an inline style string.
        /// </summary>
        /// <param name="style">The style string to parse.</param>
        /// <returns>The font size if found, otherwise null.</returns>
        private float? ExtractFontSize(string style)
        {
            var match = FontSizeRegex.Match(style ?? string.Empty);
            if (match.Success && float.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                string unit = match.Groups[2].Success ? match.Groups[2].Value.ToLower() : "px";
                return unit switch
                {
                    "px" => value,
                    "em" => value * DefaultFontSize,
                    "%" => (value / 100) * DefaultFontSize,
                    _ => value
                };
            }

            return null; // Allows inheritance from the parent element
        }

        /// <summary>
        /// Extracts the line height from an inline style string.
        /// </summary>
        /// <param name="style">The style string to parse.</param>
        /// <returns>The line height if found, otherwise null.</returns>
        private float? ExtractLineHeight(string style)
        {
            var match = LineHeightRegex.Match(style ?? string.Empty);
            if (match.Success && float.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                string unit = match.Groups[2].Success ? match.Groups[2].Value.ToLower() : "px";
                return unit switch
                {
                    "px" => value / DefaultFontSize,
                    "em" => value,
                    "%" => value / 100,
                    _ => value
                };
            }

            return null;
        }

        /// <summary>
        /// Extracts the text alignment from an inline style string.
        /// </summary>
        /// <param name="style">The style string to parse.</param>
        /// <returns>The text alignment if found, otherwise null.</returns>
        private string ExtractTextAlign(string style)
        {
            var match = TextAlignRegex.Match(style ?? string.Empty);
            return match.Success ? match.Groups[1].Value.ToLower() : null;
        }

        /// <summary>
        /// Extracts the text color from an inline style string.
        /// </summary>
        /// <param name="style">The style string to parse.</param>
        /// <returns>The extracted text color, or black if not found.</returns>
        private Color ExtractTextColor(string style)
        {
            var match = TextColorRegex.Match(style ?? string.Empty);
            if (match.Success && match.Groups[1].Value.ToLower() == "color")
            {
                var color = Color.FromName(match.Groups[2].Value.Trim());
                if (color.IsKnownColor)
                {
                    return color;
                }
            }

            return Color.Black;
        }

        /// <summary>
        /// Extracts the background color from an inline style string.
        /// </summary>
        /// <param name="style">The style string to parse.</param>
        /// <returns>The extracted background color, or transparent if not found.</returns>
        private Color ExtractBackgroundColor(string style)
        {
            var match = BGColorRegex.Match(style ?? string.Empty);
            if (match.Success && match.Groups[1].Value.ToLower() == "background-color")
            {
                var color = Color.FromName(match.Groups[2].Value.Trim());
                if (color.IsKnownColor) // Ensure it's a valid color
                {
                    return color;
                }
            }

            return Color.Transparent;
        }

        /// <summary>
        /// Extracts the margin from an inline style string.
        /// </summary>
        /// <param name="style">The style string to parse.</param>
        /// <returns>The extracted margin value in pixels, or null if not found.</returns>
        private float ExtractMargin(string style)
        {
            var match = MarginRegex.Match(style ?? string.Empty);
            if (match.Success && float.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
            {
                string unit = match.Groups[2].Success ? match.Groups[2].Value.ToLower() : "px";
                return unit switch
                {
                    "px" => value,
                    "em" => value * DefaultFontSize,
                    "%" => (value / 100) * DefaultFontSize,
                    _ => value
                };
            }

            return 0f;
        }
    }
}