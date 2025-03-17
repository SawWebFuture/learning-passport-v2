// ***********************************************************************
// <copyright file="RequestModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1623:PropertySummaryDocumentationMustMatchAccessors", Justification = "Need not conform to highest documentation standard")]
[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "This is a tool code and model classes are extremely small")]

namespace LogTransporter.Models
{
    using System.Collections.Generic;
    using Newtonsoft.Json;

    /// <summary>
    /// HTTP request json data structure in blob
    /// </summary>
    public class RequestModel
    {
        /// <summary>
        /// List of HTTP requests
        /// </summary>
        [JsonProperty("request")]
        public List<Request> Request { get; set; }

        /// <summary>
        /// Request context data
        /// </summary>
        [JsonProperty("context")]
        public Context Context { get; set; }
    }

    /// <summary>
    /// Request json data structure in blob
    /// </summary>
    public class Request
    {
        /// <summary>
        /// Id of request
        /// </summary>
        [JsonProperty("id")]
        public string Id { get; set; }

        /// <summary>
        /// Name property of request
        /// </summary>
        [JsonProperty("name")]
        public string Name { get; set; }

        /// <summary>
        /// Http response code 
        /// </summary>
        [JsonProperty("responseCode")]
        public string ResponseCode { get; set; }

        /// <summary>
        /// Whether the http request is success or failure
        /// </summary>
        [JsonProperty("success")]
        public bool Success { get; set; }

        /// <summary>
        /// Url for this http request
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

        /// <summary>
        /// Duration metric data
        /// </summary>
        [JsonProperty("durationMetric")]
        public DurationMetric DurationMetric { get; set; }

        /// <summary>
        /// Url data
        /// </summary>
        [JsonProperty("urlData")]
        public UrlData UrlData { get; set; }
    }

    /// <summary>
    /// Duration metric json data
    /// </summary>
    public class DurationMetric
    {
        /// <summary>
        /// Sampled value of the http request
        /// </summary>
        [JsonProperty("sampledValue")]
        public long SampledValue { get; set; }
    }

    /// <summary>
    /// Url data
    /// </summary>
    public class UrlData
    {
        /// <summary>
        /// Http protocol
        /// </summary>
        [JsonProperty("protocol")]
        public string Protocol { get; set; }

        /// <summary>
        /// Host for this http request
        /// </summary>
        [JsonProperty("host")]
        public string Host { get; set; }
    }

    /// <summary>
    /// Context data for http request
    /// </summary>
    public class Context
    {
        /// <summary>
        /// Context data
        /// </summary>
        [JsonProperty("data")]
        public Data Data { get; set; }
    }

    /// <summary>
    /// Context data
    /// </summary>
    public class Data
    {
        /// <summary>
        /// Event time stamp of the http request
        /// </summary>
        [JsonProperty("eventTime")]
        public string EventTime { get; set; }
    }
}