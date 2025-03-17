// ***********************************************************************
// <copyright file="MainViewModel.cs" 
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
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;

    /// <summary>
    /// Defines the <see cref="MainViewModel" />
    /// </summary>
    internal class MainViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Defines the IClientConfigurationManager
        /// </summary>
        private IClientConfigurationManager iClientConfigurationManager;

        /// <summary>
        /// Defines the errorMessageVisible
        /// </summary>
        private bool errorMessageVisible;

        /// <summary>
        /// Gets or sets a value indicating whether ErrorMessageVisible
        /// </summary>
        public bool ErrorMessageVisible
        {
            get => this.errorMessageVisible;

            set
            {
                this.errorMessageVisible = value;
                this.RaisePropertyChanged("ErrorMessageVisible");
            }
        }

        /// <summary>
        /// Defines the errorMessage
        /// </summary>
        private string errorMessage;

        /// <summary>
        /// Gets or sets the ErrorMessage
        /// </summary>
        public string ErrorMessage
        {
            get => this.errorMessage;

            set
            {
                this.errorMessage = value;
                this.RaisePropertyChanged("ErrorMessage");
            }
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Checks the user status and launch view.
        /// </summary>
        /// <returns>The <see cref="Task{ClientConstants.ClientConfigUserResponse}"/></returns>
        internal async Task<ClientConstants.ClientConfigUserResponse> CheckAndLaunchView()
        {
            this.IsLoading = true;
            this.ErrorMessageVisible = false;
            this.iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
            ClientConstants.ClientConfigUserResponse userStatus = await this.iClientConfigurationManager.GetUserStatus();

            if (userStatus == ClientConstants.ClientConfigUserResponse.USER_NOT_REGISTERED)
            {
                this.ErrorMessageVisible = true;
                this.ErrorMessage = this.GetErrorText(ErrorHelper.StatusCodes.User_Not_Registered);
            }
            else if (userStatus == ClientConstants.ClientConfigUserResponse.NETWORK_FAILURE_ERROR)
            {
                this.ErrorMessageVisible = true;
                this.ErrorMessage = this.GetErrorText(ErrorHelper.StatusCodes.No_Internet_Connectivity);
            }
            else if (userStatus == ClientConstants.ClientConfigUserResponse.FAILURE)
            {
                this.ErrorMessageVisible = true;
                this.ErrorMessage = this.GetErrorText(ErrorHelper.StatusCodes.Data_Fetch_Error);
            }

            this.IsLoading = false;
            return userStatus;
        }

        /// <summary>
        /// Gets the error text.
        /// </summary>
        /// <param name="statusCode">The status code.</param>
        /// <returns>The <see cref="string"/></returns>
        private string GetErrorText(ErrorHelper.StatusCodes statusCode)
        {
            return ErrorHelper.GetErrorMessage(ErrorHelper.EnumRestApi.GetUserStatus, statusCode);
        }
    }
}
