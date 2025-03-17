// **************************************************************************
// <copyright file="ManageUserService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// **************************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq;
    using System.Net;
    using System.Security.Claims;
    using System.Text;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Identity;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Auth.Models;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Service class that provides user management functionality for asp.net core Identity.
    /// </summary>
    public class ManageUserService : IManageUserService
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<ManageUserService> logger;

        /// <summary>
        /// Injected class of service scope factory.
        /// </summary>
        private readonly IServiceScopeFactory serviceScopeFactory;

        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="ManageUserService"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="serviceScopeFactory">Injected serviceScopeFactory instance. </param>
        /// <param name="dataAccessFactory">Injected DataAccessFactory instance.</param>
        public ManageUserService(ILogger<ManageUserService> logger, IServiceScopeFactory serviceScopeFactory, IDataAccessFactory dataAccessFactory)
        {
            this.logger = logger;
            this.serviceScopeFactory = serviceScopeFactory;
            this.dataAccessFactory = dataAccessFactory;
        }

        /// <summary>
        /// Validates if the user provided password is valid or not.
        /// </summary>
        /// <param name="username">Username to validate.</param>
        /// <param name="password">password to validate.</param>
        public async Task<bool> ValidateUserDetailsAsync(string username, string password)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            OfflineApplicationUser user = new OfflineApplicationUser
            {
                UserName = username
            };

            try
            {
                await ValidateUserNameAsync(userManager, user);
                await ValidateUserPasswordAsync(userManager, user, password);
            }
            catch (Exception exp)
            {
                logger.LogError(exp, null);
                return false;
            }

            return true;
        }

        /// <inheritdoc/>
        public async Task ValidateUserAsync(string username, string password)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            OfflineApplicationUser user = new OfflineApplicationUser
            {
                UserName = username
            };

            await ValidateUserNameAsync(userManager, user);
            await ValidateUserPasswordAsync(userManager, user, password);
        }

        /// <summary>
        /// Validates user name.
        /// </summary>
        /// <param name="username">User name to validate.</param>
        public async Task ValidateUserNameAsync(string username)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            OfflineApplicationUser user = new OfflineApplicationUser
            {
                UserName = username
            };

            await ValidateUserNameAsync(userManager, user);
        }

        /// <summary>
        /// Adds a user to .net core identity.
        /// </summary>
        /// <param name="username">Username for the user.</param>
        /// <param name="password">Password for the user.</param>
        /// <param name="firstName">User first name </param>
        /// <param name="lastName">User last name</param>
        /// <param name="passwordChangeRequired">If the user requires password reset on first login.</param>
        /// <returns>Adds a user in the offline identity store and returns the password.</returns>
        public async Task<string> AddUserAsync(string username, string password, string firstName, string lastName, bool passwordChangeRequired = false)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            var user = await userManager.FindByNameAsync(username);
            if (user != null)
            {
                throw new SangamException(ErrorResource.ErrorUserContactPreexists, ErrorResourceCode.ErrorUserContactPreexists, HttpStatusCode.BadRequest, Severity.Minor);
            }

            user = new OfflineApplicationUser { UserName = username, PasswordChangeRequired = passwordChangeRequired };

            if (string.IsNullOrWhiteSpace(password))
            {
                password = GeneratePassword();
            }

            IdentityResult result = await userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new SangamException(GetErrorMessage(result), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }

            dataAccessFactory.GetUserInstance().AddUpdateUser(user.UserName, firstName, lastName, user.Id, null, false, ObjectType.User);

            return password;
        }

        /// <summary>
        /// Updates the password details for a given user if user and password details are valid, else throws.
        /// </summary>
        /// <param name="username">Username for the user.</param>
        /// <param name="password">Password for the user.</param>
        public async Task UpdateUserPasswordAsync(string username, string password)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            var user = await userManager.FindByNameAsync(username);
            if (user == null)
            {
                throw new SangamException(ErrorResource.ErrorUserContactNotFound, ErrorResourceCode.ErrorUserContactNotFound, HttpStatusCode.BadRequest, Severity.Minor);
            }

            // remove any existing password for the user.
            await userManager.RemovePasswordAsync(user);

            var result = await userManager.AddPasswordAsync(user, password);

            if (!result.Succeeded)
            {
                throw new SangamException(GetErrorMessage(result), ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest, Severity.Minor);
            }
        }

        /// <summary>
        /// Resets the password for the user.
        /// </summary>
        /// <param name="user">Claims principal for the user.</param>
        /// <param name="oldPassword">Existing user password.</param>
        /// <param name="newPassword">New user password.</param>
        public async Task ResetUserPasswordAsync(ClaimsPrincipal user, string oldPassword, string newPassword)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            OfflineApplicationUser applicationUser = await userManager.GetUserAsync(user);
            applicationUser.PasswordChangeRequired = false;

            var result = await userManager.ChangePasswordAsync(applicationUser, oldPassword, newPassword);
            if (!result.Succeeded)
            {
                string errorMessage = string.Join("\n", result.Errors.Select(err => err.Description));
                throw new SangamException(errorMessage, ErrorResourceCode.ErrorInvalidParameterValue, HttpStatusCode.BadRequest);
            }
        }

        /// <summary>
        /// Deletes a user from .net core identity.
        /// </summary>
        /// <param name="username">Username for the user.</param>
        public async Task DeleteUserAsync(string username)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            try
            {
                var user = await userManager.FindByNameAsync(username);
                if (user == null)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.NotFound,
                        code: "UserDeletionFailed",
                        message: ErrorResource.ErrorUserContactNotFound);
                }

                IdentityResult result = await userManager.DeleteAsync(user);

                if (!result.Succeeded)
                {
                    throw new HttpException(httpStatus: HttpStatusCode.BadRequest, message: GetErrorMessage(result), code: ErrorResourceCode.ErrorInvalidParameterValue.ToString());
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, null);
                throw new HttpException(httpStatus: HttpStatusCode.BadRequest, code: "UserDeletionFailed", message: "User delete from Identity DB failed", innerException: ex);
            }
        }

        /// <inheritdoc/>
        public async Task<bool> CheckIfUserExistsAsync(string username)
        {
            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            var user = await userManager.FindByNameAsync(username);

            return user == null ? false : true;
        }

        /// <summary>
        /// Returns Errorstring based on Error code and Description
        /// </summary>
        /// <param name="errors">takes string value</param>
        /// <returns>returns error string</returns>
        internal string ErrorsToString(IEnumerable<IdentityError> errors)
        {
            var builder = new StringBuilder(32);
            foreach (var error in errors)
            {
                builder.AppendLine(error.Description);
            }

            return builder.ToString();
        }

        /// <summary>
        /// Generates a asp.net compatible password
        /// </summary>
        /// <returns>returns a password string.</returns>
        internal string GeneratePassword()
        {
            string[] characterSet = new[]
            {
                "ABCDEFGHJKLMNOPQRSTUVWXYZ",    // uppercase 
                "abcdefghijkmnopqrstuvwxyz",    // lowercase
                "0123456789",                   // digits
                "!@$?_-" // non-alphanumeric
            };

            Random rand = new Random(Environment.TickCount);
            List<char> chars = new List<char>();

            using IServiceScope scope = serviceScopeFactory.CreateScope();
            var userManager = scope.ServiceProvider.GetService<UserManager<OfflineApplicationUser>>();

            var passwordOptions = userManager.Options.Password;
            if (passwordOptions.RequireUppercase)
            {
                chars.Insert(rand.Next(0, chars.Count), characterSet[0][rand.Next(0, characterSet[0].Length)]);
            }

            if (passwordOptions.RequireLowercase)
            {
                chars.Insert(rand.Next(0, chars.Count), characterSet[1][rand.Next(0, characterSet[1].Length)]);
            }

            if (passwordOptions.RequireDigit)
            {
                chars.Insert(rand.Next(0, chars.Count), characterSet[2][rand.Next(0, characterSet[2].Length)]);
            }

            if (passwordOptions.RequireNonAlphanumeric)
            {
                chars.Insert(rand.Next(0, chars.Count), characterSet[3][rand.Next(0, characterSet[3].Length)]);
            }

            for (int i = chars.Count; i < passwordOptions.RequiredLength || chars.Distinct().Count() < passwordOptions.RequiredUniqueChars; i++)
            {
                string randomCharSet = characterSet[rand.Next(0, characterSet.Length)];
                chars.Insert(rand.Next(0, chars.Count), randomCharSet[rand.Next(0, randomCharSet.Length)]);
            }

            return new string(chars.ToArray());
        }

        /// <summary>
        /// Validates user name.
        /// </summary>
        private async Task ValidateUserNameAsync(UserManager<OfflineApplicationUser> userManager, OfflineApplicationUser user)
        {
            foreach (var userValidator in userManager.UserValidators)
            {
                var result = await userValidator.ValidateAsync(userManager, user);
                if (!result.Succeeded)
                {
                    throw new Exception("User name validation failed due to: " + ErrorsToString(result.Errors));
                }
            }
        }

        /// <summary>
        /// Validates user password.
        /// </summary>
        private async Task ValidateUserPasswordAsync(UserManager<OfflineApplicationUser> userManager, OfflineApplicationUser user, string password)
        {
            foreach (var pwdValidator in userManager.PasswordValidators)
            {
                var result = await pwdValidator.ValidateAsync(userManager, user, password);
                if (!result.Succeeded)
                {
                    throw new Exception("Password validation failed due to: " + ErrorsToString(result.Errors));
                }
            }
        }

        /// <summary>
        /// Gets the user identity error message.
        /// </summary>
        /// <param name="result">Identity result</param>
        /// <returns>Returns the error message.</returns>
        [ExcludeFromCodeCoverage]
        private string GetErrorMessage(IdentityResult result)
        {
            return string.Join("\n", result.Errors.Select(err => err.Description));
        }
    }
}
