// ***********************************************************************
// <copyright file="StringHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>For all string helper functions</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web;

    /// <summary>
    /// This class has helper functions for String.
    /// </summary>
    public class StringHelper
    {
        /// <summary>
        /// Checks whether a string is empty or null or having value as null
        /// </summary>
        /// <param name="str">string to be checked</param>
        /// <returns>Whether string is null or not</returns>
        public static bool IsStringNull(string str)
        {
            return string.IsNullOrWhiteSpace(str) || str.Equals("null", StringComparison.InvariantCultureIgnoreCase);
        }

        /// <summary>
        /// Fid the degree of change between two texts
        /// </summary>
        /// <param name="originalText">Original text</param>
        /// <param name="modifiedText">Modified Text</param>
        /// <returns>Degree of change between two texts</returns>
        public static int CalcLevenshteinDistance(string originalText, string modifiedText)
        {
            if (string.IsNullOrEmpty(originalText) && string.IsNullOrEmpty(modifiedText))
            {
                return 0;
            }

            if (string.IsNullOrEmpty(originalText))
            {
                return modifiedText.Length;
            }

            if (string.IsNullOrEmpty(modifiedText))
            {
                return originalText.Length;
            }

            int lengthA = originalText.Length;
            int lengthB = modifiedText.Length;
            var distances = new int[lengthA + 1, lengthB + 1];
            for (int i = 0; i <= lengthA;)
            {
                distances[i, 0] = i++;
            }

            for (int j = 0; j <= lengthB;)
            {
                distances[0, j] = j++;
            }

            for (int i = 1; i <= lengthA; i++)
            {
                for (int j = 1; j <= lengthB; j++)
                {
                    int cost = modifiedText[j - 1] == originalText[i - 1] ? 0 : 1;
                    distances[i, j] = Math.Min(
                        Math.Min(distances[i - 1, j] + 1, distances[i, j - 1] + 1),
                        distances[i - 1, j - 1] + cost);
                }
            }

            return distances[lengthA, lengthB];
        }

        /// <summary>
        /// Fid the degree of change between two texts
        /// </summary>
        /// <param name="originalText">Original text</param>
        /// <param name="modifiedText">Modified Text</param>
        /// <returns>Degree of change between two texts</returns>
        public static int LcsLength(string originalText, string modifiedText)
        {
            int lengthA = originalText.Length;
            int lengthB = modifiedText.Length;
            int[,] distances = new int[lengthA + 1, lengthB + 1];
            for (int i = 0; i <= lengthA; i++)
            {
                distances[i, 0] = 0;
            }

            for (int j = 0; j <= lengthB; j++)
            {
                distances[0, j] = 0;
            }

            for (int i = 1; i <= lengthA; i++)
            {
                for (int j = 1; j <= lengthB; j++)
                {
                    if (originalText[i - 1] == modifiedText[j - 1])
                    {
                        distances[i, j] = distances[i - 1, j - 1] + 1;
                    }
                    else
                    {
                        distances[i, j] = Math.Max(distances[i, j - 1], distances[i - 1, j]);
                    }
                }
            }

            return distances[lengthA, lengthB];
        }
    }
}