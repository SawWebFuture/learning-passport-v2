// ***********************************************************************
// <copyright file="JsonHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Commons
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Static logger helper class to assist in json functionalities
    /// </summary>
    public static class JsonHelper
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

        /// <summary>
        /// De serializes a JSON string to an object graph
        /// </summary>
        /// <typeparam name="T">Generic parameter</typeparam>
        /// <param name="value">The JSON string.</param>
        /// <returns>Returns de serialized object.</returns>
        public static T FromJsonString<T>(this string value)
            where T : class
        {
            using (var jsonReader = new StringReader(value))
            {
                return (T)new JsonSerializer().Deserialize(jsonReader, typeof(T));
            }
        }

        /// <summary>
        /// Check if the user JArray values are valid
        /// </summary>
        /// <param name="array">user custom field values</param>
        /// <returns>Whether the array has valid values</returns>
        public static bool IsValidJArray(JToken array)
        {
            if (array != null)
            {
                List<string> arrayValues = ((JArray)array).ToObject<List<string>>();
                arrayValues.Remove(string.Empty);
                return arrayValues.Count() > 0;
            }

            return false;
        }
    }
}
