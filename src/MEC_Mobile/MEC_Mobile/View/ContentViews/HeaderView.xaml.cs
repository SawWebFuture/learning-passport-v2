// ***********************************************************************
// <copyright file="HeaderView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View.ContentViews
{
    using System;
    using System.Linq;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="HeaderView" />
    /// </summary>
    public partial class HeaderView : ContentView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HeaderView"/> class.
        /// </summary>
        public HeaderView()
        {
            this.InitializeComponent();
            this.userName = "";
            this.BackBtn.BackgroundColor = Color.Transparent;
        }

        /// <summary>
        /// Defines the _headerTitle
        /// </summary>
        private string _headerTitle;

        /// <summary>
        /// Gets or sets the headerTitle
        /// </summary>
        public string headerTitle
        {
            get => this._headerTitle;
            set
            {
                this._headerTitle = value;
                this.HeaderTitle.Text = this._headerTitle;
            }
        }

        /// <summary>
        /// Defines the _userName
        /// </summary>
        private string _userName;

        /// <summary>
        /// Gets or sets the userName
        /// </summary>
        public string userName
        {
            get => this._userName;
            set
            {
                this._userName = value;
                this.UserName.Text = this._userName;
            }
        }

        /// <summary>
        /// Defines the _setHasBackButton
        /// </summary>
        private bool _setHasBackButton;

        /// <summary>
        /// Gets or sets a value indicating whether setHasBackButton
        /// </summary>
        public bool setHasBackButton
        {
            get => this._setHasBackButton;
            set
            {
                this._setHasBackButton = value;
                this.BackBtn.IsVisible = this._setHasBackButton;
            }
        }

        /// <summary>
        /// The BackBtn_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="args">The args<see cref="EventArgs"/></param>
        private void BackBtn_Clicked(object sender, EventArgs args)
        {
            Page CurrentPage = this.Navigation.NavigationStack.LastOrDefault();
            if (CurrentPage != null)
            {
                CurrentPage.SendBackButtonPressed();
            }
            this.Navigation.PopAsync();
        }
    }
}
