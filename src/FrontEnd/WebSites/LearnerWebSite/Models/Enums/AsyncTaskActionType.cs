// ***********************************************************************
// <copyright file="AsyncTaskActionType.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.Models
{
    /// <summary>
    /// Enumeration Async Task Action Type.
    /// </summary>
    public enum AsyncTaskActionType
    {
        /// <summary>
        /// Action type for deleting user.
        /// </summary>
        DeleteUsers = 0,

        /// <summary>
        /// Action type for adding users.
        /// </summary>
        AddUsers = 1,

        /// <summary>
        /// Action type for adding courses to the group.
        /// </summary>
        AddCoursesToGroup = 2,

        /// <summary>
        /// Action type for adding Learning Paths to the group.
        /// </summary>
        UpdateLearningPathsInGroup = 3,

        /// <summary>
        /// Action type for notification.
        /// </summary>
        Notification = 4,

        /// <summary>
        /// Action type for completing User progress.
        /// </summary>
        UserProgressCompletion = 5,

        /// <summary>
        /// Action type for smart group user addition.
        /// </summary>
        SmartGroupUserAddition = 6,

        /// <summary>
        /// Action type for smart group user deletion.
        /// </summary>
        SmartGroupUserDeletion = 7,

        /// <summary>
        /// Action type for course addition in Learning Path.
        /// </summary>
        LearningPathCourseAddition = 8,

        /// <summary>
        /// Action type for removal of courses from learning path.
        /// </summary>
        LearningPathCourseRemoval = 9,

        /// <summary>
        /// Action type for deletion of course.
        /// </summary>
        DeleteCourse = 10,

        /// <summary>
        /// Action type for removal of users from group.
        /// </summary>
        RemoveUsersFromGroup = 11,

        /// <summary>
        /// Action type for removal of courses from group.
        /// </summary>
        RemoveCoursesFromGroup = 12,

        /// <summary>
        /// Action type for a Course creation, update and delete.
        /// </summary>
        CourseUpdate = 13,

        /// <summary>
        /// Action type for a Course certificate generation.
        /// </summary>
        CourseCertificateGeneration = 14,

        /// <summary>
        /// Action type for a Learning path certificate generation.
        /// </summary>
        LearningPathCertificateGeneration = 15,

        /// <summary>
        /// Action type for a user's course/ learning path progress deletion.
        /// </summary>
        UserContentProgressDeletion = 16,

        /// <summary>
        /// Action type for a Learning path completion.
        /// </summary>
        LearningPathCompletion = 17,

        /// <summary>
        /// Action type for updating course completion of all learner after course publish.
        /// </summary>
        CourseCompletionUpdate = 18,

        /// <summary>
        /// Action type for reseting all learner certificates.
        /// </summary>
        LearnerCertificateReset = 19,

        /// <summary>
        /// Action type for copying courses for restrict courses in group.
        /// </summary>
        RestrictedCourseGroupCopy = 20,

        /// <summary>
        /// Action type for adding users to courses of learning path.
        /// </summary>
        LearningPathCourseUserAddition = 21,

        /// <summary>
        /// Action type for updating a user's smart group membership based on profile field update.
        /// </summary>
        LearnerSmartGroupMembershipUpdate = 22,

        /// <summary>
        /// Action type for generating course notification.
        /// </summary>
        CourseNotificationGeneration = 23,

        /// <summary>
        /// Action type to add and update users.
        /// </summary>
        UpsertUsers = 24,

        /// <summary>
        /// Action type for assigning course to users.
        /// </summary>
        AssignCourseToUsers = 25,

        /// <summary>
        /// Action type for adding users to a group.
        /// </summary>
        AddUsersToAGroup = 26,

        /// <summary>
        /// Action type for update category organization.
        /// </summary>
        UpdateCategoryOrganization = 27,

        /// <summary>
        /// Action type for smart group user updation.
        /// </summary>
        SmartGroupUserUpdation = 28,

        /// <summary>
        /// Action tpe for vectorizing lesson add/update
        /// </summary>
        LessonVectorizeUsingOpenAI = 29,

        /// <summary>
        /// Action type for Summary Generation.
        /// </summary>
        SummaryGeneration = 30,

        /// <summary>
        /// Action type for Indexing Doc type files.
        /// </summary>
        IndexDocFiles = 31,

        /// <summary>
        /// Action type for Indexing Media type files.
        /// </summary>
        IndexMediaFile = 32,

        /// <summary>
        /// Action type for migrating user contacts.
        /// </summary>
        MigrateUserContact = 33
    }
}
