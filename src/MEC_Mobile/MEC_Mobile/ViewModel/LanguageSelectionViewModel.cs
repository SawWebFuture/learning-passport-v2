// ***********************************************************************
// <copyright file="LanguageSelectionViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System.Collections.ObjectModel;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// Defines the <see cref="LanguageSelectionViewModel" />
    /// </summary>
    internal class LanguageSelectionViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Gets or sets the languages
        /// </summary>
        public ObservableCollection<LanguageMenu> languages { get; set; }

        /// <summary>
        /// Defines the listViewWidth
        /// </summary>
        private int listViewWidth;

        /// <summary>
        /// Gets or sets the ListViewWidth
        /// </summary>
        public int ListViewWidth
        {
            get => this.ListViewWidth;
            set
            {
                this.listViewWidth = value;
                this.RaisePropertyChanged("ListViewWidth");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageSelectionViewModel"/> class.
        /// </summary>
        public LanguageSelectionViewModel()
        {
            this.languages = new ObservableCollection<LanguageMenu>();
            this.GetLanguages();
        }

        /// <summary>
        /// The GetLanguages
        /// </summary>
        private void GetLanguages()
        {
            System.Collections.Generic.List<string> languagesList = GetLocalizationLanguages();

            foreach (string language in languagesList)
            {
                this.languages.Add(new LanguageMenu() { languageName = language });
            }

            LanguageMenu firstLanguage = this.languages.FirstOrDefault();
            firstLanguage.IsHighlightSelectedItem = true;
        }

        /// <summary>
        /// The OnViewDisappear
        /// </summary>
        public void OnViewDisappear()
        {
        }
    }
}
