// ***********************************************************************
// <copyright file="ServiceUtility.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.Utilities
{
    using System.Globalization;
    using System.IO;
    using Newtonsoft.Json;

    /// <summary>
    /// Class ServiceUtility
    /// </summary>
    public static class ServiceUtility
    {
        /// <summary>
        /// Serializes an object graph to JSON string
        /// </summary>
        /// <typeparam name="T">Type of the object</typeparam>
        /// <param name="graph">The graph.</param>
        /// <returns>System String.</returns>
        public static string ToJsonString<T>(this T graph)
            where T : class
        {
            using (var textWriter = new StringWriter(CultureInfo.InvariantCulture))
            {
                new JsonSerializer().Serialize(textWriter, graph);
                return textWriter.ToString();
            }
        }
    }
}