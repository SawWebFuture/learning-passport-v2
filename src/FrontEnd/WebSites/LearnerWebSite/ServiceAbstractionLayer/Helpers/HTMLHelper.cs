// ***********************************************************************
// <copyright file="HTMLHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Drawing;

    /// <summary>
    /// Utilities for HTML
    /// </summary>
    public class HTMLHelper
    {
        /// <summary>Checks the color of the valid format HTML.</summary>
        /// <param name="inputColor">Color of the input.</param>
        /// <returns>True or False</returns>
        public static bool CheckValidFormatHtmlColor(string inputColor)
        {
            try
            {
                if (!string.IsNullOrEmpty(inputColor))
                {
                    if (inputColor.Contains("rgb"))
                    {
                        var color = inputColor.Split(new char[] { ',', ')', '(' });
                        inputColor = ColorTranslator.ToHtml(Color.FromArgb(Convert.ToInt32(color[1]), Convert.ToInt32(color[2]), Convert.ToInt32(color[3])));
                    }

                    Color myColor = ColorTranslator.FromHtml(inputColor);
                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}