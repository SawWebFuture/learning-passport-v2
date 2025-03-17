// ***********************************************************************
// <copyright file="JobCourse.cs" 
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
    /// Defines the <see cref="JobCourse" />
    /// </summary>
    public class JobCourse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="JobCourse"/> class.
        /// </summary>
        public JobCourse()
        {
        }

        /// <summary>
        /// Gets or sets the _id
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int _id { get; set; }

        /// <summary>
        /// Gets or sets the CourseId
        /// </summary>
        [Indexed(Name = "JobCourseKey", Order = 1, Unique = true), ForeignKey(typeof(Course))]
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets the JobId
        /// </summary>
        [Indexed(Name = "JobCourseKey", Order = 1, Unique = true), ForeignKey(typeof(Job))]
        public int JobId { get; set; }

        /// <summary>
        /// Gets or sets the course
        /// </summary>
        [ManyToOne(CascadeOperations = CascadeOperation.All)]
        public Course course { get; set; }

        /// <summary>
        /// Gets or sets the job
        /// </summary>
        [ManyToOne]
        public Job job { get; set; }
    }
}
