// ***********************************************************************
// <copyright file="ServiceOrganizationManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="ServiceOrganizationManager" />
    /// </summary>
    internal class ServiceOrganizationManager : IServiceOrgManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceOrganizationManager> ServiceOrganization =
            new Lazy<ServiceOrganizationManager>(() => new ServiceOrganizationManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceOrganizationManager"/> class from being created.
        /// </summary>
        private ServiceOrganizationManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceOrganizationManager Instance => ServiceOrganization.Value;

        /// <summary>
        /// The GetAllOrganizations
        /// </summary>
        public void GetAllOrganizations()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The GetOrganizationDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        public void GetOrganizationDetails(int Id)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The SetOrganizationDetails
        /// </summary>
        /// <param name="organization">The organization<see cref="Category"/></param>
        public void SetOrganizationDetails(Category organization)
        {
            throw new NotImplementedException();
        }
    }
}
