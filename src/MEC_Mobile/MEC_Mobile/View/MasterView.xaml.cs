// ***********************************************************************
// <copyright file="MasterView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.Generic;
    using FFImageLoading.Forms;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ErrorManager;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// Defines the <see cref="MasterView" />
    /// </summary>
    public partial class MasterView : ContentPage
    {
        /// <summary>
        /// Gets or sets the MenuItems
        /// </summary>
        private List<Model.Menu> MenuItems { get; set; }

        /// <summary>
        /// Gets the ListView
        /// </summary>
        public ListView ListView => this.listView;

        /// <summary>
        /// Defines the masterViewModel
        /// </summary>
        private MasterViewModel masterViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="MasterView"/> class.
        /// </summary>
        public MasterView()
        {
            this.InitializeComponent();
            this.masterViewModel = new MasterViewModel();
            this.BindingContext = this.masterViewModel;
            this.SetMenuItemsWithLocalization();
            this.Title = DeploymentConstants.AppTitle;
            this.BackgroundColor = Color.Transparent;
            this.UserName.Text = AppResource.BlankUsername;

            TapGestureRecognizer profileTapGestureRecognizer = new TapGestureRecognizer();
            profileTapGestureRecognizer.Tapped += this.UpdateProfilePicture_Tapped;
            this.UserImage.GestureRecognizers.Add(profileTapGestureRecognizer);
            this.UserBgImage.GestureRecognizers.Add(profileTapGestureRecognizer);
            this.UserCircularImage.GestureRecognizers.Add(profileTapGestureRecognizer);
            this.UserCircularImage.Error += this.HandleUserImageError;
            listView.Effects.Clear();
            listView.Effects.Add(Effect.Resolve(AutomationConstants.ListViewEffectGroupName));

        }

        /// <summary>
        /// The UpdateUserName
        /// </summary>
        /// <param name="userName">The userName<see cref="string"/></param>
        public void UpdateUserName(string userName)
        {
            if (this.masterViewModel != null)
            {
                this.masterViewModel.UserName = string.IsNullOrEmpty(userName) ? AppResource.BlankUsername : userName;
            }
        }

        /// <summary>
        /// Sets the profile data.
        /// </summary>
        public void SetProfileData()
        {
            this.masterViewModel.SetProfileData();
        }

        /// <summary>
        /// The HandleUserImageError
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="CachedImageEvents.ErrorEventArgs"/></param>
        private void HandleUserImageError(object sender, CachedImageEvents.ErrorEventArgs e)
        {
            this.masterViewModel.ProfilePicUrl = IconConstantsHelper.UserIcon;
            this.masterViewModel.IsBgPicVisible = true;
        }

        /// <summary>
        /// The UpdateProfilePicture_Tapped
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private async void UpdateProfilePicture_Tapped(object sender, EventArgs e)
        {
            MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
            if (masterDetailsView != null)
            {
                MessagingCenter.Subscribe<MasterView, string>(this, StringConstants.ProfilePicUpdateMsg, (profileSender, profilePicUrl) =>
                {
                    masterDetailsView.IsPresented = true;
                    if (!string.IsNullOrEmpty(profilePicUrl))
                    {
                        this.masterViewModel.ProfilePicUrl = profilePicUrl;
                        this.masterViewModel.IsBgPicVisible = false;
                    }
                    MessagingCenter.Unsubscribe<MasterView, string>(this, StringConstants.ProfilePicUpdateMsg);
                });
                await masterDetailsView.Detail.Navigation.PushAsync(new UserprofilePicView(this, this.masterViewModel.ProfilePicUrl));
                masterDetailsView.IsPresented = false;
            }
        }

        /// <summary>
        /// Handles the Tapped event of the SignOut.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private async void Signout_Tapped(object sender, EventArgs e)
        {
            try
            {
                bool confirmLogout = await App.Current.MainPage.DisplayAlert(AppResource.LogoutMenuTitle, AppResource.LogoutAlertMessage, AppResource.YesTitle, AppResource.NoTitle);
                if (confirmLogout)
                {
                    await App.SignoutUser();
                    App.SetMainPageToLogin();
                }
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert(AppResource.LogoutMenuTitle, AppResource.ServiceFailureError, AppResource.OKTitle);
                ExceptionHandler.HandleException("Error in LogOut: ", ex);
            }
        }

        /// <summary>
        /// The GetMenuItems
        /// </summary>
        public void SetMenuItemsWithLocalization()
        {
            this.MenuItems = new List<Model.Menu>
            {
                new Model.Menu
                {
                    Title = AppResource.ProfileMenuTitle,
                    IconSource = MenuProfileIcon,
                    TargetType = typeof(ProfileView)
                },

                new Model.Menu
                {
                    Title = AppResource.DownloadsMenuTitle,
                    IconSource = MenuDownloadsIcon,
                    TargetType = typeof(DownloadsView)
                },

                new Model.Menu
                {
                    Title = AppResource.AboutTitle,
                    IconSource = AboutImage,
                    TargetType = typeof(AboutView)
                }
            };
            bool isExitEnable = ConversionHelper.ConvertValue<bool>(DeploymentConstants.IsExitEnable);
            if (isExitEnable)
            {
                this.MenuItems.Add(new Model.Menu { Title = AppResource.ExitTitle, IconSource = ExitImage });
            }

            this.LogoutMenu.Text = AppResource.LogoutMenuTitle;
            this.listView.FlowDirection = StringConstants.FlexDirection;
            this.listView.ItemsSource = this.MenuItems;            
        }

        /// <summary>
        /// The listViewItemSelected
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="SelectedItemChangedEventArgs"/></param>
        private void listViewItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            this.ListView.SelectedItem = null;
            Model.Menu item = e.SelectedItem as Model.Menu;
            if (item != null)
            {

                if (item.TargetType != null)
                {
                    MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
                    if (masterDetailsView != null)
                    {
                        masterDetailsView.Detail.Navigation.PopAsync();
                        masterDetailsView.Detail.Navigation.PushAsync(((Page)Activator.CreateInstance(item.TargetType)));
                        masterDetailsView.IsPresented = false;
                    }
                }
                else if (item.Title.Equals(AppResource.ExitTitle))
                {
                    MasterDetailsView masterDetailsView = App.NavRootpage as MasterDetailsView;
                    masterDetailsView.IsPresented = false;
                    DependencyService.Get<IAppInformation>().ExitApp();
                }                
            }
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.UserCircularImage.Error -= this.HandleUserImageError;
            }
        }
    }
}
