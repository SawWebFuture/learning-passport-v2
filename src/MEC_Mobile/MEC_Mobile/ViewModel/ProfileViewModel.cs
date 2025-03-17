// ***********************************************************************
// <copyright file="ProfileViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Linq;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using Newtonsoft.Json.Linq;
    using Plugin.Connectivity;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.StringConstants;

    /// <summary>
    /// Defines the <see cref="ProfileViewModel" />
    /// </summary>
    internal class ProfileViewModel : ActivityIndicatorBase
    {
        /// <summary>
        /// ShowLoginView used to show the login page when the token expires
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="showLoginView">if set to <c>true</c> [show login view].</param>
        public delegate void ShowLoginView(object sender, bool showLoginView);

        /// <summary>
        /// Occurs when [show login view on token failure].
        /// </summary>
        public event ShowLoginView ShowLoginViewOnTokenFailure;

        /// <summary>
        /// Defines the clientConfigurationManager
        /// </summary>
        private ClientConfigurationManager clientConfigurationManager;

        /// <summary>
        /// Gets or sets the EditCommand
        /// </summary>
        public ICommand EditCommand { get; set; }

        /// <summary>
        /// Defines the isPrivacyTermsVisible
        /// </summary>
        private bool isPrivacyTermsVisible;

        /// <summary>
        /// Gets or sets a value indicating whether IsPrivacyTermsVisible
        /// </summary>
        public bool IsPrivacyTermsVisible
        {
            get => this.isPrivacyTermsVisible;
            set
            {
                this.isPrivacyTermsVisible = value;
                this.RaisePropertyChanged("IsPrivacyTermsVisible");
            }
        }

        /// <summary>
        /// Defines the profileElementsList
        /// </summary>
        private ObservableCollection<UserProfileItem> profileElementsList;

        /// <summary>
        /// Gets or sets the ProfileElementsList
        /// </summary>
        public ObservableCollection<UserProfileItem> ProfileElementsList
        {
            get => this.profileElementsList;
            set
            {
                this.profileElementsList = value;
                this.RaisePropertyChanged("ProfileElementsList");
            }
        }

        /// <summary>
        /// Defines the listItemCountHelpText
        /// </summary>
        private string listItemCountHelpText;

        /// <summary>
        /// Gets or sets a ListItemCountHelpText
        /// </summary>
        public string ListItemCountHelpText
        {
            get => this.listItemCountHelpText;
            set
            {
                this.listItemCountHelpText = value;
                this.RaisePropertyChanged("ListItemCountHelpText");
            }
        }

        /// <summary>
        /// Gets or sets the PrivacyUrl
        /// </summary>
        public string PrivacyUrl { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileViewModel"/> class.
        /// </summary>
        public ProfileViewModel()
        {
            this.ProfileElementsList = new ObservableCollection<UserProfileItem>();
            this.IsLoading = true;
        }

        /// <summary>
        /// Initializes the UI.
        /// </summary>
        public async void GetUserProfileDetails()
        {
            try
            {
                this.clientConfigurationManager = (ClientConfigurationManager)ClientAbstractionLayer.Instance().GetDefaultClient();

                this.ProfileElementsList.Clear();

                // update from DB
                var userDetailsDB = ClientAbstractionLayer.Instance().GetDefaultClient().GetUserProfileDetailsFromDB();
                this.PopulateUI(userDetailsDB);

                // update from service if online 
                if (CrossConnectivity.Current.IsConnected)
                {
                    var userDetails = await ClientAbstractionLayer.Instance().GetDefaultClient().GetUserProfileDetailsFromService(this.OnTokenFailure);
                    if (userDetails.Item2 != Status.RefreshTokenFailure)
                    {
                        this.PopulateUI(userDetails.Item1);
                    }
                }

                // reordering the profile fields to have first name and last name followed by non editable and editable fields 
                this.ProfileElementsList= new ObservableCollection<UserProfileItem>(this.ProfileElementsList.OrderBy(x => x.Editable));
                this.ProfileElementsList.Move(this.ProfileElementsList.IndexOf(this.ProfileElementsList.FirstOrDefault(x => x.MappingId == (int)ProfileFields.FirstName)), 0);
                this.ProfileElementsList.Move(this.ProfileElementsList.IndexOf(this.ProfileElementsList.FirstOrDefault(x => x.MappingId == (int)ProfileFields.LastName)), 1);
            }
            catch (Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in ProfileViewModel.GetUserProfileDetails() ", ex);
            }
        }

        /// <summary>
        /// The refreshProfileElementsList
        /// </summary>
        public void RefreshProfileElementsList()
        {
            this.GetUserProfileDetails();
        }

        /// <summary>
        /// The OnViewDisAppear
        /// </summary>
        internal void OnViewDisAppear()
        {
            this.ProfileElementsList.Clear();
        }

        /// <summary>
        /// The SortProfileFields
        /// </summary>
        private void ShowTermsConditionLink()
        {
            if (this.ProfileElementsList != null && this.ProfileElementsList.Count > 0)
            {
                IEnumerable<UserProfileItem> privacyLink = this.ProfileElementsList.Where(x => x.MappingId == (int)ProfileFields.PrivacyTerms || x.Name == Key_PrivacyTermsURL);
                if (privacyLink != null && privacyLink.FirstOrDefault() != null)
                {
                    this.PrivacyUrl = privacyLink.FirstOrDefault().Value?.ToString();
                    this.IsPrivacyTermsVisible = string.IsNullOrWhiteSpace(this.PrivacyUrl) ? false : true;

                    this.ProfileElementsList.Remove(privacyLink.FirstOrDefault());
                }

                this.ProfileElementsList = new ObservableCollection<UserProfileItem>(this.ProfileElementsList.OrderBy(x => x.DisplayOrder).ToList());
            }
        }

        /// <summary>
        /// The PopulateUI
        /// </summary>
        /// <param name="userDetails">The userDetails<see cref="List{UserProfileItem}"/></param>
        private void PopulateUI(List<UserProfileItem> userDetails)
        {
            if (userDetails != null && userDetails.Any())
            {
                foreach (UserProfileItem profileElem in userDetails)
                {
                    if (string.Equals(profileElem.Name, StringConstants.Key_ProfilePicURL, StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(profileElem.Name, StringConstants.Key_IsCompleted, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    UserProfileItem existingField = this.ProfileElementsList.Where(x => x.Name == profileElem.Name).FirstOrDefault();
                    if (existingField == null)
                    {
                        if (profileElem.Type == StringConstants.ProfileMultiSelectType)
                        {
                            JArray userVal = profileElem.Value as JArray;
                            List<string> userValues = userVal?.ToObject<List<string>>() ?? new List<string>();
                            profileElem.Value = userValues;
                        }

                        this.ProfileElementsList.Add(profileElem);
                    }
                    else
                    {
                        existingField.Name = profileElem.Name;
                        if (profileElem.Type == StringConstants.ProfileMultiSelectType)
                        {
                            if(profileElem.Value != null)
                            {
                                JArray userVal = profileElem.Value as JArray;
                                List<string> userValues = userVal.ToObject<List<string>>() ?? new List<string>();
                                existingField.Value = userValues;
                            }
                            else
                            {
                                existingField.Value = profileElem.Value;
                            }

                        }
                        else
                        {
                            existingField.Value = profileElem.Value;
                        }

                        existingField.Type = profileElem.Type;
                        existingField.DisplayOrder = profileElem.DisplayOrder;
                        existingField.Editable = profileElem.Editable;
                        existingField.Mandatory = profileElem.Mandatory;
                        existingField.PossibleValues = profileElem.PossibleValues;
                        existingField.MappingId = profileElem.MappingId;
                    }
                }

                this.ShowTermsConditionLink();
            }
            else
            {
                App.Current.MainPage.DisplayAlert(AppResource.ProfileMenuTitle, string.Format(AppResource.NoUserDetails, ApiConstants.BaseUrl), AppResource.OKTitle);
            }

            this.IsLoading = false;
        }

        /// <summary>
        /// OnTokenFailure
        /// </summary>
        public void OnTokenFailure(Status status)
        {
            Xamarin.Forms.Device.BeginInvokeOnMainThread(() =>
            {
                if (status == Status.RefreshTokenFailure && ShowLoginViewOnTokenFailure != null)
                {
                    this.ShowLoginViewOnTokenFailure.Invoke(this, true);
                }
            });

        }
    }
}
