// ***********************************************************************
// <copyright file="UsersProgress.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;
    using Microsoft.Learning.Mlx.Models;

    /// <summary>
    /// Model class for representing progress details of users
    /// </summary>
    public class UsersProgress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UsersProgress"/> class.
        /// </summary>
        /// <param name="metadata">Object containing metadata unique to sync</param>
        /// <param name="usersLessonProgress">List of tuples containing Lesson completion progress for all users</param>
        /// <param name="usersKCQuestionsProgress">List of tuples containing question answers for all users and quizzes</param>
        /// <param name="usersKCAttempts">List of tuples containing number of user attempts for all users and quizzes</param>
        public UsersProgress(UsersProgressMetadata metadata, List<(int, int, bool)> usersLessonProgress, List<(int, int, int, string, FillBlankQuestionUserAnswers)> usersKCQuestionsProgress, List<(int, int, int)> usersKCAttempts)
        {
            this.Metadata = metadata;
            this.UsersLessonProgress = usersLessonProgress;
            this.UsersKCQuestionsProgress = usersKCQuestionsProgress;
            this.UsersKCAttempts = usersKCAttempts;
        }

        /// <summary>
        /// Gets object representing metadata that is unique while syncing
        /// </summary>
        public UsersProgressMetadata Metadata { get; }

        /// <summary>
        /// Gets or sets list of tuples containing Lesson completion progress for all users
        /// Tuple here is a collection of user id, lesson id and lesson completion status
        /// </summary>
        public List<(int, int, bool)> UsersLessonProgress { get; set; }

        /// <summary>
        /// Gets or sets list of tuples containing question answers for all users and quizzes
        /// Tuple here is a collection of user id, quiz id, question id and users answer
        /// </summary>
        public List<(int, int, int, string, FillBlankQuestionUserAnswers)> UsersKCQuestionsProgress { get; set; }

        /// <summary>
        /// Gets or sets list of tuples containing number of user attempts for all users and quizzes
        /// Tuple here is a collection of user id, quiz id, and number of user attempts
        /// </summary>
        public List<(int, int, int)> UsersKCAttempts { get; set; }
    }
}