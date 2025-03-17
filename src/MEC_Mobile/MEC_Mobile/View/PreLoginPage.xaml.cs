// ***********************************************************************
// <copyright file="PreLoginPage.xaml.cs" 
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
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="PreLoginPage" />
    /// </summary>
    public partial class PreLoginPage : BaseContentView
    {
        /// <summary>
        /// Defines the parentPage
        /// </summary>
        internal BaseContentView parentPage = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="PreLoginPage"/> class.
        /// </summary>
        /// <param name="parentPage">The parentPage<see cref="BaseContentView"/></param>
        public PreLoginPage(BaseContentView parentPage)
        {
            this.InitializeComponent();
            this.parentPage = parentPage;
            this.LogoName.Text = DeploymentConstants.AppTitle;
            this.LoginBtn.Text = AppResource.LoginBtnText;
            this.LoginBtn.Clicked += this.LoginBtn_Clicked;
            this.RegisterBtn.Text = AppResource.RegisterBtnText;
            this.RegisterBtn.Clicked += this.RegisterBtn_Clicked;
        }

        /// <summary>
        /// The LoginBtn_Clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void LoginBtn_Clicked(object sender, EventArgs e)
        {
            if (App.NavRootpage.Navigation.ModalStack.Count > 0)
            {
                await App.NavRootpage.Navigation.PopModalAsync();
            }
            await App.NavRootpage.Navigation.PushModalAsync(new WelcomeView(this.parentPage));
        }

        /// <summary>
        /// The RegisterBtn_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void RegisterBtn_Clicked(object sender, EventArgs e)
        {
            Device.OpenUri(new Uri(StringConstants.LinkedInRegisterUrl));
        }
    }
}
