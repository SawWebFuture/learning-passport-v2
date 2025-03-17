// ***********************************************************************
// <copyright file="ProfileView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Plugin.Connectivity;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Services;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="ProfileView" />
    /// </summary>
    public partial class ProfileView : BaseContentView, IViewUpdateListener
    {
        /// <summary>
        /// Defines the isRefreshProfileList
        /// </summary>
        private bool isRefreshProfileList = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileView"/> class.
        /// </summary>
        public ProfileView()
        {
            this.InitializeComponent();
            this.ProfileViewModel = new ProfileViewModel();
            this.BindingContext = this.ProfileViewModel;
            this.Title = AppResource.ProfileMenuTitle;

            this.callTime = DateTime.Now;
            this.ProfileViewModel.ShowLoginViewOnTokenFailure += ShowLoginView;
            this.ProfileViewModel.GetUserProfileDetails();
            ProviewViewList.Effects.Clear();
            ProviewViewList.Effects.Add(Effect.Resolve(AutomationConstants.ListViewEffectGroupName));
            this.ProfileViewModel.ListItemCountHelpText = AccessibilityResource.InListText + this.ProfileViewModel.ProfileElementsList.Count + AccessibilityResource.ItemsText + AccessibilityResource.DoubleTapToEditHelpText;

        }

        /// <summary>
        /// Gets or sets the ProfileViewModel
        /// </summary>
        internal ProfileViewModel ProfileViewModel { get; set; }

        /// <summary>
        /// The ProfileItemSelected
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="SelectedItemChangedEventArgs"/></param>
        public void ProfileItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            ((ListView)sender).SelectedItem = null;
        }

        /// <summary>
        /// The PrivacyTermsClicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="args">The args<see cref="EventArgs"/></param>
        internal void PrivacyTermsClicked(object sender, EventArgs args)
        {
            if (!string.IsNullOrEmpty(this.ProfileViewModel.PrivacyUrl))
            {
                Device.OpenUri(new Uri(this.ProfileViewModel.PrivacyUrl));
            }
        }

        /// <summary>
        /// The OnTapGestureRecognizerTapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="args">The args<see cref="EventArgs"/></param>
        internal async void OnTapGestureRecognizerTapped(object sender, EventArgs args)
        {
            try
            {
                if (CrossConnectivity.Current.IsConnected)
                {
                    UserProfileItem editElement = (UserProfileItem)((TappedEventArgs)args).Parameter;
                    if (editElement != null && editElement.Editable != false && this.ProfileViewModel != null)
                    {
                        MessagingCenter.Subscribe<ProfileEditPopupView, bool>(this, StringConstants.ProfileRefreshMsg, (popupsender, isRefrshProfileFlag) =>
                        {
                            this.isRefreshProfileList = isRefrshProfileFlag;
                            this.ProfileViewModel.RefreshProfileElementsList();
                            MessagingCenter.Unsubscribe<ProfileView, bool>(this, StringConstants.ProfileRefreshMsg);
                        });
                        await this.Navigation.PushPopupAsync(new ProfileEditPopupView(editElement));
                    }
                }
                else
                {
                    await this.DisplayAlert(null, AppResource.NetworkError, AppResource.OKTitle);
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on ProfileView.Profile_EditClick ", ex);
            }
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            /**
             * Removing the subscribtion 
             */
            MessagingCenter.Unsubscribe<ProfileView, string>(this, StringConstants.ProfileRefreshMsg);
            if (this.isRefreshProfileList)
            {
                this.isRefreshProfileList = false;
                this.ProfileViewModel.RefreshProfileElementsList();
            }
        }

        /// <summary>
        /// The OnDisappearing
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.ProfileViewModel.OnViewDisAppear();
            }
        }

        /// <summary>
        /// Application developers can override this method to provide behavior when the back button is pressed.
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            if (PopupNavigation.Instance.PopupStack.Any())
            {
                this.Navigation.PopPopupAsync();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Shows the login view.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public async void ShowLoginView(object sender, bool showLoginView)
        {
            this.SetViewUpdateListener(this);
            this.SubscribeForAuthToken();
            await this.Navigation.PushModalAsync(new WelcomeView(this));
        }

        /// <summary>
        /// Navigates the view handling.
        /// </summary>
        /// <param name="token">The token.</param>
        void IViewUpdateListener.NavigateViewHandling(string token)
        {
            this.ProfileViewModel.GetUserProfileDetails();
        }
    }
}
