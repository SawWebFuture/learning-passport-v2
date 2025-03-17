// ***********************************************************************
// <copyright file="LearningPathAdminServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Enums;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.SAL.Models.DataHolder;

    using Newtonsoft.Json;

    /// <summary>
    /// Instance for Learning path admin Service.
    /// </summary>
    public sealed class LearningPathAdminServiceInternal : ILearningPathAdminServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Injected in the constructor
        /// </summary>
        private readonly IGroupServiceInternal groupService;

        /// <summary>
        /// Organization service.
        /// </summary>
        private readonly IOrganizationServiceInternal organizationService;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of ConfigHelper
        /// </summary>
        private readonly ConfigHelper configHelper;

        /// <summary>
        /// Instance of MaskingHelper
        /// </summary>
        private readonly MaskingHelper maskingHelper;

        /// <summary>
        /// Instance of LearningPathCourseUserAdditionAsyncProcessor class.
        /// </summary>
        private readonly LearningPathCourseUserAdditionAsyncProcessor learningPathCourseUserAdditionAsyncProcessor;

        /// <summary>
        /// Private instance of the injected LearningPathCourseAssignmentAsyncProcessor
        /// </summary>
        private readonly LearningPathCourseAssignmentAsyncProcessor learningPathCourseAssignmentAsyncProcessor;

        /// <summary>
        /// Private instance of the injected learningPathCourseRemovalAsyncProcessor
        /// </summary>
        private readonly LearningPathCourseRemovalAsyncProcessor learningPathCourseRemovalAsyncProcessor;

        /// <summary>
        /// Instance of UserContentProgressDeletionAsyncProcessor class.
        /// </summary>
        private readonly UserContentProgressDeletionAsyncProcessor userContentProgressDeletionAsyncProcessor;

        /// <summary>
        /// Initializes a new instance of the <see cref="LearningPathAdminServiceInternal" /> class from being created.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection.</param>
        /// <param name="groupService">The group service</param>
        /// <param name="organizationService">DI: Organization service.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="secureAccessHelper">The secure access helper.</param>
        /// <param name="configHelper">The configuration helper.</param>
        /// <param name="maskingHelper">The masking helper.</param>
        /// <param name="learningPathCourseUserAdditionAsyncProcessor">Instance of LearningPathCourseUserAdditionAsyncProcessor class.</param>
        /// <param name="learningPathCourseAssignmentAsyncProcessor">Instance of LearningPathCourseAssignmentAsyncProvcessor.</param>
        /// <param name="learningPathCourseRemovalAsyncProcessor">Instance of LearningPathCourseRemovalAsyncProcessor.</param>
        /// <param name="userContentProgressDeletionAsyncProcessor">Instance of UserContentProgressDeletionAsyncProcessor class.</param>
        public LearningPathAdminServiceInternal(
            IDataAccessFactory dataAccessFactory,
            IGroupServiceInternal groupService,
            IOrganizationServiceInternal organizationService,
            AsyncOperationOrchestrator asyncOrchestrator,
            SecureAccessHelper secureAccessHelper,
            ConfigHelper configHelper,
            MaskingHelper maskingHelper,
            LearningPathCourseUserAdditionAsyncProcessor learningPathCourseUserAdditionAsyncProcessor,
            LearningPathCourseAssignmentAsyncProcessor learningPathCourseAssignmentAsyncProcessor,
            LearningPathCourseRemovalAsyncProcessor learningPathCourseRemovalAsyncProcessor,
            UserContentProgressDeletionAsyncProcessor userContentProgressDeletionAsyncProcessor)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.groupService = groupService;
            this.organizationService = organizationService;
            this.asyncOrchestrator = asyncOrchestrator;
            this.secureAccessHelper = secureAccessHelper;
            this.configHelper = configHelper;
            this.maskingHelper = maskingHelper;
            this.learningPathCourseUserAdditionAsyncProcessor = learningPathCourseUserAdditionAsyncProcessor;
            this.learningPathCourseAssignmentAsyncProcessor = learningPathCourseAssignmentAsyncProcessor;
            this.learningPathCourseRemovalAsyncProcessor = learningPathCourseRemovalAsyncProcessor;
            this.userContentProgressDeletionAsyncProcessor = userContentProgressDeletionAsyncProcessor;
        }

        #region Public

        /// <summary>
        /// Get list of learning paths for an Administrator.
        /// Returns a list of LerningPathMetadataResponseEntities.
        /// For V1 version of the API to get learning paths for admins.
        /// Returns the name and description corresponding to the default language.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="isSuperAdmin"> Flag stating whether the calling user is super administrator or not.</param>
        /// <returns>List of learning paths available for the administrator.</returns>
        public List<LearningPathMetadataResponseEntity> GetLearningPaths(MlxUser currentUser, bool isSuperAdmin)
        {
            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            HashSet<LearningPathLocalizedMetadataResponseEntity> learningPathsLocalized = new HashSet<LearningPathLocalizedMetadataResponseEntity>();
            if (isSuperAdmin)
            {
                learningPathsLocalized = learningPathDAO.GetAllLearningPaths().ToHashSet();
            }
            else
            {
                learningPathsLocalized = learningPathDAO.GetAdministrableLearningPaths(currentUser.Id).ToHashSet();

                // Get LPs for Default Org
                if (configHelper.GetMultiOrgDeployment() && configHelper.GetGlobalContent())
                {
                    HashSet<LearningPathLocalizedMetadataResponseEntity> defaultOrgLPs = learningPathDAO.GetAdministrableLearningPathsForDefaultOrg().ToHashSet();

                    // Add the unique LPs from defaultOrgLPs list to learningPaths list.
                    foreach (LearningPathLocalizedMetadataResponseEntity dlp in defaultOrgLPs)
                    {
                        // If the LP is present in learningPaths and defaultOrgLPs, we select the one in learningPaths, as it will have HasEditAccess = true
                        if (!learningPathsLocalized.Any(lp => lp.Id == dlp.Id))
                        {
                            learningPathsLocalized.Add(dlp);
                        }
                    }
                }
            }

            HashSet<LearningPathMetadataResponseEntity> learningPaths = new HashSet<LearningPathMetadataResponseEntity>();

            foreach (LearningPathLocalizedMetadataResponseEntity learningPathLocalized in learningPathsLocalized)
            {
                LearningPathMetadataResponseEntity learningPath = new LearningPathMetadataResponseEntity
                {
                    Id = learningPathLocalized.Id,
                    Name = learningPathLocalized.Name,
                    IconFileUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathLocalized.IconFileUrl)),
                    Description = learningPathLocalized.Description,
                    CertificateStatus = learningPathLocalized.CertificateStatus,
                    CertificateTemplateId = learningPathLocalized.CertificateTemplateId,
                    OrderRestrictionEnabled = learningPathLocalized.OrderRestrictionEnabled,
                    OrganizationId = learningPathLocalized.OrganizationId,
                    OrganizationName = learningPathLocalized.OrganizationName,
                    HasEditAccess = learningPathLocalized.HasEditAccess
                };
                learningPaths.Add(learningPath);
            }

            return learningPaths.ToList();
        }

        /// <summary>
        /// Get list of learning paths for an Administrator.
        /// Returns list of LearningPathLocalizedUIMetadataResponseEntities
        /// For V2 version of the API to get learning paths for admins.
        /// Returns all the available translations for learning path names and descriptions along with the default language code.
        /// </summary>
        /// <param name="currentUser"> Current User Object.</param>
        /// <param name="isSuperAdmin"> Flag stating whether the calling user is super administrator or not.</param>
        /// <returns>List of learning paths available for the administrator.</returns>
        public List<LearningPathLocalizedUIMetadataResponseEntity> GetLearningPathsV2(MlxUser currentUser, bool isSuperAdmin)
        {
            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            HashSet<LearningPathLocalizedMetadataResponseEntity> learningPaths = new HashSet<LearningPathLocalizedMetadataResponseEntity>();
            if (isSuperAdmin)
            {
                learningPaths = learningPathDAO.GetAllLearningPaths().ToHashSet();
            }
            else
            {
                learningPaths = learningPathDAO.GetAdministrableLearningPaths(currentUser.Id).ToHashSet();

                // Get LPs for Default Org
                if (configHelper.GetMultiOrgDeployment() && configHelper.GetGlobalContent())
                {
                    HashSet<LearningPathLocalizedMetadataResponseEntity> defaultOrgLPs = learningPathDAO.GetAdministrableLearningPathsForDefaultOrg().ToHashSet();

                    // Add the unique LPs from defaultOrgLPs list to learningPaths list.
                    foreach (LearningPathLocalizedMetadataResponseEntity dlp in defaultOrgLPs)
                    {
                        // If the LP is present in learningPaths and defaultOrgLPs, we select the one in learningPaths, as it will have HasEditAccess = true
                        if (!learningPaths.Any(lp => lp.Id == dlp.Id))
                        {
                            learningPaths.Add(dlp);
                        }
                    }
                }
            }

            HashSet<LearningPathLocalizedUIMetadataResponseEntity> learningPathsLocalized = new HashSet<LearningPathLocalizedUIMetadataResponseEntity>();

            foreach (LearningPathLocalizedMetadataResponseEntity learningPath in learningPaths)
            {
                List<LocalizedData> learningPathNames = new List<LocalizedData>();
                if (!string.IsNullOrWhiteSpace(learningPath.LocalizedNames))
                {
                    learningPathNames = JsonConvert.DeserializeObject<List<LocalizedData>>(learningPath.LocalizedNames);
                }

                List<LocalizedData> learningPathDescriptions = new List<LocalizedData>();
                if (!string.IsNullOrWhiteSpace(learningPath.LocalizedDescriptions))
                {
                    learningPathDescriptions = JsonConvert.DeserializeObject<List<LocalizedData>>(learningPath.LocalizedDescriptions);
                }

                List<LocalizedCertificateTemplateData> learningPathCertificateTemplateIds = new List<LocalizedCertificateTemplateData>();
                if (!string.IsNullOrWhiteSpace(learningPath.LocalizedCertificateTemplateIds))
                {
                    learningPathCertificateTemplateIds = JsonConvert.DeserializeObject<List<LocalizedCertificateTemplateData>>(learningPath.LocalizedCertificateTemplateIds);
                }

                LearningPathLocalizedUIMetadataResponseEntity learningPathLocalized = new LearningPathLocalizedUIMetadataResponseEntity
                {
                    Id = learningPath.Id,
                    Names = learningPathNames,
                    DefaultLanguageCode = learningPath.DefaultLanguageCode,
                    IconFileUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(learningPath.IconFileUrl)),
                    Descriptions = learningPathDescriptions,
                    CertificateStatus = learningPath.CertificateStatus,
                    CertificateTemplateIds = learningPathCertificateTemplateIds,
                    OrderRestrictionEnabled = learningPath.OrderRestrictionEnabled,
                    OrganizationId = learningPath.OrganizationId,
                    OrganizationName = learningPath.OrganizationName,
                    HasEditAccess = learningPath.HasEditAccess
                };
                learningPathsLocalized.Add(learningPathLocalized);
            }

            return learningPathsLocalized.ToList();
        }

        /// <summary>
        /// Add new learning path.
        /// For V1 version of the API to add a new learning path.
        /// The data obtained from the request body is not localized
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathMetadata">Learning path metadata.</param>
        /// <returns>Identifier for newly created learning path.</returns>
        public int AddLearningPath(MlxUser currentUser, LearningPathMetadata learningPathMetadata)
        {
            IOrganization orgDbAccessor = this.dataAccessFactory.GetOrganizationInstance();
            string defaultLanguageCode = orgDbAccessor.GetDefaultLanguageCode(Constants.DefaultOrganizationId);

            string localizedNames = null;
            if (!string.IsNullOrWhiteSpace(learningPathMetadata.Name))
            {
                LocalizedData localizedName = new LocalizedData { LanguageCode = defaultLanguageCode, Value = learningPathMetadata.Name };
                List<LocalizedData> localizedNamesArray = new List<LocalizedData>();
                localizedNamesArray.Add(localizedName);
                localizedNames = JsonConvert.SerializeObject(localizedNamesArray);
            }

            string localizedDescriptions = null;
            if (!string.IsNullOrWhiteSpace(learningPathMetadata.Description))
            {
                LocalizedData localizedDescription = new LocalizedData { LanguageCode = defaultLanguageCode, Value = learningPathMetadata.Description };
                List<LocalizedData> localizedDescriptionsArray = new List<LocalizedData>();
                localizedDescriptionsArray.Add(localizedDescription);
                localizedDescriptions = JsonConvert.SerializeObject(localizedDescriptionsArray);
            }

            string localizedCertificateTemplateIds = null;
            LocalizedCertificateTemplateData localizedCertificateTemplateId = new LocalizedCertificateTemplateData { LanguageCode = defaultLanguageCode, CertificateTemplateId = learningPathMetadata.CertificateTemplateId };
            List<LocalizedCertificateTemplateData> localizedCertificateTemplateIdArray = new List<LocalizedCertificateTemplateData>();
            localizedCertificateTemplateIdArray.Add(localizedCertificateTemplateId);
            localizedCertificateTemplateIds = JsonConvert.SerializeObject(localizedCertificateTemplateIdArray);

            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            LearningPathLocalizedMetadata learningPathLocalizedMetadata = new LearningPathLocalizedMetadata
            {
                Name = learningPathMetadata.Name,
                Description = learningPathMetadata.Description,
                DefaultLanguageCode = defaultLanguageCode,
                LocalizedNames = localizedNames,
                IconFileUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathMetadata.IconFileUrl),
                LocalizedDescriptions = localizedDescriptions,
                CertificateStatus = learningPathMetadata.CertificateStatus,
                CertificateTemplateId = learningPathMetadata.CertificateTemplateId,
                LocalizedCertificateTemplateIds = localizedCertificateTemplateIds,
                OrderRestrictionEnabled = learningPathMetadata.OrderRestrictionEnabled,
                OrganizationId = learningPathMetadata.OrganizationId == 0 ? currentUser.OrganizationId : learningPathMetadata.OrganizationId
            };
            return learningPathDAO.AddLearningPath(learningPathLocalizedMetadata.OrganizationId, currentUser.Id, learningPathLocalizedMetadata);
        }

        /// <summary>
        /// Add new learning path.
        /// For V2 verion of the API to add a new learning path
        /// The request body has localized names, descriptions and certificate ids. Defalut language code is present in the request body as well
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathLocalizedUIMetadata">Learning path metadata.</param>
        /// <returns>Identifier for newly created learning path.</returns>
        public int AddLearningPathV2(MlxUser currentUser, LearningPathLocalizedUIMetadata learningPathLocalizedUIMetadata)
        {
            string name = null;
            if (learningPathLocalizedUIMetadata.Names != null && learningPathLocalizedUIMetadata.Names.Count != 0 && learningPathLocalizedUIMetadata.Names.Exists((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)))
            {
                name = learningPathLocalizedUIMetadata.Names.Find((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)).Value;
            }

            string description = null;
            if (learningPathLocalizedUIMetadata.Descriptions != null && learningPathLocalizedUIMetadata.Descriptions.Count != 0 && learningPathLocalizedUIMetadata.Descriptions.Exists((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)))
            {
                description = learningPathLocalizedUIMetadata.Descriptions.Find((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)).Value;
            }

            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();

            int certificateTemplateId = 0;
            if (learningPathLocalizedUIMetadata.CertificateTemplateIds != null && learningPathLocalizedUIMetadata.CertificateTemplateIds.Count != 0)
            {
                if (learningPathLocalizedUIMetadata.CertificateTemplateIds.Exists((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)))
                {
                    certificateTemplateId = learningPathLocalizedUIMetadata.CertificateTemplateIds.Find((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)).CertificateTemplateId;
                }
            }

            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            LearningPathLocalizedMetadata learningPathLocalizedMetadata = new LearningPathLocalizedMetadata
            {
                Name = name,
                Description = description,
                DefaultLanguageCode = learningPathLocalizedUIMetadata.DefaultLanguageCode,
                LocalizedNames = JsonConvert.SerializeObject(learningPathLocalizedUIMetadata.Names),
                IconFileUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathLocalizedUIMetadata.IconFileUrl),
                LocalizedDescriptions = JsonConvert.SerializeObject(learningPathLocalizedUIMetadata.Descriptions),
                CertificateStatus = learningPathLocalizedUIMetadata.CertificateStatus,
                CertificateTemplateId = certificateTemplateId,
                LocalizedCertificateTemplateIds = JsonConvert.SerializeObject(learningPathLocalizedUIMetadata.CertificateTemplateIds),
                OrderRestrictionEnabled = learningPathLocalizedUIMetadata.OrderRestrictionEnabled,
                OrganizationId = learningPathLocalizedUIMetadata.OrganizationId == 0 ? currentUser.OrganizationId : learningPathLocalizedUIMetadata.OrganizationId
            };
            return learningPathDAO.AddLearningPath(learningPathLocalizedMetadata.OrganizationId, currentUser.Id, learningPathLocalizedMetadata);
        }

        /// <summary>
        /// Gets the list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="version">The API version.</param>
        /// <returns>List of administrators for a learning path.</returns>
        public List<LearningPathAdministrator> GetLearningPathAdministrators(MlxUser currentUser, int learningPathId, string version = null)
        {
            ILearningPathAdmin learningPathAdminDAO = this.dataAccessFactory.GetLearningPathAdminInstance(this.dataAccessFactory);
            List<LearningPathAdministrator> learningPathAdministrators = learningPathAdminDAO.GetLearningPathAdministrators(learningPathId, version).ToList();
            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(learningPathAdministrators, typeof(LearningPathAdministrator));
            }

            return learningPathAdministrators;
        }

        /// <summary>
        /// Add a list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of administrator contacts.</param>
        public async Task AddLearningPathAdministratorsAsync(MlxUser currentUser, int learningPathId, ContactsDataHolder adminContacts)
        {
            ILearningPathAdmin learningPathAdminDAO = this.dataAccessFactory.GetLearningPathAdminInstance(this.dataAccessFactory);
            int orgId = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory).GetLearningPathOrganizationId(learningPathId);
            await learningPathAdminDAO.AddLearningPathAdministratorsAsync(orgId, currentUser.Id, learningPathId, adminContacts.Contacts);
        }

        /// <summary>
        /// Delete a list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="adminContacts">The list of admin contacts.</param>
        public async Task RemoveLearningPathAdministratorsAsync(MlxUser currentUser, int learningPathId, ContactsDataHolder adminContacts)
        {
            ILearningPathAdmin learningPathAdminDAO = this.dataAccessFactory.GetLearningPathAdminInstance(this.dataAccessFactory);
            int orgId = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory).GetLearningPathOrganizationId(learningPathId);
            await learningPathAdminDAO.DeleteLearningPathAdministratorsAsync(orgId, currentUser.Id, learningPathId, adminContacts.Contacts);
        }

        /// <inheritdoc/>
        public async Task RemoveLearningPathAdministratorAsync(MlxUser currentUser, int learningPathId, int adminUserId)
        {
            IUser userDAO = dataAccessFactory.GetUserInstance();
            ContactsDataHolder contactsDataHolder = new ContactsDataHolder
            {
                Contacts = new List<string>
                {
                    userDAO.Get(adminUserId).EmailAddress
                }
            };

            await this.RemoveLearningPathAdministratorsAsync(currentUser, learningPathId, contactsDataHolder);
        }

        /// <summary>
        /// Update learning path metadata.
        /// For V1 version of the api to update learning paths
        /// The data from the request body is not localized.
        /// </summary>
        /// <param name="currentUser">Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="learningPathMetadata">Learning path metadata.</param>
        public void UpdateLearningPathMetadata(MlxUser currentUser, int learningPathId, LearningPathMetadata learningPathMetadata)
        {
            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            IOrganization orgDbAccessor = this.dataAccessFactory.GetOrganizationInstance();
            string defaultLanguageCode = orgDbAccessor.GetDefaultLanguageCode(Constants.DefaultOrganizationId);

            string localizedNames = null;
            if (!string.IsNullOrWhiteSpace(learningPathMetadata.Name))
            {
                LocalizedData localizedName = new LocalizedData { LanguageCode = defaultLanguageCode, Value = learningPathMetadata.Name };
                List<LocalizedData> localizedNamesArray = new List<LocalizedData>();
                localizedNamesArray.Add(localizedName);
                localizedNames = JsonConvert.SerializeObject(localizedNamesArray);
            }

            string localizedDescriptions = null;
            if (!string.IsNullOrWhiteSpace(learningPathMetadata.Description))
            {
                LocalizedData localizedDescription = new LocalizedData { LanguageCode = defaultLanguageCode, Value = learningPathMetadata.Description };
                List<LocalizedData> localizedDescriptionsArray = new List<LocalizedData>();
                localizedDescriptionsArray.Add(localizedDescription);
                localizedDescriptions = JsonConvert.SerializeObject(localizedDescriptionsArray);
            }

            string localizedCertificateTemplateIds = null;
            LocalizedCertificateTemplateData localizedCertificateTemplateId = new LocalizedCertificateTemplateData { LanguageCode = defaultLanguageCode, CertificateTemplateId = learningPathMetadata.CertificateTemplateId };
            List<LocalizedCertificateTemplateData> localizedCertificateTemplateIdArray = new List<LocalizedCertificateTemplateData>();
            localizedCertificateTemplateIdArray.Add(localizedCertificateTemplateId);
            localizedCertificateTemplateIds = JsonConvert.SerializeObject(localizedCertificateTemplateIdArray);

            LearningPathLocalizedMetadata learningPathLocalizedMetadata = new LearningPathLocalizedMetadata
            {
                Name = learningPathMetadata.Name,
                IconFileUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathMetadata.IconFileUrl),
                Description = learningPathMetadata.Description,
                LocalizedNames = localizedNames,
                LocalizedDescriptions = localizedDescriptions,
                DefaultLanguageCode = defaultLanguageCode,
                CertificateStatus = learningPathMetadata.CertificateStatus,
                CertificateTemplateId = learningPathMetadata.CertificateTemplateId,
                LocalizedCertificateTemplateIds = localizedCertificateTemplateIds,
                OrderRestrictionEnabled = learningPathMetadata.OrderRestrictionEnabled,
                OrganizationId = learningPathMetadata.OrganizationId == 0 ? currentUser.OrganizationId : learningPathMetadata.OrganizationId
            };

            learningPathDAO.UpdateLearningPath(learningPathLocalizedMetadata.OrganizationId, currentUser.Id, learningPathId, learningPathLocalizedMetadata);
        }

        /// <summary>
        /// Update learning path metadata.
        /// For V2 verion of the API to update a learning path
        /// The request body has localized names, descriptions and certificate ids. Defalut language code is present in the request body as well
        /// </summary>
        /// <param name="currentUser">Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="learningPathLocalizedUIMetadata">Learning path metadata.</param>
        public void UpdateLearningPathMetadataV2(MlxUser currentUser, int learningPathId, LearningPathLocalizedUIMetadata learningPathLocalizedUIMetadata)
        {
            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            string name = null;
            if (learningPathLocalizedUIMetadata.Names != null && learningPathLocalizedUIMetadata.Names.Count != 0 && learningPathLocalizedUIMetadata.Names.Exists((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)))
            {
                name = learningPathLocalizedUIMetadata.Names.Find((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)).Value;
            }

            string description = null;
            if (learningPathLocalizedUIMetadata.Descriptions != null && learningPathLocalizedUIMetadata.Descriptions.Count != 0 && learningPathLocalizedUIMetadata.Descriptions.Exists((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)))
            {
                description = learningPathLocalizedUIMetadata.Descriptions.Find((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)).Value;
            }

            ICertificateTemplate certificateTemplateDAO = dataAccessFactory.GetCertificateTemplateInstance();

            int certificateTemplateId = 0;
            if (learningPathLocalizedUIMetadata.CertificateTemplateIds != null && learningPathLocalizedUIMetadata.CertificateTemplateIds.Count != 0)
            {
                if (learningPathLocalizedUIMetadata.CertificateTemplateIds.Exists((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)))
                {
                    certificateTemplateId = learningPathLocalizedUIMetadata.CertificateTemplateIds.Find((item) => string.Equals(item.LanguageCode, learningPathLocalizedUIMetadata.DefaultLanguageCode)).CertificateTemplateId;
                }
            }

            LearningPathLocalizedMetadata learningPathLocalizedMetadata = new LearningPathLocalizedMetadata
            {
                Name = name,
                IconFileUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(learningPathLocalizedUIMetadata.IconFileUrl),
                Description = description,
                LocalizedNames = JsonConvert.SerializeObject(learningPathLocalizedUIMetadata.Names),
                LocalizedDescriptions = JsonConvert.SerializeObject(learningPathLocalizedUIMetadata.Descriptions),
                DefaultLanguageCode = learningPathLocalizedUIMetadata.DefaultLanguageCode,
                CertificateStatus = learningPathLocalizedUIMetadata.CertificateStatus,
                CertificateTemplateId = certificateTemplateId,
                LocalizedCertificateTemplateIds = JsonConvert.SerializeObject(learningPathLocalizedUIMetadata.CertificateTemplateIds),
                OrderRestrictionEnabled = learningPathLocalizedUIMetadata.OrderRestrictionEnabled,
                OrganizationId = learningPathLocalizedUIMetadata.OrganizationId == 0 ? currentUser.OrganizationId : learningPathLocalizedUIMetadata.OrganizationId
            };

            learningPathDAO.UpdateLearningPath(learningPathLocalizedMetadata.OrganizationId, currentUser.Id, learningPathId, learningPathLocalizedMetadata);
        }

        /// <summary>
        /// Delete a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        public void DeleteLearningPath(MlxUser currentUser, int learningPathId)
        {
            int orgId = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory).GetLearningPathOrganizationId(learningPathId);
            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            learningPathDAO.DeleteLearningPath(orgId, currentUser.Id, learningPathId);
        }

        /// <summary>
        /// Get courses assigned to a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">Learning path Id</param>
        /// <param name="currentLanguageCode">Cureent Language Code</param>
        /// <returns>List of Courses assigned to the learning path.</returns>
        public List<LearningPathCourse> GetLearningPathCourses(MlxUser currentUser, int learningPathId, string currentLanguageCode = "")
        {
            ILearningPathCourse learningPathCourseDAO = this.dataAccessFactory.GetLearningPathCourseInstance(this.dataAccessFactory);
            List<LearningPathCourse> courses = learningPathCourseDAO.GetLearningPathCourses(learningPathId).ToList();
            foreach (LearningPathCourse lpCourse in courses)
            {
                string categoryName = lpCourse.CategoryName;
                if (!string.IsNullOrWhiteSpace(currentLanguageCode) && !string.IsNullOrWhiteSpace(lpCourse.LocalizedCategoryNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(lpCourse.LocalizedCategoryNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        categoryName = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                lpCourse.CategoryName = categoryName;
                lpCourse.LocalizedCategoryNames = null; // not to be sent in response
                lpCourse.CourseThumbnailUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lpCourse.CourseThumbnailUrl));
                lpCourse.CategoryThumbnailUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lpCourse.CategoryThumbnailUrl));
            }

            return courses;
        }

        /// <inheritdoc/>
        public LearningPathGroupAssignmentResponse GetAllAssignableAndAssignedLearningPathsForAGroup(OrganizationDTO org, int groupId, string currentLanguageCode = "")
        {
            // Populate assignable learning path to the group.
            // Populate already assigned learner paths to the group.
            LearningPathGroupAssignmentResponse response = new LearningPathGroupAssignmentResponse
            {
                Courses = this.dataAccessFactory.GetLearningPathCourseInstance(this.dataAccessFactory).GetAllLearningPathCourses(org.Id, groupId).ToList(),
                AssignedLearningPathIds = this.dataAccessFactory.GetLearningPathGroupInstance(this.dataAccessFactory).GetAssignedLearningPaths(groupId).ToList(),
            };

            // Add default organizations learning path courses to response, when the deployment is multi-org and IsGlobalContentEnabled flag is enabled.
            if (org.Id != Constants.DefaultOrganizationId && (configHelper.GetMultiOrgDeployment() && configHelper.GetGlobalContent()))
            {
                // Get default learning path courses.
                var defaultOrgLpCourses = this.dataAccessFactory.GetLearningPathCourseInstance(this.dataAccessFactory)
                    .GetAllLearningPathCourses(Constants.DefaultOrganizationId, groupId).ToList();

                if (defaultOrgLpCourses != null)
                {
                    response.Courses.AddRange(defaultOrgLpCourses);
                }
            }

            // Add sas tokens to images.
            foreach (LearningPathGroupAssignmentResponse.LearningPathCourseWrapper lpCourse in response.Courses)
            {
                string categoryName = lpCourse.CategoryName;
                if (!string.IsNullOrWhiteSpace(currentLanguageCode) && !string.IsNullOrWhiteSpace(lpCourse.LocalizedCategoryNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(lpCourse.LocalizedCategoryNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        categoryName = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                string learningPathName = lpCourse.LearningPathName;
                if (!string.IsNullOrWhiteSpace(currentLanguageCode) && !string.IsNullOrWhiteSpace(lpCourse.LocalizedLearningPathNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(lpCourse.LocalizedLearningPathNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        learningPathName = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                lpCourse.CategoryName = categoryName;
                lpCourse.LocalizedCategoryNames = null; // not to be sent in response
                lpCourse.LearningPathName = learningPathName;
                lpCourse.LocalizedLearningPathNames = null;
                lpCourse.CourseThumbnailUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lpCourse.CourseThumbnailUrl));
                lpCourse.CategoryThumbnailUrl = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(lpCourse.CategoryThumbnailUrl));
            }

            return response;
        }

        /// <summary>
        /// Update courses assigned to a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">Learning path Identifier.</param>
        /// <param name="courseMapUpdateRequest">COurse map update request entity.</param>
        public async Task UpdateLearningPathCoursesAsync(MlxUser currentUser, int learningPathId, LearningPathCourseUpdateRequest courseMapUpdateRequest)
        {
            ILearningPathCourse learningPathCourseDAO = this.dataAccessFactory.GetLearningPathCourseInstance(this.dataAccessFactory);
            List<int> courseIdsForAddition = courseMapUpdateRequest.AddedCourses.Select(c => c.CourseId).ToList();
            List<int> courseIdsForReordering = courseMapUpdateRequest.ReorderedCourses.Select(c => c.CourseId).ToList();
            if (courseIdsForAddition.Count > 0 && learningPathCourseDAO.DoesCourseMappingsExist(learningPathId, courseIdsForAddition))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.Conflict,
                    code: ErrorCode.Conflict.ToString(),
                    message: ErrorResource.ErrorLearningPathCourseMappingAlreadyExists);
            }

            if ((courseMapUpdateRequest.RemovedCourseIds.Count > 0 && !learningPathCourseDAO.DoesCourseMappingsExist(learningPathId, courseMapUpdateRequest.RemovedCourseIds)) ||
                (courseIdsForReordering.Count > 0 && !learningPathCourseDAO.DoesCourseMappingsExist(learningPathId, courseIdsForReordering)))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorLearningPathCourseMappingDoesNotExists);
            }

            List<int> displayOrders = courseMapUpdateRequest.AddedCourses.Select(c => c.DisplayOrder).ToList();
            displayOrders.AddRange(courseMapUpdateRequest.ReorderedCourses.Select(c => c.DisplayOrder).ToList());
            int total = displayOrders.Count;
            int uniqueCount = new HashSet<int>(displayOrders).Count;
            if (total != uniqueCount)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorDuplicateDisplayOrder);
            }

            int orgId = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory).GetLearningPathOrganizationId(learningPathId);
            learningPathCourseDAO.UpsertLearningPathCourses(orgId, currentUser.Id, learningPathId, courseMapUpdateRequest.AddedCourses, courseMapUpdateRequest.RemovedCourseIds, courseMapUpdateRequest.ReorderedCourses);

            if (courseIdsForAddition.Count > 0 || courseMapUpdateRequest.RemovedCourseIds.Count > 0)
            {
                await this.UpdateUserAssignmentForCoursesAsync(orgId, currentUser, learningPathId, courseIdsForAddition, courseMapUpdateRequest.RemovedCourseIds);
            }
        }

        /// <summary>
        /// Delete a list of administrators for a learning path.
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="userIdList">The list of user identifiers.</param>
        public void RemoveLearningPathUsers(MlxUser currentUser, int learningPathId, UserIdDataHolder userIdList)
        {
            ILearningPathUser learningpathUserDAO = this.dataAccessFactory.GetLearningPathUserInstance();
            learningpathUserDAO.RemoveLearningPathUsers(learningPathId, userIdList.Ids);
        }

        /// <summary>
        /// Get the users enrolled for a learning path
        /// </summary>
        /// <param name="currentUser"> Current User Oject.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="searchTerm">Search token.</param>
        /// <param name="skip">Number of rows to skip.</param>
        /// <param name="pageSize">Required page size.</param>
        /// <returns>List of Users with total user count.</returns>
        public UsersModel GetLearningPathUsers(MlxUser currentUser, int learningPathId, string searchTerm, int skip, int pageSize)
        {
            ILearningPathUser learningpathUserDAO = this.dataAccessFactory.GetLearningPathUserInstance();
            List<User> users;
            int totalUserCount = learningpathUserDAO.GetUsersCountInLearningPath(learningPathId);

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                users = learningpathUserDAO.GetLearningPathUsers(learningPathId, skip, pageSize).ToList();
            }
            else
            {
                users = learningpathUserDAO.SearchLearningPathUsers(learningPathId, searchTerm, skip, pageSize).ToList();
            }

            if (ConfigHelper.IsProfileFieldsMaskEnabled)
            {
                maskingHelper.Mask(users, typeof(Mlx.Models.User));
            }

            UsersModel usersModel = new UsersModel
            {
                Users = users,
                TotalUsers = totalUserCount,
                NextPageLink = this.GetNextPageLink(totalUserCount, skip, pageSize, searchTerm),
            };

            return usersModel;
        }

        /// <summary>
        /// Get groups for the learning path
        /// </summary>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <returns>Groups for the learning path</returns>
        public Task<List<GroupInfo>> GetLearningPathGroupsAsync(int learningPathId)
        {
            ILearningPath learningPathDAO = this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory);
            return learningPathDAO.GetLearningPathGroupsAsync(learningPathId);
        }

        /// <summary>
        /// Delete progress of a user from a learning path
        /// </summary>
        /// <param name="currentUserId">Current User ID.</param>
        /// <param name="learningPathId">The learning path identifier</param>
        /// <param name="userContact">User identifier whose progress is to be deleted</param>
        public async Task DeleteLearningPathUserProgressAsync(int currentUserId, int learningPathId, ContactsDataHolder userContact)
        {
            UserContentProgressDeletionMessage userContentProgressDeletionMessage = new UserContentProgressDeletionMessage()
            {
                ContentId = learningPathId,
                CurrentUserId = currentUserId,
                UserContact = userContact.Contacts.FirstOrDefault(),
                IsLearningPath = true
            };
            await asyncOrchestrator.ProcessAsync(userContentProgressDeletionAsyncProcessor, userContentProgressDeletionMessage, AsyncTaskActionType.UserContentProgressDeletion);
        }

        /// <inheritdoc/>
        public async Task<HomeModel> GetCategoriesAndCoursesAsync(int learningPathId, string currentLanguageCode = "")
        {
            var learningPath = await this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory).GetLearningPathByIdAsync(learningPathId);
            var org = this.organizationService.FindOrganizationById(learningPath.OrgId);
            // Fetch all categories and courses that can be added to the current learning path.
            // That ie categories and courses belong to the same organization as the learning path.
            // Additionally if multi org and global content is switched on, add categories and courses from default organization.
            HomeModelLocalized orgCategoriesAndCourses = await dataAccessFactory.GetOfferAdminInstance().GetOrganizationCategoriesAndCoursesAsync(org, true);

            // Fetch all course & category in Default Org, when the deployment is multi-org and IsGlobalContentEnabled flag is enabled.
            if (org.Id != Constants.DefaultOrganizationId && configHelper.GetMultiOrgDeployment() && configHelper.GetGlobalContent())
            {
                // Get default org categories and courses.
                HomeModelLocalized defaultOrgCategoriesAndCourses = await dataAccessFactory.GetOfferAdminInstance().GetOrganizationCategoriesAndCoursesAsync(
                    new OrganizationDTO
                    {
                        Id = Constants.DefaultOrganizationId,
                        Name = Constants.DefaultOrganizationName
                    },
                    true);

                // Add default org
                orgCategoriesAndCourses.Offers.AddRange(defaultOrgCategoriesAndCourses.Offers);
                orgCategoriesAndCourses.CourseItems.AddRange(defaultOrgCategoriesAndCourses.CourseItems);
            }

            // update blob api path for logo and image urls
            orgCategoriesAndCourses.Offers?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo)));
            orgCategoriesAndCourses.CourseItems?.ForEach(x => x.Logo = secureAccessHelper.GetBlobSasUri(ContentDeliveryHelper.GetAbsoluteContentUrl(x.Logo)));

            // Note: We should not include the representation in service layer.
            // Representation should be separate from business logic.
            // Keeping this code as it is for now. But we should move it tome some api versioned convertor.
            List<CategoryListInfo> categories = new List<CategoryListInfo>();
            List<CourseCategoryInfo> courses = new List<CourseCategoryInfo>();
            List<CourseCategoryInfo> restrictedCourses = new List<CourseCategoryInfo>();

            orgCategoriesAndCourses.Offers?.ForEach(category =>
            {
                string name = category.Name;
                if (!string.IsNullOrWhiteSpace(category.LocalizedNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(category.LocalizedNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                CategoryListInfo offer = new CategoryListInfo
                {
                    Id = category.Id,
                    Name = name,
                    Names = null,
                    DefaultLanguageCode = null,
                    Logo = category.Logo,
                    OrganizationId = category.OrganizationId,
                    OrganizationName = category.OrganizationName,
                };

                categories.Add(offer);
            });

            orgCategoriesAndCourses.CourseItems?.ForEach(course =>
            {
                string name = course.ParentName;
                if (!string.IsNullOrWhiteSpace(course.LocalizedParentNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(course.LocalizedParentNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                CourseCategoryInfo courseItem = new CourseCategoryInfo
                {
                    Id = course.Id,
                    ParentId = course.ParentId,
                    Name = course.Name,
                    ParentName = name,
                    ParentNames = null,
                    ParentDefaultLanguageCode = null,
                    Description = course.Description,
                    Logo = course.Logo,
                    OrganizationId = course.OrganizationId,
                    OrganizationName = course.OrganizationName,
                    EnrollmentType = course.EnrollmentType,
                    IsCertificate = course.IsCertificate,
                    ContentLanguage = course.ContentLanguage,
                    ParentCourseId = course.ParentCourseId,
                    LearningFlowType = course.LearningFlowType,
                    CertificateTemplateId = course.CertificateTemplateId,
                    NumPublishedLessons = course.NumPublishedLessons,
                    NumPublishedKCs = course.NumPublishedKCs,
                    FeedbackFormUrl = course.FeedbackFormUrl,
                    ImportContentType = (ImportContentType)course.ImportContentType,
                    ImportContentURL = course.ImportContentURL,
                    OfflineSync = course.OfflineSync,
                };
                courses.Add(courseItem);
            });

            orgCategoriesAndCourses.RestrictedCourseItems?.ForEach(restrictedCourse =>
            {
                string name = restrictedCourse.ParentName;
                if (!string.IsNullOrWhiteSpace(restrictedCourse.LocalizedParentNames))
                {
                    List<LocalizedData> localizedNames = JsonConvert.DeserializeObject<List<LocalizedData>>(restrictedCourse.LocalizedParentNames);
                    if (localizedNames.Exists((item) => string.Equals(item.LanguageCode, currentLanguageCode)))
                    {
                        name = localizedNames.Find((item) => string.Equals(item.LanguageCode, currentLanguageCode)).Value;
                    }
                }

                CourseCategoryInfo courseItem = new CourseCategoryInfo
                {
                    Id = restrictedCourse.Id,
                    ParentId = restrictedCourse.ParentId,
                    Name = restrictedCourse.Name,
                    ParentName = name,
                    ParentNames = null,
                    ParentDefaultLanguageCode = null,
                    Description = restrictedCourse.Description,
                    Logo = restrictedCourse.Logo,
                    OrganizationId = restrictedCourse.OrganizationId,
                    OrganizationName = restrictedCourse.OrganizationName,
                    EnrollmentType = restrictedCourse.EnrollmentType,
                    IsCertificate = restrictedCourse.IsCertificate,
                    ContentLanguage = restrictedCourse.ContentLanguage,
                    ParentCourseId = restrictedCourse.ParentCourseId,
                    LearningFlowType = restrictedCourse.LearningFlowType,
                    CertificateTemplateId = restrictedCourse.CertificateTemplateId,
                    NumPublishedLessons = restrictedCourse.NumPublishedLessons,
                    NumPublishedKCs = restrictedCourse.NumPublishedKCs,
                    FeedbackFormUrl = restrictedCourse.FeedbackFormUrl,
                    ImportContentType = (ImportContentType)restrictedCourse.ImportContentType,
                    ImportContentURL = restrictedCourse.ImportContentURL,
                    OfflineSync = restrictedCourse.OfflineSync,
                };
                restrictedCourses.Add(courseItem);
            });

            return new HomeModel
            {
                Offers = categories,
                CourseItems = courses,
                RestrictedCourseItems = restrictedCourses,
            };
        }

        /// <inheritdoc/>
        public async Task AssignLearningPathToUsersAsync(
            int learningPathId,
            List<Mlx.Models.Users.UserDto> users,
            MlxUser apiCaller,
            bool isAsync,
            int errorLimit)
        {
            var learningPath = await this.dataAccessFactory.GetLearningPathInstance(this.dataAccessFactory).GetLearningPathByIdAsync(learningPathId);
            var org = this.organizationService.FindOrganizationById(learningPath.OrgId);

            // Users to be assigned to learning path.
            var existingUserIds = new List<int>();

            if (users.Count() > 0)
            {
                var exceptions = new List<Exception>();

                foreach (var user in users)
                {
                    IUser userInstance = dataAccessFactory.GetUserInstance();
                    MLXUser mlxUser = null;

                    // Before assignment check if learning path is in default organization, and (multi org and global content is switched on).
                    //    Then it can be assigned to user in any org.
                    //    Else match user org and learning path org.
                    if (org.Id == Constants.DefaultOrganizationId && (ConfigHelper.IsMultiOrgDeployment && ConfigHelper.IsGlobalContentEnabled))
                    {
                        mlxUser = await userInstance.GetUserBasedOnContactAsync(user.Identity);
                    }
                    else
                    {
                        mlxUser = await userInstance.GetAsync(org.Id, user.Identity);
                    }

                    if (mlxUser == null)
                    {
                        exceptions.Add(new HttpException(
                            httpStatus: HttpStatusCode.BadRequest,
                            code: ErrorCode.InvalidRequest.ToString(),
                            message: string.Format(ErrorResource.ErrorUserNotFoundInOrg, user.RowNumber, org.Name)));

                        // Error limit encountered check.
                        // In case of 'errorLimit' is encountered return.
                        if (exceptions.Count >= errorLimit)
                        {
                            throw new HttpAggregateException(string.Format(ErrorResource.AggregateException, errorLimit), exceptions);
                        }
                    }
                    else
                    {
                        existingUserIds.Add(mlxUser.UserID);
                    }
                }

                if (exceptions.Count > 0)
                {
                    throw new HttpAggregateException(exceptions);
                }

                List<LearningPathCourse> courseList = GetLearningPathCourses(apiCaller, learningPathId);
                List<int> courseIds = courseList.Select(c => c.CourseId).ToList();

                LearningPathCourseUserAdditionMessage learningPathCourseUserAdditionMessage = new LearningPathCourseUserAdditionMessage
                {
                    AdminUser = apiCaller,
                    LearningPathId = learningPathId,
                    Contacts = users.Select(u => u.Identity).ToList(),
                    CourseIds = courseIds
                };

                await asyncOrchestrator.ProcessAsync(
                    learningPathCourseUserAdditionAsyncProcessor,
                    learningPathCourseUserAdditionMessage,
                    AsyncTaskActionType.LearningPathCourseUserAddition,
                    !isAsync);
            }
        }

        #endregion Public

        #region Private

        /// <summary>
        /// Generate the next page Link.
        /// </summary>
        /// <param name="totalUserCount">Total user count.</param>
        /// <param name="skip">Total rows to be skipped.</param>
        /// <param name="pageSize">Page size.</param>
        /// <param name="searchTerm">Search token.</param>
        /// <returns>Generated next page link.</returns>
        internal string GetNextPageLink(int totalUserCount, int skip, int pageSize, string searchTerm)
        {
            string nextPageLink = null;
            if (skip + pageSize < totalUserCount)
            {
                nextPageLink = "?skip=" + (skip + pageSize) + "&pageSize=" + pageSize;
            }

            if (!string.IsNullOrWhiteSpace(nextPageLink) && !string.IsNullOrWhiteSpace(searchTerm))
            {
                nextPageLink = string.Concat(nextPageLink, "&searchTerm=", searchTerm);
            }

            return nextPageLink;
        }

        /// <summary>
        /// Update group assignment for newly added or removed courses.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="currentUser">Current user object.</param>
        /// <param name="learningPathId">The learning path identifier.</param>
        /// <param name="courseIdsForAddition">The course identifiers for addition.</param>
        /// <param name="courseIdsForRemoval">The course identifiers for removal.</param>
        internal async Task UpdateUserAssignmentForCoursesAsync(int orgId, MlxUser currentUser, int learningPathId, List<int> courseIdsForAddition, List<int> courseIdsForRemoval)
        {
            // Update Course user mappings
            LearningPathCourseAdditionMessage learningPathCourseAdditionMessage = new LearningPathCourseAdditionMessage
            {
                AdminUserId = currentUser.Id,
                LearningPathId = learningPathId,
                OrgId = orgId,
                CourseIds = courseIdsForAddition
            };

            await asyncOrchestrator.ProcessAsync(learningPathCourseAssignmentAsyncProcessor, learningPathCourseAdditionMessage, AsyncTaskActionType.LearningPathCourseAddition);

            // Update groups, where this learning Path has been assigned to
            ILearningPathGroup learningPathGroupDAO = this.dataAccessFactory.GetLearningPathGroupInstance(this.dataAccessFactory);
            List<int> groupIds = learningPathGroupDAO.GetGroupsForLearningPath(learningPathId).ToList();
            IGroup groupDAO = this.dataAccessFactory.GetGroupInstance();

            foreach (int groupId in groupIds)
            {
                // Assign only un-assigned courses to the group
                List<int> assignedNewCourseIds = groupDAO.GetAssignedCourses(groupId, courseIdsForAddition).ToList();
                List<CoursePriorityDataHolder> unassignedCoursePriorities = courseIdsForAddition
                                                                                .Where(item1 => !assignedNewCourseIds.Any(item2 => item2 == item1))
                                                                                .Select(id => new CoursePriorityDataHolder
                                                                                {
                                                                                    CourseId = id,
                                                                                    Priority = (int)CoursePriority.Default
                                                                                })
                                                                                .ToList();
                this.groupService.AddCoursesToGroup(groupId, unassignedCoursePriorities, currentUser);

                // Remove assigned courses from the group
                List<int> assignedOldCourseIds = groupDAO.GetAssignedCourses(groupId, courseIdsForRemoval).ToList();
                IGroup group = dataAccessFactory.GetGroupInstance();
                ILearningPathCourse learningPathCourseDAO = dataAccessFactory.GetLearningPathCourseInstance(dataAccessFactory);

                HashSet<int> learningPathsInGroup = learningPathGroupDAO.GetAssignedLearningPaths(groupId).ToHashSet();
                if (learningPathsInGroup != null && learningPathsInGroup.Any())
                {
                    List<int> coursesInLearningPaths = learningPathCourseDAO.GetLearningPathCourses(learningPathsInGroup).ToList();

                    if (coursesInLearningPaths != null && coursesInLearningPaths.Any())
                    {
                        assignedOldCourseIds = assignedOldCourseIds.Except(coursesInLearningPaths).ToList();
                    }
                }

                group.DeleteCoursesFromRestrictedCourseGroup(assignedOldCourseIds, groupId);
                group.DeleteCoursesInGroup(assignedOldCourseIds, groupId);
            }

            LearningPathCourseRemovalMessage learningPathCourseRemovalMessage = new LearningPathCourseRemovalMessage()
            {
                LearningPathId = learningPathId,
                CourseIdsRemoved = courseIdsForRemoval,
                CurrentUserId = currentUser.Id
            };
            
            await asyncOrchestrator.ProcessAsync(learningPathCourseRemovalAsyncProcessor, learningPathCourseRemovalMessage, AsyncTaskActionType.LearningPathCourseRemoval);
        }

        #endregion Private
    }
}