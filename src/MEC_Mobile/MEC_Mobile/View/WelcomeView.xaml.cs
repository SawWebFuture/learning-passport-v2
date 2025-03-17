// ***********************************************************************
// <copyright file="WelcomeView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;    
    using System.Linq;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="WelcomeView" />
    /// </summary>
    public partial class WelcomeView : ContentPage
    {
        /// <summary>
        /// Gets or sets the PlatformParameters
        /// </summary>
        public object PlatformParameters { get; set; }

        /// <summary>
        /// Defines the AcquireTokenStatus
        /// </summary>
        private bool AcquireTokenStatus = false;

        /// <summary>
        /// Defines the mainPage
        /// </summary>
        private BaseContentView mainPage;

        /// <summary>
        /// Initializes a new instance of the <see cref="WelcomeView"/> class.
        /// </summary>
        /// <param name="mainPage">The mainPage<see cref="BaseContentView"/></param>
        public WelcomeView(BaseContentView mainPage)
        {
            this.InitializeComponent();
            this.FlowDirection = StringConstants.FlexDirection;
            NavigationPage.SetHasNavigationBar(this, false);
            this.mainPage = mainPage;

            if (!this.AcquireTokenStatus)
            {
                this.acquireToken();
            }
        }

        /// <summary>
        /// The acquireToken
        /// </summary>
        private async void acquireToken()
        {
            try
            {
                /**
                 * Default aadhaar authentication
                 */

                string selectedLanguageCode = (StringConstants.localizationLanguagesAndCodes?.FirstOrDefault(x => x.Value.Equals(Settings.LocalizedLanguage)).Key);

                string token = await ClientAbstractionLayer.Instance().GetDefaultClient().Login(this.PlatformParameters, selectedLanguageCode);

                if (token != null)
                {
                    if (token.Equals(StringConstants.BackPressed))
                    {
                        MainPage.ShouldExitApp = true;
                        this.OnBackButtonPressed();
                    }
                    else if (token.Equals(StringConstants.UserIdNotWhiteListedErrorCode))
                    {
                        await this.DisplayAlert(AppResource.UnauthorizedTitle, AppResource.UnauthorizedMessage, AppResource.OKTitle);
                        await App.SignoutUser();
                        this.acquireToken();
                    }
                    else
                    {
                        await this.Navigation.PopModalAsync();
                        MessagingCenter.Send(this.mainPage, StringConstants.MessageAuthToken, token);
                        this.AcquireTokenStatus = true;
                    }
                }
                else
                {
                    await ShowErrorAlert(AppResource.ErrorOccuredText, AppResource.LoginFailureText, AppResource.DismissText);
                    if (!this.AcquireTokenStatus)
                    {
                        //// [ToDo] Need to have a retry count here, or the user will
                        //// end up in an infinite loop of acquire token
                        this.acquireToken();
                    }
                }
            }
            catch (Exception ee)
            {
                await ShowErrorAlert(AppResource.ErrorOccuredText, AppResource.ExceptionMessageText + ee.Message, AppResource.DismissText);
                if (!this.AcquireTokenStatus)
                {
                    //// [ToDo] Need to have a retry count here, or the user will
                    //// end up in an infinite loop of acquire token
                    this.acquireToken();
                }
            }
        }

        /// <summary>
        /// The OnBackButtonPressed
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            return base.OnBackButtonPressed();
        }
    }
}
