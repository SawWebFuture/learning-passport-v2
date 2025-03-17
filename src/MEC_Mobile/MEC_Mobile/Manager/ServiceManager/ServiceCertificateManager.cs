// ***********************************************************************
// <copyright file="ServiceCertificateManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// ServiceCertificateManager to handle service calls
    /// </summary>
    internal class ServiceCertificateManager : IServiceCertificateManager
    {
        /// <summary>
        /// The lazy
        /// </summary>
        private static readonly Lazy<ServiceCertificateManager> ServiceCertificate =
            new Lazy<ServiceCertificateManager>(() => new ServiceCertificateManager());

        /// <summary>
        /// The irest
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceCertificateManager"/> class from being created.
        /// </summary>
        private ServiceCertificateManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceCertificateManager Instance => ServiceCertificate.Value;

        /// <summary>
        /// Gets the certificate from service.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns></returns>
        public async Task<string> GetCertificateFromService(int courseId)
        {
            try
            {
                this.irest = IRestService.Instance;
                return await this.irest.GetCertificateFromService(courseId);
            }
            catch (ErrorManager.ServiceManagerError)
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the certificates achieved.
        /// </summary>
        public void GetCertificatesAchieved()
        {
        }
    }
}
