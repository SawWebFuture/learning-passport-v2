//-------------------------------------------------------------------------------------
// <copyright file="TestModel.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------
namespace UnitTestMockData.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Test model class
    /// </summary>
    public class TestModel
    {
        /// <summary>
        /// Gets or sets the categories.
        /// </summary>
        /// <value>
        /// The categories.
        /// </value>
        public List<Category> Categories { get; set; }

        /// <summary>
        /// Gets or sets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        public User User { get; set; }

        /// <summary>
        /// Gets or sets the search term.
        /// </summary>
        /// <value>
        /// The search term.
        /// </value>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets the search forum.
        /// </summary>
        /// <value>
        /// The search forum.
        /// </value>
        public string SearchForum { get; set; }

        /// <summary>
        /// Gets or sets the search course.
        /// </summary>
        /// <value>
        /// The search course.
        /// </value>
        public string SearchCourse { get; set; }

        /// <summary>
        /// Gets or sets Privacy terms
        /// </summary>
        /// <value>The Privacy Terms.</value>
        public string PrivacyTerms { get; set; }

        /// <summary>
        /// Gets or sets User Profile Fields 
        /// </summary>
        /// <value>The User Profile Fields.</value>
        public List<UserProfileField> UserProfileFields { get; set; }
    }
}
