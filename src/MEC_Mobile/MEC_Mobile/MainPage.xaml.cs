// ***********************************************************************
// <copyright file="MainPage.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using Plugin.Connectivity;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="MainPage" />
    /// </summary>
    public partial class MainPage : BaseContentView, IViewUpdateListener
    {
        /// <summary>
        /// Defines the clientConfigurationManager
        /// </summary>
        private IClientConfigurationManager clientConfigurationManager;

        /// <summary>
        /// Gets or sets a value indicating whether Retry
        /// </summary>
        private bool Retry { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MainPage"/> class.
        /// </summary>
        public MainPage()
        {
            this.InitializeComponent();
            NavigationPage.SetHasNavigationBar(this, false);
            bool isJobs = ConversionHelper.ConvertValue<bool>(DeploymentConstants.ViewJobs);
            if (!isJobs)
            {
                this.Title = DeploymentConstants.AppTitle;
            }
            else
            {
                this.Title = AppResource.CoursesTabTitle;
            }

            this.RetryBtn.Clicked += this.RetryBtn_Clicked;
            if (string.IsNullOrEmpty(Settings.AuthData))
            {
                this.ErrorStack.IsVisible = true;
            }
            else
            {
                this.ErrorStack.IsVisible = false;
            }

            this.ErrorRetryLabel.GestureRecognizers.Add(new TapGestureRecognizer
            {
                Command = new Command(() => this.OnLabelClicked()),
            });

            ShouldExitApp = false;

            MessagingCenter.Subscribe<string>(this, StringConstants.ExitAppMsg, (showState) =>
            {
                MessagingCenter.Unsubscribe<string>(this, StringConstants.ExitAppMsg);
                this.PleaseWaitLabel.Text = AppResource.PressBackToExit;
                this.Loader.IsVisible = false;
            });
        }

        /// <summary>
        /// The OnLabelClicked
        /// </summary>
        private void OnLabelClicked()
        {
            Device.OpenUri(new Uri(ApiConstants.BaseUrl));
        }

        /// <summary>
        /// The Retry Button Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void RetryBtn_Clicked(object sender, EventArgs e)
        {
            this.StartView(true);
        }

        /// <summary>
        /// The invokeApp
        /// </summary>
        public void InvokeApp()
        {
            try
            {
                this.clientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                this.clientConfigurationManager.InitializeDataBase();
                base.SetViewUpdateListener(this);
                base.SubscribeForAuthToken();

                // StringConstants.ShowLocalizationView is local flag to disable the localization screens for now
                // Show localization view when app has more than one default language, default language is English
                if (Settings.LocalizedLanguage == string.Empty || !Settings.IsLoggedIn)
                {
                    LanguageSelectionView languageView = new LanguageSelectionView(this);
                    MessagingCenter.Subscribe<MainPage, string>(this, StringConstants.LanguageSelected, (sender, selectedLanguage) =>
                    {                       
                        Settings.LocalizedLanguage = selectedLanguage;
                        this.SetLocalizationLanguage();
                        this.AcquireToken();
                        this.MainStack.Children.Remove(languageView);
                        this.ActivityStack.IsVisible = true;
                        this.PleaseWaitLabel.Text = AppResource.PleaseWait;
                        this.MainStack.VerticalOptions = LayoutOptions.CenterAndExpand;
                        MessagingCenter.Unsubscribe<MainPage, string>(this, StringConstants.LanguageSelected);
                    });

                    this.ActivityStack.IsVisible = false;
                    this.MainStack.VerticalOptions = LayoutOptions.FillAndExpand;
                    this.MainStack.Children.Add(languageView);
                }
                else
                {
                    this.SetLocalizationLanguage();
                    this.AcquireToken();
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in MainPage.invokeApp ", ex);
            }
        }

        /// <summary>
        /// The SetLocalizationLanguage
        /// </summary>
        private void SetLocalizationLanguage()
        {
            try
            {
                if (Settings.LocalizedLanguage != string.Empty)
                {
                    StringConstants.FlexDirection = UtilityHelper.FlexDirection();
                    string selectedLanguage = Settings.LocalizedLanguage;
                    string languageCode = StringConstants.localizationLanguagesAndCodes.FirstOrDefault(language => language.Value == selectedLanguage).Key;
                    DependencyService.Get<ICultureInfo>().SetCurrentCulture(languageCode);
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on MainPage.SetLocalizationLanguage ", ex);
            }
        }

        /// <summary>
        /// The OnBackButtonPressed
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            base.DeleteUpdateListener(this);
            return base.OnBackButtonPressed();
        }

        /// <summary>
        /// The Reload
        /// </summary>
        private async void Reload()
        {
            ClientAbstractionLayer.Instance().GetDefaultClient().InitializeLogin();
            await this.Navigation.PushModalAsync(new WelcomeView(this));
        }

        /// <summary>
        /// The StartView
        /// </summary>
        /// <param name="retry">The retry<see cref="bool"/></param>
        private async void StartView(bool retry)
        {
            try
            {
                Settings.IsLoggedIn = true;
                CoursesViewModelLocator.MainPageModel.IsLoading = true;
                this.Retry = retry;
                this.SetLocalizationLanguage();

#if (!DEBUG)
                {
                    if (CrossConnectivity.Current.IsConnected)
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            bool isUpdate = await DependencyService.Get<IAppInformation>().CheckUpdate();
                        });
                    }
                }
#endif

                if (Settings.IsProfileCompleted)
                {
                    App.MoveToCoursesViewAfterLogin();
                }
                else
                {
                    // Check if user profile is complete, if yes navigate inside, if no then navigate to registration page, 
                    // if no internet then check if local profile is complete by checking fn and ln and then navigate accordingly to inside or registration.
                    if (CrossConnectivity.Current.IsConnected)
                    {
                        var userDetails = await ClientAbstractionLayer.Instance().GetDefaultClient().GetUserProfileDetailsFromService();
                        if (userDetails.Item1 != null)
                        {
                            bool isProfileCompleted = this.CheckIfProfileIsComplete(userDetails.Item1);
                            if (isProfileCompleted)
                            {
                                App.MoveToCoursesViewAfterLogin();
                                Settings.IsProfileCompleted = true;
                            }
                            else
                            {
                                CoursesViewModelLocator.MainPageModel.IsLoading = false;
                                this.ShowRegistrationView(userDetails.Item1);
                            }
                        }
                        else
                        {
                            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
                            {
                                NavigationPage.SetHasNavigationBar(this, true);
                                CoursesViewModelLocator.MainPageModel.ErrorMessage = AppResource.ServiceFailureError;
                                CoursesViewModelLocator.MainPageModel.ErrorMessageVisible = true;
                            });
                        }
                    }
                    else
                    {
                        // Get Details form DB 
                        // if available navigate to Main screen.
                        // if not available then show error.
                        List<UserProfileItem> userDetails = ClientAbstractionLayer.Instance().GetDefaultClient().GetUserProfileDetailsFromDB();
                        if (userDetails != null)
                        {
                            bool isProfileCompleted = this.CheckIfProfileIsComplete(userDetails);
                            if (isProfileCompleted)
                            {
                                App.MoveToCoursesViewAfterLogin();
                                Settings.IsProfileCompleted = true;
                            }
                            else
                            {
                                CoursesViewModelLocator.MainPageModel.IsLoading = false;
                                this.ShowRegistrationView(userDetails);
                            }
                        }
                        else
                        {
                            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
                            {
                                NavigationPage.SetHasNavigationBar(this, true);
                                CoursesViewModelLocator.MainPageModel.ErrorMessage = AppResource.ServiceFailureError;
                                CoursesViewModelLocator.MainPageModel.ErrorMessageVisible = true;
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on StartView ", ex);
            }
        }

        /// <summary>
        /// The acquireToken
        /// </summary>
        private async void AcquireToken()
        {
            try
            {
                await ClientAbstractionLayer.Instance().GetDefaultClient().AcquireLoginTokenWithoutUserInput();
                if (string.IsNullOrEmpty(Settings.AuthData))
                {
                    throw new Exception("Acquire token failed");
                }
            }
            catch (System.Exception)
            {
                if (string.IsNullOrEmpty(Settings.AuthData))
                {
                    if (StringConstants.loginFlowType == LoginFlowType.LinkedIn)
                    {
                        await this.Navigation.PushModalAsync(new PreLoginPage(this));
                    }
                    else
                    {
                        await this.Navigation.PushModalAsync(new WelcomeView(this));
                    }

                    return;
                }

                if (CrossConnectivity.Current.IsConnected &&
                    !string.IsNullOrEmpty(Settings.AuthData))
                {
                    /**
                     * With network connected unable to retreive the token from TokenCache
                     * cleaning up previous token
                     */

                    // AccountStoreHelper.GetAccountStoreHelper().RemoveUserTokenFromAccount();
                    await this.Navigation.PushModalAsync(new WelcomeView(this));
                    return;
                }
            }

            this.StartView(true);
        }

        /// <summary>
        /// The NavigateViewHandling
        /// </summary>
        /// <param name="token">The token<see cref="string"/></param>
        void IViewUpdateListener.NavigateViewHandling(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                this.ErrorStack.IsVisible = false;
                this.StartView(false);
            }
            else
            {
                this.ErrorStack.IsVisible = true;
                this.Reload();
            }
        }

        /// <summary>
        /// The CheckIfProfileIsComplete
        /// </summary>
        /// <param name="userDetails">The userDetails<see cref="List{UserProfileItem}"/></param>
        /// <returns>The <see cref="bool"/></returns>
        private bool CheckIfProfileIsComplete(List<UserProfileItem> userDetails)
        {
            string firstName = userDetails?.FirstOrDefault(x => x.MappingId == (int)ProfileFields.FirstName)?.Value?.ToString();
            string lastName = userDetails?.FirstOrDefault(x => x.MappingId == (int)ProfileFields.LastName)?.Value?.ToString();
            return (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName)) ? false : true;
        }

        /// <summary>
        /// The ShowProfileView
        /// </summary>
        /// <param name="currentUser">The currentUser<see cref="List{UserProfileFields}"/></param>
        private void ShowRegistrationView(List<UserProfileItem> currentUser)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                if (currentUser != null)
                {
                    // we should go to UserProfileView first profile screen page only if GetUserProfileData api call is successfull.
                    UserProfileView profileView = new UserProfileView(this, currentUser);
                    this.MainStack.VerticalOptions = LayoutOptions.FillAndExpand;
                    this.MainStack.Children.Add(profileView);
                }
                else
                {
                    // For service api fail we are sending userProfileData response as null from service layer, and  in that case we are showing Main page screen with error message.
                    NavigationPage.SetHasNavigationBar(this, true);
                    CoursesViewModelLocator.MainPageModel.ErrorMessage = AppResource.ServiceFailureError;
                    CoursesViewModelLocator.MainPageModel.ErrorMessageVisible = true;
                }
            });
        }

        /// <summary>
        /// The should exit application
        /// </summary>
        public static bool ShouldExitApp;

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (ShouldExitApp)
            {
                ShouldExitApp = false;
                base.OnBackButtonPressed();
            }
        }
    }
}
