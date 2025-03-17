// ***********************************************************************
// <copyright file="ServiceManagerError.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ErrorManager
{
    using System;
    using System.Net.Http;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;

    /// <summary>
    /// Defines the <see cref="ServiceManagerError" />
    /// </summary>
    internal class ServiceManagerError : Exception
    {
        /// <summary>
        /// Defines the SERVICENETWORKFAILURE
        /// </summary>
        public static readonly string SERVICENETWORKFAILURE = AppResource.NetworkError;

        /// <summary>
        /// Defines the SERVICENETWORKFAILURERETRY
        /// </summary>
        public static readonly string SERVICENETWORKFAILURERETRY = AppResource.ServiceNetworkFailureRetry;

        /// <summary>
        /// The service API code
        /// </summary>
        private readonly ErrorHelper.EnumRestApi serviceApiCode;

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceManagerError"/> class.
        /// </summary>
        /// <param name="message">The message<see cref="string"/></param>
        public ServiceManagerError(string message) : base(message)
        {
            AppCenterAnalyticsTracking.TrackAppException(this, false);
            AppCenterAppTracking.TrackCustomException(this);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ServiceManagerError"/> class.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="innerException">The inner exception.</param>
        /// <param name="serviceApiCode">The service API code.</param>
        public ServiceManagerError(string message, Exception innerException, ErrorHelper.EnumRestApi serviceApiCode = ErrorHelper.EnumRestApi.None) : base(message, innerException ?? new Exception(message))
        {
            this.serviceApiCode = serviceApiCode;
            AppCenterAnalyticsTracking.TrackAppException(this, false);
            AppCenterAppTracking.TrackCustomException(this);
        }

        /// <summary>
        /// The ToString
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public
        override string ToString()
        {
            return "ServiceManagerError: " + this.Message;
        }

        /// <summary>
        /// The getErrorText
        /// </summary>
        /// <returns>The <see cref="string"/></returns>
        public string GetErrorText()
        {
            string errorText = string.Empty;
            if (this.InnerException is System.IO.IOException ||
                 this.InnerException is System.Net.WebException)
            {
                errorText = SERVICENETWORKFAILURERETRY;
            }
            else
            {
                /**
                 * Fatal service error
                 */
                errorText = SERVICENETWORKFAILURE;
            }

            return errorText;
        }

        /// <summary>
        /// Gets the error information.
        /// </summary>
        /// <returns></returns>
        public Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> GetErrorInfo()
        {
            ErrorHelper.StatusCodes errorCode;

            if (this.InnerException != null && this.InnerException is Refit.ApiException &&
                ((Refit.ApiException)this.InnerException).StatusCode == System.Net.HttpStatusCode.NoContent)
            {
                errorCode = ErrorHelper.StatusCodes.No_Content_From_Service;
            }
            else if (this.InnerException is HttpRequestException && this.InnerException.InnerException != null && this.InnerException.InnerException is System.Net.WebException && (((System.Net.WebException)this.InnerException.InnerException).Status == System.Net.WebExceptionStatus.ConnectFailure || (int)((System.Net.WebException)this.InnerException.InnerException).Status == ErrorHelper.NameResolutionFailure))
            {
                errorCode = ErrorHelper.StatusCodes.No_Internet_Connectivity;
            }
            else if (this.InnerException?.GetType()?.ToString() == StringConstants.JavaNetUnknownHostException)
            {
                //// we are getting Java exception as we are using AndroidClientHandler to meet TLS security guidelines.
                //// Previously we used to get WebException with HttpclientHandler.
                //// As Xamarin has no wraper for this exception we are handling this as below.
                //// More info: https://bugzilla.xamarin.com/show_bug.cgi?id=47783

                errorCode = ErrorHelper.StatusCodes.No_Internet_Connectivity;
            }
            else
            {
                /**
                * Fatal service error
                */
                errorCode = ErrorHelper.StatusCodes.Data_Fetch_Error;
            }

            Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = Tuple.Create<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes>(this.serviceApiCode, errorCode);
            return errorInfo;
        }
    }
}
