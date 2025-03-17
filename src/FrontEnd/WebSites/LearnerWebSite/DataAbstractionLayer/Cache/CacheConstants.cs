// ***********************************************************************
// <copyright file="CacheConstants.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Cache
{
    using System;

    /// <summary>
    /// Cache Constants.
    /// </summary>
    public class CacheConstants
    {
        /// <summary>
        /// Cache key for storing organization list
        /// </summary>
        public const string OrganizationKeyName = "ORG";

        /// <summary>
        /// Cache Org Config Key Name
        /// </summary>
        public const string OrgConfigKeyName = "ORG_CONFIG";

        /// <summary>
        /// Cache Org Config New Key Name
        /// </summary>
        public const string OrgConfigNewKeyName = "ORG_CONFIG_NEW";

        /// <summary>
        /// Cache store name
        /// </summary>
        public const string CacheStoreName = "SangamInMemoryCache";

        /// <summary>
        /// Landing page courses Key name for cache
        /// </summary>
        public const string LandingPageCoursesKeyName = "LANDING_PAGE_COURSES";

        /// <summary>
        /// Cache key name for deployment version info.
        /// </summary>
        public const string VersionInfoKeyName = "DEPLOYMENT_VERSION_INFO";

        /// <summary>
        /// Course meta data Key name prefix for cache
        /// </summary>
        public const string CoursesMetaDataKeyNamePrefix = "COURSE_META_DATA";

        /// <summary>
        /// External course of MS learn Key name prefix for cache
        /// </summary>
        public const string ExternalCourseMSLearnKeyNamePrefix = "COURSE_META_DATA";

        /// <summary>
        /// Key name delimiter for cache
        /// </summary>
        public const string CacheKeyNameDelimiter = "|";

        /// <summary>
        /// Lesson data Key name prefix for cache
        /// </summary>
        public const string LessonDataKeyNamePrefix = "LESSON_DATA";

        /// <summary>
        /// Cache key for storing a list auto enrolled and published course ids
        /// </summary>
        public const string AutoEnrollPublishedCourseIds = "AUTO_ENROLLED_AND_PUBLISHED_COURSE_IDS";

        /// <summary>
        /// Cache key for storing a list admin managed and published course ids
        /// </summary>
        public const string AdminManagedPublishedCourseIds = "ADMIN_MANAGED_AND_PUBLISHED_COURSE_IDS";

        /// <summary>
        /// Cache key for storing SAS tokens for different blob URLs
        /// </summary>
        public const string BlobUrlSASToken = "BLOB_URL_SAS_TOKEN";

        /// <summary>
        /// Cache key prefix for course video token.
        /// </summary>
        public const string MediaTokenPrefix = "MEDIA_TOKEN";

        /// <summary>
        /// Cache key for storing metadata of different users based on their contact
        /// </summary>
        public const string UserContactKey = "USER_CONTACT";

        /// <summary>
        /// Cache key for storing metadata of different users based on their objectID
        /// </summary>
        public const string UserObjectIdKey = "USER_OBJECT_ID";

        /// <summary>
        /// Cache key prefix for storing child course data for a course's translation
        /// </summary>
        public const string ChildCoursePrefix = "CHILD_COURSE";

        /// <summary>
        /// Cache key prefix for storing course's translation list
        /// </summary>
        public const string CourseTranslationListPrefix = "COURSE_TRANSLATION_LIST";

        /// <summary>
        /// Learning Path keyname prefix for cache
        /// </summary>
        public const string LearningPathDataKeynamePrefix = "LEARNING_PATH_DATA";

        /// <summary>
        /// Certificate template keyname prefix for cache
        /// </summary>
        public const string CertificateTemplateDataKeynamePrefix = "CERTIFICATE_TEMPLATE_DATA";

        /// <summary>
        /// Certificate template binary data keyname prefix for cache
        /// </summary>
        public const string CertificateTemplateBinaryKeynamePrefix = "CERTIFICATE_TEMPLATE_BINARY";

        /// <summary>
        /// Default expiration time span for caching policy configuration of user contact metadata.
        /// </summary>
        public static readonly TimeSpan DefaultExpiration = TimeSpan.FromSeconds(4 * Commons.Constants.OneHourSeconds);
    }
}
