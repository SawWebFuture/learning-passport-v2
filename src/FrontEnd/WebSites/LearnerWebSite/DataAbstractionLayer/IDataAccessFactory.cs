// ***********************************************************************
// <copyright file="IDataAccessFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Data access factory to get data repository Object</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Factory interface that provides implementation of DataAccessors.
    /// </summary>
    public interface IDataAccessFactory
    {
        /// <summary>
        /// Gets the instance of active media jobs data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IActiveMediaJobs object</returns>
        IActiveMediaJobs GetActiveMediaJobsInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Get an instance of the AdministratorAnalytics
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IAdministratorAnalytics object</returns>
        IAdministratorAnalytics GetAdministratorAnalyticsInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gives the IAuditLog based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>IAuditLog object</returns>
        IAuditLog GetAuditLogInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of ICategory 
        /// </summary>
        /// <returns>ICategory object</returns>
        ICategory GetCategoryInstance();

        /// <summary>
        /// Gets the ICertificateTemplate instance
        /// </summary>
        /// <returns>ICertificatTemplate object</returns>
        ICertificateTemplate GetCertificateTemplateInstance();

        /// <summary>
        /// Gets the course admin instance based on database type
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>ICourseAdmin object</returns>
        ICourseAdmin GetCourseAdminInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of ICourse
        /// </summary>
        /// <returns>ICourse object</returns>
        /// <param name="connectionTimeout">Database connection timeout</param>
        ICourse GetCourseInstance(int? connectionTimeout = null);

        /// <summary>
        /// Gets the instance of ICourseItem
        /// </summary>
        /// <param name="connectionTimeout"> DB Connection timeout </param>
        /// <returns>ICourseItem object</returns>
        ICourseItem GetCourseItemInstance(int? connectionTimeout = null);

        /// <summary>
        /// Gets the instance of learner module progress data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout"> DB Connection timeout </param>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearnerModuleProgress object</returns>
        ICourseUser GetCourseUserInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Checks whether Group admin based on database type
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IGroupAdmin object</returns>
        IGroupAdmin GetGroupAdminInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Get an instance of the Group
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IGroup object</returns>
        IGroup GetGroupInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the group mapping instance.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>IGroupMapping instance</returns>
        IGroupMapping GetGroupMappingInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of KC data access object based on database type.
        /// </summary>
        /// <returns>IKC object</returns>
        IKC GetKCInstance();

        /// <summary>
        /// Gets the instance of Learner Course Activity data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearnerCourseActivity object</returns>
        ILearnerCourseActivity GetLearnerCourseActivityInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of learner KC Answers based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearnerKCAnswers object</returns>
        ILearnerKCAnswers GetLearnerKCAnswersInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of learner module progress data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearnerModuleProgress object</returns>
        ILearnerModuleProgress GetLearnerModuleProgressInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of learning path data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearningPath object.</returns>
        ILearningPath GetLearningPathInstance(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of Learning Path Admin data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearningPathAdmin object.</returns>
        ILearningPathAdmin GetLearningPathAdminInstance(IDataAccessFactory dataAccessFactory, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of Learning Path User data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearningPathUser object.</returns>
        ILearningPathUser GetLearningPathUserInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of Learning Path Course data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearningPathCourse object</returns>
        ILearningPathCourse GetLearningPathCourseInstance(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of Learning Path Group data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearningPathGroup object</returns>
        ILearningPathGroup GetLearningPathGroupInstance(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of lesson
        /// </summary>
        /// <returns>ILesson object</returns>
        ILesson GetLessonInstance();

        /// <summary>
        /// Gets the instance of Migrations data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IMigrations object</returns>
        IMigrations GetMigrationsInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of the Notification object
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>INotification object</returns>
        INotification GetNotificationInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the offer admin instance based on database type
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>IOfferAdmin object</returns>
        IOfferAdmin GetOfferAdminInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the organization instance based on database type.
        /// </summary>
        /// <returns>IOrganization object.</returns>
        IOrganization GetOrganizationInstance();

        /// <summary>
        /// Gives the IOrganizationAdmin based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>IOrganizationAdmin object</returns>
        IOrganizationAdmin GetOrgAdminInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gives the IOrganizationConfig instance.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <returns>IOrganizationConfig object</returns>
        IOrganizationConfig GetOrganizationConfigInstance(int? connectionTimeout = null);

        /// <summary>
        /// Gives the IOrganizationConfigNew instance.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <returns>OrganizationConfigNew object</returns>
        public IOrganizationConfigNew GetOrganizationConfigNewInstance(int? connectionTimeout = null);

        /// <summary>
        /// Gets the instance of Product data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IProduct object</returns>
        IProduct GetProductInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of Questions data access object based on database type.
        /// </summary>
        /// <returns>IQuestion object</returns>
        IQuestion GetQuestionInstance();

        /// <summary>
        /// Gets the instance of Tags data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>ITags object</returns>
        ITags GetTagsInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of the Taxonomy object
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>ITaxonomy object</returns>
        ITaxonomy GetTaxonomyInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the instance of Telemetry based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>ITelemetry object</returns>
        ITelemetry GetTelemetryInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IUser object</returns>
        IUser GetUserInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the user status instance.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>IUserStatus instance</returns>
        IUserStatus GetUserStatusInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets the learning path progress instance
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IUserProgress object.</returns>
        IUserProgress GetUserContentProgressInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of IEdgeDevice 
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IEdgeDevice object.</returns>
        IEdgeDevice GetEdgeDeviceInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of IEdgeDeviceContentSync
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IEdgeDeviceContentSync object</returns>
        IEdgeDeviceContentSync GetEdgeDeviceContentSyncInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of IOfflineContent
        /// </summary>
        /// <param name="type">Type of database</param>
        /// <returns>IOfflineContent object</returns>
        IOfflineContent GetOfflineContentInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of IOfflineSyncTrack
        /// </summary>
        /// <param name="type">Type of database</param>
        /// <returns>IOfflineSyncTrack object</returns>
        IOfflineSyncTrack GetOfflineSyncTrackInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of IAsyncJobProgress 
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IAsyncJobProgress object.</returns>
        IAsyncJobProgress GetAsyncJobProgressInstance(DatabaseType type = DatabaseType.MSSQL);

        /// <summary>
        /// Gets an instance of IGlobalConfig
        /// </summary>
        /// <returns>IGlobalConfig object</returns>
        IGlobalConfig GetGlobalConfigInstance();

        /// <summary>
        /// Gets an instance of IPendingMigrations
        /// </summary>
        IPendingMigrations GetPendingMigrationsInstance();
    }
}