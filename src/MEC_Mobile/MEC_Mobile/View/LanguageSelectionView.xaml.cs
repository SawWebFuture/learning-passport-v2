// ***********************************************************************
// <copyright file="LanguageSelectionView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Globalization;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="LanguageSelectionView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LanguageSelectionView : ContentView
    {
        /// <summary>
        /// Defines the selectedItemIndex
        /// </summary>
        private int selectedItemIndex = 0;

        /// <summary>
        /// Gets or sets the SelectedLanguage
        /// </summary>
        private string SelectedLanguage { get; set; }

        /// <summary>
        /// Gets or sets the LanguageModel
        /// </summary>
        private LanguageSelectionViewModel LanguageModel { get; set; }

        /// <summary>
        /// Defines the mainPage
        /// </summary>
        private MainPage mainPage;

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageSelectionView"/> class.
        /// </summary>
        /// <param name="mainPage">The mainPage<see cref="MainPage"/></param>
        public LanguageSelectionView(MainPage mainPage)
        {
            this.InitializeComponent();
            this.mainPage = mainPage;
            this.LanguageModel = new LanguageSelectionViewModel();
            this.BindingContext = this.LanguageModel;
            this.ContinueBtn.Text = AppResource.LoginBtnText;
            this.WelcomeLbl.Text = string.Format(CultureInfo.InvariantCulture, AppResource.WelcomeTo, Environment.NewLine + this.mainPage.Title);
            this.PrefferedLangLbl.Text = AppResource.ChooseLanguage;

            // Hide welcome label and language selection list if there is only one default language
            this.languageslistview.IsVisible = this.PrefferedLangLbl.IsVisible = LanguageModel.languages.Count > 1;
            this.languageslistview.ItemTapped += (sender, e) =>
            {
                this.LanguageModel.languages[this.selectedItemIndex].IsHighlightSelectedItem = false;
                LanguageMenu SelectedObject = (LanguageMenu)e.Item;
                this.SelectedLanguage = SelectedObject.languageName;
                this.selectedItemIndex = this.LanguageModel.languages.IndexOf(SelectedObject);
                this.LanguageModel.languages[this.selectedItemIndex].IsHighlightSelectedItem = true;
                ((ListView)sender).SelectedItem = null;
            };
        }

        /// <summary>
        /// The Continue_Clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private async void Continue_Clicked(object sender, EventArgs e)
        {
            try
            {                
                if ((IdentityProvider)Enum.Parse(typeof(IdentityProvider), DeploymentConstants.IdentityProviderString.ToUpper()) == IdentityProvider.EMAIL && !DependencyService.Get<IAuthenticator>().IsChromeEnabled())
                {
                    // Authentication provider is Email and Chrome browser is disabled
                    await this.mainPage.DisplayAlert(string.Empty, AppResource.EnableChromeText, AppResource.OKTitle);
                    return;
                }

                if (this.SelectedLanguage == null)
                {
                    this.SelectedLanguage = this.LanguageModel.languages.FirstOrDefault().languageName;
                }
                MessagingCenter.Send(this.mainPage, StringConstants.LanguageSelected, this.SelectedLanguage);
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on languages continue clicked: ", ex);
            }
        }
    }
}
