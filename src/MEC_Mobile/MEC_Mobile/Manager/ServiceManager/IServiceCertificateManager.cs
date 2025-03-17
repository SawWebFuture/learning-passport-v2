// ***********************************************************************
// <copyright file="IServiceCertificateManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="IServiceCertificateManager" />
    /// </summary>
    internal interface IServiceCertificateManager
    {
        /// <summary>
        /// The GetCertificateFromService
        /// </summary>
        /// <param name="courseId">The courseId<see cref="int"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        Task<string> GetCertificateFromService(int courseId);

        /// <summary>
        /// The GetCertificatesAchieved
        /// </summary>
        void GetCertificatesAchieved();
    }
}
