// ***********************************************************************
// <copyright file="MandatoryProfileFieldsPopupModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Globalization;
    using System.Linq;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using Newtonsoft.Json.Linq;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="MandatoryProfileFieldsPopupModel" />
    /// </summary>
    internal class MandatoryProfileFieldsPopupModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// Defines the popupView
        /// </summary>
        private readonly MandatoryProfileFieldsPopupView popupView;

        /// <summary>
        /// Defines the profileElements
        /// </summary>
        private readonly List<UserProfileItem> profileElements;

        /// <summary>
        /// Defines the newMandatoryFields
        /// </summary>
        private List<UserProfileItem> newMandatoryFields;

        /// <summary>
        /// Defines the updatedProfileFields
        /// </summary>
        private readonly List<UserProfileItem> updatedProfileFields;

        /// <summary>
        /// Gets the ButtonCommand
        /// </summary>
        public Command ButtonCommand { get; }

        /// <summary>
        /// Gets the previous button command.
        /// </summary>
        public Command PreviousBtnCommand { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MandatoryProfileFieldsPopupModel"/> class.
        /// </summary>
        /// <param name="mandatoryProfileFieldsPopupView">The mandatoryProfileFieldsPopupView<see cref="MandatoryProfileFieldsPopupView"/></param>
        /// <param name="currentUserFieldsDetails">The currentUserFieldsDetails<see cref="List{UserProfileItem}"/></param>
        public MandatoryProfileFieldsPopupModel(MandatoryProfileFieldsPopupView mandatoryProfileFieldsPopupView, List<UserProfileItem> currentUserFieldsDetails)
        {
            this.popupView = mandatoryProfileFieldsPopupView;
            this.profileElements = currentUserFieldsDetails;
            this.ButtonCommand = new Command(this.Button_Clicked);
            this.PreviousBtnCommand = new Command(this.PreviousBtn_Clicked);
            this.updatedProfileFields = new List<UserProfileItem>();
        }

        /// <summary>
        /// Initializes the UI.
        /// </summary>
        public void InitializeUI()
        {
            string fName = this.profileElements?.FirstOrDefault(x => x.MappingId == (int)ProfileFields.FirstName)?.Value?.ToString();
            this.PopupTitle = string.Format(CultureInfo.InvariantCulture, "{0}, {1}!", AppResource.MandatoryFieldPopupTitle, fName);

            this.newMandatoryFields = this.profileElements.Where(x => x.Mandatory == true && UtilityHelper.ProfileFieldTypeHelper(x)).ToList();
            this.SetButtonText();
            this.ShowNextMandatoryField();
        }
        
        /// <summary>
        /// The SetButtonText
        /// </summary>
        private void SetButtonText()
        {
            if (this.newMandatoryFields != null && this.newMandatoryFields.Any())
            {
                if (this.newMandatoryFields.Count > 1)
                {
                    this.ButtonText = AppResource.NextBtnString;
                    this.IsDoneEnabled = true;
                }
                else
                {
                    this.ButtonText = AppResource.DoneButtonTitle;
                }
            }

            if (this.updatedProfileFields != null && this.updatedProfileFields.Any())
            {
                this.ShowPrevious = true;
            }
            else
            {
                this.ShowPrevious = false;
            }
        }

        /// <summary>
        /// Shows the next mandatory field.
        /// </summary>
        private void ShowNextMandatoryField()
        {
            if (this.newMandatoryFields != null && this.newMandatoryFields.Any())
            {
                this.selectedField = this.newMandatoryFields.FirstOrDefault();
                this.FieldType = this.selectedField.Type;
                this.UserField = this.selectedField.Name;
                UserProfileItem particularUserField = this.profileElements.FirstOrDefault(x => x.MappingId == this.selectedField.MappingId);
                if (particularUserField != null)
                {
                    List<string> possibleValues = particularUserField.PossibleValues?.ToList();
                    if (possibleValues != null && possibleValues.Any())
                    {
                        this.ShowDropDown = true;
                        this.ProfilePossibleValues = new ObservableCollection<ProfilePossibleValues>();
                        foreach (string item in possibleValues)
                        {
                            if (this.selectedField.Type == StringConstants.ProfileMultiSelectType)
                            {
                                List<string> userValues = this.selectedField.Value as List<string> ?? new List<string>();
                                if (userValues.Contains(item))
                                {
                                    this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = this.selectedField.Name, ProfileValue = item, IsSelected = true, IsMultiSelect = true });
                                }
                                else
                                {
                                    this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = this.selectedField.Name, ProfileValue = item, IsSelected = false, IsMultiSelect = true });
                                }
                            }
                            else
                            {
                                this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = particularUserField.Name, ProfileValue = item, IsSelected = false, IsMultiSelect = false });
                            }
                        }
                    }
                    else
                    {
                        this.ShowDropDown = false;
                    }
                }
            }
        }

        /// <summary>
        /// The Button_Clicked
        /// </summary>
        private void Button_Clicked()
        {
            // update the selected Field
            string editTextEntered = this.UserData;
            if (!string.IsNullOrWhiteSpace(editTextEntered))
            {
                if (this.selectedField.Type == StringConstants.ProfileMultiSelectType)
                {
                    List<string> userValues = new List<string>();
                    foreach (var item in this.profilePossibleValues)
                    {
                        if (item.IsSelected)
                        {
                            userValues.Add(item.ProfileValue);
                        }
                    }

                    this.selectedField.Value = userValues;
                }
                else
                {
                    this.selectedField.Value = editTextEntered;
                }

                this.updatedProfileFields.Add(this.selectedField);

                // Remove the field and load next if available
                this.newMandatoryFields.Remove(this.selectedField);
                if (this.newMandatoryFields.Any())
                {
                    this.SetButtonText();
                    this.ShowNextMandatoryField();
                    this.UserField = this.selectedField.Name;
                    if (this.selectedField.Type != StringConstants.ProfileMultiSelectType)
                    {
                        this.UserData = this.selectedField.Value?.ToString() ?? string.Empty;
                    }
                    else
                    {
                        List<string> arr = this.selectedField.Value as List<string> ?? new List<string>();
                        this.UserData = string.Join(",", arr);
                    }
                }
                else
                {
                    this.UpdateTheUserProfile();
                }
            }
            else
            {
                App.Current.MainPage.DisplayAlert(AppResource.ErrorTitle, string.Format(AppResource.ProfileMandatoryFields, this.selectedField.Name), AppResource.OKTitle);
            }
        }

        /// <summary>
        /// Backs the clicked.
        /// </summary>
        private void PreviousBtn_Clicked()
        {
            this.ShowPreviousMandatoryField();
        }

        /// <summary>
        /// Shows the next mandatory field.
        /// </summary>
        private void ShowPreviousMandatoryField()
        {
            if (this.updatedProfileFields != null && this.updatedProfileFields.Any())
            {
                // get the previous updated field from the updated list
                this.selectedField = this.updatedProfileFields.LastOrDefault();
                // Add the previous field back to mandatory list/
                this.newMandatoryFields.Insert(0, this.selectedField);
                // remove the previous filed from updated fields list.
                this.updatedProfileFields.Remove(this.selectedField);

                this.SetButtonText();

                UserProfileItem particularUserField = this.profileElements.FirstOrDefault(x => x.MappingId == this.selectedField.MappingId);
                if (particularUserField != null)
                {
                    List<string> possibleValues = particularUserField.PossibleValues?.ToList();
                    if (possibleValues != null && possibleValues.Any())
                    {
                        this.ShowDropDown = true;
                        this.ProfilePossibleValues = new ObservableCollection<ProfilePossibleValues>();
                        foreach (string item in possibleValues)
                        {
                            if (this.selectedField.Type == StringConstants.ProfileMultiSelectType)
                            {
                                List<string> userValues = this.selectedField.Value as List<string> ?? new List<string>();
                                if (userValues.Contains(item))
                                {
                                    this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = this.selectedField.Name, ProfileValue = item, IsSelected = true, IsMultiSelect = true });
                                }
                                else
                                {
                                    this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = this.selectedField.Name, ProfileValue = item, IsSelected = false, IsMultiSelect = true });
                                }
                            }
                            else
                            {
                                this.ProfilePossibleValues.Add(new ProfilePossibleValues { ProfileField = particularUserField.Name, ProfileValue = item, IsSelected = false, IsMultiSelect = false });
                            }
                        }
                    }
                    else
                    {
                        this.ShowDropDown = false;
                    }
                }

                this.FieldType = this.selectedField.Type;
                this.UserField = this.selectedField.Name;
                if (this.selectedField.Type != StringConstants.ProfileMultiSelectType)
                {
                    this.UserData = this.selectedField.Value?.ToString();
                }
                else
                {
                    List<string> arr = this.selectedField.Value as List<string> ?? new List<string>();
                    this.UserData = string.Join(",", arr);
                }
            }
        }

        /// <summary>
        /// Updates the user profile.
        /// </summary>
        private async void UpdateTheUserProfile()
        {
            try
            {
                ClientConfigurationManager clientConfigurationManager = (ClientConfigurationManager)ClientAbstractionLayer.Instance().GetDefaultClient();
                if (this.updatedProfileFields != null && this.updatedProfileFields.Any())
                {
                    Status status = await clientConfigurationManager.UpdateUserProfileDetailsAPI(this.updatedProfileFields);
                    if (status == Status.Success)
                    {
                        // Update user first name in home page if the updated field is First Name
                        this.UpdateUserFirstName(this.updatedProfileFields);
                        this.popupView.ClosePopup();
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
                    }
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on ProfileEditPopupModel.DoneCommand_Clicked", ex);
            }
        }

        /// <summary>
        /// Called when [view disappear].
        /// </summary>
        public void OnViewDisappear()
        {
        }

        /// <summary>
        /// Defines the popupTitle
        /// </summary>
        private string popupTitle;

        /// <summary>
        /// Gets or sets the PopupTitle
        /// </summary>
        public string PopupTitle
        {
            get => this.popupTitle;
            set
            {
                this.popupTitle = value;
                this.RaisePropertyChanged("PopupTitle");
            }
        }

        /// <summary>
        /// Defines the showDropdown
        /// </summary>
        private bool showDropdown;

        /// <summary>
        /// Gets or sets a value indicating whether ShowDropDown
        /// </summary>
        public bool ShowDropDown
        {
            get => this.showDropdown;
            set
            {
                this.showDropdown = value;
                this.RaisePropertyChanged("ShowDropDown");
            }
        }

        /// <summary>
        /// Defines the isDoneEnabled
        /// </summary>
        private bool isDoneEnabled;

        /// <summary>
        /// Gets or sets a value indicating whether IsDoneEnabled
        /// </summary>
        public bool IsDoneEnabled
        {
            get => this.isDoneEnabled;
            set
            {
                this.isDoneEnabled = value;
                this.RaisePropertyChanged("IsDoneEnabled");
            }
        }

        /// <summary>
        /// Defines the userField
        /// </summary>
        private string userField;

        /// <summary>
        /// Defines the selectedField
        /// </summary>
        private UserProfileItem selectedField;

        /// <summary>
        /// Defines the FieldType
        /// </summary>
        public string FieldType {get; set;}

        /// <summary>
        /// Gets or sets the UserField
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
        /// Defines the buttonText
        /// </summary>
        private string buttonText;

        /// <summary>
        /// Gets or sets the ButtonText
        /// </summary>
        public string ButtonText
        {
            get => this.buttonText;
            set
            {
                this.buttonText = value;
                this.RaisePropertyChanged("ButtonText");
            }
        }

        /// <summary>
        /// Defines the profilePossibleValues
        /// </summary>
        private ObservableCollection<ProfilePossibleValues> profilePossibleValues;

        /// <summary>
        /// Gets or sets the ProfilePossibleValues
        /// </summary>
        public ObservableCollection<ProfilePossibleValues> ProfilePossibleValues
        {
            get => this.profilePossibleValues;

            set
            {
                this.profilePossibleValues = value;
                this.RaisePropertyChanged("ProfilePossibleValues");
            }
        }

        /// <summary>
        /// Defines the userData
        /// </summary>
        private string userData;

        /// <summary>
        /// Gets or sets the UserData
        /// </summary>
        public string UserData
        {
            get => this.userData;
            set
            {
                this.userData = value;
                this.RaisePropertyChanged("UserData");
            }
        }

        /// <summary>
        /// Defines the showPrevious
        /// </summary>
        private bool showPrevious;

        /// <summary>
        /// Gets or sets a value indicating whether ShowPrevious
        /// </summary>
        public bool ShowPrevious
        {
            get => this.showPrevious;
            set
            {
                this.showPrevious = value;
                this.RaisePropertyChanged("ShowPrevious");
            }
        }

        /// <summary>
        /// Updates the first name of the user.
        /// </summary>
        /// <param name="updatedProfileFields">The updated profile fields.</param>
        private void UpdateUserFirstName(List<UserProfileItem> updatedProfileFields)
        {
            // Update user first name in home page if the updated field is First Name
            string profileElement = updatedProfileFields.Where(x => x.MappingId == (int)ProfileFields.FirstName)?.FirstOrDefault()?.Value?.ToString();
            if (!string.IsNullOrEmpty(profileElement))
            {
                string userFirstName = string.Format(CultureInfo.InvariantCulture, "{0} {1}!", AppResource.Hi, profileElement);

                CoursesViewModelLocator.CoursesViewModel.SetUserFirstName(userFirstName);
                MessagingCenter.Send(this, StringConstants.MessageAuthToken, userFirstName);
                MasterView masterDetailsView = (MasterView)((MasterDetailsView)App.Current.MainPage).Master;
                if (masterDetailsView != null)
                {
                    masterDetailsView.UpdateUserName(userFirstName);
                }
            }
        }
    }
}
