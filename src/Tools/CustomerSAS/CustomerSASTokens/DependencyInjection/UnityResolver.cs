// ***********************************************************************
// <copyright file="UnityResolver.cs" company="Microsoft corporation">
//     Copyright (c) . All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace CustomerSASTokens.DependencyInjection
{
    using System;
    using System.Collections.Generic;
    using System.Web.Http.Dependencies;
    using Microsoft.Practices.Unity;

    /// <summary>
    /// Unity resolver for dependency resolver
    /// </summary>
    public class UnityResolver : IDependencyResolver
    {
        /// <summary>
        /// Unity container
        /// </summary>
        private IUnityContainer container;

        /// <summary>
        /// Initializes a new instance of the <see cref="UnityResolver" /> class.
        /// </summary>
        /// <param name="container">Unity container</param>
        public UnityResolver(IUnityContainer container)
        {
            this.container = container ?? throw new ArgumentNullException("container");
        }

        /// <summary>
        /// Returns service objects
        /// </summary>
        /// <param name="serviceType">Type of service specified</param>
        /// <returns>Returns the service object</returns>
        public object GetService(Type serviceType)
        {
            try
            {
                return this.container.Resolve(serviceType);
            }
            catch (ResolutionFailedException)
            {
                return null;
            }
        }

        /// <summary>
        /// Gets enumerable service objects 
        /// </summary>
        /// <param name="serviceType">Type of service</param>
        /// <returns>Service object</returns>
        public IEnumerable<object> GetServices(Type serviceType)
        {
            try
            {
                return this.container.ResolveAll(serviceType);
            }
            catch (ResolutionFailedException)
            {
                return new List<object>();
            }
        }

        /// <summary>
        /// Begins scoping for injection
        /// </summary>
        /// <returns>Dependency scope</returns>
        public IDependencyScope BeginScope()
        {
            var child = this.container.CreateChildContainer();
            return new UnityResolver(child);
        }

        /// <summary>
        /// Disposes objects
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
        }

        /// <summary>
        /// Disposes container generated objects
        /// </summary>
        /// <param name="disposing">Boolean to dispose the container</param>
        protected virtual void Dispose(bool disposing)
        {
            this.container.Dispose();
        }
    }
}