//-------------------------------------------------------------------------------------
// <copyright file="MLXUser.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------
namespace Microsoft.Learning.Mlx.Models
{
    using Newtonsoft.Json;

    /// <summary>
    /// Represents a MLX User
    /// </summary>
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class MlxUser
    {
        /// <summary>
        /// Gets or sets Role bit mask.
        /// </summary>
        /// <value>
        /// The role bit mask.
        /// </value>
        public long RoleBitmask { get; set; }

        /// <summary>
        /// Gets or sets Sign in token.
        /// </summary>
        /// <value>
        /// The sign in token.
        /// </value>
        public string SignInToken { get; set; }

        /// <summary>
        /// Gets or sets Organization Id.
        /// </summary>
        /// <value>
        /// The organization Id.
        /// </value>
        public int OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets Sign in name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string SignInName { get; set; }

        /// <summary>
        /// Gets or sets First name.
        /// </summary>
        /// <value>
        /// The first name.
        /// </value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets Last name.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets Name of the college.
        /// </summary>
        /// <value>
        /// The last name.
        /// </value>
        public string College { get; set; }

        /// <summary>
        /// Gets or sets user's create date time
        /// </summary>
        public System.DateTime CreateDatetime { get; set; }

        /// <summary>
        /// Gets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name
        {
            get
            {
                return this.FirstName + " " + this.LastName;
            }
        }

        /// <summary>
        /// Gets or sets Id of the user.
        /// </summary>
        /// <value>
        /// The id.
        /// </value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets Email address
        /// </summary>
        /// <value>
        /// Email address from the database
        /// </value>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets Email address from token
        /// </summary>
        /// <value>
        /// Email address from the token
        /// </value>
        public string SignInEmailAddress { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether an user is active or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is active; otherwise, <c>false</c>.
        /// </value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets Organization channel.
        /// </summary>
        /// <value>
        /// The organization channel.
        /// </value>
        public string OrganizationChannel { get; set; }

        /// <summary>
        /// Gets or sets Points a user has earned in the system.
        /// </summary>
        /// <value>
        /// Non-negative integer value
        /// </value>
        public int Points { get; set; }

        /// <summary>
        /// Gets or sets Access token.
        /// </summary>
        /// <value>
        /// The access token.
        /// </value>
        public string AccessToken { get; set; }

        /// <summary>
        /// Gets or sets Phone number of the user.
        /// </summary>
        /// <value>
        /// The phone.
        /// </value>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the instance is referrer or not.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is referrer; otherwise, <c>false</c>.
        /// </value>
        public bool IsReferrer { get; set; }

        /// <summary>
        /// Gets or sets Name of the state.
        /// </summary>
        /// <value>
        /// The name of the state.
        /// </value>
        public string StateName { get; set; }

        /// <summary>
        /// Gets or sets Name of the city.
        /// </summary>
        /// <value>
        /// The name of the city.
        /// </value>
        public string CityName { get; set; }

        /// <summary>
        /// Gets or sets College identifier.
        /// </summary>
        /// <value>
        /// The college identifier.
        /// </value>
        public string CollegeId { get; set; }

        /// <summary>
        /// Gets or sets Profile pic URL.
        /// </summary>
        /// <value>
        /// The profile pic URL.
        /// </value>
        public string ProfilePicUrl { get; set; }

        /// <summary>
        /// Gets or sets Whether this instance is complete.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is complete; otherwise, <c>false</c>.
        /// </value>
        public bool? IsComplete { get; set; }

        /// <summary>
        /// Gets or sets if the password reset is required for the user.
        /// </summary>
        /// <value>
        ///   <c>true</c> if the user needs password reset; otherwise, <c>false</c>.
        /// </value>
        public bool? PasswordResetRequired { get; set; }
    }
}
