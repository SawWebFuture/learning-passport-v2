// ***********************************************************************
// <copyright file="IClientUserManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// User profile interface
    /// </summary>
    public interface IClientUserManager
    {
        /// <summary>
        /// Sets the type of the login object.
        /// </summary>
        /// <param name="loginObject">The login object.</param>
        void SetLoginObjectType(IClientLoginManager loginObject);

        /// <summary>
        /// The GetUserProfileDetailsFromService
        /// </summary>
        /// <returns>The <see cref="Task{Tuple{List{UserProfileItem}, Status}}"/></returns>
        Task<Tuple<List<UserProfileItem>, Status>> GetUserProfileDetailsFromService(Action<Status> callback = null);

        /// <summary>
        /// Gets the local user details.
        /// </summary>
        /// <returns>Returns the local user details</returns>
        List<UserProfileItem> GetUserProfileDetailsFromDB();

        /// <summary>
        /// The UpdateUserInfoFromService
        /// </summary>
        /// <param name="profileElem">The profile elem.</param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        Task<Status> UpdateUserProfileDetailsAPI(List<UserProfileItem> profileElem);

        /// <summary>
        /// The SaveAndUpdateUserProfileDetailsInDB
        /// </summary>
        /// <param name="userProfileItems">The userProfileItems<see cref="List{UserProfileItem}"/></param>
        void SaveAndUpdateUserProfileDetailsInDB(List<UserProfileItem> userProfileItems);

        /// <summary>
        /// Updates the profile picture.
        /// </summary>
        /// <param name="profilePicData">The profile pic data.</param>
        /// <returns></returns>
        Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData);

        /// <summary>
        /// The DeleteUserProfileDetails
        /// </summary>
        /// <param name="deleteUserData">The deleteUserData<see cref="List{UserProfileItem}"/></param>
        void DeleteUserProfileDetails(List<UserProfileItem> deleteUserData);
    }
}
