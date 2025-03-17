// **********************************************************************
// <copyright file="SqlOrganization.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Globalization;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Models;
    using Newtonsoft.Json;

    /// <summary>
    /// SQL implementation for the Organization table
    /// </summary>
    public class SqlOrganization : SqlCommonTask, IOrganization
    {
        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOrganization"/> class.
        /// </summary>
        /// <param name="context">Container context</param>
        public SqlOrganization(MlxContainer context)
        {
            this.Init(context);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOrganization"/> class.
        /// </summary>       
        /// <param name="dataAccessFactory">The data access factory.</param>
        public SqlOrganization(IDataAccessFactory dataAccessFactory)
        {
            this.dataAccessFactory = dataAccessFactory;
            this.Init(null);
        }

        /// <summary>
        /// Get all Organizations
        /// </summary>
        /// <returns>IEnumerable object of organizations</returns>
        public IEnumerable<OrganizationDTO> GetAllOrganizations()
        {
            // For teams deployment, we also want to add TenantId in the response.
            if (ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams))
            {
                return this.DbContext.Organization
                    .Where(org => org.OrganizationID != Constants.DefaultOrganizationId)
                    .GroupJoin(this.DbContext.Tenant, o => o.OrganizationID, t => t.OrgId, (o, t) => new { o, t })
                    .SelectMany(leftJoin => leftJoin.t.DefaultIfEmpty(), (org, tenant) => new { org = org.o, tenant = tenant })
                    .Select(orgDTO => new OrganizationDTO()
                    {
                        Id = orgDTO.org.OrganizationID,
                        Name = orgDTO.org.OrganizationName,
                        Description = orgDTO.org.OrganizationDesc,
                        TenantId = orgDTO.tenant.TenantId,
                    }).ToList();
            }

            return this.DbContext.Organization.Where(o => o.OrganizationID != Constants.DefaultOrganizationId)
                                              .Select(o => new OrganizationDTO
                                              {
                                                  Id = o.OrganizationID,
                                                  Name = o.OrganizationName,
                                                  Description = o.OrganizationDesc
                                              }).ToList();
        }

        /// <summary>
        /// Get all Organizations
        /// </summary>
        /// <returns>IEnumerable object of organizations</returns>
        public IEnumerable<OrganizationDTO> ListOrganizations()
        {
            // For teams deployment, we also want to add TenantId in the response.
            if (ConfigHelper.DeploymentType.Equals(DeploymentType.MicrosoftTeams))
            {
                return this.DbContext.Organization
                    .Where(org => org.OrganizationID != Constants.DefaultOrganizationId)
                    .GroupJoin(this.DbContext.Tenant, o => o.OrganizationID, t => t.OrgId, (o, t) => new { o, t })
                    .SelectMany(leftJoin => leftJoin.t.DefaultIfEmpty(), (org, tenant) => new { org = org.o, tenant = tenant })
                    .Select(x => new OrganizationDTO()
                    {
                        Id = x.org.OrganizationID,
                        Name = x.org.OrganizationName,
                        Description = x.org.OrganizationDesc,
                        TenantId = x.tenant.TenantId,
                    }).ToList();
            }

            return this.DbContext.Organization.Select(o => new OrganizationDTO
            {
                Id = o.OrganizationID,
                Name = o.OrganizationName,
                Description = o.OrganizationDesc
            });
        }

        /// <summary>
        /// Create an Organization
        /// </summary>
        /// <param name="userId">The user identifier who initiated the action</param>
        /// <param name="name">The organization name</param>
        /// <param name="description">The organization description</param>
        /// <returns>The identifier of newly created organization</returns>
        public int AddOrganization(int userId, string name, string description)
        {
            OrganizationSetting defaultOrgSetting = new OrganizationSetting
            {
                AppTitle = Constants.DefaultAppTitle,
                BannerBgImage = Constants.DefaultBannerImageUrl,
                BannerTitle = Constants.DefaultBannerTitle,
                PrimaryColourTheme = Constants.DefaultPrimaryColourTheme,
                FooterText = string.Empty,
                FooterTitle = string.Empty,
                LogoUrl = Constants.DefaultAppLogoUrl,
                PrivacyTerms = string.Empty,
                LanguagesEnabled = Constants.DefaultLanguage,
            };

            Organization newOrganization = new Organization
            {
                OrganizationName = name,
                OrganizationDesc = description,
                CreatedBy = Convert.ToString(userId, CultureInfo.InvariantCulture),
                UpdatedBy = Convert.ToString(userId, CultureInfo.InvariantCulture),
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
                Settings = JsonConvert.SerializeObject(defaultOrgSetting, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None, StringEscapeHandling = StringEscapeHandling.EscapeNonAscii })
            };

            this.DbContext.Organization.Add(newOrganization);
            this.DbContext.SaveChanges();

            int orgId = newOrganization.OrganizationID;

            return orgId;
        }

        /// <summary>
        /// Update organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        /// <param name="name">The new organization name</param>
        /// <param name="description">The new organization description</param>
        public void UpdateOrganization(int userId, int orgId, string name, string description)
        {
            Organization editableOrganization = this.DbContext.Organization.Where(o => o.OrganizationID == orgId).FirstOrDefault();
            editableOrganization ??= this.DbContext.Organization.Where(o => o.OrganizationID != orgId && o.OrganizationName == name).FirstOrDefault();

            editableOrganization.OrganizationName = name;
            editableOrganization.OrganizationDesc = description;
            editableOrganization.UpdatedBy = Convert.ToString(userId, CultureInfo.InvariantCulture);
            editableOrganization.ChangeDatetime = DateTime.UtcNow;

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Delete organization
        /// </summary>
        /// <param name="userId">The user identifier</param>
        /// <param name="orgId">The organization identifier</param>
        public void DeleteOrganization(int userId, int orgId)
        {
            Organization organizationForDeletion = this.DbContext.Organization.SingleOrDefault(o => o.OrganizationID == orgId);
            this.DbContext.Organization.Remove(organizationForDeletion);
            this.DbContext.SaveChanges();

            var auditLog = this.GetAuditLogObject(userId, orgId, "Delete Organization", "Organization Name", organizationForDeletion.OrganizationName, "Organization Id", Convert.ToString(orgId));
            this.dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLog);
        }

        /// <inheritdoc/>
        public OrganizationDTO GetOrganizationByName(string organizationName)
        {
            return this.DbContext.Organization.
                Where(o => o.OrganizationName == organizationName).
                Select(o => new OrganizationDTO
                {
                    Id = o.OrganizationID,
                    Name = o.OrganizationName,
                    Description = o.OrganizationDesc
                }).FirstOrDefault();
        }

        /// <inheritdoc/>
        public Organization GetOrganizationById(int orgId)
        {
            return this.DbContext.Organization.SingleOrDefault(o => o.OrganizationID == orgId);
        }

        /// <inheritdoc/>
        public async Task<Tenant> GetTenantByIdAsync(string tenantId)
        {
            return await this.DbContext.Tenant.SingleOrDefaultAsync(t => t.TenantId == tenantId);
        }

        /// <inheritdoc/>
        public OrganizationDTO GetOrganizationByIdNew(int orgId)
        {
            return this.DbContext.Organization.
                Where(o => o.OrganizationID == orgId).
                Select(o => new OrganizationDTO
                {
                    Id = o.OrganizationID,
                    Name = o.OrganizationName,
                    Description = o.OrganizationDesc
                }).FirstOrDefault();
        }

        /// <summary>
        /// Creates a new tenant, an organization and add mapping between them.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <param name="orgName">Name of the org.</param>
        /// <param name="description">The description.</param>
        /// <returns>The identifier of the newly created organization.</returns>
        public int AddOrgTenantMapping(int userId, string tenantId, string orgName = "", string description = "")
        {
            // Create a new Org
            int orgId = AddOrganization(userId, string.IsNullOrWhiteSpace(orgName) ? tenantId : orgName, string.IsNullOrWhiteSpace(description) ? tenantId : description);

            // Create a new Tenant and add the Mapping with the orgId
            Tenant tenant = new Tenant
            {
                TenantId = tenantId,
                OrgId = orgId,
                CreatedBy = userId,
                UpdatedBy = userId,
                CreateDatetime = DateTime.UtcNow,
                ChangeDatetime = DateTime.UtcNow,
            };
            this.DbContext.Tenant.Add(tenant);
            this.DbContext.SaveChanges();

            return orgId;
        }

        /// <summary>
        /// Gets the organization by tenant identifier.
        /// </summary>
        /// <param name="tenantId">The tenant identifier.</param>
        /// <returns>Organization Object </returns>
        public Organization GetOrganizationByTenantId(string tenantId)
        {
            Tenant tenant = this.DbContext.Tenant.SingleOrDefault(t => t.TenantId == tenantId);
            if (tenant == null || tenant.OrgId <= 1)
            {
                return null;
            }

            return GetOrganizationById(tenant.OrgId);
        }

        /// <inheritdoc/>
        public OrganizationSetting GetOrganizationSettings(int orgId)
        {
            Organization organization = this.GetOrganizationById(orgId);
            if (organization != null && organization.Settings != null)
            {
                return JsonConvert.DeserializeObject<OrganizationSetting>(organization.Settings, new JsonSerializerSettings
                {
                    StringEscapeHandling = StringEscapeHandling.EscapeNonAscii 
                });
            }

            return default;
        }

        /// <inheritdoc/>
        public OrganizationSetting UpdateOrganizationSettings(int orgId, OrganizationSetting newSettings)
        {
            Organization organization = this.DbContext.Organization.Find(orgId);
            if (organization == null)
            {
                return null;
            }

            OrganizationSetting currentSettings = GetOrganizationSettings(orgId) ?? new OrganizationSetting();

            bool updateSettings = false;

            // App title can not be empty, so dont allow
            if (!string.IsNullOrWhiteSpace(newSettings.AppTitle) &&
                (string.IsNullOrWhiteSpace(currentSettings.AppTitle) || !currentSettings.AppTitle.Equals(newSettings.AppTitle)))
            {
                currentSettings.AppTitle = newSettings.AppTitle;
                updateSettings = true;
            }

            // Languages Supported can not be empty, so dont allow
            if (!string.IsNullOrWhiteSpace(newSettings.LanguagesEnabled) &&
                (string.IsNullOrWhiteSpace(currentSettings.LanguagesEnabled) || !currentSettings.LanguagesEnabled.Equals(newSettings.LanguagesEnabled)))
            {
                currentSettings.LanguagesEnabled = newSettings.LanguagesEnabled;
                updateSettings = true;
            }

            // Banner Image can not be empty, so dont allow
            if (!string.IsNullOrWhiteSpace(newSettings.BannerBgImage))
            {
                currentSettings.BannerBgImage = newSettings.BannerBgImage;
                updateSettings = true;
            }

            if (newSettings.BannerTitle != null &&
                (string.IsNullOrWhiteSpace(currentSettings.BannerTitle) || !currentSettings.BannerTitle.Equals(newSettings.BannerTitle)))
            {
                currentSettings.BannerTitle = newSettings.BannerTitle;
                updateSettings = true;
            }

            if (newSettings.LogoUrl != null)
            {
                currentSettings.LogoUrl = newSettings.LogoUrl;
                updateSettings = true;
            }

            if (newSettings.FooterTitle != null)
            {
                currentSettings.FooterTitle = newSettings.FooterTitle;
                updateSettings = true;
            }

            if (newSettings.PrimaryColourTheme != null)
            {
                currentSettings.PrimaryColourTheme = newSettings.PrimaryColourTheme;
                updateSettings = true;
            }

            if (newSettings.FooterText != null)
            {
                currentSettings.FooterText = newSettings.FooterText;
                updateSettings = true;
            }

            if (newSettings.PrivacyTerms != null)
            {
                currentSettings.PrivacyTerms = newSettings.PrivacyTerms;
                updateSettings = true;
            }

            if (newSettings.MobileAppName != null)
            {
                currentSettings.MobileAppName = newSettings.MobileAppName;
                updateSettings = true;
            }

            if (newSettings.MobileAppShortName != null)
            {
                currentSettings.MobileAppShortName = newSettings.MobileAppShortName;
                updateSettings = true;
            }

            if (newSettings.MobileBackgroundColour != null)
            {
                currentSettings.MobileBackgroundColour = newSettings.MobileBackgroundColour;
                updateSettings = true;
            }

            if (newSettings.MobileLogoUrl != null)
            {
                currentSettings.MobileLogoUrl = newSettings.MobileLogoUrl;
                currentSettings.MobileLogoUrlCollection = newSettings.MobileLogoUrlCollection;
                updateSettings = true;
            }

            if (updateSettings == true)
            {
                organization.Settings = JsonConvert.SerializeObject(currentSettings, new JsonSerializerSettings { StringEscapeHandling = StringEscapeHandling.EscapeNonAscii });
                
                this.DbContext.SaveChanges();

                var auditLogObject = this.GetAuditLogObject(Constants.DefaultUserId, orgId, "Update Organization", "OrgSettings", organization.Settings);
                dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLogObject);
            }

            return newSettings;
        }

        /// <inheritdoc/>
        public void CreateDefaultOrganizationForDefaultSettings()
        {
            OrganizationSetting currentSettings = GetOrganizationSettings(Constants.DefaultOrganizationId);
            if (currentSettings != null)
            {
                return;
            }

            OrganizationSetting orgSetting = new OrganizationSetting
            {
                AppTitle = Constants.DefaultAppTitle,
                BannerBgImage = Constants.DefaultBannerImageUrl,
                BannerTitle = Constants.DefaultBannerTitle,
                PrimaryColourTheme = Constants.DefaultPrimaryColourTheme,
                FooterText = string.Empty,
                FooterTitle = string.Empty,
                LogoUrl = Constants.DefaultAppLogoUrl,
                PrivacyTerms = string.Empty,
                LanguagesEnabled = Constants.DefaultLanguage,
            };

            UpdateOrganizationSettings(Constants.DefaultOrganizationId, orgSetting);
        }

        /// <inheritdoc/>
        public string GetDefaultLanguageCode(int organizationId)
        {
            var currentSetting = this.GetOrganizationSettings(organizationId);
            if (currentSetting == null)
            {
                return Constants.DefaultLanguage;
            }

            var languageCodes = currentSetting.LanguagesEnabled.Split(';');
            if (languageCodes == null || languageCodes.Length == 0)
            {
                return Constants.DefaultLanguage;
            }

            return languageCodes[0];
        }
    }
}
