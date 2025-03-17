// ***********************************************************************
// <copyright file="UsersProgressMetadata.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Models
{
    using System.Collections.Generic;

    /// <summary>
    /// Model class containing metadata mappings 
    /// </summary>
    public class UsersProgressMetadata
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UsersProgressMetadata"/> class.
        /// </summary>
        /// <param name="userIdMapping">List of Tuple holding metadata for mapping user ids on target MCT instance.</param>
        /// <param name="lessonIdMapping">List of Tuple holding metadata for mapping lesson ids on target MCT instance.</param>
        /// <param name="kcIdMapping">List of Tuple holding metadata for mapping quiz ids on target MCT instance.</param>
        /// <param name="questionIdMapping">List of Tuple holding metadata for mapping question ids on target MCT instance.</param>
        public UsersProgressMetadata(List<(int, string)> userIdMapping, List<(int, string)> lessonIdMapping, List<(int, string)> kcIdMapping, List<(int, string)> questionIdMapping)
        {
            this.UserIdMapping = userIdMapping;
            this.LessonIdMapping = lessonIdMapping;
            this.KCIdMapping = kcIdMapping;
            this.QuestionIdMapping = questionIdMapping;
        }

        /// <summary>
        /// Gets list of Tuple holding metadata for mapping user ids on target MCT instance.
        /// Metadata here would be user email addresses
        /// </summary>
        public List<(int, string)> UserIdMapping { get; }

        /// <summary>
        /// Gets list of Tuple holding metadata for mapping lesson ids on target MCT instance.
        /// Metadata here would be lesson names, suffixed by their corresponding course names, to guarantee better uniqueness.
        /// </summary>
        public List<(int, string)> LessonIdMapping { get; }

        /// <summary>
        /// Gets list of Tuple holding metadata for mapping quiz ids on target MCT instance.
        /// Metadata here would be quiz names, suffixed by their corresponding course names, to guarantee better uniqueness.
        /// </summary>
        public List<(int, string)> KCIdMapping { get; }

        /// <summary>
        /// Gets list of Tuple holding metadata for mapping question ids on target MCT instance.
        /// Metadata here would be question content, prefixed by their corresponding course names and course item names, to guarantee better uniqueness.
        /// </summary>
        public List<(int, string)> QuestionIdMapping { get; }
    }
}