//-------------------------------------------------------------------------------------
// <copyright file="ReferralLeaderboardModel.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

[module: System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "*", Justification = "Suppression is OK here.")]

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Referral leader board model
    /// </summary>
    public class ReferralLeaderboardModel
    {
        /// <summary>
        /// Gets or sets the referrers.
        /// </summary>
        /// <value>
        /// The referrers.
        /// </value>
        public List<Referrer> Referrers { get; set; }
    }

    /// <summary>
    /// Referrer class
    /// </summary>
    public class Referrer
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the profile pic URL.
        /// </summary>
        /// <value>
        /// The profile pic URL.
        /// </value>
        public string ProfilePicUrl { get; set; }

        /// <summary>
        /// Gets or sets the college.
        /// </summary>
        /// <value>
        /// The college.
        /// </value>
        public string College { get; set; }

        /// <summary>
        /// Gets or sets the points.
        /// </summary>
        /// <value>
        /// The points.
        /// </value>
        public int Points { get; set; }

        /// <summary>
        /// Gets or sets the users referred.
        /// </summary>
        /// <value>
        /// The users referred.
        /// </value>
        public int UsersReferred { get; set; }

        /// <summary>
        /// Gets or sets the registrations.
        /// </summary>
        /// <value>
        /// The registrations.
        /// </value>
        public int Registrations { get; set; }

        /// <summary>
        /// Gets or sets the active registrations.
        /// </summary>
        /// <value>
        /// The active registrations.
        /// </value>
        public int ActiveRegistrations { get; set; }
    }
}