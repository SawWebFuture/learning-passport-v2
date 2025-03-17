// ***********************************************************************
// <copyright file="CrossMediaPluginUtil.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Threading.Tasks;
    using MEC_Mobile.LocResources;
    using MEC_Mobile.Manager.ErrorManager;
    using Plugin.Media;
    using Plugin.Media.Abstractions;
    using Plugin.Permissions.Abstractions;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// Defines the <see cref="CrossMediaPluginUtil" />
    /// </summary>
    public class CrossMediaPluginUtil
    {
        /// <summary>
        /// Picks the photo.
        /// </summary>
        /// <param name="mode">The mode.</param>
        /// <returns>The <see cref="Task{MediaFile}"/></returns>
        public static async Task<MediaFile> PickPhoto(PickPhotoMode mode)
        {
            await CrossMedia.Current.Initialize();
            try
            {
                if (!CrossMedia.Current.IsCameraAvailable || !CrossMedia.Current.IsTakePhotoSupported)
                {
                    await UtilityHelper.ShowErrorAlert(AppResource.CameraFailureHeader, AppResource.CameraFailureMsg, AppResource.OKTitle);
                    return null;
                }

                MediaFile profileImage = null;
                if (mode == PickPhotoMode.Camera)
                {
                    bool cameraPermission = await PermissionsUtil.CheckPermissionAsync(Permission.Camera);
                    if (cameraPermission)
                    {
                        profileImage = await Plugin.Media.CrossMedia.Current.TakePhotoAsync(new StoreCameraMediaOptions
                        {
                            CompressionQuality = 90,
                            PhotoSize = PhotoSize.Small
                        });
                        return profileImage;
                    }
                }
                else if (mode == PickPhotoMode.Gallery)
                {
                    bool storagePermission = await PermissionsUtil.CheckPermissionAsync(Permission.Storage);
                    if (storagePermission)
                    {
                        profileImage = await Plugin.Media.CrossMedia.Current.PickPhotoAsync(new PickMediaOptions
                        {
                            CompressionQuality = 90,
                            PhotoSize = PhotoSize.Small
                        });

                        return profileImage;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.HandleException("Error on Profile Pictrue update ", ex);
            }

            return null;
        }
    }
}
