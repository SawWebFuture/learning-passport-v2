// <copyright file="Utils.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace MCTMonitoring.Helper
{
    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Globalization;
    using System.Threading.Tasks;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Miscellaneous utility functions.
    /// </summary>
    public class Utils
    {
        /// <summary>
        /// Returns Iso8601 formatted string representation of DateTime.
        /// </summary>
        /// <param name="dateTime">dateTime.</param>
        /// <returns>Returns string representation of DateTime.</returns>
        public static string Iso8601FormattedDateTime(DateTime dateTime)
        {
            return dateTime.ToString(Constants.Iso8601DateTimeFormat, DateTimeFormatInfo.InvariantInfo);
        }

        /// <summary>
        /// Converts json string representation of an object to actual type.
        /// </summary>
        /// <typeparam name="T">Type of object.</typeparam>
        /// <param name="obj">Json string object.</param>
        /// <returns>Returns default vault to type T.</returns>
        public static T JsonStringToType<T>(object obj)
        {
            if (obj != null)
            {
                return JsonConvert.DeserializeObject<T>(obj.ToString());
            }

            return default(T);
        }

        /// <summary>
        /// Dynamic types in kusto tables are wrapped with number of different fields
        /// This function tries to find the name of the fields wrapped inside dynamic type.
        /// </summary>
        /// <param name="objectName">Wrapper object name..</param>
        /// <param name="dyn">Dynamic wrapped type.</param>
        /// <returns>Wrapper Object.</returns>
        public static object GetWrappedObject(string objectName, dynamic dyn)
        {
            var properties = TypeDescriptor.GetProperties(dyn);

            foreach (PropertyDescriptor property in properties)
            {
                if (property.Name.Equals(objectName, StringComparison.InvariantCultureIgnoreCase))
                {
                    return property.GetValue(dyn);
                }
            }

            return null;
        }

        /// <summary>
        /// Fetches subscription id from a azure resource id string.
        /// </summary>
        /// <param name="id">Azure resource id.</param>
        /// <returns>Return subscription id string.</returns>
        public static string GetSubscriptionIdFromResourceId(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return string.Empty;
            }

            // Skip the first '/' if any, and then split using '/'
            string[] splits = id.StartsWith("/") ? id.Substring(1).Split('/') : id.Split('/');

            if (splits.Length < 2)
            {
                return string.Empty;
            }

            return splits[1];
        }

        /// <summary>
        /// Replaces new line chars in json string with html br tag.
        /// </summary>
        /// <param name="jsonToken">Json string.</param>
        /// <returns>string.</returns>
        public static string JsonTokenReplaceNewLineWithHtmlBrTag(JToken jsonToken)
        {
            string stringValue = jsonToken.ToString(Formatting.Indented);
            if (stringValue.TrimStart().StartsWith("\""))
            {
                stringValue = stringValue.TrimStart().TrimStart('"');
            }

            if (stringValue.TrimEnd().EndsWith("\""))
            {
                stringValue = stringValue.TrimEnd().TrimEnd('"');
            }

            return stringValue.Replace("\n", "<br/>").Replace(" ", "&nbsp;");
        }

        /// <summary>
        /// Converts object to formatted json string.
        /// </summary>
        /// <param name="objs">Object to be formatted.</param>
        /// <returns>Formatted json string equivalent of object.</returns>
        public static string[] FormatLoggedObjects(params object[] objs)
        {
            var returnValues = new string[objs.Length];

            for (int i = 0; i < objs.Length; i++)
            {
                returnValues[i] = JsonConvert.SerializeObject(objs[0], new JsonConverter[] { new StringEnumConverter() });
            }

            return returnValues;
        }

        /// <summary>
        /// Measures time duration of the underlying method in milli seconds.
        /// </summary>
        /// <param name="function">Function under test</param>
        /// <returns>Time duration in milli seconds</returns>
        public static async Task<long> MeasureTimeInMillis(Func<Task> function)
        {
            // Starts the stop watch
            Stopwatch watch = Stopwatch.StartNew();

            // Invokes method asynchronously
            await function.Invoke();

            // Stops the watch
            watch.Stop();
            return watch.ElapsedMilliseconds;
        }
    }
}
