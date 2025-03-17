// ***********************************************************************
// <copyright file="AppConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    /// <summary>
    /// Class AppConstants.
    /// </summary>
    public static class AppConstants
    {
        /// <summary>
        /// Gets or sets the single choice question type
        /// </summary>
        public const string SingleChoiceQuestionType = "Single choice";

        /// <summary>
        /// Gets or sets the multiple choice question type
        /// </summary>
        public const string MultipleChoiceQuestionType = "Multiple choice";

        /// <summary>
        /// Gets or sets the multiple choice question type
        /// </summary>
        public const string FillBlankQuestionType = "Fill blanks";

        /// <summary>
        /// Gets or sets the multiple choice question type
        /// </summary>
        public const string TrueFalseQuestionType = "True false";

        /// <summary>
        /// Gets or sets the First Name profile field
        /// </summary>
        public const string FirstNameProfileField = "First Name";

        /// <summary>
        /// Gets or sets the Last Name profile field
        /// </summary>
        public const string LastNameProfileField = "Last Name";

        /// <summary>
        /// Gets or sets the batchsize for fetching users in async operations
        /// </summary>
        public const int ContentDeassignmentBatchSize = 5000;

        /// <summary>
        /// Prefix of the Asset Id prefix.
        /// </summary>
        public const string AssetIDPrefix = "AssetID:";
    }
}