// <copyright file="JsonSerializerHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace FFMpegEncoder.Job.Helpers
{
    /// <summary>
    /// JsonSerializerHelper class. Used to help with JSON serialization.
    /// </summary>
    public static class JsonSerializerHelper
    {
        /// <summary>
        /// Tries to deserialize a JSON string into a given type.
        /// </summary>
        /// <typeparam name="TValue"> value type. </typeparam>
        /// <param name="json"> json as a string. </param>
        /// <param name="result"> TResult result. </param>
        /// <param name="options"> serialization options. </param>
        /// <returns> bool that indicates if the json was deserialized </returns>
        public static bool TryDeserialize<TValue>(string json, [NotNullWhen(true)] out TValue? result, JsonSerializerOptions? options = null)
        {
            try
            {
                result = JsonSerializer.Deserialize<TValue>(json, options);
                return result != null;
            }
            catch (JsonException)
            {
                result = default;
                return false;
            }
        }
    }
}
