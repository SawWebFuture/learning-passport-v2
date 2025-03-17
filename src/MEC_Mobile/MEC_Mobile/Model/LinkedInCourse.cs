// ***********************************************************************
// <copyright file="LinkedInCourse.cs" 
//    company="Microsoft Corporation">
//    (c) © 2013 Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************;

namespace MEC_Mobile.Model
{
    using System.Collections.ObjectModel;
    using Xamarin.Forms;

    /// <summary>
    /// Defines the <see cref="LinkedInCourse" />
    /// </summary>
    internal class LinkedInCourse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LinkedInCourse"/> class.
        /// </summary>
        public LinkedInCourse()
        {
        }

        /// <summary>
        /// Gets or sets the CourseTitle
        /// </summary>
        public string CourseTitle { get; set; }

        /// <summary>
        /// Gets or sets the CourseSubTitle
        /// </summary>
        public string CourseSubTitle { get; set; }

        /// <summary>
        /// Gets or sets the CourseColor
        /// </summary>
        public Color CourseColor { get; set; }

        /// <summary>
        /// Gets or sets the CourseUrl
        /// </summary>
        public string CourseUrl { get; set; }

        /// <summary>
        /// Gets or sets the CourseLogo
        /// </summary>
        public string CourseLogo { get; set; }

        /// <summary>
        /// The GetLinkedInCourses
        /// </summary>
        /// <returns>The <see cref="ObservableCollection{LinkedInCourse}"/></returns>
        public static ObservableCollection<LinkedInCourse> GetLinkedInCourses()
        {
            ObservableCollection<LinkedInCourse> linkedInCourses = new ObservableCollection<LinkedInCourse>
            {
                new LinkedInCourse {
                    CourseTitle = "TEAMWORK",
                    CourseSubTitle = "Working in teams",
                    CourseColor = Color.Blue,
                    CourseUrl = "https://www.linkedin.com/learning/teamwork-fundamentals/welcome?u=104",
                    CourseLogo = "teamwork.png"
                },
                new LinkedInCourse {
                    CourseTitle = "INTERPERSONAL SKILLS",
                    CourseSubTitle = "Customer service fundamentals",
                    CourseColor = Color.Pink,
                    CourseUrl = "https://www.linkedin.com/learning/customer-service-fundamentals?u=104",
                    CourseLogo = "interpersonalskills.png"
                },
                new LinkedInCourse {
                    CourseTitle = "LIFE SKILLS",
                    CourseSubTitle = "Achieving your goals",
                    CourseColor = Color.Orange,
                    CourseUrl = "https://www.linkedin.com/learning/achieving-your-goals?u=104",
                    CourseLogo = "lifeskills.png"
                },
                new LinkedInCourse {
                    CourseTitle = "COMPUTER SKILLS",
                    CourseSubTitle = "Getting started with excel",
                    CourseColor = Color.Green,
                    CourseUrl = "https://www.linkedin.com/learning/learn-excel-2016-the-basics?u=104",
                    CourseLogo = "excel.png"
                },
                new LinkedInCourse {
                    CourseTitle = "COMPUTER SKILLS",
                    CourseSubTitle = "Typing fundamentals",
                    CourseColor = Color.Blue,
                    CourseUrl = "https://www.linkedin.com/learning/typing-fundamentals?u=104",
                    CourseLogo = "typing.png"
                },
                new LinkedInCourse {
                    CourseTitle = "CAREER SKILLS",
                    CourseSubTitle = "Writing a resume",
                    CourseColor = Color.Blue,
                    CourseUrl = "https://www.linkedin.com/learning/creating-an-effective-resume-2011/formatting-fundamentals-for-your-resume?u=104",
                    CourseLogo = "resume.png"
                }
            };

            return linkedInCourses;
        }
    }
}
