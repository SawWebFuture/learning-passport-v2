// ***********************************************************************
// <copyright file="IClientCertificateManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

/// <summary>
/// IClientCertificateManager interface
/// </summary>

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="IClientCertificateManager" />
    /// </summary>
    public interface IClientCertificateManager
    {
        /// <summary>
        /// Gets the certificate from service.
        /// </summary>
        /// <param name="courseObj">The course object.</param>
        /// <returns></returns>
        Task<Tuple<Status, string>> GetCertificateFromService(Course courseObj);

        /// <summary>
        /// Gets the certificates achieved.
        /// </summary>
        void GetCertificatesAchieved();
    }
}
