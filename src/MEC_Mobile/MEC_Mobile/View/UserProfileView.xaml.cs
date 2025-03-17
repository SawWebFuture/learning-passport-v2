// ***********************************************************************
// <copyright file="UserProfileView.cs" 
//    company="Microsoft Corporation">
//    (c) © 2019 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace MEC_Mobile.View
{

    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using MEC_Mobile.Behaviours;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Model;
    using MEC_Mobile.View.Converters;
    using MEC_Mobile.ViewModel;
    using Newtonsoft.Json.Linq;
    using Rg.Plugins.Popup.Extensions;
    using System.Linq;
    using Xamarin.Forms;
    using Xamarin.Forms.Xaml;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.StringConstants;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// New User Profile Registration View
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UserProfileView : ContentView
    {
        /// <summary>
        /// List of mandatory profile entries
        /// </summary>
        private List<Entry> profileMandatoryEntryList = new List<Entry>();

        /// <summary>
        /// List of entries having dropdown profile values
        /// </summary>
        private List<Entry> dropdownEntries = new List<Entry>();

        /// <summary>
        /// Indices of dropdown profile elements
        /// </summary>
        private List<int> dropdownProfileElementIndexes = new List<int>();

        /// <summary>
        /// The next click count
        /// </summary>
        private int nextClickcount = 0;

        /// <summary>
        /// Total profile fields
        /// </summary>
        private int profileFieldsCount;

        /// <summary>
        /// Percentage of profile entry completed
        /// </summary>
        private double profileFieldsPercentage;

        /// <summary>
        /// Gets or sets the user profile view model.
        /// </summary>
        private UserProfileViewModel userProfileViewModel;

        /// <summary>
        /// The main page
        /// </summary>
        private MainPage mainPage;

        /// <summary>
        /// The privacy url
        /// </summary>
        private string privacyUrl;

        /// <summary>
        /// List of user profile fields
        /// </summary>
        private List<UserProfileItem> profileFieldsList = new List<UserProfileItem>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UserProfileView"/> class.
        /// </summary>
        /// <param name="mainPage">The mainPage<see cref="MainPage"/></param>
        /// <param name="userProfileFields">List of user profile fields.</param>
        public UserProfileView(MainPage mainPage, List<UserProfileItem> userProfileFields)
        {
            this.InitializeComponent();
            this.userProfileViewModel = new UserProfileViewModel
            {
                ShowProfilePicSkipBtn = false
            };
            this.profileFieldsList = userProfileFields;
            this.BuildProfileData(mainPage);
        }

        /// <summary>
        /// Build profile data
        /// </summary>
        /// <param name="mainPage">The mainPage<see cref="MainPage"/></param>
        public void BuildProfileData(MainPage mainPage)
        {
            this.mainPage = mainPage;
            this.HideProfile();
            this.BindingContext = this.userProfileViewModel;
            this.ProfileFieldsStack.IsVisible = true;
            if (this.profileFieldsList != null)
            {
                UserProfileItem privacyTermsField = this.profileFieldsList.Where(x => x.MappingId == (int)ProfileFields.PrivacyTerms).FirstOrDefault();
                if (privacyTermsField != null && !string.IsNullOrWhiteSpace(privacyTermsField.Value?.ToString()))
                {
                    this.privacyUrl = privacyTermsField.Value?.ToString();
                }
            }

            if (this.profileFieldsList != null && this.profileFieldsList.Count > 0)
            {
                // Ignoring UniqueId and ProfilePic Url and PrivacyTerms from list
                int[] profileElementsToRemove = new int[] { (int)ProfileFields.UniqueId, (int)ProfileFields.ProfilePicUrl, (int)ProfileFields.PrivacyTerms };

                // add the UniqueId and ProfilePic Url and PrivacyTermsin the list and other fields that are not editable to save to DB
                List<UserProfileItem> ignoredFields = this.profileFieldsList.Where(x => profileElementsToRemove.Contains(x.MappingId)).ToList();
                ignoredFields.AddRange(this.profileFieldsList.Where(x => !profileElementsToRemove.Contains(x.MappingId)).Where(x => !x.Editable).ToList());
                foreach (UserProfileItem item in ignoredFields)
                {
                    this.userProfileViewModel.ProfileElementsList.Add(new UserProfileItem()
                    {
                        Name = item.Name,
                        DisplayOrder = item.DisplayOrder,
                        MappingId = item.MappingId,
                        Editable = item.Editable,
                        Value = item.Value,
                        Mandatory = item.Mandatory,
                        Type = item.Type
                    });
                }

                this.profileFieldsList = this.profileFieldsList.Where(x => !profileElementsToRemove.Contains(x.MappingId)).Where(x=>x.Editable).ToList();
                this.profileFieldsList = this.profileFieldsList.OrderBy(x => x.DisplayOrder).ToList();
                this.profileFieldsCount = this.profileFieldsList.Count;
            }

            this.BuildProfileView(0);
            this.PrivacyTermsStack.IsVisible = string.IsNullOrWhiteSpace(this.privacyUrl) ? false : true;

            this.userProfileViewModel.ProgressPercentage = this.profileFieldsPercentage;
            this.profileFieldsPercentage = 100 / (this.profileFieldsCount + 1);

            this.PictureImg.Rotation = (StringConstants.FlexDirection == FlowDirection.RightToLeft) ? ProfileHeaderTitleIconRotation : 0;
        }

        /// <summary>
        /// Builds the next dropdown
        /// </summary>
        /// <param name="index">Index of dropdown</param>
        private void BuildProfileView(int index)
        {
            StackLayout profileItemStack = new StackLayout() { Orientation = StackOrientation.Vertical };
            if (this.profileFieldsCount == 0 || index > this.profileFieldsCount)
            {
                return;
            }

            if (this.profileFieldsList != null)
            {
                UserProfileItem profileField = this.profileFieldsList[index];
                if (profileField != null)
                {
                    // Check if next element has value and enable the next button accordingly.
                    bool shouldEnable = (profileField.Mandatory && UtilityHelper.ProfileFieldTypeHelper(profileField)) ? false : true;
                    this.ShouldEnableNextButton(shouldEnable);

                    this.userProfileViewModel.ProgressPercentage += this.profileFieldsPercentage;

                    StackLayout profileHeaderLabelStack = new StackLayout()
                    {
                        Orientation = StackOrientation.Horizontal,
                        Spacing = 10
                    };

                    Image profileIcon = new Image()
                    {
                        Source = IconConstantsHelper.ProfileArrow,
                        Aspect = Aspect.AspectFit,
                        WidthRequest = 20,
                        HeightRequest = 20,
                        Margin = new Thickness(10, 0, 0, 0)
                    };

                    string headerTitle;
                    if (profileField.MappingId == (int)ProfileFields.FirstName)
                    {
                        headerTitle = AppResource.FirstName;
                    }
                    else if (profileField.MappingId == (int)ProfileFields.LastName)
                    {
                        headerTitle = AppResource.LastName;
                    }
                    else
                    {
                        headerTitle = profileField.Name;
                    }

                    Label profileHeader = new Label()
                    {
                        Text = headerTitle,
                        TextColor = UtilityHelper.GetColorFromKey("ProfileHeaderColor"),
                        LineBreakMode = LineBreakMode.WordWrap,
                        HorizontalOptions = LayoutOptions.StartAndExpand,
                        FontSize = Device.GetNamedSize(NamedSize.Medium, typeof(Label))
                    };

                    if (!profileField.Mandatory)
                    {
                        Span earlierText = new Span { Text = headerTitle + " " };
                        FormattedString formattedString = new FormattedString();
                        formattedString.Spans.Add(earlierText);
                        formattedString.Spans.Add(new Span { Text = "(Optional)", FontAttributes = FontAttributes.Italic, TextColor = Color.Gray, FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Label)) });
                        profileHeader.FormattedText = formattedString;
                    }

                    if (this.FlowDirection == FlowDirection.RightToLeft)
                    {
                        profileIcon.Rotation = ProfileHeaderTitleIconRotation;
                        profileHeaderLabelStack.Children.Add(profileIcon);
                        profileHeaderLabelStack.Children.Add(profileHeader);
                    }
                    else
                    {
                        profileHeaderLabelStack.Children.Add(profileIcon);
                        profileHeaderLabelStack.Children.Add(profileHeader);
                    }

                    profileItemStack.Children.Add(profileHeaderLabelStack);

                    if (profileField.Type == StringConstants.ProfileStringType)
                    {
                        StackLayout profileValueStack = new StackLayout() { Padding = new Thickness(40, 0, 30, 0), Spacing = 0 };
                        UserProfileItem profField = this.profileFieldsList.Where(x => x.Name == profileField.Name).ToList().FirstOrDefault();
                        string selectedProfileItem = null;
                        if (profField != null && !string.IsNullOrWhiteSpace(profileField.Value?.ToString()))
                        {
                            selectedProfileItem = profileField.Value?.ToString();
                        }

                        this.userProfileViewModel.ProfileElementsList.Add(new UserProfileItem()
                        {
                            Name = profField.Name,
                            DisplayOrder = profField.DisplayOrder,
                            MappingId = profField.MappingId,
                            Editable = profField.Editable,
                            Value = !string.IsNullOrEmpty(selectedProfileItem) ? selectedProfileItem : profField.Value,
                            Mandatory = profileField.Mandatory,
                            Type = profileField.Type
                        });

                        List<UserProfileItem> profileBindingContext = this.userProfileViewModel.ProfileElementsList.Where(x => x.Name == profileField.Name).ToList();
                        Entry profileEntry = new Entry()
                        {
                            Text = profField.Value?.ToString(),
                            Placeholder = headerTitle,
                            IsEnabled = profileField.Editable,
                            TextColor = GetColorFromKey("ProfileEntryColor"),
                            FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Entry)),
                        };

                        profileEntry.TextChanged += this.OnTextChanged;

                        BoxView profileEntryBarBoxView = new BoxView() { Color = GetColorFromKey("ProfileEntryBarColor"), HeightRequest = 1 };

                        // add behavior for mandatory fields
                        if (profileField.Mandatory)
                        {
                            EntryValidatorBehaviour entryBehavior = new EntryValidatorBehaviour();

                            // Error label
                            Label errorLabel = new Label()
                            {
                                Text = string.Format(AppResource.ProfileMandatoryFields, headerTitle),
                                TextColor = GetColorFromKey("ErrorTextColor")
                            };

                            errorLabel.SetBinding(Label.IsVisibleProperty, new Binding(source: entryBehavior, path: "IsValid", converter: new InverseBooleanConverter(), mode: BindingMode.TwoWay));
                            profileValueStack.Children.Add(errorLabel);

                            profileEntry.Behaviors.Add(entryBehavior);
                            profileEntryBarBoxView.SetBinding(BoxView.ColorProperty, new Binding(source: entryBehavior, path: "IsValid", converter: new EntryLineColorConverter(), mode: BindingMode.TwoWay));

                            this.profileMandatoryEntryList.Add(profileEntry);
                        }

                        if (index == 0)
                        {
                            profileEntry.AutomationId = AutomationConstants.RegistrationFlowFirstName;
                        }
                        else if (index == 1)
                        {
                            profileEntry.AutomationId = AutomationConstants.RegistrationFlowLastName;
                        }
                        else
                        {
                            // automationid for extended profile entry field EX: Location in admin page 
                            profileEntry.AutomationId = AutomationConstants.RegistrationFlowEntryType;
                        }

                        profileValueStack.BindingContext = profileBindingContext[0];
                        profileEntry.SetBinding(Entry.TextProperty, "Value", BindingMode.TwoWay);

                        profileValueStack.Children.Add(profileEntry);
                        profileValueStack.Children.Add(profileEntryBarBoxView);
                        profileItemStack.Children.Add(profileValueStack);
                    }
                    else
                    {
                        StackLayout profileOptionsStack = new StackLayout()
                        {
                            HorizontalOptions = LayoutOptions.FillAndExpand,
                            VerticalOptions = LayoutOptions.Start,
                            Padding = new Thickness(40, 0, 20, 0)
                        };

                        if (profileField.PossibleValues != null)
                        {
                            ObservableCollection<ProfilePossibleValues> possibleValues = new ObservableCollection<ProfilePossibleValues>();
                            foreach (string item in profileField.PossibleValues)
                            {
                                possibleValues.Add(new ProfilePossibleValues { ProfileValue = item, ProfileField = profileField.Name });
                            }

                            this.userProfileViewModel.ProfileOptions.Add(possibleValues);
                        }

                        this.dropdownEntries.Add(new Entry()
                        {
                            Text = string.Empty,
                            Placeholder = AppResource.ProfileDropDownPlaceholder,
                            TextColor = GetColorFromKey("ProfileEntryColor"),
                            FontSize = Device.GetNamedSize(NamedSize.Small, typeof(Entry)),
                            Keyboard = null,
                            AutomationId = (profileField.Type == StringConstants.ProfileMultiSelectType) ? AutomationConstants.RegistrationFlowMultiSelectType : AutomationConstants.RegistrationFlowDropDownType
                        });

                        this.dropdownEntries.Last().Focused += this.OnDropdownEntryFocused;

                        if (this.userProfileViewModel != null && this.userProfileViewModel.ProfileElementsList != null)
                        {
                            this.dropdownProfileElementIndexes.Add(this.userProfileViewModel.ProfileElementsList.Count);
                            this.userProfileViewModel.ProfileElementsList.Add(new UserProfileItem()
                            {
                                Name = profileField.Name,
                                DisplayOrder = profileField.DisplayOrder,
                                MappingId = profileField.MappingId,
                                Editable = profileField.Editable,
                                Value = profileField.Value,
                                Mandatory = profileField.Mandatory,
                                Type = profileField.Type
                            });
                        }

                        profileOptionsStack.Children.Add(this.dropdownEntries.Last());
                        profileOptionsStack.Children.Add(new BoxView() { Color = ColorConstants.AppHeaderColor, HeightRequest = 1 });
                        profileItemStack.Children.Add(profileOptionsStack);
                    }

                    this.ProfileFieldsStack.Children.Add(profileItemStack);
                    AnimateView(profileItemStack, this.FlowDirection);

                    this.nextClickcount++;
                }
            }
        }

        /// <summary>
        /// Called when [text changed].
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            Entry profileEntry = (Entry)sender;
            this.CheckIfAllMandatoryFieldsOnScreen();
        }

        /// <summary>
        /// Checks if all mandatory fields on screen.
        /// </summary>
        private void CheckIfAllMandatoryFieldsOnScreen()
        {
            List<UserProfileItem> elementsOnScreen = this.userProfileViewModel.ProfileElementsList.ToList();
            foreach (UserProfileItem profField in elementsOnScreen)
            {
                if (profField != null && profField.Mandatory)
                {
                    bool shouldEnable = !UtilityHelper.ProfileFieldTypeHelper(profField);
                    this.ShouldEnableNextButton(shouldEnable);
                    if (!shouldEnable)
                    {
                        // If any of the mandatory element is not satisfied, disable the button and break the loop
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Should enable next button.
        /// </summary>
        /// <param name="isEnabled">if set to <c>true</c> [is enabled].</param>
        private void ShouldEnableNextButton(bool isEnabled)
        {
            if (isEnabled)
            {
                this.userProfileViewModel.IsContinueEnabled = true;
                this.ContinueBtn.BackgroundColor = ColorConstants.AppHeaderColor;
            }
            else
            {
                this.userProfileViewModel.IsContinueEnabled = false;
                this.ContinueBtn.BackgroundColor = Color.LightGray;
            }
        }

        /// <summary>
        /// Event to trigger when a dropdown entry is focused
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Event arguments</param>
        private async void OnDropdownEntryFocused(object sender, EventArgs e)
        {
            try
            {
                Entry entry = (Entry)sender;
                int dropdownIndex = this.dropdownEntries.FindIndex(x => x == entry);
                UserProfileItem editElement = this.userProfileViewModel.ProfileElementsList[this.dropdownProfileElementIndexes[dropdownIndex]];
                if (this.userProfileViewModel != null)
                {
                    UserProfileItem userprofileFields = this.profileFieldsList.FirstOrDefault(x => x.MappingId == editElement.MappingId);
                    if (editElement.Type == StringConstants.ProfileMultiSelectType)
                    {
                        MessagingCenter.Subscribe<ProfileEditPopupModel, object>(this, StringConstants.ProfileDropdownValue, (popupsender, val) =>
                        {
                            if (entry != null && editElement != null)
                            {
                                List<string> userValues = val as List<string> ?? new List<string>();
                                entry.Text = string.Join(",", userValues);
                                editElement.Value = userValues;
                                entry = null;
                                editElement = null;
                                MessagingCenter.Unsubscribe<ProfileEditPopupModel, bool>(this, StringConstants.ProfileDropdownValue);

                                // check if mandatory fields are satisfied on dropdown selection.
                                this.CheckIfAllMandatoryFieldsOnScreen();

                                if (dropdownIndex == this.dropdownEntries.Count - 1)
                                {
                                    this.Next_Action();
                                }
                            }
                        });
                        await this.Navigation.PushPopupAsync(new ProfileEditPopupView(userprofileFields, false));
                    }
                    else
                    {
                        MessagingCenter.Subscribe<ProfileEditPopupView, object>(this, StringConstants.ProfileDropdownValue, (popupsender, val) =>
                        {
                            if (entry != null && editElement != null)
                            {
                                entry.Text = val?.ToString();
                                editElement.Value = val?.ToString();
                                entry = null;
                                editElement = null;
                                MessagingCenter.Unsubscribe<ProfileEditPopupView, bool>(this, StringConstants.ProfileDropdownValue);

                                // check if mandatory fields are satisfied on dropdown selection.
                                this.CheckIfAllMandatoryFieldsOnScreen();

                                if (dropdownIndex == this.dropdownEntries.Count - 1)
                                {
                                    this.Next_Action();
                                }
                            }
                        });
                        await this.Navigation.PushPopupAsync(new ProfileEditPopupView(userprofileFields, false));
                    }
                }
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error on ProfileView.Profile_EditClick ", ex);
            }
        }

        /// <summary>
        /// Event to trigger when the next button is clicked
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void Next_clicked(object sender, EventArgs e)
        {
            this.Next_Action();
        }

        /// <summary>
        /// Action trigged when next is clicked or when previous dropdown item is selected
        /// </summary>
        private async void Next_Action()
        {
            // validate profile data.
            if (!string.IsNullOrWhiteSpace(this.ValidateProfileData()))
            {
                return;
            }

            if (this.nextClickcount < this.profileFieldsCount)
            {
                this.userProfileViewModel.IsContinueEnabled = false;
                this.BuildProfileView(this.nextClickcount);
                await this.ProfileScrollView.ScrollToAsync(0, this.ProfileScrollView.ContentSize.Height, true);
            }
            else
            {
                // ignoring privacyterms element in update profile input.
                List<UserProfileItem> userProfileItems = this.userProfileViewModel.ProfileElementsList.Where(profile => profile.MappingId != (int)ProfileFields.PrivacyTerms).ToList();
                Status status = await this.userProfileViewModel.UpdateProfile_clicked(userProfileItems);
                if (status == Status.Success)
                {
                    this.HideProfile();
                    this.Picturestack.IsVisible = true;
                    AnimateView(this.Picturestack, this.FlowDirection);
                    this.userProfileViewModel.ShowProfilePicSkipBtn = true;
                    this.userProfileViewModel.ProgressPercentage += this.profileFieldsPercentage;
                }
                else
                {
                    if (status == Status.InternetConnection_Failure)
                    {
                        await ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.NetworkError, AppResource.OKTitle);
                    }
                    else if (status == Status.InputValidation_Failure)
                    {
                        await ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.ProfileMandatoryFieldsAlert, AppResource.OKTitle);
                    }
                    else
                    {
                        await ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.ServiceFailureError, AppResource.OKTitle);
                    }
                }
            }
        }

        /// <summary>
        /// Event to trigger when skip button is clicked
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Event arguments</param>
        private void Skip_clicked(object sender, EventArgs e)
        {
            Settings.IsProfileCompleted = true;
            App.MoveToCoursesViewAfterLogin();
        }

        /// <summary>
        /// Event triggered when privacy terms is clicked
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="args">The args<see cref="EventArgs"/></param>
        private void PrivacyTermsClicked(object sender, EventArgs args)
        {
            if (!string.IsNullOrEmpty(this.privacyUrl))
            {
                Device.OpenUri(new Uri(this.privacyUrl));
            }
        }

        /// <summary>
        /// Event to trigger when submit button is clicked
        /// </summary>
        /// <param name="sender">The sender object</param>
        /// <param name="e">Event arguments</param>
        private async void Submit_clicked(object sender, EventArgs e)
        {
            bool updateStatus = await this.userProfileViewModel.UpdateProfilePicture();
            if (updateStatus)
            {
                Settings.IsProfileCompleted = true;
                App.MoveToCoursesViewAfterLogin();
            }
        }

        /// <summary>
        /// Hide profile view
        /// </summary>
        private void HideProfile()
        {
            this.ProfileFieldsStack.IsVisible = false;
            this.Picturestack.IsVisible = false;
            this.PrivacyTermsStack.IsVisible = false;
        }

        /// <summary>
        /// Validates the profile data.
        /// </summary>
        /// <returns>key value of profile field if validation fails otherwise empty</returns>
        private string ValidateProfileData()
        {
            string requiredField = string.Empty;
            try
            {
                if (this.userProfileViewModel?.ProfileElementsList?.Count > 0)
                {
                    foreach (UserProfileItem profileElement in this.userProfileViewModel.ProfileElementsList)
                    {
                        if (profileElement.Mandatory && UtilityHelper.ProfileFieldTypeHelper(profileElement))
                        {
                            // Self assigning the text property of entry to raise validation behaviours.
                            Entry entry = this.profileMandatoryEntryList.FirstOrDefault(x => string.IsNullOrWhiteSpace(x.Text));
                            entry.Text = string.Empty;
                            return profileElement.Name;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return requiredField;
            }

            return requiredField;
        }
    }
}
