// ***********************************************************************
// <copyright file="IServiceUserManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ServiceManager
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// User profile service layer interface
    /// </summary>
    public interface IServiceUserManager
    {
        /// <summary>
        /// Gets the user profile details.
        /// </summary>
        /// <returns>returns the User profile item list</returns>
        Task<List<UserProfileItem>> GetUserProfileDetailsFromAPI();

        /// <summary>
        /// Updates the user details.
        /// </summary>
        /// <param name="userProfile">The user profile.</param>
        /// <returns>returns the status</returns>
        Task<Status> UpdateUserDetailsAPI(List<UserProfileItem> userProfile);

        /// <summary>
        /// Updates the profile pic.
        /// </summary>
        /// <param name="profilePicData">The profilePicData<see cref="ProfilePicture"/></param>
        /// <returns>returns the status as success or failure</returns>
        Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData);
    }
}
