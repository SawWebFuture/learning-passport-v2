// ***********************************************************************
// <copyright file="MandatoryProfileFieldsPopupView.xaml.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.View
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using MEC_Mobile.ViewModel;
    using Rg.Plugins.Popup.Extensions;
    using Rg.Plugins.Popup.Pages;
    using Rg.Plugins.Popup.Services;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;

    /// <summary>
    /// Defines the <see cref="MandatoryProfileFieldsPopupView" />
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MandatoryProfileFieldsPopupView : PopupPage
    {
        /// <summary>
        /// Defines the viewModel
        /// </summary>
        private MandatoryProfileFieldsPopupModel viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="MandatoryProfileFieldsPopupView"/> class.
        /// </summary>
        /// <param name="currentUserFieldsDetails">The currentUserFieldsDetails<see cref="List{UserProfileItem}"/></param>
        public MandatoryProfileFieldsPopupView(List<UserProfileItem> currentUserFieldsDetails)
        {
            this.InitializeComponent();

            this.HasSystemPadding = true;
            this.HasKeyboardOffset = true;
            this.SystemPaddingSides = Rg.Plugins.Popup.Enums.PaddingSide.All;

            this.viewModel = new MandatoryProfileFieldsPopupModel(this, currentUserFieldsDetails);
            this.BindingContext = this.viewModel;
        }

        /// <summary>
        /// The ClosePopup
        /// </summary>
        public async void ClosePopup()
        {
            PopupPage popstack = PopupNavigation.Instance.PopupStack.LastOrDefault();

            if (popstack != null && popstack.GetType() == typeof(MandatoryProfileFieldsPopupView))
            {
                await this.Navigation.PopPopupAsync();
            }
        }

        /// <summary>
        /// The OnAppearing
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();
            this.viewModel.InitializeUI();
        }

        /// <summary>
        /// The OnBackButtonPressed
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackButtonPressed()
        {
            return true;
        }

        /// <summary>
        /// The OnBackgroundClicked
        /// </summary>
        /// <returns>The <see cref="bool"/></returns>
        protected override bool OnBackgroundClicked()
        {
            return false;
        }

        /// <summary>
        /// Event triggered when dropdown entry text is changed
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Event arguments</param>
        private void OnDropDownTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (!this.viewModel.ShowDropDown)
                {
                    return;
                }

                this.viewModel.IsDoneEnabled = false;

                if (this.DropdownEntry.Text != null && this.SuggestionList.ItemsSource != null)
                {
                    if (this.viewModel.FieldType == StringConstants.ProfileDropDownType)
                    {
                        List<ProfilePossibleValues> items = this.viewModel.ProfilePossibleValues.Where(x => x.ProfileValue.StartsWith(e.NewTextValue, StringComparison.CurrentCultureIgnoreCase)).ToList();

                        if (items != null && items.Count > 0)
                        {
                            this.SuggestionList.ItemsSource = items;
                        }

                        if (e.NewTextValue.Equals(string.Empty) || this.viewModel.ProfilePossibleValues.Any(x => x.ProfileValue.Equals(e.NewTextValue)))
                        {
                            this.viewModel.IsDoneEnabled = true;
                        }
                    }
                    else
                    {
                        this.viewModel.IsDoneEnabled = true;
                        this.SuggestionList.ItemsSource = this.viewModel.ProfilePossibleValues;
                    }
                }
                else
                {
                    this.SuggestionList.ItemsSource = this.viewModel.ProfilePossibleValues;
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in ProfileEditPopupView.xaml.cs.OnDropDownTextChanged", ex);
            }
        }

        /// <summary>
        /// Suggested the item selected.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="args">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void SuggestedItemSelected(object sender, EventArgs args)
        {
            try
            {
                if (((ListView)sender).SelectedItem == null)
                {
                    return;
                }

                if (this.viewModel.FieldType == StringConstants.ProfileMultiSelectType)
                {
                    List<string> selectedItems = new List<string>();
                    foreach (var item in this.viewModel.ProfilePossibleValues)
                    {
                        if (item.ProfileValue == ((ProfilePossibleValues)this.SuggestionList.SelectedItem).ProfileValue)
                        {
                            item.IsSelected = !item.IsSelected;
                        }

                        if (item.IsSelected)
                        {
                            selectedItems.Add(item.ProfileValue);
                        }
                    }

                    this.DropdownEntry.Text = string.Join(",", selectedItems.ToArray());
                }
                else
                {
                    this.DropdownEntry.Text = ((ProfilePossibleValues)this.SuggestionList.SelectedItem).ProfileValue;
                }

                ((ListView)sender).SelectedItem = null;
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in ProfileEditPopupView.xaml.cs.OnDropDownTextChanged", ex);
            }
        }
    }
}
