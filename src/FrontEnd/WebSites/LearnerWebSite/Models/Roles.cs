// ***********************************************************************
// <copyright file="Roles.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Provides the list of roles available in the system
    /// as strings and through associative lookup
    /// </summary>
    public static class Roles
    {
        /// <summary>
        /// The anonymous authenticated user
        /// </summary>
        public const string AnonymousAuthenticatedUser = "AnonymousAuthenticatedUser";

        /// <summary>
        /// The learner.
        /// </summary>
        public const string Learner = "Learner";

        /// <summary>
        /// The course administrator.
        /// </summary>
        public const string Instructor = "Instructor";

        /// <summary>
        /// The learning path administrator.
        /// </summary>
        public const string LearningPathAdministrator = "LearningPathAdministrator";

        /// <summary>
        /// The group administrator.
        /// </summary>
        public const string GroupAdministrator = "GroupAdministrator";

        /// <summary>
        /// The category administrator.
        /// </summary>
        public const string Administrator = "Administrator";

        /// <summary>
        /// The super administrator.
        /// </summary>
        public const string SuperAdministrator = "SuperAdministrator";

        /// <summary>
        /// The least privilege role bit mask.
        /// </summary>
        public const long LeastPrivilegeRoleBitmask = 1;

        /// <summary>
        /// All roles
        /// </summary>
        public static readonly string[] AllRoles = { AnonymousAuthenticatedUser, Learner, Instructor, LearningPathAdministrator, GroupAdministrator, Administrator, SuperAdministrator };

        /// <summary>
        /// The assignable roles.
        /// </summary>
        public static readonly string[] AssignableRoles = { Learner, Instructor, LearningPathAdministrator, Administrator, GroupAdministrator };

        /// <summary>
        /// Gets the roles for the given bit mask.
        /// </summary>
        /// <param name="bitmask">The bit mask.</param>
        /// <returns>System String.</returns>
        public static IEnumerable<string> GetRolesForBitmask(long bitmask)
        {
            for (int i = 0; i < AllRoles.Length; i++)
            {
                if ((bitmask & (1 << i)) > 0)
                {
                    yield return AllRoles[i];
                }
            }
        }

        /// <summary>
        /// Gets the bit mask for roles.
        /// </summary>
        /// <param name="roles">The roles.</param>
        /// <returns>System Integer.</returns>
        /// <exception cref="System.ArgumentNullException">Throws exception is no role is available</exception>
        public static long GetBitmaskForRoles(params string[] roles)
        {
            if (roles == null)
            {
                throw new ArgumentNullException("roles");
            }

            uint bitmask = 0;
            foreach (var role in roles)
            {
                var currentIndex = Array.IndexOf(AllRoles, role);

                // -1 is returned in case of role not found, avoid shifting currentIndex in that case 
                if (currentIndex != -1)
                {
                    bitmask = bitmask | (uint)(1 << currentIndex);
                }
            }

            return bitmask;
        }

        /// <summary>
        /// Determines whether [is role in administration segment] [the specified role].
        /// </summary>
        /// <param name="role">The role.</param>
        /// <returns><c>true</c> if [is role in administration segment] [the specified role]; otherwise, <c>false</c>.</returns>
        public static bool IsRoleInAdministrationSegment(this string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                return false;
            }

            return role.IndexOf(Administrator, StringComparison.OrdinalIgnoreCase) >= 0 || role.Equals(Instructor, StringComparison.OrdinalIgnoreCase) || role.Equals(LearningPathAdministrator, StringComparison.OrdinalIgnoreCase);
        }
    }
}
