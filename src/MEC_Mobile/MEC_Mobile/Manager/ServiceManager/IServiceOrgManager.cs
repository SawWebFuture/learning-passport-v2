// ***********************************************************************
// <copyright file="IServiceOrgManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    /// <summary>
    /// Defines the <see cref="IServiceOrgManager" />
    /// </summary>
    public interface IServiceOrgManager
    {
        /// <summary>
        /// The GetAllOrganizations
        /// </summary>
        void GetAllOrganizations();

        /// <summary>
        /// The GetOrganizationDetails
        /// </summary>
        /// <param name="Id">The Id<see cref="int"/></param>
        void GetOrganizationDetails(int Id);

        /// <summary>
        /// The SetOrganizationDetails
        /// </summary>
        /// <param name="organization">The organization<see cref="Model.Category"/></param>
        void SetOrganizationDetails(Model.Category organization);
    }
}
