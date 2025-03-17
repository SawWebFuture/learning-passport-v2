// ***********************************************************************
// <copyright file="CertificateView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Plugin.Permissions.Abstractions;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Pages;
    using Rg.Plugins.Popup.Services;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// CertificateView
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CertificateView : PopupPage
    {
        /// <summary>
        /// The certificate view model
        /// </summary>
        private CertificateViewModel certificateViewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="CertificateView"/> class.
        /// </summary>
        /// <param name="courseCompleted">if set to <c>true</c> [course completed].</param>
        /// <param name="courseObj">The courseObj<see cref="Course"/></param>
        public CertificateView(bool courseCompleted, Course courseObj)
        {
            this.InitializeComponent();
            this.ViewCertificateBtn.Text = AppResource.DownloadString.ToUpper();
            this.certificateViewModel = new CertificateViewModel(courseCompleted, courseObj);
            this.BindingContext = this.certificateViewModel;

            TapGestureRecognizer closePopUpTapGestureRecognizer = new TapGestureRecognizer();
            closePopUpTapGestureRecognizer.Tapped += this.ClosePopUpTapGestureRecognizer_Tapped;
            this.CloseImage.GestureRecognizers.Add(closePopUpTapGestureRecognizer);

            this.HasSystemPadding = true;
            this.HasKeyboardOffset = true;
            this.SystemPaddingSides = Rg.Plugins.Popup.Enums.PaddingSide.All;
        }

        /// <summary>
        /// Called when [appearing animation end].
        /// </summary>
        protected override async void OnAppearingAnimationEnd()
        {
            base.OnAppearingAnimationEnd();

            if (DependencyService.Get<ICheckAccessibility>().IsAccessibilityEnabled())
            {
                // have to delay to set the accessibility focus
                await Task.Delay(500);
                UtilityHelper.SetAccessibilityFocusToControl(this.CertificateHeader);
            }
        }

        /// <summary>
        /// Handles the Tapped event of the ClosePopUpTapGestureRecognizer control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private async void ClosePopUpTapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            await this.ClosePopup();
        }

        /// <summary>
        /// Handles the Clicked event of the Ok control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        public async void Ok_Clicked(object sender, EventArgs e)
        {
            await this.ClosePopup();
        }

        /// <summary>
        /// Handles the Clicked event of the Download control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        public async void Download_Clicked(object sender, EventArgs e)
        {
            bool storagePermission = await PermissionsUtil.CheckPermissionAsync(Permission.Storage);
            if (storagePermission)
            {
                await this.certificateViewModel.GetAndDownloadCertificate();
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await this.ClosePopup();
                });
            }
        }

        /// <summary>
        /// The ClosePopup
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        private async Task ClosePopup()
        {
            if (PopupNavigation.Instance.PopupStack.Any())
            {
                await this.Navigation.PopPopupAsync();
            }
        }
    }
}
