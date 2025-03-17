//-------------------------------------------------------------------------------------
// <copyright file="User.cs" company="Microsoft Corporation">           
//     (c) © 2018 Microsoft. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------
namespace UnitTestMockData.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// User model
    /// </summary>
    public class User
    {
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
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets Location
        /// </summary>
        /// <value>The Location.</value>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets Education
        /// </summary>
        /// <value>The Education.</value>
        public List<string> Education { get; set; }

        /// <summary>
        /// Gets or sets Skills
        /// </summary>
        /// <value>The Skills.</value>
        public List<string> Skills { get; set; }
    }
}
