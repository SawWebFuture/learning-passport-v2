//-------------------------------------------------------------------------------------
// <copyright file="Course.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------
namespace UnitTestMockData.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Course class
    /// </summary>
    public class Course
    {
        /// <summary>
        /// Gets or sets the name of the course.
        /// </summary>
        /// <value>
        /// The name of the course.
        /// </value>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets the certificate enabled.
        /// </summary>
        /// <value>
        /// The certificate enabled.
        /// </value>
        public string CertificateEnabled { get; set; }

        /// <summary>
        /// Gets or sets the learner enrollment.
        /// </summary>
        /// <value>
        /// The learner enrollment.
        /// </value>
        public string LearnerEnrollment { get; set; }

        /// <summary>
        /// Gets or sets the lessons.
        /// </summary>
        /// <value>
        /// The lessons.
        /// </value>
        public List<Lesson> Lessons { get; set; }

        /// <summary>
        /// Gets or sets the quizzes.
        /// </summary>
        /// <value>
        /// The quizzes.
        /// </value>
        public List<Quiz> Quizzes { get; set; }

        /// <summary>
        /// Gets or sets the exam.
        /// </summary>
        /// <value>
        /// The Exam.
        /// </value>
        public List<Exam> Exam { get; set; }
    }
}
