// ***********************************************************************
// <copyright file="CertificateViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.StringConstants;

    /// <summary>
    /// CertificateViewModel handle the certificate UI actions
    /// </summary>
    internal class CertificateViewModel : ActivityIndicatorBase
    {
        /// <summary>
        /// The certificate heading
        /// </summary>
        private string certificateHeading;

        /// <summary>
        /// The certificate message
        /// </summary>
        private string certificateMessage;

        /// <summary>
        /// The certificate is available
        /// </summary>
        private bool certificateIsAvailable;

        /// <summary>
        /// Defines the certificateLockIconSource
        /// </summary>
        private string certificateLockIconSource = string.Empty;

        /// <summary>
        /// Defines the courseObj
        /// </summary>
        private readonly Course courseObj;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateViewModel"/> class.
        /// </summary>
        /// <param name="courseCompleted">if set to <c>true</c> [course completed].</param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public CertificateViewModel(bool courseCompleted, Course courseObj)
        {
            this.CertificateLockIconSource = IconConstantsHelper.LockImage;
            this.courseObj = courseObj;
            if (courseCompleted)
            {
                this.CertificateIsAvailable = true;
                this.CertificateHeading = AppResource.CertificateDoneTitle;
                this.CertificateMessage = AppResource.CertificateDoneMessage;
            }
            else
            {
                this.CertificateIsAvailable = false;
                this.CertificateHeading = AppResource.CertificateLockTitle;
                this.CertificateMessage = AppResource.CertificateLockMessage;
            }
        }

        /// <summary>
        /// Gets or sets the certificate heading.
        /// </summary>
        public string CertificateHeading
        {
            get => this.certificateHeading;
            set
            {
                this.certificateHeading = value;
                this.RaisePropertyChanged("CertificateHeading");
            }
        }

        /// <summary>
        /// Gets or sets the certificate message.
        /// </summary>
        public string CertificateMessage
        {
            get => this.certificateMessage;
            set
            {
                this.certificateMessage = value;
                this.RaisePropertyChanged("CertificateMessage");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether [certificate is available].
        /// </summary>
        public bool CertificateIsAvailable
        {
            get => this.certificateIsAvailable;
            set
            {
                this.certificateIsAvailable = value;
                this.RaisePropertyChanged("CertificateIsAvailable");
            }
        }

        /// <summary>
        /// Gets or sets the CertificateLockIconSource
        /// Gets the certificate lock icon source.
        /// </summary>
        public string CertificateLockIconSource
        {
            get => this.certificateLockIconSource;
            set
            {
                this.certificateLockIconSource = value;
                this.RaisePropertyChanged("CertificateLockIconSource");
            }
        }

        /// <summary>
        /// The GetAndDownloadCertificate
        /// </summary>
        /// <returns>The <see cref="Task{EnumHelper.Status}"/></returns>
        public async Task GetAndDownloadCertificate()
        {
            if (string.IsNullOrEmpty(this.courseObj.CertificateUrl))
            {
                IClientConfigurationManager clientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                Tuple<EnumHelper.Status, string> certificate = await clientConfigurationManager.GetCertificateFromService(this.courseObj);

                Device.BeginInvokeOnMainThread(() =>
                {
                    if (certificate.Item1 == EnumHelper.Status.Success)
                    {
                        this.DownloadCertificate(certificate.Item2);
                    }
                    else
                    {
                        DependencyService.Get<IToastImpl>().ShowToast(certificate.Item2);
                    }
                });
            }
            else
            {
                this.DownloadCertificate(this.courseObj.CertificateUrl);
            }
        }

        /// <summary>
        /// The DownloadCertificate
        /// </summary>
        /// <param name="url">The url<see cref="string"/></param>
        /// <returns>The <see cref="Task{EnumHelper.Status}"/></returns>
        public void DownloadCertificate(string url)
        {
            string fileName = UtilityHelper.GetFilename(url);
            DependencyService.Get<IFileManager>().DownloadCertificate(url, fileName, this.courseObj.Id);
        }
    }
}
