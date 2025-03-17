// ***********************************************************************
// <copyright file="UserprofilePicView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using FFImageLoading.Forms;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// Defines the <see cref="UserprofilePicView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UserprofilePicView : ContentPage
    {
        /// <summary>
        /// Gets or sets the user profile Pic ViewModel
        /// </summary>
        private UserprofilePicViewModel userprofilePicViewModel { get; set; }

        /// <summary>
        /// Gets or sets the masterView
        /// </summary>
        internal MasterView masterView { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserprofilePicView"/> class.
        /// </summary>
        /// <param name="masterView">The masterView<see cref="MasterView"/></param>
        /// <param name="profileUrl">The profileUrl<see cref="string"/></param>
        public UserprofilePicView(MasterView masterView, string profileUrl)
        {
            this.InitializeComponent();
            this.masterView = masterView;
            this.userprofilePicViewModel = new UserprofilePicViewModel();
            this.BindingContext = this.userprofilePicViewModel;

            this.PictureImg.Rotation = (StringConstants.FlexDirection == FlowDirection.RightToLeft) ? StringConstants.ProfileHeaderTitleIconRotation : 0;

            if (profileUrl != UserIcon)
            {
                this.userprofilePicViewModel.ProfilePicture = profileUrl;
            }

            this.UserProfileImage.Error += this.HandleProfileImageError;
        }

        /// <summary>
        /// Next action.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        public async void Submit_clicked(object sender, EventArgs e)
        {
            bool updateStatus = await this.userprofilePicViewModel.UpdateProfilePicture();
            if (updateStatus)
            {
                MessagingCenter.Send(this.masterView, StringConstants.ProfilePicUpdateMsg, this.userprofilePicViewModel.ProfilePicture);
                await this.Navigation.PopAsync();
            }
        }

        /// <summary>
        /// The Skip_clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        public void Skip_clicked(object sender, EventArgs e)
        {
            MessagingCenter.Send(this.masterView, StringConstants.ProfilePicUpdateMsg, string.Empty);
            this.Navigation.PopAsync();
        }

        /// <summary>
        /// The HandleProfileImageError
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="CachedImageEvents.ErrorEventArgs"/></param>
        private void HandleProfileImageError(object sender, CachedImageEvents.ErrorEventArgs e)
        {
            this.userprofilePicViewModel.ProfilePicture = IconConstantsHelper.ForumsUserFallbackIcon;
        }

        /// <summary>
        /// The OnParentSet
        /// </summary>
        protected override void OnParentSet()
        {
            base.OnParentSet();

            if (this.Parent == null)
            {
                this.UserProfileImage.Error -= this.HandleProfileImageError;
            }
        }
    }
}
