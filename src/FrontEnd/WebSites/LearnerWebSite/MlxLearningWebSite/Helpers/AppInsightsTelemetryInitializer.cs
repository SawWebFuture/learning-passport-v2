// ***********************************************************************
// <copyright file="AppInsightsTelemetryInitializer.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.FrontEnd.Helpers
{
    using System;
    using System.Collections.Generic;
    using Microsoft.ApplicationInsights.Channel;
    using Microsoft.ApplicationInsights.DataContracts;
    using Microsoft.ApplicationInsights.Extensibility;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Class AppInsightsTelemetryInitializer.
    /// </summary>
    /// <seealso cref="ITelemetryInitializer" />
    /// A Custom TelemetryInitializer that sets the user ID.
    public class AppInsightsTelemetryInitializer : ITelemetryInitializer
    {
        /// <summary>
        /// The HTTP context accessor
        /// </summary>
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// List of request headers
        /// </summary>
        public List<string> RequestHeaders { get; set; }

        /// <summary>
        /// List of response headers
        /// </summary>
        public List<string> ResponseHeaders { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppInsightsTelemetryInitializer" /> class.
        /// </summary>
        /// <param name="httpContextAccessor">The HTTP context accessor.</param>
        public AppInsightsTelemetryInitializer(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
            RequestHeaders = Commons.Constants.TrackedRequestHeaders;
            ResponseHeaders = Commons.Constants.TrackedResponseHeaders;
        }

        /// <summary>
        /// Initialize Telemetry
        /// </summary>
        /// <param name="telemetry">The telemetry item.</param>
        public void Initialize(ITelemetry telemetry)
        {
            // For a full experience, track each user across sessions. For an incomplete view of user
            // behavior within a session, store user ID on the HttpContext Session.

            // Set the user id on the Application Insights telemetry item.
            if (httpContextAccessor.HttpContext != null)
            {
                // DependencyTelemetry is triggered when a link query or sp is called, we dont want to log for that as of now.
                // RequestTelemetry is for every request, we dont need analytics based on userId for that.
                if (telemetry is not DependencyTelemetry && telemetry is not RequestTelemetry)
                {
                    try
                    {
                        string device = GetClientDeviceString();
                        telemetry.Context.GlobalProperties.Add("UI Type", device);
                    }
                    catch (Exception)
                    {
                        // Log and ignore
                    }
                }

                if (telemetry is RequestTelemetry)
                {
                    var requestTelemetry = telemetry as RequestTelemetry;

                    // Is this a TrackRequest() ?
                    if (requestTelemetry == null)
                    {
                        return;
                    }

                    if (httpContextAccessor.HttpContext == null)
                    {
                        return;
                    }

                    foreach (var headerName in RequestHeaders)
                    {
                        string header = httpContextAccessor.HttpContext.Request.Headers[headerName];
                        if (!string.IsNullOrWhiteSpace(header))
                        {
                            telemetry.Context.GlobalProperties.Add($"Request-{headerName}", header);
                        }
                    }

                    foreach (var headerName in ResponseHeaders)
                    {
                        string header = httpContextAccessor.HttpContext.Response.Headers[headerName];
                        if (!string.IsNullOrWhiteSpace(header))
                        {
                            telemetry.Context.GlobalProperties.Add($"Response-{headerName}", header);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the device string from user agent
        /// </summary>
        /// <returns>device string - desktop, android app, mobile browser, tablet browser</returns>
        private string GetClientDeviceString()
        {
            if (httpContextAccessor.HttpContext.Request == null)
            {
                return null;
            }

            string ua = httpContextAccessor.HttpContext.Request.Headers["User-Agent"].ToString();
            string device = "Desktop";
            if (ua != null)
            {
                if (ua.Contains("Dalvik"))
                {
                    // Dalvik is VM Java processor in Android devices eg. Dalvik/2.1.0 (Linux; U; Android 6.0.1; vivo 1610 Build/MMB29M)
                    device = "Android app";
                }
                else if (ua.Contains("Android"))
                {
                    // Mozilla / 5.0(Linux; U; Android 3.0; en - us; Xoom Build/ HRI39) AppleWebKit / 534.13(KHTML, like Gecko) Version / 4.0 Safari / 534.13
                    device = "Tablet Browser";
                    if (ua.Contains("Mobile"))
                    {
                        // Mozilla/5.0 (Linux; U; Android 2.2.1; en-us; Nexus One Build/FRG83) AppleWebKit/533.1 (KHTML, like Gecko) Version/4.0 Mobile Safari/533.1
                        device = "Mobile Browser";
                    }
                }
            }

            return device;
        }
    }
}