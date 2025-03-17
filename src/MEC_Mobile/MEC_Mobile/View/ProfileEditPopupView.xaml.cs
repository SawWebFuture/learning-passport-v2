// ***********************************************************************
// <copyright file="ProfileEditPopupView.xaml.cs" 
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

    /// <summary>
    /// Defines the <see cref="ProfileEditPopupView" />
    /// </summary>
    public partial class ProfileEditPopupView : PopupPage
    {
        /// <summary>
        /// Defines the profileModel
        /// </summary>
        private ProfileEditPopupModel profileModel = null;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileEditPopupView"/> class.
        /// </summary>
        /// <param name="editElement">The edit element.</param>
        /// <param name="isUpdate">The isUpdate<see cref="bool"/></param>
        public ProfileEditPopupView(UserProfileItem editElement, bool isUpdate = true)
        {
            this.InitializeComponent();
            this.HasSystemPadding = true;
            this.HasKeyboardOffset = true;
            this.SystemPaddingSides = Rg.Plugins.Popup.Enums.PaddingSide.All;

            this.profileModel = new ProfileEditPopupModel(this, editElement, isUpdate);
            this.BindingContext = this.profileModel;
            TapGestureRecognizer commentTapGesture = new TapGestureRecognizer();
            commentTapGesture.Tapped += (s, e) =>
            {
                this.ClosePopup(false);
            };
            this.CloseBtn.GestureRecognizers.Add(commentTapGesture);
        }

        /// <summary>
        /// The ClosePopup
        /// </summary>
        /// <param name="status">The status<see cref="bool"/></param>
        public async void ClosePopup(bool status)
        {
            PopupPage popstack = PopupNavigation.Instance.PopupStack.LastOrDefault();

            if (popstack != null && popstack.GetType() == typeof(ProfileEditPopupView))
            {
                await this.Navigation.PopPopupAsync();
                this.profileModel.EnableDoneAction = true;
            }
        }

        /// <summary>
        /// When popup appear animation ends
        /// </summary>
        protected override void OnAppearingAnimationEnd()
        {
            base.OnAppearingAnimationEnd();

            if (this.profileModel.DropDown)
            {
                if (!this.profileModel.IsUpdate)
                {
                    this.DropdownEntry.Focus();
                }
            }
            else
            {
                this.NameEntry.CursorPosition = string.IsNullOrWhiteSpace(this.NameEntry.Text) ? 0 : this.NameEntry.Text.Length + 1;
                this.NameEntry.Focus();
            }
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
                if (!this.profileModel.DropDown)
                {
                    return;
                }

                this.profileModel.EnableDoneAction = false;

                if (this.DropdownEntry.Text != null && this.SuggestionList.ItemsSource != null)
                {
                    if (this.profileModel.fieldType == StringConstants.ProfileDropDownType)
                    {
                        List<ProfilePossibleValues> items = this.profileModel.ProfilePossibleValues.Where(x => x.ProfileValue.StartsWith(e.NewTextValue, StringComparison.CurrentCultureIgnoreCase)).ToList();

                        if (items != null && items.Count > 0)
                        {
                            this.SuggestionList.ItemsSource = items;
                        }

                        if (e.NewTextValue.Equals(string.Empty) || this.profileModel.ProfilePossibleValues.Any(x => x.ProfileValue.Equals(e.NewTextValue)))
                        {
                            this.profileModel.EnableDoneAction = true;
                        }
                    }
                    else
                    {
                        this.profileModel.EnableDoneAction = true;
                    }
                }
                else
                {
                    this.SuggestionList.ItemsSource = this.profileModel.ProfilePossibleValues;
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in ProfileEditPopupView.xaml.cs.OnDropDownTextChanged", ex);
            }
        }

        /// <summary>
        /// Event triggered when an item is selected from the suggestion list
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="args">Event arguments</param>
        private void SuggestedItemSelected(object sender, EventArgs args)
        {
            try
            {
                if (((ListView)sender).SelectedItem == null)
                {
                    return;
                }

                if (this.profileModel.fieldType == StringConstants.ProfileMultiSelectType)
                {
                    List<string> userValues = new List<string>();
                    foreach (var item in this.profileModel.ProfilePossibleValues)
                    {
                        if (item.ProfileValue == ((ProfilePossibleValues)this.SuggestionList.SelectedItem).ProfileValue)
                        {
                            item.IsSelected = !item.IsSelected;
                        }

                        if (item.IsSelected == true)
                        {
                            userValues.Add(item.ProfileValue);
                        }
                    }

                    this.DropdownEntry.Text = string.Join(",", userValues.ToArray());
                }
                else
                {
                    this.DropdownEntry.Text = ((ProfilePossibleValues)this.SuggestionList.SelectedItem).ProfileValue;
                }

                if (this.profileModel.fieldType != StringConstants.ProfileMultiSelectType)
                {
                    MessagingCenter.Send<ProfileEditPopupView, object>(this, StringConstants.ProfileDropdownValue, this.DropdownEntry.Text);
                }

                ((ListView)sender).SelectedItem = null;
                if (this.profileModel.fieldType == StringConstants.ProfileDropDownType)
                {
                    this.profileModel.ConfirmSelectionAndClose(this.DropdownEntry.Text);
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in ProfileEditPopupView.xaml.cs.OnDropDownTextChanged", ex);
            }
        }
    }
}
