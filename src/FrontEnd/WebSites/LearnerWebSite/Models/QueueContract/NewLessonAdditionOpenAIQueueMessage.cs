//-------------------------------------------------------------------------------------
// <copyright file="NewLessonAdditionOpenAIQueueMessage.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.SAL.Models
{
    /// <summary>
    /// Lesson queue message model for open AI queue trigger function
    /// </summary>
    public class NewLessonAdditionOpenAIQueueMessage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NewLessonAdditionOpenAIQueueMessage"/> class.
        /// </summary>
        /// <param name="blobName">The blob name.</param>
        /// <param name="lessonId">The lesson ID.</param>
        /// <param name="courseId">The course ID.</param>
        public NewLessonAdditionOpenAIQueueMessage(string blobName, string lessonId, string courseId)
        {
            BlobName = blobName;
            LessonId = lessonId;
            CourseId = courseId;
        }

        /// <summary>
        /// Gets or sets the blob name.
        /// </summary>
        public string BlobName { get; set; }

        /// <summary>
        /// Gets or sets the lesson ID.
        /// </summary>
        public string LessonId { get; set; }

        /// <summary>
        /// Gets or sets the course ID.
        /// </summary>
        public string CourseId { get; set; }
    }
}
