// <copyright file="IMessageBody.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.MCTEventFramework.Models.MessageBody
{
    using System.Text.Json;

    /// <summary>
    /// Base class for Message
    /// </summary>
    public interface IMessageBody
    {
        /// <summary>
        /// Converts to jsonstring.
        /// </summary>
        /// <returns>The JSON String</returns>
        public string ToJsonString()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,

                // This is done so that the quotation mark is encoded as \" rather than \u0022.
                // https://docs.microsoft.com/en-us/dotnet/api/system.text.encodings.web.javascriptencoder.unsaferelaxedjsonescaping?view=net-5.0
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            };
            return JsonSerializer.Serialize(this, GetType(), options);
        }

        /// <summary>
        /// Logs the non pii data.
        /// </summary>
        /// <returns> Info to be logged </returns>
        string LogNonPIIData();
    }
}
