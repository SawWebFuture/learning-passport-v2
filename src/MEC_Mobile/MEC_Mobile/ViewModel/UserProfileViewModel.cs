// ***********************************************************************
// <copyright file="UserProfileViewModel.cs" 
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
    using System.Threading.Tasks;
    using System.Windows.Input;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager;
    using MEC_Mobile.Manager.ClientManager;
    using MEC_Mobile.Model;
    using Plugin.Media.Abstractions;
    using Xamarin.Forms;
    using static MEC_Mobile.Helpers.EnumHelper;
    using static MEC_Mobile.Helpers.UtilityHelper;

    /// <summary>
    /// UserProfileViewModel to update the profile and profile picture
    /// </summary>
    internal class UserProfileViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// The default progress percentage
        /// </summary>
        private readonly int defaultProgressPercentage = 20;

        /// <summary>
        /// The full progress percentage
        /// </summary>
        private readonly int fullProgressPercentage = 100;

        /// <summary>
        /// The profile options
        /// </summary>
        private List<ObservableCollection<ProfilePossibleValues>> profileOptions;

        /// <summary>
        /// Defines the isContinueEnabled
        /// </summary>
        private bool isContinueEnabled;

        /// <summary>
        /// The profile picture
        /// </summary>
        private string profilePicture;

        /// <summary>
        /// The progress percentage
        /// </summary>
        private double progressPercentage;

        /// <summary>
        /// The next button text
        /// </summary>
        private string nextButtonText;

        /// <summary>
        /// Defines the showProfilePicSkip Button
        /// </summary>
        private bool showProfilePicSkipBtn;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserProfileViewModel"/> class.
        /// </summary>
        public UserProfileViewModel()
        {
            ProfileElementsList = new ObservableCollection<UserProfileItem>();
            ProfilePicture = IconConstantsHelper.ForumsUserFallbackIcon;
            TakePhoto = new Command(() => TakePhoto_Clicked());
            ChoosePhoto = new Command(() => ChoosePhoto_Clicked());
            ProgressPercentage = defaultProgressPercentage;
            NextButtonText = AppResource.NextBtnString;
        }

        /// <summary>
        /// Gets or sets the TakePhoto
        /// The take photo
        /// </summary>
        public ICommand TakePhoto { get; set; }

        /// <summary>
        /// Gets or sets the profile elements list.
        /// </summary>
        public ObservableCollection<UserProfileItem> ProfileElementsList { get; set; }

        /// <summary>
        /// Gets or sets the ChoosePhoto
        /// The choose photo
        /// </summary>
        public ICommand ChoosePhoto { get; set; }

        /// <summary>
        /// Gets or sets the profile options.
        /// </summary>
        public List<ObservableCollection<ProfilePossibleValues>> ProfileOptions
        {
            get
            {
                if (profileOptions == null)
                {
                    profileOptions = new List<ObservableCollection<ProfilePossibleValues>>();
                }

                return profileOptions;
            }

            set
            {
                profileOptions = value;
                RaisePropertyChanged("ProfileOptions");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsContinueEnabled
        /// </summary>
        public bool IsContinueEnabled
        {
            get => isContinueEnabled;

            set
            {
                isContinueEnabled = value;
                RaisePropertyChanged("IsContinueEnabled");
            }
        }

        /// <summary>
        /// Gets or sets the profile picture.
        /// </summary>
        public string ProfilePicture
        {
            get => profilePicture;

            set
            {
                profilePicture = value;
                RaisePropertyChanged("ProfilePicture");
            }
        }

        /// <summary>
        /// Gets or sets the progress percentage.
        /// </summary>
        public double ProgressPercentage
        {
            get => progressPercentage;

            set
            {
                progressPercentage = value;
                RaisePropertyChanged("ProgressPercentage");
            }
        }

        /// <summary>
        /// Gets or sets the next button text.
        /// </summary>
        public string NextButtonText
        {
            get => nextButtonText;

            set
            {
                nextButtonText = value;
                RaisePropertyChanged("NextButtonText");
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether Show Profile Pic Skip Button
        /// </summary>
        public bool ShowProfilePicSkipBtn
        {
            get => showProfilePicSkipBtn;

            set
            {
                showProfilePicSkipBtn = value;
                RaisePropertyChanged("ShowProfilePicSkipBtn");
            }
        }

        /// <summary>
        /// Gets or sets the profile image file.
        /// </summary>
        private MediaFile ProfileImageFile { get; set; }

        /// <summary>
        /// Updates the profile clicked.
        /// </summary>
        /// <param name="profileElementsList">The profileElementsList<see cref="List{ProfileElement}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> UpdateProfile_clicked(List<UserProfileItem> profileElementsList)
        {
            IsLoading = true;
            ClientConfigurationManager clientConfigurationManager = (ClientConfigurationManager)ClientAbstractionLayer.Instance().GetDefaultClient();
            Status status = await clientConfigurationManager.UpdateUserProfileDetailsAPI(profileElementsList);
            IsLoading = false;
            if (status == Status.Success)
            {
                Settings.IsProfileCompleted = true;
            }

            return status;
        }

        /// <summary>
        /// Takes the photo.
        /// </summary>
        public async void TakePhoto_Clicked()
        {
            MediaFile profileImage = await CrossMediaPluginUtil.PickPhoto(PickPhotoMode.Camera);

            if (profileImage == null)
            {
                return;
            }

            ProfileImageFile = profileImage;
            ProfilePicture = ProfileImageFile.Path;
            ProgressPercentage = fullProgressPercentage;
            NextButtonText = AppResource.SubmitBtnString;
        }

        /// <summary>
        /// Chooses the photo.
        /// </summary>
        public async void ChoosePhoto_Clicked()
        {
            MediaFile profileImage = await CrossMediaPluginUtil.PickPhoto(PickPhotoMode.Gallery);

            if (profileImage == null)
            {
                return;
            }

            ProfileImageFile = profileImage;
            ProfilePicture = ProfileImageFile.Path;
            ProgressPercentage = fullProgressPercentage;
            NextButtonText = AppResource.SubmitBtnString;
        }

        /// <summary>
        /// Updates the profile picture.
        /// </summary>
        /// <returns>true on successful update otherwise false</returns>
        public async Task<bool> UpdateProfilePicture()
        {
            if (ProfileImageFile == null)
            {
                await ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.ProfilePictureValidation, AppResource.OKTitle);
                return false;
            }

            IsLoading = true;
            string extension = ProfilePicture.Substring(ProfilePicture.LastIndexOf(".") + 1);

            ProfilePicture picture = new ProfilePicture
            {
                profileImage = ProfileImageFile.GetStream(),
                extension = extension
            };
            ClientConfigurationManager clientConfigurationManager = (ClientConfigurationManager)ClientAbstractionLayer.Instance().GetDefaultClient();

            try
            {
                string profileUrl = await clientConfigurationManager.UpdateProfilePictureAPI(picture);
                IsLoading = false;
                if (string.IsNullOrEmpty(profileUrl))
                {
                    await ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.ServiceFailureError, AppResource.OKTitle);
                    return false;
                }
                else
                {
                    ProfilePicture = profileUrl;
                    return true;
                }
            }
            catch (Manager.ErrorManager.ServiceManagerError ex)
            {
                IsLoading = false;
                Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                await ShowErrorAlert(AppResource.ProfileMenuTitle, ErrorHelper.GetErrorMessage(errorInfo.Item1, errorInfo.Item2), AppResource.OKTitle);
                return false;
            }
            catch (Exception)
            {
                IsLoading = false;
                await ShowErrorAlert(AppResource.ProfileMenuTitle, AppResource.ServiceFailureError, AppResource.OKTitle);
                return false;
            }
        }

        /// <summary>
        /// Called when [view disappear].
        /// </summary>
        public void OnViewDisappear()
        {
        }
    }
}
