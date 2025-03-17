// ***********************************************************************
// <copyright file="ProfileEditPopupModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// View model for update profile popup view
    /// </summary>
    internal class ProfileEditPopupModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Whether this entry is a dropdown
        /// </summary>
        private bool dropdown;

        /// <summary>
        /// The field type of the current profile field.
        /// </summary>
        public string fieldType { get; set; }

        /// <summary>
        /// The profile element
        /// </summary>
        private readonly UserProfileItem profElement;

        /// <summary>
        /// The profile view
        /// </summary>
        private readonly ProfileEditPopupView profileView;

        /// <summary>
        /// The user field
        /// </summary>
        private string userField;

        /// <summary>
        /// The user data
        /// </summary>
        private string userdata;

        /// <summary>
        /// Condition to enable done action
        /// </summary>
        private bool enableDoneAction;

        /// <summary>
        /// Dropdown values
        /// </summary>
        private List<ProfilePossibleValues> profilePossibleValues;

        /// <summary>
        /// The mandatory
        /// </summary>
        private bool mandatory;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileEditPopupModel"/> class.
        /// </summary>
        /// <param name="profileEditPopupView">The profile edit popup view.</param>
        /// <param name="editElement">The edit element.</param>
        /// <param name="isUpdate">if set to <c>true</c> [is update].</param>
        public ProfileEditPopupModel(ProfileEditPopupView profileEditPopupView, UserProfileItem editElement, bool isUpdate)
        {
            this.profileView = profileEditPopupView;
            this.profElement = editElement;
            this.IsUpdate = isUpdate;
            this.EnableDoneAction = true;
            this.DropDown = false;
            this.OptionalLabel = string.Format("({0})", AppResource.Optional);
            this.fieldType = editElement.Type;
            if (this.profElement != null)
            {
                this.UserField = this.profElement.Name;
                List<string> selectedMultiSelectValues = null;
                if (this.profElement.Type != StringConstants.ProfileMultiSelectType)
                {
                    this.UserData = this.profElement.Value?.ToString();
                }
                else
                {
                    selectedMultiSelectValues = this.profElement.Value as List<string> ?? new List<string>();
                    this.UserData = (selectedMultiSelectValues != null) ? string.Join(",", selectedMultiSelectValues) : string.Empty;
                }
                
                this.Mandatory = this.profElement.Mandatory;

                if (this.profElement.PossibleValues != null && (this.profElement.Type == StringConstants.ProfileDropDownType || this.profElement.Type == StringConstants.ProfileMultiSelectType))
                {
                    this.DropDown = true;
                    this.ProfilePossibleValues = new List<ProfilePossibleValues>();
                    foreach (string item in this.profElement.PossibleValues.ToList())
                    {
                        if (this.profElement.Type == StringConstants.ProfileMultiSelectType && selectedMultiSelectValues != null)
                        {
                            if (selectedMultiSelectValues.Contains(item))
                            {
                                this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = this.profElement.Name, ProfileValue = item, IsSelected = true, IsMultiSelect = true });
                            }
                            else
                            {
                                this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = this.profElement.Name, ProfileValue = item, IsSelected = false, IsMultiSelect = true });
                            }
                        }
                        else
                        {
                            this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = this.profElement.Name, ProfileValue = item, IsSelected = false, IsMultiSelect = false });
                        }
                    }
                }
            }

            this.DoneCommand = new Command<string>(this.DoneCommand_Clicked);
            this.PickerDoneCommand = new Command<string>(this.PickerDoneCommand_Clicked);
        }

        /// <summary>
        /// Gets or sets the Command fired when done button is clicked in normal entries
        /// </summary>
        public ICommand DoneCommand { get; set; }

        /// <summary>
        /// Gets or sets the Command when button is clicked in dropdown entries
        /// </summary>
        public ICommand PickerDoneCommand { get; set; }

        /// <summary>
        /// Gets or sets the Command fired when Close icon is clicked
        /// </summary>
        public ICommand CloseCommand { get; set; }

        /// <summary>
        /// Gets or sets Whether this popup is raised from update profile view
        /// </summary>
        public bool IsUpdate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether DropDown
        /// </summary>
        public bool DropDown
        {
            get => this.dropdown;

            set
            {
                this.dropdown = value;
                this.RaisePropertyChanged("dropdown");
            }
        }

        /// <summary>
        /// Gets or sets the The user field
        /// </summary>
        public string UserField
        {
            get => this.userField;

            set
            {
                this.userField = value;
                this.RaisePropertyChanged("UserField");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ProfileEditPopupModel"/> is mandatory.
        /// </summary>
        public bool Mandatory
        {
            get => this.mandatory;

            set
            {
                this.mandatory = value;
                this.RaisePropertyChanged("Mandatory");
            }
        }

        /// <summary>
        /// Gets or sets the The user data
        /// </summary>
        public string UserData
        {
            get => this.userdata;

            set
            {
                this.userdata = value;
                this.RaisePropertyChanged("UserData");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to Enable Done Action
        /// </summary>
        public bool EnableDoneAction
        {
            get => this.enableDoneAction;

            set
            {
                this.enableDoneAction = value;
                this.RaisePropertyChanged("EnableDoneAction");
            }
        }

        /// <summary>
        /// Gets or sets the Dropdown values
        /// </summary>
        public List<ProfilePossibleValues> ProfilePossibleValues
        {
            get => this.profilePossibleValues;

            set
            {
                this.profilePossibleValues = value;
                this.RaisePropertyChanged("ProfilePossibleValues");
            }
        }

        /// <summary>
        /// The optional label
        /// </summary>
        private string optionalLabel;

        /// <summary>
        /// Gets or sets the optional label.
        /// </summary>
        public string OptionalLabel
        {
            get => this.optionalLabel;
            set
            {
                this.optionalLabel = value;
                this.RaisePropertyChanged("OptionalLabel");
            }
        }

        /// <summary>
        /// Method to confirm dropdown selection and close popup
        /// </summary>
        /// <param name="obj">The string entered inside entry</param>
        public async void ConfirmSelectionAndClose(string obj)
        {
            this.EnableDoneAction = false;

            if (this.IsUpdate && obj != null)
            {
                if (this.profElement != null)
                {
                    if (string.IsNullOrWhiteSpace(obj) && this.profElement.Mandatory)
                    {
                        await UtilityHelper.ShowErrorAlert(AppResource.ProfileMenuTitle, string.Format(AppResource.ProfileMandatoryFields, this.profElement.Name), AppResource.OKTitle);
                        this.EnableDoneAction = true;
                    }
                    else
                    {
                        ClientConfigurationManager clientConfigurationManager = (ClientConfigurationManager)ClientAbstractionLayer.Instance().GetDefaultClient();
                        if (this.profElement.Type == StringConstants.ProfileMultiSelectType)
                        {
                            List<ProfilePossibleValues> arr = this.ProfilePossibleValues.Where(x => x.IsSelected).ToList();
                            List<string> selectedItems = new List<string>();
                            foreach (var item in arr)
                            {
                                if (item.IsSelected)
                                {
                                    selectedItems.Add(item.ProfileValue);
                                }
                            }

                            this.profElement.Value = selectedItems;
                        }
                        else
                        {
                            this.profElement.Value = obj;
                        }

                        List<UserProfileItem> profileList = new List<UserProfileItem> { this.profElement };

                        Status status = await clientConfigurationManager.UpdateUserProfileDetailsAPI(profileList);
                        if (status == Status.Success)
                        {
                            this.profileView.ClosePopup(true);
                        }
                        else
                        {
                            if (status == Status.InternetConnection_Failure)
                            {
                                await UtilityHelper.ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.NetworkError, AppResource.OKTitle);
                            }
                            else
                            {
                                await UtilityHelper.ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.ServiceFailureError, AppResource.OKTitle);
                            }

                            this.profileView.ClosePopup(false);
                        }
                    }
                }
            }
            else
            {
                this.profileView.ClosePopup(false);
            }
        }

        /// <summary>
        /// Event fired for view disappear
        /// </summary>
        public void OnViewDisappear()
        {
        }

        /// <summary>
        /// Event fired when done command is clicked for dropdown entries
        /// </summary>
        /// <param name="obj">The string entered inside entry</param>
        private void PickerDoneCommand_Clicked(string obj)
        {
            List<ProfilePossibleValues> possibleValues = this.ProfilePossibleValues.Where(x => x.IsSelected).ToList();
            List<string> selectedItems = new List<string>();
            foreach (var item in possibleValues)
            {
                if (item.IsSelected)
                {
                    selectedItems.Add(item.ProfileValue);
                }
            }

            MessagingCenter.Send<ProfileEditPopupModel, object>(this, StringConstants.ProfileDropdownValue, selectedItems);
            this.ConfirmSelectionAndClose(obj);
        }

        /// <summary>
        /// Event fired when done command is clicked for normal entries
        /// </summary>
        /// <param name="obj">The string entered in entry</param>
        private async void DoneCommand_Clicked(string obj)
        {
            try
            {
                this.EnableDoneAction = false;
                string editTextEntred = (string)obj;
                ClientConfigurationManager clientConfigurationManager = (ClientConfigurationManager)ClientAbstractionLayer.Instance().GetDefaultClient();
                if (this.profElement != null)
                {
                    if (this.profElement.Mandatory && string.IsNullOrWhiteSpace(editTextEntred))
                    {
                        string localizedName;
                        if (this.profElement.MappingId == (int)ProfileFields.FirstName)
                        {
                            localizedName = AppResource.FirstName;
                        }
                        else if (this.profElement.MappingId == (int)ProfileFields.LastName)
                        {
                            localizedName = AppResource.LastName;
                        }
                        else
                        {
                            localizedName = this.profElement.Name;
                        }

                        await UtilityHelper.ShowErrorAlert(AppResource.ProfileMenuTitle, string.Format(AppResource.ProfileMandatoryFields, localizedName), AppResource.OKTitle);
                        this.EnableDoneAction = true;
                        return;
                    }

                    if (this.profElement.Type == StringConstants.ProfileMultiSelectType)
                    {
                        List<ProfilePossibleValues> arr = this.ProfilePossibleValues.Where(x => x.IsSelected).ToList();
                        List<string> selectedItems = new List<string>();
                        foreach (var item in arr)
                        {
                            if (item.IsSelected)
                            {
                                selectedItems.Add(item.ProfileValue);
                            }
                        }

                        this.profElement.Value = selectedItems;
                    }
                    else
                    {
                        this.profElement.Value = editTextEntred;
                    }
                    
                    List<UserProfileItem> profileList = new List<UserProfileItem>
                    {
                        this.profElement
                    };

                    Status status = await clientConfigurationManager.UpdateUserProfileDetailsAPI(profileList);
                    if (status == Status.Success)
                    { 
                        // Update user first name in home page if the updated field is First Name
                        string profileElement = profileList.Where(x => x.MappingId == (int)ProfileFields.FirstName)?.FirstOrDefault()?.Value?.ToString();
                        if (!string.IsNullOrEmpty(profileElement))
                        {
                            string userFirstName = string.Format(CultureInfo.InvariantCulture, "{0} {1}!", AppResource.Hi, profileElement);                           
                            CoursesViewModelLocator.CoursesViewModel.SetUserFirstName(userFirstName);                            
                            MasterView masterDetailsView = (MasterView)((MasterDetailsView)App.Current.MainPage).Master;
                            if (masterDetailsView != null)
                            {
                                masterDetailsView.UpdateUserName(userFirstName);
                            }
                        }

                        this.profileView.ClosePopup(true);
                    }
                    else
                    {
                        if (status == Status.InternetConnection_Failure)
                        {
                            await UtilityHelper.ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.NetworkError, AppResource.OKTitle);
                        }
                        else
                        {
                            await UtilityHelper.ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.ServiceFailureError, AppResource.OKTitle);
                        }

                        this.profileView.ClosePopup(false);
                    }
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on ProfileEditPopupModel.DoneCommand_Clicked", ex);
            }
        }
    }
}
