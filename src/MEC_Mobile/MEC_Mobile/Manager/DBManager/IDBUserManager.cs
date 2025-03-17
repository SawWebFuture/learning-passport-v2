// ***********************************************************************
// <copyright file="IDBUserManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.DBManager
{
    using System.Collections.Generic;
    using MEC_Mobile.Model;

    /// <summary>
    /// Defines the <see cref="IDBUserManager" />
    /// </summary>
    public interface IDBUserManager
    {
        /// <summary>
        /// Gets the current user.
        /// </summary>
        /// <returns>returns the user profile</returns>
        List<UserProfileItem> GetUserProfileDetailsFromDB();

        /// <summary>
        /// Updates the user profile details.
        /// </summary>
        /// <param name="userModel">The userModel<see cref="List{UserProfileItem}"/></param>
        void InsertOrUpdateUserProfileDetailsInDB(List<UserProfileItem> userModel);

        /// <summary>
        /// The DeleteUserProfileDetails
        /// </summary>
        /// <param name="deleteUserData">The deleteUserData<see cref="List{UserProfileItem}"/></param>
        void DeleteUserProfileDetailsFromDB(List<UserProfileItem> deleteUserData);

        /// <summary>
        /// The CloseDatabaseConnection
        /// </summary>
        void CloseDatabaseConnection();

        /// <summary>
        /// The OpenDatabaseConnection
        /// </summary>
        void OpenDatabaseConnection();
    }
}
