//-------------------------------------------------------------------------------------
// <copyright file="CourseEntity.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace DatabaseHelper.Entities
{
    /// <summary>
    /// Course Entity class
    /// </summary>
    public class CourseEntity
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseEntity"/> class.
        /// </summary>
        public CourseEntity()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseEntity"/> class.
        /// </summary>
        /// <param name="courseName">Name of the course.</param>
        /// <param name="courseDescription">The course description.</param>
        /// <param name="offerId">The offer identifier.</param>
        /// <param name="iconUrl">The icon URL.</param>
        /// <param name="courseRegistrationFlow">The course registration flow.</param>
        public CourseEntity(string courseName, string courseDescription, int offerId, string iconUrl, Microsoft.Learning.Mlx.Models.CourseRegistrationFlow courseRegistrationFlow)
        {
            this.CourseName = courseName;
            this.CourseDescription = courseDescription;
            this.OfferId = offerId;
            this.IconUrl = iconUrl;
            this.CourseRegistrationFlow = courseRegistrationFlow;
        }

        /// <summary>
        /// Gets or sets Course Id
        /// </summary>
        public int CourseId { get; set; }

        /// <summary>
        /// Gets or sets Course Name
        /// </summary>
        public string CourseName { get; set; }

        /// <summary>
        /// Gets or sets Course Description
        /// </summary>
        public string CourseDescription { get; set; }

        /// <summary>
        /// Gets or sets offer Id
        /// </summary>
        public int OfferId { get; set; }

        /// <summary>
        /// Gets or sets Icon Url
        /// </summary>
        public string IconUrl { get; set; }

        /// <summary>
        /// Gets or sets Course Registration Flow
        /// </summary>
        public Microsoft.Learning.Mlx.Models.CourseRegistrationFlow CourseRegistrationFlow { get; set; }
    }
}
