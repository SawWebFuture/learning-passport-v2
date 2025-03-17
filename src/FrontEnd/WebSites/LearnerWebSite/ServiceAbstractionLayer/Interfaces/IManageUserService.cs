// **************************************************************************
// <copyright file="IManageUserService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Interfaces
{
    using System.Security.Claims;
    using System.Threading.Tasks;

    /// <summary>
    /// Service Interface that provides functionality for user management for asp.net core Identity.
    /// </summary>
    public interface IManageUserService
    {
        /// <summary>
        /// Adds a user to .net core identity.
        /// </summary>
        /// <param name="username">Username for the user.</param>
        /// <param name="password">Password for the user.</param>
        /// <param name="firstName">First name of user</param>
        /// <param name="lastName">Last name of user</param>
        /// <param name="passwordChangeRequired">If password change is required on first user login.</param>
        /// <returns>Adds a user in the offline identity store.</returns>
        Task<string> AddUserAsync(string username, string password, string firstName, string lastName, bool passwordChangeRequired = false);

        /// <summary>
        /// Validates if the user provided password is valid or not.
        /// </summary>
        /// <param name="username">Username to validate.</param>
        /// <param name="password">password to validate.</param>
        Task<bool> ValidateUserDetailsAsync(string username, string password);

        /// <summary>
        /// Validates if the user name and password is valid.
        /// </summary>
        /// <param name="username">User name to validate.</param>
        /// <param name="password">password to validate.</param>
        Task ValidateUserAsync(string username, string password);

        /// <summary>
        /// Validates user name.
        /// </summary>
        /// <param name="username">User name to validate.</param>
        Task ValidateUserNameAsync(string username);

        /// <summary>
        /// Updates the password details for a given user if user and password details are valid, else throws.
        /// </summary>
        /// <param name="username">Username for the user.</param>
        /// <param name="password">Password for the user.</param>
        Task UpdateUserPasswordAsync(string username, string password);

        /// <summary>
        /// Resets the password for the user.
        /// </summary>
        /// <param name="user">Claims principal for the user.</param>
        /// <param name="oldPassword">Existing user password.</param>
        /// <param name="newPassword">New user password.</param>
        Task ResetUserPasswordAsync(ClaimsPrincipal user, string oldPassword, string newPassword);

        /// <summary>
        /// Deletes a user from .net core identity.
        /// </summary>
        /// <param name="username">Username for the user.</param>
        Task DeleteUserAsync(string username);

        /// <summary>
        /// Checks if user exists in .net core identity database
        /// </summary>
        /// <param name="username">Username of the user</param>
        /// <returns>True if user exists, False if user does not</returns>
        Task<bool> CheckIfUserExistsAsync(string username);
    }
}
