// ***********************************************************************
// <copyright file="PermissionsUtil.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Threading;
    using System.Threading.Tasks;
    using MEC_Mobile.LocResources;
    using Plugin.Permissions;
    using Plugin.Permissions.Abstractions;

    /// <summary>
    /// Defines the <see cref="PermissionsUtil" />
    /// </summary>
    public class PermissionsUtil
    {
        // Instantiate a Singleton of the Semaphore with an initial count of 1.
        private static SemaphoreSlim semaphoreSlim = new SemaphoreSlim(1);

        /// <summary>
        /// The CheckPermissionAsync
        /// </summary>
        /// <param name="permission">The permission<see cref="Permission"/></param>
        /// <returns>The <see cref="Task{bool}"/></returns>
        public static async Task<bool> CheckPermissionAsync(Permission permission)
        {
            // Asynchronously wait to enter the Semaphore. If no-one has been granted access to the Semaphore, code execution will proceed, 
            // otherwise this thread waits here until the semaphore is released 
            await semaphoreSlim.WaitAsync();
            bool result = false;
            try
            {
                PermissionStatus status = await CrossPermissions.Current.CheckPermissionStatusAsync(permission);
                if (status == PermissionStatus.Granted)
                {
                    return true;
                }
                else
                {
                    bool shouldShowRationale = await CrossPermissions.Current.ShouldShowRequestPermissionRationaleAsync(permission);
                    if (shouldShowRationale)
                    {
                        bool openSettings = await App.Current.MainPage.DisplayAlert(AppResource.PermissionAlertText, AppResource.OpenSettingsAlertMessage, AppResource.OpenSettingsText, AppResource.Cancel);

                        if (openSettings)
                        {
                            CrossPermissions.Current.OpenAppSettings();
                        }
                    }
                    else
                    {
                        Dictionary<Permission, PermissionStatus> results = await CrossPermissions.Current.RequestPermissionsAsync(new[] { permission });
                        status = results[permission];
                    }

                }
                result = status == PermissionStatus.Granted;
            }
            catch (System.Exception ex)
            {
                Manager.ErrorManager.ExceptionHandler.HandleException("Error in PermissionsUtil.CheckPermissionAsync: ", ex);
            }
            finally
            {
                // When the task is ready, release the semaphore. It is vital to ALWAYS release the semaphore when we are ready, or else we will end up with a Semaphore that is forever locked.
                // This is why it is important to do the Release within a try...finally clause; program execution may crash or take a different path, this way you are guaranteed execution
                semaphoreSlim.Release();
            }
            return result;
        }
    }
}
