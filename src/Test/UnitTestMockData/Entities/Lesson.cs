//-------------------------------------------------------------------------------------
// <copyright file="Lesson.cs" company="Microsoft Corporation">           
//     (c) © 2013 Microsoft Corporation. All rights reserved.  
// </copyright>                                                                
//-------------------------------------------------------------------------------------

namespace UnitTestMockData.Entities
{
    using System.Collections.Generic;

    /// <summary>
    /// Lesson class
    /// </summary>
    public class Lesson
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        /// <value>
        /// The name.
        /// </value>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the lesson URL.
        /// </summary>
        /// <value>
        /// The lesson URL.
        /// </value>
        public string LessonUrl { get; set; }

        /// <summary>
        /// Gets or sets the duration of a video lesson
        /// </summary>
        /// <value>
        /// The video duration
        /// </value>
        public string VideoDuration { get; set; }

        /// <summary>
        /// Gets or sets the type of lesson
        /// </summary>
        /// <value>
        /// The type of lesson
        /// </value>
        public string LessonType { get; set; }

        /// <summary>
        /// Gets or sets the ForumCommentsL.
        /// </summary>
        /// <value>
        /// The ForumComments.
        /// </value>
        public List<ForumComments> ForumComments { get; set; }
    }
}
