// ***********************************************************************
// <copyright file="OrganizationServiceInternal.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Threading.Tasks;

    using Microsoft.AspNetCore.Http;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;
    using Microsoft.Learning.Mlx.StAL;

    /// <summary>
    /// Class OrganizationServiceInternal
    /// </summary>
    /// <seealso cref="IOrganizationServiceInternal" />
    public class OrganizationServiceInternal : IOrganizationServiceInternal
    {
        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Private instance of the injected CloudStorageHelper
        /// </summary>
        private readonly CloudStorageHelper cloudStorageHelper;

        /// <summary>
        /// Private instance of the injected BlobOperation
        /// </summary>
        private readonly BlobOperation blobOperation;

        /// <summary>
        /// ContentExchangeHelper instance.
        /// </summary>
        private readonly ContentExchangeHelper contentExchangeHelper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Org setting Async processor
        /// </summary>
        private readonly OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrganizationServiceInternal" /> class.
        /// </summary>
        /// <param name="dataAccessFactory">Instance of Data Access Factory injected via Dependency Injection</param>
        /// <param name="cloudStorageHelper">Instance of cloud storage helper injected via Dependency Injection</param>
        /// <param name="contentExchangeHelper">Instance of ContentExchangeHelper</param>
        /// <param name="blobOperation">Instance of BlobOperation</param>
        /// <param name="secureAccessHelper">Instance of secure access helper</param>
        /// <param name="orgSettingSyncAsyncProcess">Org sync process</param>
        public OrganizationServiceInternal(IDataAccessFactory dataAccessFactory, CloudStorageHelper cloudStorageHelper, ContentExchangeHelper contentExchangeHelper, BlobOperation blobOperation, SecureAccessHelper secureAccessHelper, OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.cloudStorageHelper = cloudStorageHelper;
            this.contentExchangeHelper = contentExchangeHelper;
            this.blobOperation = blobOperation;
            this.secureAccessHelper = secureAccessHelper;
            this.orgSettingSyncAsyncProcess = orgSettingSyncAsyncProcess;
        }

        /// <summary>
        /// Get all organizations
        /// </summary>
        /// <returns>List of all organizations</returns>s
        public List<OrganizationDTO> GetAllOrganizations()
        {
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            return organizationDAO.GetAllOrganizations().ToList();
        }

        /// <inheritdoc/>
        public List<OrganizationDTO> ListOrganizations()
        {
            return this.dataAccessFactory.GetOrganizationInstance().ListOrganizations().ToList();
        }

        /// <inheritdoc/>
        public OrganizationDTO GetOrganizationById(int orgId)
        {
            return this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByIdNew(orgId);
        }

        /// <inheritdoc/>
        public OrganizationDTO GetOrganizationByName(string orgName)
        {
            return this.dataAccessFactory.GetOrganizationInstance().GetOrganizationByName(orgName);
        }

        /// <inheritdoc/>
        public OrganizationDTO FindOrganizationById(int orgId)
        {
            var org = this.GetOrganizationById(orgId);
            if (org == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorResourceCode.ErrorOrganizationNotFound.ToString(),
                    message: string.Format(ErrorResource.OrgByIdNotFound, orgId));
            }

            return org;
        }

        /// <inheritdoc/>
        public OrganizationDTO FindOrganizationByName(string orgName)
        {
            var org = this.GetOrganizationByName(orgName);
            if (org == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorResourceCode.ErrorOrganizationNotFound.ToString(),
                    message: string.Format(ErrorResource.OrgByNameNotFound, orgName));
            }

            return org;
        }

        /// <summary>
        /// Create an organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="data">The organization data <see cref="Organization"/></param>
        /// <returns>The identifier of the newly created organization</returns>
        public int AddOrganization(int userId, OrganizationDTO data)
        {
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            if (ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams) && !string.IsNullOrWhiteSpace(data.TenantId))
            {
                return organizationDAO.AddOrgTenantMapping(userId, data.TenantId, data.Name, data.Description);
            }
            else
            {
                return organizationDAO.AddOrganization(userId, data.Name, data.Description);
            }
        }

        /// <summary>
        /// Update organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        /// <param name="data">The updated organization data <see cref="OrganizationDTO"/></param>
        public void UpdateOrganization(int userId, int orgId, OrganizationDTO data)
        {
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            organizationDAO.UpdateOrganization(userId, orgId, data.Name, data.Description);
        }

        /// <summary>
        /// Delete organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        public void DeleteOrganization(int userId, int orgId)
        {
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            organizationDAO.DeleteOrganization(userId, orgId);
        }

        /// <summary>
        /// Gets the Organization Settings for a given organization id.
        /// </summary>
        /// <returns>Returns OrganizationModel</returns>
        public OrganizationSetting GetOrganizationSetting(int orgId)
        {
            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting organizationSetting = organizationDAO.GetOrganizationSettings(orgId);

            // update secure url for blob items
            organizationSetting.BannerBgImage = secureAccessHelper.GetBlobSasUri(organizationSetting.BannerBgImage);
            organizationSetting.LogoUrl = secureAccessHelper.GetBlobSasUri(organizationSetting.LogoUrl);
            organizationSetting.MobileLogoUrl = secureAccessHelper.GetBlobSasUri(organizationSetting.MobileLogoUrl);
            Dictionary<string, string> mobileLogoSasUrls = new Dictionary<string, string>();
            if (organizationSetting.MobileLogoUrlCollection != null)
            {
                foreach (var key in organizationSetting.MobileLogoUrlCollection.Keys)
                {
                    mobileLogoSasUrls[key] = ContentDeliveryHelper.GetAbsoluteContentUrl(organizationSetting.MobileLogoUrlCollection[key], Constants.ManifestBlobStorageApiUrl);
                }

                if (mobileLogoSasUrls.Count > 0)
                {
                    organizationSetting.MobileLogoUrlCollection = mobileLogoSasUrls;
                }
            }

            return organizationSetting;
        }

        /// <summary>
        /// Updates the organization settings.
        /// </summary>
        /// <param name="orgId">The organization identifier.</param>
        /// <param name="organizationSetting">The org data.</param>
        /// <param name="bannerImg">The banner image.</param>
        /// <param name="logoImg">The logo image.</param>
        /// <param name="mobileLogoImg">The square logo image received for mobile.</param>
        /// <param name="adminUser">The Admin user.</param>
        public async Task UpdateOrganizationSettingAsync(int orgId, OrganizationSetting organizationSetting, IFormFile bannerImg, IFormFile logoImg, IFormFile mobileLogoImg, MlxUser adminUser)
        {
            // ToDo :  reduce params in UploadGenericFileToBlob
            ContentUrls contentUrlsBannerImage = (bannerImg != null) ? await contentExchangeHelper.UploadGenericFileToBlobAsync(bannerImg.OpenReadStream(), bannerImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeOrgBanner, bannerImg.ContentType) : null;
            ContentUrls contentUrlLogo = (logoImg != null) ? await contentExchangeHelper.UploadGenericFileToBlobAsync(logoImg.OpenReadStream(), logoImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeOrgLogo, logoImg.ContentType) : null;

            // PWA / TWA assets (webmanifest + apple app icon)
            if (mobileLogoImg != null)
            {
                ContentUrls contentMobileUrlLogo = await contentExchangeHelper.UploadGenericFileToBlobAsync(mobileLogoImg.OpenReadStream(), mobileLogoImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeMobileLogo, mobileLogoImg.ContentType);
                ContentUrls contentMobileUrlLogo192 = await contentExchangeHelper.UploadGenericFileToBlobAsync(mobileLogoImg.OpenReadStream(), mobileLogoImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeMobileLogo192, mobileLogoImg.ContentType);
                ContentUrls contentMobileUrlLogo180 = await contentExchangeHelper.UploadGenericFileToBlobAsync(mobileLogoImg.OpenReadStream(), mobileLogoImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeMobileLogo180, mobileLogoImg.ContentType);
                ContentUrls contentMobileUrlLogo144 = await contentExchangeHelper.UploadGenericFileToBlobAsync(mobileLogoImg.OpenReadStream(), mobileLogoImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeMobileLogo144, mobileLogoImg.ContentType);
                ContentUrls contentMobileUrlLogo96 = await contentExchangeHelper.UploadGenericFileToBlobAsync(mobileLogoImg.OpenReadStream(), mobileLogoImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeMobileLogo96, mobileLogoImg.ContentType);
                ContentUrls contentMobileUrlLogo72 = await contentExchangeHelper.UploadGenericFileToBlobAsync(mobileLogoImg.OpenReadStream(), mobileLogoImg.FileName, orgId.ToString(), SAL.Constants.UploadTypeImage, SAL.Constants.EntityTypeMobileLogo72, mobileLogoImg.ContentType);

                organizationSetting.MobileLogoUrl = (contentMobileUrlLogo != null) ? contentMobileUrlLogo.DownloadUrl : organizationSetting.MobileLogoUrl;
                organizationSetting.MobileLogoUrl = ContentDeliveryHelper.GetRelativeContentUrl(organizationSetting.MobileLogoUrl);

                Dictionary<string, string> mobileLogoCollection = organizationSetting.MobileLogoUrlCollection;
                if (mobileLogoCollection == null)
                {
                    mobileLogoCollection = new Dictionary<string, string>();
                }

                mobileLogoCollection[Constants.MobileLogoDimension512Key] = (contentMobileUrlLogo != null) ? contentMobileUrlLogo.DownloadUrl : (mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension512Key) ? mobileLogoCollection[Constants.MobileLogoDimension512Key] : null);
                mobileLogoCollection[Constants.MobileLogoDimension192Key] = (contentMobileUrlLogo192 != null) ? contentMobileUrlLogo192.DownloadUrl : (mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension192Key) ? mobileLogoCollection[Constants.MobileLogoDimension192Key] : null);
                mobileLogoCollection[Constants.MobileLogoDimension180Key] = (contentMobileUrlLogo180 != null) ? contentMobileUrlLogo180.DownloadUrl : (mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension180Key) ? mobileLogoCollection[Constants.MobileLogoDimension180Key] : null);
                mobileLogoCollection[Constants.MobileLogoDimension144Key] = (contentMobileUrlLogo144 != null) ? contentMobileUrlLogo144.DownloadUrl : (mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension144Key) ? mobileLogoCollection[Constants.MobileLogoDimension144Key] : null);
                mobileLogoCollection[Constants.MobileLogoDimension96Key] = (contentMobileUrlLogo96 != null) ? contentMobileUrlLogo96.DownloadUrl : (mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension96Key) ? mobileLogoCollection[Constants.MobileLogoDimension96Key] : null);
                mobileLogoCollection[Constants.MobileLogoDimension72Key] = (contentMobileUrlLogo72 != null) ? contentMobileUrlLogo72.DownloadUrl : (mobileLogoCollection.ContainsKey(Constants.MobileLogoDimension72Key) ? mobileLogoCollection[Constants.MobileLogoDimension72Key] : null);

                // Format URL to relative URL format
                mobileLogoCollection[Constants.MobileLogoDimension512Key] = ContentDeliveryHelper.GetRelativeContentUrl(mobileLogoCollection[Constants.MobileLogoDimension512Key]);
                mobileLogoCollection[Constants.MobileLogoDimension192Key] = ContentDeliveryHelper.GetRelativeContentUrl(mobileLogoCollection[Constants.MobileLogoDimension512Key]);
                mobileLogoCollection[Constants.MobileLogoDimension180Key] = ContentDeliveryHelper.GetRelativeContentUrl(mobileLogoCollection[Constants.MobileLogoDimension512Key]);
                mobileLogoCollection[Constants.MobileLogoDimension144Key] = ContentDeliveryHelper.GetRelativeContentUrl(mobileLogoCollection[Constants.MobileLogoDimension512Key]);
                mobileLogoCollection[Constants.MobileLogoDimension96Key] = ContentDeliveryHelper.GetRelativeContentUrl(mobileLogoCollection[Constants.MobileLogoDimension512Key]);
                mobileLogoCollection[Constants.MobileLogoDimension72Key] = ContentDeliveryHelper.GetRelativeContentUrl(mobileLogoCollection[Constants.MobileLogoDimension512Key]);

                organizationSetting.MobileLogoUrlCollection = mobileLogoCollection;
            }

            organizationSetting.BannerBgImage = (contentUrlsBannerImage != null) ? contentUrlsBannerImage.DownloadUrl : organizationSetting.BannerBgImage;
            organizationSetting.LogoUrl = (contentUrlLogo != null) ? contentUrlLogo.DownloadUrl : organizationSetting.LogoUrl;

            // Format URL to relative URL format
            organizationSetting.BannerBgImage = ContentDeliveryHelper.GetRelativeContentUrl(organizationSetting.BannerBgImage);
            organizationSetting.LogoUrl = ContentDeliveryHelper.GetRelativeContentUrl(organizationSetting.LogoUrl);

            IOrganization organizationDAO = this.dataAccessFactory.GetOrganizationInstance();
            OrganizationSetting currentSettings = organizationDAO.GetOrganizationSettings(orgId);

            OrganizationSetting updatedSettings = organizationDAO.UpdateOrganizationSettings(orgId, organizationSetting);

            if (orgId == Constants.DefaultOrganizationId)
            {
                _ = orgSettingSyncAsyncProcess.UploadOrgBrandingDataToBlobAsync();
            }

            await this.DeleteOldImagesAsync(currentSettings, organizationSetting);
        }

        /// <summary>
        /// Delete the old blobs if required.
        /// </summary>
        /// <param name="oldSetting">Old setting of Organization </param>
        /// <param name="newSetting">Updated setting of Organization </param>
        internal async Task DeleteOldImagesAsync(OrganizationSetting oldSetting, OrganizationSetting newSetting)
        {
            if (oldSetting == null || newSetting == null)
            {
                return;
            }

            oldSetting.BannerBgImage = ContentDeliveryHelper.GetAbsoluteContentUrl(oldSetting.BannerBgImage, cloudStorageHelper.Storage.BlobEndpoint);
            oldSetting.LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(oldSetting.LogoUrl, cloudStorageHelper.Storage.BlobEndpoint);
            newSetting.BannerBgImage = ContentDeliveryHelper.GetAbsoluteContentUrl(newSetting.BannerBgImage, cloudStorageHelper.Storage.BlobEndpoint);
            newSetting.LogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(newSetting.LogoUrl, cloudStorageHelper.Storage.BlobEndpoint);
            oldSetting.MobileLogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(oldSetting.MobileLogoUrl, cloudStorageHelper.Storage.BlobEndpoint);
            newSetting.MobileLogoUrl = ContentDeliveryHelper.GetAbsoluteContentUrl(newSetting.MobileLogoUrl, cloudStorageHelper.Storage.BlobEndpoint);

            // Delete the BannerBgImage
            if (CommonHelper.IsBlobDeletable(oldSetting.BannerBgImage, newSetting.BannerBgImage))
            {
                await this.blobOperation.RemoveBlobDataAsync(oldSetting.BannerBgImage);
            }

            // Delete the Logo
            if (CommonHelper.IsBlobDeletable(oldSetting.LogoUrl, newSetting.LogoUrl))
            {
                await this.blobOperation.RemoveBlobDataAsync(oldSetting.LogoUrl);
            }

            // Delete the mobile logos
            if (CommonHelper.IsBlobDeletable(oldSetting.MobileLogoUrl, newSetting.MobileLogoUrl))
            {
                await this.blobOperation.RemoveBlobDataAsync(oldSetting.MobileLogoUrl);
                await this.blobOperation.RemoveBlobDataAsync(oldSetting.MobileLogoUrlCollection[Constants.MobileLogoDimension192Key]);
                await this.blobOperation.RemoveBlobDataAsync(oldSetting.MobileLogoUrlCollection[Constants.MobileLogoDimension144Key]);
                await this.blobOperation.RemoveBlobDataAsync(oldSetting.MobileLogoUrlCollection[Constants.MobileLogoDimension96Key]);
                await this.blobOperation.RemoveBlobDataAsync(oldSetting.MobileLogoUrlCollection[Constants.MobileLogoDimension72Key]);
            }
        }
    }
}