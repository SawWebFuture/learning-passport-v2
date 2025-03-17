// ***********************************************************************
// <copyright file="DataAccessFactory.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Data access factory to get data repository Object</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL
{
    using AutoMapper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.ServiceContracts;
    using Microsoft.Learning.Mlx.DAL.DataAccessors;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Implementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;

    /// <summary>
    /// Factory to decide which implementation of schema is required.
    /// </summary>
    public sealed class DataAccessFactory : IDataAccessFactory
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// Private injected instance of IMapper
        /// </summary>
        private readonly IMapper mapper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataAccessFactory"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="mapper">Mapper</param>
        /// <param name="secureAccessHelper">Instance of secure access helper.</param>
        /// <param name="configHelper">Instance of config helper.</param>
        public DataAccessFactory(
            ILogger<DataAccessFactory> logger,
            IMapper mapper,
            SecureAccessHelper secureAccessHelper,
            ConfigHelper configHelper)
        {
            this.logger = logger;
            this.mapper = mapper;
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
        }

        /// <summary>
        /// Gets the instance of active media jobs data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IActiveMediaJobs object</returns>
        public IActiveMediaJobs GetActiveMediaJobsInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlActiveMediaJobs();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Get an instance of the AdministratorAnalytics
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IAdministratorAnalytics object</returns>
        public IAdministratorAnalytics GetAdministratorAnalyticsInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlAdministratorAnalytics();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Get an instance of the Group
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IGroup object</returns>
        public IGroup GetGroupInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlGroup(logger, this, connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the IOrganization instance
        /// </summary>
        /// <returns>IOrganization object.</returns>
        public IOrganization GetOrganizationInstance()
        {
            return new OrganizationDataAccessor(logger, this);
        }

        /// <summary>
        /// Gives the IOrganizationConfig instance.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <returns>IOrganizationConfig object</returns>
        public IOrganizationConfig GetOrganizationConfigInstance(int? connectionTimeout = null)
        {
            return new OrganizationConfigDataAccessor(this.logger, this, connectionTimeout);
        }

        /// <inheritdoc/>
        public IOrganizationConfigNew GetOrganizationConfigNewInstance(int? connectionTimeout = null)
        {
            return new OrganizationConfigNewDataAccessor(logger, this);
        }

        /// <summary>
        /// Gets the ICertificateTemplate instance
        /// </summary>
        /// <returns>ICertificatTemplate object</returns>
        public ICertificateTemplate GetCertificateTemplateInstance()
        {
            return new CertificateTemplateDataAccessor(logger, this);
        }

        /// <summary>
        /// Gives the IAuditLog based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>IAuditLog object</returns>
        public IAuditLog GetAuditLogInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlAuditLog();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gives the IOrganizationAdmin based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>IOrganizationAdmin object</returns>
        public IOrganizationAdmin GetOrgAdminInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new OrganizationAdminDataAccessor(logger);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Checks whether Group admin based on database type
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IGroupAdmin object</returns>
        public IGroupAdmin GetGroupAdminInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlGroupAdmin();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the offer admin instance based on database type
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>IOfferAdmin object</returns>
        public IOfferAdmin GetOfferAdminInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlOfferAdmin(logger);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the course admin instance based on database type
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>ICourseAdmin object</returns>
        public ICourseAdmin GetCourseAdminInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlCourseAdmin(logger);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Get an instance of the MLX User
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IUser object</returns>
        public IUser GetUserInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            return new UserDataAccessor(logger, secureAccessHelper, configHelper, connectionTimeout);
        }

        /// <summary>
        /// Gets the instance of learner KC Answers based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearnerKCAnswers object</returns>
        public ILearnerKCAnswers GetLearnerKCAnswersInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlLearnerKCAnswers();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Telemetry based on database type.
        /// </summary>
        /// <param name="type">Type of Database.</param>
        /// <returns>ITelemetry object</returns>
        public ITelemetry GetTelemetryInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlTelemetry(logger, this);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of ICategory 
        /// </summary>
        /// <returns>ICategory object</returns>
        public ICategory GetCategoryInstance()
        {
            return new CategoryDataAccessor(logger);
        }

        /// <summary>
        /// Gets the instance of ICourse
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <returns>ICourse object</returns>
        public ICourse GetCourseInstance(int? connectionTimeout = null)
        {
            return new CourseDataAccessor(logger, mapper, configHelper, connectionTimeout);
        }

        /// <summary>
        /// Gets an instance of the Taxonomy object
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>ITaxonomy object</returns>
        public ITaxonomy GetTaxonomyInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlTaxonomy();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets an instance of the Notification object
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>INotification object</returns>
        public INotification GetNotificationInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlNotification(logger, this);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the group mapping instance.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>IGroupMapping instance</returns>
        public IGroupMapping GetGroupMappingInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlGroupMapping();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the user status instance.
        /// </summary>
        /// <param name="type">The type.</param>
        /// <returns>IUserStatus instance</returns>
        public IUserStatus GetUserStatusInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlUserStatus();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of lesson
        /// </summary>
        /// <returns>ILesson object</returns>
        public ILesson GetLessonInstance()
        {
            return new LessonDataAccessor(logger, mapper);
        }

        /// <summary>
        /// Gets the instance of course user data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>ICourseUser object</returns>
        public ICourseUser GetCourseUserInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlCourseUser(connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of learner module progress data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearnerModuleProgress object</returns>
        public ILearnerModuleProgress GetLearnerModuleProgressInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlLearnerModuleProgress();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of KC data access object based on database type.
        /// </summary>
        /// <returns>IKC object</returns>
        public IKC GetKCInstance()
        {
            return new KCDataAccessor(logger, mapper);
        }

        /// <summary>
        /// Gets the instance of ICourseItem
        /// </summary>
        /// <param name="connectionTimeout"> DB Connection timeout </param>
        /// <returns>ICourseItem object</returns>
        public ICourseItem GetCourseItemInstance(int? connectionTimeout = null)
        {
            return new CourseItemDataAccessor(logger, connectionTimeout);
        }

        /// <summary>
        /// Gets the instance of Questions data access object based on database type.
        /// </summary>
        /// <returns>IQuestion object</returns>
        public IQuestion GetQuestionInstance()
        {
            return new QuestionDataAccessor(logger, mapper);
        }

        /// <summary>
        /// Gets the instance of Product data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IProduct object</returns>
        public IProduct GetProductInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlProduct();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Learner Course Activity data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearnerCourseActivity object</returns>
        public ILearnerCourseActivity GetLearnerCourseActivityInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlLearnerCourseActivity(connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Tags data access object based on database type.
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>ITags object</returns>
        public ITags GetTagsInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlTags();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Migrations data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IMigrations object</returns>
        public IMigrations GetMigrationsInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlMigrations(logger, connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of learning path data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearningPath object.</returns>
        public ILearningPath GetLearningPathInstance(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            return new LearningPathDataAccessor(logger, dataAccessFactory, connectionTimeout, type);
        }

        /// <summary>
        /// Gets the instance of Learning Path Admin data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearningPathAdmin object.</returns>
        public ILearningPathAdmin GetLearningPathAdminInstance(IDataAccessFactory dataAccessFactory, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlLearningPathAdmin(logger, dataAccessFactory);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Learning Path User data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearningPathUser object.</returns>
        public ILearningPathUser GetLearningPathUserInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlLearningPathUser(connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Learning Path Course data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database.</param>
        /// <returns>ILearningPathCourse object.</returns>
        public ILearningPathCourse GetLearningPathCourseInstance(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlLearningPathCourse(dataAccessFactory, connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Learning Path Group data access object based on database type.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>ILearningPathGroup object</returns>
        public ILearningPathGroup GetLearningPathGroupInstance(IDataAccessFactory dataAccessFactory, int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlLearningPathGroup(dataAccessFactory, connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of Learning Path Progress data access object based on database type.
        /// </summary>
        /// <param name="connectionTimeout">Database connection timeout</param>
        /// <param name="type">Type of Database</param>
        /// <returns>IUserProgress object.</returns>
        public IUserProgress GetUserContentProgressInstance(int? connectionTimeout = null, DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlUserProgress(connectionTimeout);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets an instance of IEdgeDevice 
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IEdgeDevice object.</returns>
        public IEdgeDevice GetEdgeDeviceInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlEdgeDevice(this);
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets an instance of IEdgeDeviceContentSync
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IEdgeDeviceContentSync object</returns>
        public IEdgeDeviceContentSync GetEdgeDeviceContentSyncInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlEdgeDeviceContentSync();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets an instance of IOfflineContent
        /// </summary>
        /// <param name="type">Type of database</param>
        /// <returns>IOfflineContent object</returns>
        public IOfflineContent GetOfflineContentInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlOfflineContent();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets an instance of IOfflineSyncTrack
        /// </summary>
        /// <param name="type">Type of database</param>
        /// <returns>IOfflineSyncTrack object</returns>
        public IOfflineSyncTrack GetOfflineSyncTrackInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlOfflineSyncTrack();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets an instance of IAsyncJobProgress 
        /// </summary>
        /// <param name="type">Type of Database</param>
        /// <returns>IAsyncJobProgress object.</returns>
        public IAsyncJobProgress GetAsyncJobProgressInstance(DatabaseType type = DatabaseType.MSSQL)
        {
            if (type == DatabaseType.MSSQL)
            {
                return new SqlAsyncJobProgress();
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the instance of IGlobalConfig
        /// </summary>
        /// <returns>IGlobalConfig object</returns>
        public IGlobalConfig GetGlobalConfigInstance()
        {
            return new GlobalConfigDataAccessor();
        }

        /// <inheritdoc />
        public IPendingMigrations GetPendingMigrationsInstance()
        {
            return new SqlPendingMigrations();
        }
    }
}
