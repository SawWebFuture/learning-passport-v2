// ***********************************************************************
// <copyright file="AboutView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.Generic;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ErrorManager;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="AboutView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AboutView : ContentPage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AboutView"/> class.
        /// </summary>
        public AboutView()
        {
            this.InitializeComponent();

            try
            {
                this.listView.ItemsSource = this.GetMenuItems();
                this.listView.ItemTapped += (sender, e) =>
            {
                this.listView.SelectedItem = null;
                Model.Menu item = e.Item as Model.Menu;
                if (item.Title == AppResource.Privacy)
                {
                    Device.OpenUri(new Uri(item.Url));
                }
                else if (item.Title == AppResource.LicensesText)
                {
                    this.Navigation.PushAsync(new LicenseTermsView());
                }
            };

                this.VersionLabel.Text = string.Format(AppResource.AppVersion, DependencyService.Get<IAppInformation>().GetVersionNumber());
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error in AboutView: ", ex);
            }
        }

        /// <summary>
        /// Gets or sets the menu items.
        /// </summary>
        private List<Model.Menu> MenuItems { get; set; }

        /// <summary>
        /// Gets the menu items.
        /// </summary>
        /// <returns>The <see cref="List{Model.Menu}"/></returns>
        private List<Model.Menu> GetMenuItems()
        {
            this.MenuItems = new List<Model.Menu>
            {
                new Model.Menu
                {
                    Title = AppResource.Privacy,
                    Url = StringConstants.PrivacyUrl
                },

                new Model.Menu
                {
                    Title = AppResource.LicensesText
                }
            };

            return this.MenuItems;
        }
    }
}
