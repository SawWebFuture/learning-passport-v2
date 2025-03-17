// ***********************************************************************
// <copyright file="WebApiConfig.cs" company="Microsoft Corporation">
//     (c) © 2012 Microsoft. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens
{
    using System.Web.Http;
    using System.Web.Http.Routing;
    using CustomerSASTokens.DependencyInjection;
    using CustomerSASTokens.SAL;
    using CustomerSASTokens.SAL.Interfaces;
    using Microsoft.Practices.Unity;
    using Microsoft.Web.Http.Routing;
    using Microsoft.Web.Http.Versioning;

    /// <summary>
    /// Class Web API Config.
    /// </summary>
    public static class WebApiConfig
    {
        /// <summary>
        /// Registers the specified configuration.
        /// </summary>
        /// <param name="config">The configuration.</param>
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Add versioning support using Microsoft.AspNet.WebApi.Versioning library
            var constraintResolver = new DefaultInlineConstraintResolver();
            constraintResolver.ConstraintMap.Add("apiVersion", typeof(ApiVersionRouteConstraint));

            // Web API routes (Enable attribute based routing)
            config.MapHttpAttributeRoutes(constraintResolver);
            config.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ApiVersionReader = new HeaderApiVersionReader("api-version");
            });

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional });

            // Dependency Injection of services 
            var container = new UnityContainer();
            container.RegisterType<ITokenServiceInternal, TokenServiceInternal>(new HierarchicalLifetimeManager());
            config.DependencyResolver = new UnityResolver(container);
        }
    }
}
