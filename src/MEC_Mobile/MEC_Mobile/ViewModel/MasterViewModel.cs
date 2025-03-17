// ***********************************************************************
// <copyright file="MasterViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using MEC_Mobile.View;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.ConversionHelper;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.IconConstantsHelper;

    /// <summary>
    /// Defines the <see cref="MasterViewModel" />
    /// </summary>
    internal class MasterViewModel : ActivityIndicatorBase
    {
        /// <summary>
        /// Gets or sets the userName
        /// </summary>
        private string userName { get; set; }

        /// <summary>
        /// Gets or sets the UserName
        /// </summary>
        public string UserName
        {
            get => this.userName;

            set
            {
                this.userName = value;
                this.RaisePropertyChanged("UserName");
            }
        }

        /// <summary>
        /// Gets or sets the profilePicUrl
        /// </summary>
        private string profilePicUrl { get; set; }

        /// <summary>
        /// Gets or sets the ProfilePicUrl
        /// </summary>
        public string ProfilePicUrl
        {
            get => this.profilePicUrl;

            set
            {
                this.profilePicUrl = value;
                this.RaisePropertyChanged("ProfilePicUrl");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether isBgPicVisible
        /// </summary>
        private bool isBgPicVisible { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether IsBgPicVisible
        /// </summary>
        public bool IsBgPicVisible
        {
            get => this.isBgPicVisible;

            set
            {
                this.isBgPicVisible = value;
                this.RaisePropertyChanged("IsBgPicVisible");
            }
        }      

        /// <summary>
        /// Initializes a new instance of the <see cref="MasterViewModel"/> class.
        /// </summary>
        public MasterViewModel()
        {
        }

        /// <summary>
        /// The UpdateProfileData
        /// </summary>
        /// <returns>The <see cref="Task"/></returns>
        private async Task UpdateProfileData()
        {
            await Task.Run(() =>
            {
                IClientConfigurationManager iClientConfigurationManager = ClientAbstractionLayer.Instance().GetDefaultClient();
                List<UserProfileItem> userProfileItems = iClientConfigurationManager.GetUserProfileDetailsFromDB();

                Device.BeginInvokeOnMainThread(() =>
                {
                    if (userProfileItems != null && userProfileItems.Any())
                    {
                        UserProfileItem FirstnameElem;
                        if (userProfileItems.Any(x => x.MappingId == (int)ProfileFields.FirstName))
                        {
                            FirstnameElem = userProfileItems.FirstOrDefault(x => x.MappingId == (int)ProfileFields.FirstName);
                            if (FirstnameElem != null && !string.IsNullOrEmpty(FirstnameElem.Value?.ToString()))
                            {
                                this.UserName = string.Format(CultureInfo.InvariantCulture, "{0} {1}!", AppResource.Hi, FirstnameElem.Value);
                                UserProfileItem profilePicURL;

                                if (userProfileItems.Any(x => x.MappingId == (int)ProfileFields.ProfilePicUrl))
                                {
                                    profilePicURL = userProfileItems.FirstOrDefault(x => x.MappingId == (int)ProfileFields.ProfilePicUrl);
                                    if (profilePicURL != null && !string.IsNullOrEmpty(profilePicURL.Value?.ToString()))
                                    {
                                        this.ProfilePicUrl = profilePicURL.Value?.ToString();
                                        this.IsBgPicVisible = false;
                                    }
                                    else
                                    {
                                        this.ProfilePicUrl = UserIcon;
                                        this.IsBgPicVisible = true;
                                    }
                                }
                                else
                                {
                                    this.ProfilePicUrl = UserIcon;
                                    this.IsBgPicVisible = true;
                                }
                            }
                            else
                            {
                                this.UserName = AppResource.BlankUsername;
                                this.ProfilePicUrl = UserIcon;
                                this.IsBgPicVisible = true;
                            }
                        }
                        else
                        {
                            this.UserName = AppResource.BlankUsername;
                            this.ProfilePicUrl = UserIcon;
                            this.IsBgPicVisible = true;
                        }
                    }
                    else
                    {
                        this.UserName = AppResource.BlankUsername;
                        this.ProfilePicUrl = UserIcon;
                        this.IsBgPicVisible = true;
                    }

                    CoursesViewModelLocator.CoursesViewModel.SetUserFirstName(this.UserName);
                });
                return;
            });
        }

        /// <summary>
        /// The SetProfileData
        /// </summary>
        public async void SetProfileData()
        {
            await this.UpdateProfileData();
        }
    }
}
