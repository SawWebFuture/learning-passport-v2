// ***********************************************************************
// <copyright file="ClientUserManager.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Manager.ClientManager
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Threading.Tasks;
    using MEC_Mobile.Helpers;
    using MEC_Mobile.Model;
    using static MEC_Mobile.Helpers.EnumHelper;

    /// <summary>
    /// User profile implementation
    /// </summary>
    internal class ClientUserManager : IClientUserManager
    {
        /// <summary>
        /// Lazy instance
        /// </summary>
        private static readonly Lazy<ClientUserManager> CUserManager = new Lazy<ClientUserManager>(() => new ClientUserManager());

        /// <summary>
        /// The login object
        /// </summary>
        private IClientLoginManager loginObject;

        /// <summary>
        /// Prevents a default instance of the <see cref="ClientUserManager"/> class from being created.
        /// </summary>
        private ClientUserManager()
        {
        }

        /// <summary>
        /// Gets the Instance
        /// </summary>
        public static ClientUserManager Instance => CUserManager.Value;

        /// <summary>
        /// The SetLoginObjectType
        /// </summary>
        /// <param name="loginObject">The loginObject<see cref="IClientLoginManager"/></param>
        public void SetLoginObjectType(IClientLoginManager loginObject)
        {
            this.loginObject = loginObject;
        }

        /// <summary>
        /// The GetUserProfileDetails
        /// </summary>
        /// <returns>The <see cref="Task{Tuple{List{UserProfileItem},Status}}"/></returns>
        public async Task<Tuple<List<UserProfileItem>, Status>> GetUserProfileDetailsFromService(Action<Status> callback)
        {
            bool isTokenRefreshed = false;
            int retryCount = 0;
            Status statusCode = Status.Failure;
            List<UserProfileItem> currentUserServer = null;
            do
            {
                try
                {
                    currentUserServer = await ServiceAbstractionLayer.Instance().GetDefaultService().GetUserProfileDetailsFromAPI();
                    if (currentUserServer != null)
                    {
                        // Save the UserProfile in Database
                        this.SaveAndUpdateUserProfileDetailsInDB(currentUserServer);
                    }

                    statusCode = Status.Success;
                    isTokenRefreshed = true;
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    statusCode = await ErrorHelper.HandleServiceError(this.loginObject, ex, retryCount);
                    retryCount++;

                    if (statusCode == Status.Failure)
                    {
                        isTokenRefreshed = true;
                        throw;
                    }

                    if (statusCode == Status.RefreshTokenFailure)
                    {
                        isTokenRefreshed = true;
                        callback?.Invoke(Status.RefreshTokenFailure);
                    }
                }
                catch (Exception ex)
                {
                    ErrorManager.ExceptionHandler.HandleException("Error in ClientUserManager.GetUserProfileDetails", ex);
                }
            } while (!isTokenRefreshed);
            return new Tuple<List<UserProfileItem>, Status>(currentUserServer, statusCode);
        }

        /// <summary>
        /// Gets the local user details.
        /// </summary>
        /// <returns>The <see cref="List{UserProfileItem}"/></returns>
        public List<UserProfileItem> GetUserProfileDetailsFromDB()
        {
            List<UserProfileItem> currentUserDB = null;
            try
            {
                currentUserDB = DBAbstractionLayer.Instance().GetDefaultDB().GetUserProfileDetailsFromDB();
            }
            catch (ErrorManager.DBManagerError ex)
            {
                Debug.WriteLine("Exception: {0}", ex.Message);
            }

            return currentUserDB;
        }

        /// <summary>
        /// Submits the user details.
        /// </summary>
        /// <param name="profileElem">The profileElem<see cref="List{ProfileElement}"/></param>
        /// <returns>The <see cref="Task{Status}"/></returns>
        public async Task<Status> UpdateUserProfileDetailsAPI(List<UserProfileItem> profileElem)
        {
            Status userDetailsStatus;

            try
            {
                userDetailsStatus = await ServiceAbstractionLayer.Instance().GetDefaultService().UpdateUserDetailsAPI(profileElem);
                if (userDetailsStatus == Status.Success)
                {
                    // Save the updated values in DB
                    this.SaveAndUpdateUserProfileDetailsInDB(profileElem);
                    return Status.Success;
                }
                else if (userDetailsStatus == Status.InputValidation_Failure)
                {
                    return Status.InputValidation_Failure;
                }
            }
            catch (ErrorManager.ServiceManagerError ex)
            {
                Tuple<ErrorHelper.EnumRestApi, ErrorHelper.StatusCodes> errorInfo = ex.GetErrorInfo();
                if (errorInfo.Item2 == ErrorHelper.StatusCodes.No_Internet_Connectivity)
                {
                    return Status.InternetConnection_Failure;
                }
                else
                {
                    return Status.Failure;
                }
            }
            catch (Exception ex)
            {
                ErrorManager.ExceptionHandler.HandleException("Error in ClientUserManager.UpdateUserDetails", ex);
            }

            return Status.Failure;
        }

        /// <summary>
        /// The SetUserDetails
        /// </summary>
        /// <param name="userProfileItems">The userProfileItems<see cref="List{UserProfileItem}"/></param>
        public void SaveAndUpdateUserProfileDetailsInDB(List<UserProfileItem> userProfileItems)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().InsertOrUpdateUserProfileDetailsInDB(userProfileItems);
            }
            catch (ErrorManager.DBManagerError ex)
            {
                ErrorManager.ExceptionHandler.HandleException("Error in ClientUserManager.SaveUserProfileDetails", ex);
            }
        }

        /// <summary>
        /// The UpdateProfilePicture
        /// </summary>
        /// <param name="profilePicData">The profilePicData<see cref="ProfilePicture"/></param>
        /// <returns>The <see cref="Task{string}"/></returns>
        public async Task<string> UpdateProfilePictureAPI(ProfilePicture profilePicData)
        {
            string profilePicUrl = string.Empty;
            await Task.Run(async () =>
            {
                try
                {
                    profilePicUrl = await ServiceAbstractionLayer.Instance().GetDefaultService().UpdateProfilePictureAPI(profilePicData);

                    if (!string.IsNullOrEmpty(profilePicUrl))
                    {
                        List<UserProfileItem> userDetailsFromDB = this.GetUserProfileDetailsFromDB();
                        UserProfileItem profileField = userDetailsFromDB.FirstOrDefault(x => x.MappingId == (int)ProfileFields.ProfilePicUrl);
                        if (profileField != null)
                        {
                            profileField.Value = profilePicUrl;
                        }

                        this.SaveAndUpdateUserProfileDetailsInDB(userDetailsFromDB);
                    }
                }
                catch (ErrorManager.ServiceManagerError ex)
                {
                    ErrorManager.ExceptionHandler.HandleException("Error in ClientUserManager.UpdateProfilePicture", ex);
                    throw;
                    // TODO: we may need to send message to UI layer to show the user.
                }
                catch (Exception ex)
                {
                    ErrorManager.ExceptionHandler.HandleException("Error in ClientUserManager.UpdateProfilePicture", ex);
                    throw;
                    // TODO: we may need to send message to UI layer to show the user.
                }
            });

            return profilePicUrl;
        }

        /// <summary>
        /// The DeleteUserProfileDetails
        /// </summary>
        /// <param name="deleteUserDetails">The deleteUserDetails<see cref="List{UserProfileItem}"/></param>
        public void DeleteUserProfileDetails(List<UserProfileItem> deleteUserDetails)
        {
            try
            {
                DBAbstractionLayer.Instance().GetDefaultDB().DeleteUserProfileDetailsFromDB(deleteUserDetails);
            }
            catch (ErrorManager.DBManagerError)
            {
                throw;
            }
        }
    }
}
