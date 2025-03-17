// ***********************************************************************
// <copyright file="RedeemingUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// An entity type for binding AccessCodeRedemption page inputs
    /// </summary>
    public class RedeemingUser
    {
        /// <summary>
        /// Gets or sets the first name.
        /// </summary>
        /// <value>The first name.</value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>The last name.</value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the email address.
        /// </summary>
        /// <value>The email address.</value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the Referral Code.
        /// </summary>
        /// <value>The referral code.</value>
        public string ReferralCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is EULA accepted.
        /// </summary>
        /// <value><c>true</c> if this instance is EULA accepted; otherwise, <c>false</c>.</value>
        public bool IsEulaAccepted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is faculty.
        /// </summary>
        /// <value><c>true</c> if this instance is faculty; otherwise, <c>false</c>.</value>
        public bool IsFaculty { get; set; }

        /// <summary>
        /// Gets or sets the phone.
        /// </summary>
        /// <value>The phone.</value>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the name of the state.
        /// </summary>
        /// <value>The name of the state.</value>
        public string StateName { get; set; }

        /// <summary>
        /// Gets or sets the name of the city.
        /// </summary>
        /// <value>The name of the city.</value>
        public string CityName { get; set; }
    }
}