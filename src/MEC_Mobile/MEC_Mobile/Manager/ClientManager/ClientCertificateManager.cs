// ***********************************************************************
// <copyright file="ClientCertificateManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// ClientCertificateManager to handle the certificate related API
    /// </summary>
    internal class ClientCertificateManager : IClientCertificateManager
    {
        /// <summary>
        /// The lazy
        /// </summary>
        private static readonly Lazy<ClientCertificateManager> CCertificateManager =
           new Lazy<ClientCertificateManager>(() => new ClientCertificateManager());

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientCertificateManager"/> class from being created.
        /// </summary>
        private ClientCertificateManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientCertificateManager Instance => CCertificateManager.Value;

        /// <summary>
        /// Gets the certificate from service.
        /// </summary>
        /// <param name="courseObj">The course object.</param>
        /// <returns>The Tuple with Status</returns>
        public async Task<Tuple<Status, string>> GetCertificateFromService(Course courseObj)
        {
            string certificateString = string.Empty;
            Status certificateStatus = Status.Success;
            await Task.Run(async () =>
            {
                try
                {
                    certificateString = await ServiceAbstractionLayer.Instance().GetDefaultService().GetCertificateFromService(courseObj.Id);
                    if (string.IsNullOrEmpty(certificateString))
                    {
                        certificateString = AppResource.ServiceFailureError;
                        certificateStatus = Status.Failure;
                    }
                    else
                    {
                        courseObj.CertificateUrl = certificateString;
                        this.UpdateCourseCertificate(courseObj);
                    }
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                    certificateString = ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2);
                    certificateStatus = Status.Failure;
                }
            });

            return Tuple.Create(certificateStatus, certificateString);
        }

        /// <summary>
        /// Gets the certificates achieved.
        /// </summary>
        public void GetCertificatesAchieved()
        {
            try
            {
                ServiceAbstractionLayer.Instance().GetDefaultService().GetCertificatesAchieved();
            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                // TODO Check Spec for failure here
                throw new Exception("Exception Inside GetCertificatesAchieved: " + ex.Message + "\n" + ex.StackTrace, ex);
            }
        }

        /// <summary>
        /// Updates the course certificate.
        /// </summary>
        /// <param name="courseObj">The course object.</param>
        private void UpdateCourseCertificate(Course courseObj)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().UpdateCourseCertificate(courseObj);
            }
            catch (ErrorManager.DBManagerError)
            {
                // Logged exception in the db layer
            }
        }
    }
}
