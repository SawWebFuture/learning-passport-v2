//-------------------------------------------------------------------------------------
// <copyright file="User.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Globalization;

    /// <summary>
    /// User entity class
    /// </summary>
    public class User
    {
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets user token
        /// </summary>
        /// <value>The user token.</value>
        public string UserToken { get; set; }

        /// <summary>
        /// Gets or sets the User FirstName
        /// </summary>
        /// <value>The first name.</value>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the last name.
        /// </summary>
        /// <value>The last name.</value>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets learner email address
        /// </summary>
        /// <value>The email.</value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets learner email address
        /// </summary>
        /// <value>The profile image.</value>
        public string ProfileImage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is active.
        /// </summary>
        /// <value><c>true</c> if this instance is active; otherwise, <c>false</c>.</value>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the id provider.
        /// </summary>
        /// <value>The id provider.</value>
        public string IdProviderWhr { get; set; }

        /// <summary>
        /// Gets or sets the Object ID.
        /// </summary>
        /// <value>The Object ID.</value>
        public string ObjectID { get; set; }

        /// <summary>
        /// Gets the display name.
        /// </summary>
        /// <value>The display name.</value>
        public virtual string DisplayName
        {
            get
            {
                return this.ToString();
            }
        }

        /// <summary>
        /// Gets or sets the class or department.
        /// </summary>
        /// <value>The class or department.</value>
        public string ClassOrDepartment { get; set; }

        /// <summary>
        /// Gets or sets the access token.
        /// </summary>
        /// <value>The access token.</value>
        public string AccessToken { get; set; }

        /// <summary>
        /// Gets or sets the tenant identifier.
        /// </summary>
        /// <value>
        /// The tenant identifier.
        /// </value>
        public string TenantId { get; set; }

        /// <summary>
        /// Format the user data as a displayable string
        /// </summary>
        /// <returns>string representing the User</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "{0}, {1}", this.LastName, this.FirstName);
        }
    }
}
