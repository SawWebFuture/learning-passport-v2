// ***********************************************************************
// <copyright file="ServiceUserManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// User profile service layer implementation
    /// </summary>
    internal class ServiceUserManager : IServiceUserManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ServiceUserManager> SUserManager = new Lazy<ServiceUserManager>(() => new ServiceUserManager());

        /// <summary>
        /// The irest property
        /// </summary>
        private IRestService irest;

        /// <summary>
        /// Prevents a default instance of the <see cref="ServiceUserManager"/> class from being created.
        /// </summary>
        private ServiceUserManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ServiceUserManager Instance => SUserManager.Value;

        /// <summary>
        /// The GetUserProfileDetailsFromAPI
        /// </summary>
        /// <returns>The <see cref="Task{List{UserProfileItem}}"/></returns>
        public async Task<List<UserProfileItem>> GetUserProfileDetailsFromAPI()
        {
            List<UserProfileItem> userProfileFieldsList = null;
            try
            {
                this.irest = IRestService.Instance;
                userProfileFieldsList = await this.irest.GetUserProfileDetailsAPI();
            }
            catch (ErrorManager.ServiceManagerError)
            {
                // Need to throw exception to handle error scenario.
                throw;
            }
            return userProfileFieldsList;
        }

        /// <summary>
        /// Updates the user details.
        /// </summary>
        /// <param name="userProfile">The user profile.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> UpdateUserDetailsAPI(List<UserProfileItem> userProfile)
        {
            Status updateUserProfileStatus;
            try
            {
                this.irest = IRestService.Instance;
                updateUserProfileStatus = await this.irest.UpdateUserProfileDataAPI(userProfile);
            }
            catch (ErrorManager.ServiceManagerError)
            {
                throw;
            }

            /**
             * Returns user details
             */
            return updateUserProfileStatus;
        }

        /// <summary>
        /// Updates the profile pic.
        /// </summary>
        /// <param name="profilePicData"></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData)
        {
            try
            {
                this.irest = IRestService.Instance;
                return await this.irest.UpdateProfilePictureAPI(profilePicData);
            }
            catch (ErrorManager.ServiceManagerError)
            {
                throw;
            }
        }
    }
}
