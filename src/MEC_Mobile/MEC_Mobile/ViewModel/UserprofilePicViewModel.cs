// ***********************************************************************
// <copyright file="UserprofilePicViewModel.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.ViewModel
{
    using System;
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
    /// User Profile Pic ViewModel
    /// </summary>
    internal class UserprofilePicViewModel : ActivityIndicatorBase, IBaseViewModel
    {
        /// <summary>
        /// The profile picture
        /// </summary>
        private string profilePicture;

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
        /// Gets or sets the TakePhoto
        /// </summary>
        public ICommand TakePhoto { get; set; }

        /// <summary>
        /// Gets or sets the ChoosePhoto
        /// </summary>
        public ICommand ChoosePhoto { get; set; }

        /// <summary>
        /// Gets or sets the profile image file.
        /// </summary>
        private MediaFile ProfileImageFile { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="UserprofilePicViewModel"/> class.
        /// </summary>
        public UserprofilePicViewModel()
        {
            ProfilePicture = IconConstantsHelper.ForumsUserFallbackIcon;
            TakePhoto = new Command(() => TakePhoto_Clicked());
            ChoosePhoto = new Command(() => ChoosePhoto_Clicked());
        }

        /// <summary>
        /// Takes the photo.
        /// </summary>
        /// <summary>
        /// Takes the photo.
        /// </summary>
        public async void TakePhoto_Clicked()
        {
            ProfileImageFile = await CrossMediaPluginUtil.PickPhoto(PickPhotoMode.Camera);

            if (ProfileImageFile == null)
            {
                return;
            }

            ProfilePicture = ProfileImageFile.Path;
        }

        /// <summary>
        /// Chooses the photo.
        /// </summary>
        public async void ChoosePhoto_Clicked()
        {
            ProfileImageFile = await CrossMediaPluginUtil.PickPhoto(PickPhotoMode.Gallery);

            if (ProfileImageFile == null)
            {
                return;
            }

            ProfilePicture = ProfileImageFile.Path;
        }

        /// <summary>
        /// Updates the profile picture.
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/></returns>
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
