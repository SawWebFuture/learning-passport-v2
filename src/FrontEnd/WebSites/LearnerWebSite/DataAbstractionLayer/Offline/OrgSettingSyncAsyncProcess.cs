//-------------------------------------------------------------------------------------
// <copyright file="OrgSettingSyncAsyncProcess.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
//-------------------------------------------------------------------------------------

namespace Microsoft.Learning.Mlx.DAL.Offline
{
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.Offline;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.StAL;
    using Newtonsoft.Json;

    /// <summary>
    /// OrgSettingSyncAsyncProcess processor. This handles all the updates to the course entity and notifies edge devices of the
    /// changes.
    /// </summary>
    public class OrgSettingSyncAsyncProcess
    {
        private readonly string ORG_BRANDING_CONTENT_GUID_STRING = "edf9f177-5eea-425e-bf97-a42e5ebaf832";
        private readonly Guid ORG_BRANDING_CONTENT_GUID = Guid.Parse("edf9f177-5eea-425e-bf97-a42e5ebaf832");

        /// <summary>
        /// Instance of dataAccessFactory to  access data accessors.
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Instance of secure access Helper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Instance of CloudStorageHelper
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// OrgSettingSyncAsyncProcess constructor
        /// </summary>
        /// <param name="dataAccessFactory">Instance of data access factory</param>
        /// <param name="cloudStorageHelper">Instance of cloud storage helper</param>
        /// <param name="secureAccessHelper">Instance of secure access helper</param>
        public OrgSettingSyncAsyncProcess(
            IDataAccessFactory dataAccessFactory,
            CloudStorageHelper cloudStorageHelper,
            SecureAccessHelper secureAccessHelper)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.secureAccessHelper = secureAccessHelper;
        }

        /// <summary>
        /// Main methon for syncing org branding setting
        /// </summary>
        /// <returns>Task</returns>
        public async Task ExecuteAsync()
        {
            if (ConfigHelper.OfflineCloud)
            {
                try
                {
                    await UploadOrgBrandingDataToBlobAsync();

                    if (!(await this.dataAccessFactory.GetOfflineContentInstance().IsOfflineContentExist(ORG_BRANDING_CONTENT_GUID)))
                    {
                        OfflineContent offlineContent = new OfflineContent
                        {
                            ContentUuid = ORG_BRANDING_CONTENT_GUID,
                            ActionType = (byte)ContentSyncActionType.SyncBranding,
                            IsLatest = true,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };

                        this.dataAccessFactory.GetOfflineContentInstance().AddOfflineContentAsync(offlineContent).GetAwaiter();
                    }
                }
                catch (Exception ex) 
                {
                   System.Console.WriteLine(ex);
                }
            }
        }

        /// <summary>
        /// Uploads all course specific data in a JSON file to the blob storage
        /// </summary>
        public async Task UploadOrgBrandingDataToBlobAsync()
        {
            if (!ConfigHelper.OfflineCloud)
            {
                return;
            }

            OrganizationSetting organizationSetting = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationSettings(Constants.DefaultOrganizationId);

            organizationSetting.LanguagesEnabled = null;
            organizationSetting.BannerBgImage = secureAccessHelper.GetBlobSasUri(organizationSetting.BannerBgImage, true);
            organizationSetting.LogoUrl = secureAccessHelper.GetBlobSasUri(organizationSetting.LogoUrl, true);
            organizationSetting.MobileLogoUrl = secureAccessHelper.GetBlobSasUri(organizationSetting.MobileLogoUrl, true);

            if (organizationSetting.MobileLogoUrlCollection != null)
            {
                foreach (var item in organizationSetting.MobileLogoUrlCollection)
                {
                    organizationSetting.MobileLogoUrlCollection[item.Key] = organizationSetting.MobileLogoUrl;
                }
            }

            List<ProfileField> profileFields = new List<ProfileField>();
            profileFields.AddRange(await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(Constants.DefaultOrganizationId));

            List<CertificateTemplate> certificateTemplates = new List<CertificateTemplate>();
            certificateTemplates.AddRange(this.dataAccessFactory.GetCertificateTemplateInstance().GetAllTemplates());

            foreach (var certificateTemplate in certificateTemplates)
            {
                certificateTemplate.TemplateUrl = secureAccessHelper.GetBlobSasUri(certificateTemplate.TemplateUrl, true);
            }

            OrgSettingSyncModel syncModel = new OrgSettingSyncModel 
                                                { 
                                                organizationSetting = organizationSetting,
                                                profileFields = profileFields,
                                                certificateTemplates = certificateTemplates
                                                };

            string jsonFileContent = JsonConvert.SerializeObject(syncModel);

            await this.cloudStorageHelper.CreateContainerAsync(Constants.ContentSyncStorageContainer);
            var container = this.cloudStorageHelper.GetContainerReference(Constants.ContentSyncStorageContainer);

            var blob = container.GetBlockBlobReference(ORG_BRANDING_CONTENT_GUID_STRING + Constants.JsonFileExtension);
            await blob.UploadTextAsync(jsonFileContent);
        }
    }
}
