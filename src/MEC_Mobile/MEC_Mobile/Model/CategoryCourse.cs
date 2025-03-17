// ***********************************************************************
// <copyright file="CategoryCourse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using SQLite;
    using SQLiteNetExtensions.Attributes;

    /// <summary>
    /// Defines the <see cref="CategoryCourse" />
    /// </summary>
    public class CategoryCourse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CategoryCourse"/> class.
        /// </summary>
        public CategoryCourse()
        {
        }

        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the organization identifier.
        /// </summary>
        [Indexed(Name = "CategoryCourseKey", Order = 1, Unique = true), ForeignKey(typeof(Category))]
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the course identifier.
        /// </summary>
        [Indexed(Name = "CategoryCourseKey", Order = 1, Unique = true), ForeignKey(typeof(Course))]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the Course
        /// </summary>
        [ManyToOne]
        public Course Course { get; set; }

        /// <summary>
        /// Gets or sets the Category
        /// </summary>
        [ManyToOne]
        public Category Category { get; set; }

        /// <summary>
        /// Compares the specified object.
        /// </summary>
        /// <param name="obj">The object.</param>
        /// <returns></returns>
        public bool Compare(CategoryCourse obj)
        {
            if (this.Course.Compare(obj.Course))
            {
                return true;
            }
            return false;
        }
    }
}
