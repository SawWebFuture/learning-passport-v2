//-------------------------------------------------------------------------------------
// <copyright file="Category.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------
namespace UnitTestMockData.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Category class
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the courses.
        /// </summary>
        /// <value>
        /// The courses.
        /// </value>
        public List<Course> Courses { get; set; }
    }
}
