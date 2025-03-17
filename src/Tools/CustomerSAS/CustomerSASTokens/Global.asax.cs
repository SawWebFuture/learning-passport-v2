// ***********************************************************************
// <copyright file="Global.asax.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens
{ 
    using System.Net;
    using System.Web.Http;
    using System.Web.Mvc;
    using System.Web.Routing;
    using CustomerSASTokens.Helpers;
    using Microsoft.ApplicationInsights.Extensibility;

    /// <summary>
    /// Class Web API Application
    /// </summary>
    public class WebApiApplication : System.Web.HttpApplication
    {
        /// <summary>
        /// Application start
        /// </summary>
        protected void Application_Start()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            SecretsHelper.PopulateSecrets();

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            // Fetch instrumentation key from web configuration and set in telemetry configuration
            TelemetryConfiguration.Active.InstrumentationKey = System.Configuration.ConfigurationManager.AppSettings["AppInsightsInstrumentationKey"];
        }
    }
}
