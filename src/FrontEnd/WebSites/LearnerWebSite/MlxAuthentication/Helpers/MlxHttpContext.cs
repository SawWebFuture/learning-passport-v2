// ***********************************************************************
// <copyright file="MlxHttpContext.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
namespace Microsoft.Learning.Mlx.Auth.Helpers
{
    using System.Collections.Generic;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Class MLX Http Context.
    /// </summary>
    public static class MlxHttpContext
    {
        /// <summary>
        /// The context current user key
        /// </summary>
        private const string ContextCurrentUserKey = "ContextCurrentUser";

        /// <summary>
        /// The context current user role key
        /// </summary>
        private const string ContextCurrentUserRoleKey = "ContextUserRole";

        /// <summary>
        /// The context current user role key
        /// </summary>
        private const string ContextCurrentUserRolesKey = "ContextUserRoles";

        /// <summary>
        /// Sets the user.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mlxUser">The MLX user.</param>
        public static void SetCurrentUser(this HttpContext context, MlxUser mlxUser)
        {
            context.Items[ContextCurrentUserKey] = mlxUser;
        }

        /// <summary>
        /// Users the exist.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>MLX User.</returns>
        public static MlxUser GetCurrentUser(this HttpContext context)
        {
            if (!(context.Items[ContextCurrentUserKey] is MlxUser user))
            {
                user = new MlxUser
                {
                    RoleBitmask = Roles.GetBitmaskForRoles(Roles.AnonymousAuthenticatedUser)
                };
            }

            return user;
        }

        /// <summary>
        /// Sets the current user role.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="role">The role.</param>
        public static void SetCurrentUserRole(this HttpContext context, string role)
        {
            context.Items[ContextCurrentUserRoleKey] = role;
        }

        /// <summary>
        /// Sets all the allowed roles for the current user.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="roles">The roles.</param>
        public static void SetCurrentUserRoles(this HttpContext context, HashSet<string> roles)
        {
            context.Items[ContextCurrentUserRolesKey] = roles;
        }

        /// <summary>
        /// Gets the current user role.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>System String.</returns>
        public static string GetCurrentUserRole(this HttpContext context)
        {
            return context.Items[ContextCurrentUserRoleKey] as string;
        }

        /// <summary>
        /// Gets all the allowed roles for the current user.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns>The list of Roles.</returns>
        public static HashSet<string> GetCurrentUserRoles(this HttpContext context)
        {
            return context.Items[ContextCurrentUserRolesKey] as HashSet<string> ?? new HashSet<string>();
        }

        /// <summary>
        /// Users the exists.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <returns><c>true</c> if , <c>false</c> otherwise.</returns>
        public static bool UserExists(this HttpContext context)
        {
            return context.Items.ContainsKey(ContextCurrentUserKey);
        }
    }
}