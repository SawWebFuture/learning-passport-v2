// ***********************************************************************
// <copyright file="SqlOrganizationConfig.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary>Implemenation of ITenantConfig data</summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Contracts.DatabaseContracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Validators;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// SQL implementation for OrganizationConfig schema. It join the data from Organization schema also.
    /// </summary>
    /// <seealso cref="IOrganizationConfig" />
    public class SqlOrganizationConfig : SqlCommonTask, IDBOrganizationConfig
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// Instance of IDataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlOrganizationConfig"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="dataAccessFactory">Instance of IDataAccessFactory</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlOrganizationConfig(ILogger<DataAccessFactory> logger,  IDataAccessFactory dataAccessFactory, int? connectionTimeout = null)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.Init(null, connectionTimeout);
        }

        /// <summary>
        /// Get The OrganizationConfig Data.
        /// </summary>
        /// <returns>Returns OrganizationConfig</returns>
        public OrganizationConfig GetOrganizationConfig()
        {
            OrganizationConfig currentConfig = this.DbContext.OrganizationConfig.FirstOrDefault();
            return currentConfig;
        }

        /// <summary>
        /// Create the the default OrganizationConfig if it does not exist.
        /// </summary>
        /// <returns>Returns true if new organization is created, false otherwise</returns>
        public bool CreateDefaultOrganizationConfig()
        {
            // Handling the exception as it should not crash because this function is called in App start 
            try
            {
                return this.CreateOrganizationConfigIfNotExists().wasNewOrgCreated;
            }
            catch (Exception ex)
            {
                // This should not happen, if it happens log it.
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CreateOrganization));
                return false;
            }
        }

        /// <summary>
        /// Update the Organization settings both in OrganizationConfig as well Organization schema.It logs the entry in Audit table also.
        /// </summary>
        /// <param name="newConfig">OrganizationConfig data</param>
        /// <param name="userId">User id to log who created the Organization</param>
        /// <returns>Returns old OrganizationSetting and certificate update flag</returns>
        public (OrganizationSetting, bool) UpdateOrganizationConfig(OrganizationConfig newConfig, int userId)
        {
            OrganizationSetting oldSetting = null;
            bool updateCertificateStatus = false;
            if (newConfig != null)
            {
                OrganizationConfig currentConfig = this.DbContext.OrganizationConfig.Where(org => org.OrganizationID == newConfig.OrganizationID).FirstOrDefault();
                if (currentConfig != null)
                {
                    OrganizationSetting newSettings = JsonConvert.DeserializeObject<OrganizationSetting>(newConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    OrganizationSetting currentSettings = JsonConvert.DeserializeObject<OrganizationSetting>(currentConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    oldSetting = JsonConvert.DeserializeObject<OrganizationSetting>(currentConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    Organization orgObj = new Organization();
                    if (newSettings != null && currentSettings != null)
                    {
                        // Encode all input which we are taking from UI.
                        this.HtmlEncodeSettings(newSettings);
                        bool updateConfig = false;
                        bool updateOrganization = false;
                        orgObj.OrganizationID = newConfig.OrganizationID;
                        //// App title can not be empty, so dont allow
                        if (!string.IsNullOrWhiteSpace(newSettings.AppTitle) &&
                           (string.IsNullOrWhiteSpace(currentSettings.AppTitle) || !currentSettings.AppTitle.Equals(newSettings.AppTitle)))
                        {
                            currentSettings.AppTitle = newSettings.AppTitle;
                            updateConfig = true;
                            updateCertificateStatus = true;
                        }

                        //// Languages Supported can not be empty, so dont allow
                        if (!string.IsNullOrWhiteSpace(newSettings.LanguagesEnabled) &&
                           (string.IsNullOrWhiteSpace(currentSettings.LanguagesEnabled) || !currentSettings.LanguagesEnabled.Equals(newSettings.LanguagesEnabled)))
                        {
                            currentSettings.LanguagesEnabled = newSettings.LanguagesEnabled;
                            updateConfig = true;
                        }

                        //// Banner Image can not be empty, so dont allow
                        if (!string.IsNullOrWhiteSpace(newSettings.BannerBgImage))
                        {
                            currentSettings.BannerBgImage = newSettings.BannerBgImage;
                            updateConfig = true;
                        }

                        if (newSettings.CertificateTemplateConfig != null &&
                           (currentSettings.CertificateTemplateConfig == null || !currentSettings.CertificateTemplateConfig.Equals(newSettings.CertificateTemplateConfig)))
                        {
                            currentSettings.CertificateTemplateConfig = newSettings.CertificateTemplateConfig;
                            updateConfig = true;
                        }

                        if (newSettings.BannerTitle != null &&
                           (string.IsNullOrWhiteSpace(currentSettings.BannerTitle) || !currentSettings.BannerTitle.Equals(newSettings.BannerTitle)))
                        {
                            currentSettings.BannerTitle = newSettings.BannerTitle;
                            updateConfig = true;
                        }

                        //// Organization Name can not be empty, so dont allow
                        if (!string.IsNullOrWhiteSpace(newSettings.OrganizationName) &&
                           (string.IsNullOrWhiteSpace(currentSettings.OrganizationName) || !currentSettings.OrganizationName.Equals(newSettings.OrganizationName)))
                        {
                            // if there is change in Organization name, change the Organization table also
                            orgObj.OrganizationName = currentSettings.OrganizationName = newSettings.OrganizationName;
                            updateOrganization = updateConfig = true;
                        }

                        if (newSettings.LogoUrl != null)
                        {
                            orgObj.Logo = currentSettings.LogoUrl = newSettings.LogoUrl;
                            updateConfig = true;

                            if (string.IsNullOrEmpty(oldSetting.LogoUrl) || (!oldSetting.LogoUrl.Equals(newSettings.LogoUrl)))
                            {
                                updateCertificateStatus = true;
                            }
                        }

                        if (newSettings.FooterTitle != null)
                        {
                            currentSettings.FooterTitle = newSettings.FooterTitle;
                            updateConfig = true;
                        }

                        if (newSettings.PrimaryColourTheme != null)
                        {
                            currentSettings.PrimaryColourTheme = newSettings.PrimaryColourTheme;
                            updateConfig = true;
                        }

                        if (newSettings.FooterText != null)
                        {
                            currentSettings.FooterText = newSettings.FooterText;
                            updateConfig = true;
                        }

                        if (newSettings.PrivacyTerms != null)
                        {
                            currentSettings.PrivacyTerms = newSettings.PrivacyTerms;
                            updateConfig = true;
                        }

                        if (!newSettings.Whitelist.Equals(currentSettings.Whitelist))
                        {
                            currentSettings.Whitelist = newSettings.Whitelist;
                            updateConfig = true;
                        }

                        if (!newSettings.RestrictedGroup.Equals(currentSettings.RestrictedGroup))
                        {
                            currentSettings.RestrictedGroup = newSettings.RestrictedGroup;
                            updateConfig = true;
                        }

                        if (newSettings.MobileAppName != null)
                        {
                            currentSettings.MobileAppName = newSettings.MobileAppName;
                            updateConfig = true;
                        }

                        if (newSettings.MobileAppShortName != null)
                        {
                            currentSettings.MobileAppShortName = newSettings.MobileAppShortName;
                            updateConfig = true;
                        }

                        if (newSettings.MobileBackgroundColour != null)
                        {
                            currentSettings.MobileBackgroundColour = newSettings.MobileBackgroundColour;
                            updateConfig = true;
                        }

                        if (newSettings.MobileLogoUrl != null)
                        {
                            currentSettings.MobileLogoUrl = newSettings.MobileLogoUrl;
                            currentSettings.MobileLogoUrlCollection = newSettings.MobileLogoUrlCollection;
                            updateConfig = true;
                        }

                        if (updateConfig == true)
                        {
                            if (updateOrganization == true)
                            {
                                this.UpdateOrganization(orgObj, userId);
                            }

                            currentConfig.Settings = JsonConvert.SerializeObject(currentSettings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None, StringEscapeHandling = StringEscapeHandling.EscapeNonAscii });
                            this.DbContext.SaveChanges();

                            var auditLogObject = this.GetAuditLogObject(userId, newConfig.OrganizationID, "Update Organization", "OrgSettings", newConfig.Settings);
                            dataAccessFactory.GetAuditLogInstance().InsertAuditLog(auditLogObject);

                            return (oldSetting, updateCertificateStatus);
                        }
                    }
                }
            }

            return (oldSetting, updateCertificateStatus);
        }

        /// <summary>
        /// Get The OrganizationConfig Data for a specific OrgId.
        /// </summary>
        /// <param name="orgId">Organization identifier</param>
        /// <returns>Returns OrganizationConfig</returns>
        public OrganizationConfig GetOrganizationConfig(int orgId)
        {
            return this.DbContext.OrganizationConfig.Where(org => org.OrganizationID == orgId).FirstOrDefault();
        }

        /// <summary>
        /// Update profile fields metadata
        /// </summary>
        /// <param name="addedFields">List of fields to be added</param>
        /// <param name="updatedFields">List of fields to be updated</param>
        /// <param name="fieldsWithNoChange">List of fields with no change</param>
        /// <param name="deletedFields">List of fields to be deleted</param>
        /// <returns>Updated set of profile fields information</returns>
        public List<DBProfileField> UpdateProfileFields(List<DBProfileField> addedFields, List<DBProfileField> updatedFields, List<DBProfileField> fieldsWithNoChange, List<DBProfileField> deletedFields)
        {
            //// As of now, only taking into account addedFields (Primary scenario and to unblock client)
            int orgId = this.CreateOrganizationConfigIfNotExists().orgId;

            bool mandatoryFieldAdded = false;
            if (addedFields.Any(pf => pf.Mandatory == true))
            {
                mandatoryFieldAdded = true;
            }

            List<DBProfileField> updatedAndExistingFields = new List<DBProfileField>(addedFields);
            updatedAndExistingFields.AddRange(updatedFields);
            updatedAndExistingFields.AddRange(fieldsWithNoChange);
            string updatedCustomProfileFieldsColumn = JsonConvert.SerializeObject(updatedAndExistingFields, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });

            /*
            * The stored procedure spUpdateUsersCustomProfileFields does these 4 things:
            * 1. If a new mandatory field has been added, or an existing non-mandatory field has been changed to 
            *    mandatory, IsComplete needs to be made false for all the users where this value doesn't exist
            * 2. If the dropdown options in any field have been updated, the corresponding custom field needs to be changed
            *    for all the users 
            * 3. For all the deleted fields, updated the custom profile column for all the users.
            * 4. Update the JSON in organization config table 
            */

            //// update OrganizationConfig table
            var orgConfig = (from oc in this.DbContext.OrganizationConfig
                             where oc.OrganizationID == orgId
                             select oc).SingleOrDefault();

            if (updatedAndExistingFields == null || !updatedAndExistingFields.Any())
            {
                orgConfig.CustomProfileFields = null;
            }
            else
            {
                orgConfig.CustomProfileFields = JsonConvert.SerializeObject(updatedAndExistingFields, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
            }

            this.DbContext.SaveChanges();

            //// Make the users update asynchronous
            _ = Task.Run(() => this.UpdateUsersCustomProfileFields(updatedAndExistingFields, deletedFields, updatedFields.Count > 0, mandatoryFieldAdded));

            return updatedAndExistingFields;
        }

        /// <summary>
        /// Get basic profile fields (These fields are common across all deployments)
        /// </summary>
        /// <param name="uniqueIdName">Unique ID column name</param>
        /// <returns>Information about basic profile fields</returns>
        public List<DBProfileField> GetBasicProfileFields(string uniqueIdName)
        {
            int currentDisplayOrder = 1;

            List<DBProfileField> basicFields = new List<DBProfileField>
            {
                new DBProfileField()
                {
                    DisplayOrder = currentDisplayOrder++,
                    Name = AppConstants.FirstNameProfileField,
                    Editable = true,
                    Mandatory = true,
                    PossibleValues = null,
                    ValidationLogic = string.Empty,
                    Type = ProfileFieldType.String,
                    MappingId = -1,
                    Hidden = false
                },

                new DBProfileField()
                {
                    DisplayOrder = currentDisplayOrder++,
                    Name = AppConstants.LastNameProfileField,
                    Editable = true,
                    Mandatory = true,
                    PossibleValues = null,
                    ValidationLogic = string.Empty,
                    Type = ProfileFieldType.String,
                    MappingId = -2,
                    Hidden = false
                },

                new DBProfileField()
                {
                    DisplayOrder = currentDisplayOrder++,
                    Name = uniqueIdName,
                    Editable = false,
                    Mandatory = true,
                    PossibleValues = null,
                    ValidationLogic = string.Empty,
                    Type = ProfileFieldType.String,
                    MappingId = -3,
                    Hidden = false
                },

                new DBProfileField()
                {
                    DisplayOrder = currentDisplayOrder++,
                    Name = Constants.ProfilePicUrlProfileField,
                    Editable = true,
                    Mandatory = false,
                    PossibleValues = null,
                    ValidationLogic = string.Empty,
                    Type = ProfileFieldType.String,
                    MappingId = -4,
                    Hidden = false
                },

                new DBProfileField()
                {
                    DisplayOrder = currentDisplayOrder++,
                    Name = Constants.PrivacyTerms,
                    Editable = false,
                    Mandatory = false,
                    PossibleValues = null,
                    ValidationLogic = string.Empty,
                    Type = ProfileFieldType.String,
                    MappingId = -5,
                    Hidden = false
                }
            };

            return basicFields;
        }

        /// <summary>
        /// Updates the version in the database
        /// </summary>
        /// <param name="versionModel">The version model to update in database</param>
        public void UpdateVersion(VersionModel versionModel)
        {
            this.DbContext.OrganizationConfig.FirstOrDefault().Version = JsonConvert.SerializeObject(versionModel);
            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Update custom profile fields metadata
        /// </summary>
        /// <param name="profileFields">List of custom profile fields to be updated.</param>
        public void MigrateProfileFields(List<DBProfileField> profileFields)
        {
            OrganizationConfig organizationConfig = this.DbContext.OrganizationConfig.FirstOrDefault();
            organizationConfig.CustomProfileFields = JsonConvert.SerializeObject(profileFields);
            this.DbContext.SaveChanges();
        }

        /// <inheritdoc/>
        public int UpdateCustomProfileFieldsMigrated(int orgId, bool value)
        {
            var orgConfig = (from oc in this.DbContext.OrganizationConfig
                             where oc.OrganizationID == orgId
                             select oc).SingleOrDefault();

            orgConfig.CustomProfileFieldsMigrated = value;
            return this.DbContext.SaveChanges();
        }

        //// User specific function. Cache not required as of now.

        /// <summary>
        /// Updates users table in batches and org config table on change of custom profile field(s) in the system.
        /// </summary>
        /// <param name="updatedFields">List of Custom Profile Fields in the system after update.</param>
        /// <param name="deletedFields">List of deleted Custom Profile Fields if any.</param>
        /// <param name="fieldChangeRequiresChangesToUserTable">True, if field changes required to user table, false otherwise.</param>
        /// <param name="mandatoryFieldAdded">True, if mandatory field added to the system, false otherwise.</param>
        private void UpdateUsersCustomProfileFields(List<DBProfileField> updatedFields, List<DBProfileField> deletedFields, bool fieldChangeRequiresChangesToUserTable, bool mandatoryFieldAdded)
        {
            //// Sublist that contains mandatory updated fields.
            List<DBProfileField> updatedMandatoryFields = new List<DBProfileField>();

            //// Populate Sublist that contains mandatory updated fields.
            if (updatedFields != null && updatedFields.Any())
            {
                updatedMandatoryFields = updatedFields.Where(x => x.Mandatory == true).ToList();
            }

            //// Iterate over users only if required.
            if (mandatoryFieldAdded || (deletedFields != null && deletedFields.Any()) || fieldChangeRequiresChangesToUserTable)
            {
                //// Get the count of all users.
                int totalUsers = this.DbContext.MLXUser
                      .Where(CommonHelper.GetValidUserFilter())
                      .Count();

                //// Initializing the start index.
                int firstRowIndex = 0;

                //// The batch size
                int batchSize = 1000;

                //// Iterate for all users in batches -START
                while (firstRowIndex < totalUsers)
                {
                    try
                    {
                        //// Flag used to store profile completion status of each user.
                        bool profileComplete = false;

                        //// Fetch batch of users ordered by UserId skipping up till users already fetched in previous batches and taking the next batch.
                        var usersProfile = this.DbContext.MLXUser
                                  .Where(CommonHelper.GetValidUserFilter())
                                  .OrderBy(x => x.UserID)
                                  .Skip(firstRowIndex)
                                  .Take(batchSize)
                                  .ToList();

                        //// If a mandatory field was added, set profile complete to false for all users in the batch.
                        if (mandatoryFieldAdded)
                        {
                            usersProfile.ForEach(x => x.IsComplete = false);
                        }

                        //// Iterate over each user of the batch - START
                        foreach (var elem in usersProfile)
                        {
                            if (string.IsNullOrWhiteSpace(elem.FirstName) || string.IsNullOrWhiteSpace(elem.LastName))
                            {
                                profileComplete = false;
                            }
                            else
                            {
                                profileComplete = true;
                            }

                            JObject existingCustomProfile = new JObject();

                            //// updating customprofilefields to null when it is empty
                            if (string.IsNullOrEmpty(elem.CustomProfileFields))
                            {
                                elem.CustomProfileFields = null;
                            }

                            if (!string.IsNullOrWhiteSpace(elem.CustomProfileFields))
                            {
                                existingCustomProfile = JObject.Parse(elem.CustomProfileFields);
                            }

                            //// Iterate for all updated mandatory fields - START
                            foreach (var updated in updatedMandatoryFields)
                            {
                                //// If the mapping Id of updated field does not exist in the user's custom profile 
                                if (existingCustomProfile[updated.MappingId.ToString()] == null)
                                {
                                    //// Set the complete flag to false for the user.
                                    profileComplete = false;
                                }
                                else if (existingCustomProfile[updated.MappingId.ToString()] != null && existingCustomProfile[updated.MappingId.ToString()].Type == JTokenType.Null)
                                {
                                    //// Else if it exists and has the corresponding value as null
                                    //// Remove it from user's custom profile 
                                    existingCustomProfile.Property(updated.MappingId.ToString())?.Remove();

                                    //// Set the complete flag to false for the user.
                                    profileComplete = false;
                                }
                                else
                                {
                                    //// If the mapping id of updated field exists in the user's custom profile AND has a non null value in the user's existing custom profile. 
                                    //// If the custom profile field is of type dropdown.
                                    if (updated.Type.Equals(ProfileFieldType.Dropdown))
                                    {
                                        //// If the value corresponding to mapping id in user's existing custom profile is not contained in the allowed possible values 
                                        if (!updated.PossibleValues.Contains(existingCustomProfile[updated.MappingId.ToString()].ToObject<string>()))
                                        {
                                            //// Set the value corresponding to deleted mapping to null in user's custom profile fields.
                                            existingCustomProfile[updated.MappingId.ToString()] = null;

                                            //// Set the complete flag to false for the user.
                                            profileComplete = false;
                                        }
                                    }
                                }
                            }
                            //// Iterate for all updated mandatory fields - END

                            //// Iterate for all deleted fields - START   
                            foreach (var deleted in deletedFields)
                            {
                                //// If the mapping id of deleted field exists in the user's existing custom profile field and the corresponding value is null, remove it from user's custom profile  
                                //// Else if the mapping id of deleted field exists in the user's existing custom profile and the corresponding value is not null, set it to null.
                                if (existingCustomProfile[deleted.MappingId.ToString()] != null && existingCustomProfile[deleted.MappingId.ToString()].Type == JTokenType.Null)
                                {
                                    existingCustomProfile.Property(deleted.MappingId.ToString())?.Remove();
                                }
                                else if (existingCustomProfile[deleted.MappingId.ToString()] != null && existingCustomProfile[deleted.MappingId.ToString()].Type != JTokenType.Null)
                                {
                                    existingCustomProfile[deleted.MappingId.ToString()] = null;
                                }
                            }
                            //// Iterate for all deleted fields - END

                            //// If atleast one new mandatory field was added to the system, set the profile complete flag to false.
                            if (mandatoryFieldAdded)
                            {
                                profileComplete = false;
                            }

                            if (existingCustomProfile != null && existingCustomProfile.HasValues)
                            {
                                elem.CustomProfileFields = JsonConvert.SerializeObject(existingCustomProfile);
                            }
                            else
                            {
                                elem.CustomProfileFields = null;
                            }

                            elem.IsComplete = profileComplete;
                        }
                        //// Iterate over each user of the batch - END
                        //// Save changes to Db
                        this.DbContext.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.CustomProfileAdminUpdate));
                    }

                    //// Increment index in order to fetch next batch of users.
                    firstRowIndex += batchSize;
                }
                //// Iterate for all users -END                      
            }
        }

        /// <summary>
        /// Update the Organization.
        /// </summary>
        /// <param name="orgObj">Organization data</param>
        /// <param name="userId">User id to log who created the Organization</param>
        /// <returns>Returns > 0 if updates data</returns>
        private int UpdateOrganization(Organization orgObj, int userId)
        {
            if (orgObj != null)
            {
                return this.DbContext.spUpdateOrganization(orgObj.OrganizationID, userId, orgObj.OrganizationName);
            }

            return -1;
        }

        /// <summary>
        /// Encode OrganizationSetting object to avoid XSS attacks.
        /// </summary>
        /// <param name="settings">Organization settings</param>
        private void HtmlEncodeSettings(OrganizationSetting settings)
        {
            if (settings != null)
            {
                if (!string.IsNullOrWhiteSpace(settings.AppTitle))
                {
                    settings.AppTitle = HtmlValidator.Encode(settings.AppTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.BannerTitle))
                {
                    settings.BannerTitle = HtmlValidator.Encode(settings.BannerTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.OrganizationName))
                {
                    settings.OrganizationName = HtmlValidator.Encode(settings.OrganizationName);
                }

                if (!string.IsNullOrWhiteSpace(settings.FooterTitle))
                {
                    settings.FooterTitle = HtmlValidator.Encode(settings.FooterTitle);
                }

                if (!string.IsNullOrWhiteSpace(settings.PrimaryColourTheme))
                {
                    settings.PrimaryColourTheme = HtmlValidator.Encode(settings.PrimaryColourTheme);
                }

                if (!string.IsNullOrWhiteSpace(settings.FooterText))
                {
                    settings.FooterText = HtmlValidator.Encode(settings.FooterText);
                }

                if (!string.IsNullOrWhiteSpace(settings.LanguagesEnabled))
                {
                    settings.LanguagesEnabled = HtmlValidator.Encode(settings.LanguagesEnabled);
                }
            }
        }

        /// <summary>
        /// Create organization config if not exists for the single tenant organization
        /// </summary>
        /// <returns>Returns a tuple of organization id and a boolean flag indicating whether a new organization was created</returns>
        private (bool wasNewOrgCreated, int orgId) CreateOrganizationConfigIfNotExists()
        {
            OrganizationConfig organizationConfig = this.GetOrganizationConfig();
            if (organizationConfig == null)
            {
                Organization organization = this.DbContext.Organization.First();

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
                    OrganizationName = organization.OrganizationName,
                    Whitelist = false,
                    RestrictedGroup = false,
                    LanguagesEnabled = Constants.DefaultLanguage,
                    CertificateTemplateConfig = new CertificateTemplateConfig { Language = Constants.DefaultLanguage }
                };

                VersionModel versionModel = new VersionModel
                {
                    Version = Constants.DefaultVersion,
                    AppVersion = ConfigHelper.AppVersion,
                    DatabaseVersion = ConfigHelper.AppVersion,
                    PackageBuildDate = ConfigHelper.PackageBuildDate,
                    DatabaseBuildDate = ConfigHelper.DatabaseBuildDate
                };

                OrganizationConfig orgConfig = new OrganizationConfig
                {
                    Idp = ConfigHelper.IdpSelection.ToString(),
                    OrganizationCode = Constants.BaseDomainReferrerValue,
                    OrganizationID = organization.OrganizationID,
                    Settings = JsonConvert.SerializeObject(orgSetting),
                    Version = JsonConvert.SerializeObject(versionModel)
                };

                this.DbContext.OrganizationConfig.Add(orgConfig);
                this.DbContext.SaveChanges();
                return (true, orgConfig.OrganizationID);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(organizationConfig.Settings))
                {
                    try
                    {
                        OrganizationSetting orgSetting = JsonConvert.DeserializeObject<OrganizationSetting>(organizationConfig.Settings, new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.None });
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, null, ScenarioTags.SetWhitelistAppRestart));
                    }
                }
            }

            return (false, organizationConfig.OrganizationID);
        }
    }
}
