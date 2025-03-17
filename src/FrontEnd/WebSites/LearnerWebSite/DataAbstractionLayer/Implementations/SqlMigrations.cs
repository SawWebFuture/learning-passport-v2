// <copyright file="SqlMigrations.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************

namespace Microsoft.Learning.Mlx.DAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Data;
    using System.Data.Entity;
    using System.Data.Entity.Core.Objects;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Implementations.DatabaseImplementations;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Migration logic implementation.
    /// </summary>
    public class SqlMigrations : SqlCommonTask, IMigrations
    {
        /// <summary>
        /// The SQL command timeout for the migration procedure
        /// </summary>
        private const int RelativeContentUrlMigrationTimeout = 300;

        /// <summary>
        /// The SQL command timeout of 8 hours for the migration procedure in seconds
        /// </summary>
        private const int LearnerAssessmentResponsesMigrationTimeout = 28800;

        /// <summary>
        /// The batch size for running migration queries
        /// </summary>
        private const int MigrationBatchSize = 10000;

        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<DataAccessFactory> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="SqlMigrations"/> class.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="connectionTimeout">Database connection timeout</param>
        public SqlMigrations(ILogger<DataAccessFactory> logger, int? connectionTimeout)
        {
            this.logger = logger;
            this.Init(null, connectionTimeout);
        }

        /// <summary>
        /// Migrate all database URLs from absolute to relative
        /// </summary>
        /// <param name="oldContentEndpointPlaceholder">Content endpoint in old absolute URLs</param>
        /// <param name="newContentEndpointPlaceholder">New placeholder text to be used</param>
        public void RelativeContentUrlMigration(string oldContentEndpointPlaceholder, string newContentEndpointPlaceholder)
        {
            this.DbContext.Database.CommandTimeout = RelativeContentUrlMigrationTimeout;
            this.DbContext.spRelativeContentUrlMigration(oldContentEndpointPlaceholder, newContentEndpointPlaceholder);
        }

        /// <summary>
        /// Migrate learner assessment responses.
        /// </summary>
        /// <param name="migrationStatusTuple">Migration status tuple</param>
        /// <returns>The tuple with relevant error codes.</returns>
        public Tuple<int, int> LearnerAssessmentResponsesMigration(Tuple<int, int, int> migrationStatusTuple)
        {
            try
            {
                var errorCode1 = new ObjectParameter("errorCode1", typeof(int));
                var errorCode2 = new ObjectParameter("errorCode2", typeof(int));

                this.DbContext.Database.CommandTimeout = LearnerAssessmentResponsesMigrationTimeout;
                this.DbContext.Configuration.EnsureTransactionsForFunctionsAndCommands = false;

                this.DbContext.spMigrateLearnerAssessmentResponses(
                    (int)LearnerAssessmentResponseMigrationStatus.NotMigrated,
                    (int)LearnerAssessmentResponseMigrationStatus.SuccessfullyMigrated,
                    (int)LearnerAssessmentResponseMigrationStatus.FailedMigrationFirstRun,
                    errorCode1,
                    errorCode2);

                int errorCode1Value = errorCode1 != null ? (int)errorCode1.Value : 0;
                int errorCode2Value = errorCode2 != null ? (int)errorCode2.Value : 0;
                return Tuple.Create(errorCode1Value, errorCode2Value);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.LearnerAssessmentResponseMigration));
                return Tuple.Create(ErrorResourceCode.ErrorMigratingLearnerAssessmentResponsesGeneric, ErrorResourceCode.ErrorMigratingLearnerAssessmentResponsesGeneric);
            }
        }

        /// <summary>
        /// Get the migration status of different rows of data for learner assessment responses
        /// </summary>
        /// <returns>The migration status of different rows of data for learner assessment responses</returns>
        public async Task<MigrationStatusModel> GetLearnerAssessmentResponseMigrationStatusAsync()
        {
            var migrationStatusModel = await this.DbContext.Database.SqlQuery<MigrationStatusModel>(
                  " SELECT count(MigrationStatus) AS TotalEntries,"
                + " sum(case when MigrationStatus = 0 then 1 else 0 end) AS NotMigratedRowCount,"
                + " sum(case when MigrationStatus = 1 then 1 else 0 end) AS SuccessfullyMigratedRowCount,"
                + " sum(case when MigrationStatus = 2 then 1 else 0 end) AS FailureMigrationNoRetryRowCount,"
                + " sum(case when MigrationStatus = 3 then 1 else 0 end) AS FailureMigrationWithRetryRowCount"
                + " FROM MSLCatalog.LearnerKCAnswers").ToListAsync();

            return (MigrationStatusModel)migrationStatusModel.FirstOrDefault();
        }

        /// <summary>
        /// Migrate references of custom certificate template data into the course tables.
        /// </summary>
        /// <param name="templateId">The custom certificate template id.</param>
        public void MigrateCourseCertificateTemplates(int templateId)
        {
            List<DataAccess.Entities.Course> courseList = this.DbContext.Course.ToList();

            // Prior to course level certificate update, all courses used the custom template uploaded to platform
            // Hence use the template for all courses until new custom templates are added to the instance                    
            try
            {
                foreach (DataAccess.Entities.Course course in courseList)
                {
                    course.CertificateTemplateId = templateId;
                }

                this.DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.UpdateCertificateTemplateForAllCourses));
            }
        }

        /// <summary>
        /// Migrate super Administrator Bitmask.
        /// </summary>
        public void MigrateSuperAdminBitmask()
        {
            List<MLXUser> superAdmins = this.DbContext.MLXUser
               .Where(u => (u.RoleTypeBitMaskList & 64) == 64)
               .ToList();
            foreach (MLXUser superAdmin in superAdmins)
            {
                superAdmin.RoleTypeBitMaskList |= 8;
            }

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Migrate media lesson entries with new assets, locators, and content key policies.
        /// </summary>
        /// <param name="mediaCourseItem">Migrated media lesson metadata.</param>
        public void MigrateAMSv3Lesson(MediaCourseItem mediaCourseItem)
        {
            DataAccess.Entities.Lesson lesson = this.DbContext.Lesson.FirstOrDefault(x => x.LessonId == mediaCourseItem.LessonId);
            if (lesson != null)
            {
                lesson.VideoAsset = mediaCourseItem.MediaAsset;
                lesson.Url = mediaCourseItem.Url;
                lesson.ThumbnailUrl = mediaCourseItem.ThumbnailUrl;
                this.DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Update parent course id value to course id for parent courses.
        /// </summary>
        public void UpdateParentCourseIds(int initialParentCourseId)
        {
            string queryString = @"UPDATE MSLCatalog.Course SET ParentCourseId = CourseId where ParentCourseId = @ParentCourseId";
            this.DbContext.Database.ExecuteSqlCommand(queryString, new SqlParameter("@ParentCourseId", initialParentCourseId));
        }

        /// <summary>
        /// Update the scoring strategy with default value for certificate templates.
        /// </summary>
        public void UpdateCertificateTemplates()
        {
            List<CertificateTemplates> certificateTemplates = this.DbContext.CertificateTemplates.ToList();
            foreach (CertificateTemplates template in certificateTemplates)
            {
                if (template.TemplateString != null)
                {
                    template.TemplateString = template.TemplateString.Replace("[EXAM SCORE]", "[AVERAGE EXAM SCORE]", StringComparison.InvariantCultureIgnoreCase);
                }
            }

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Populate the lesson type and file extension columns in the lesson table.
        /// </summary>
        public void PopulateLessonTypeAndExtension()
        {
            var lessons = this.DbContext.Lesson.ToList();
            HashSet<string> lessonTypeValues = new HashSet<string>(Enum.GetNames(typeof(LessonType)), StringComparer.OrdinalIgnoreCase);

            string fileType;
            foreach (DataAccess.Entities.Lesson lesson in lessons)
            {
                fileType = lesson.FileType;
                if (!string.IsNullOrWhiteSpace(fileType) && lessonTypeValues.Contains(lesson.FileType))
                {
                    string fileExtension = string.Concat(".", fileType.ToLower());
                    if (Constants.ExtensionToLessonTypeMap.ContainsKey(fileExtension))
                    {
                        lesson.FileExtension = fileExtension;
                        lesson.LessonType = (int)Constants.ExtensionToLessonTypeMap[fileExtension];
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(lesson.DownloadUrl))
                        {
                            lesson.FileExtension = Path.GetExtension(lesson.DownloadUrl);
                            Enum.TryParse(fileType, out FileType fileTypeEnum);
                            switch (fileTypeEnum)
                            {
                                case FileType.Video:
                                    lesson.LessonType = (int)LessonType.Video;
                                    break;
                                case FileType.Audio:
                                    lesson.LessonType = (int)LessonType.Audio;
                                    break;
                                case FileType.HTML:
                                    lesson.LessonType = (int)LessonType.HTML;
                                    break;
                                case FileType.ExternalLink:
                                    lesson.LessonType = (int)LessonType.ExternalLink;
                                    lesson.FileExtension = string.Concat(".", LessonType.ExternalLink.ToString().ToLower());
                                    break;
                                default:
                                    lesson.LessonType = (int)LessonType.Unknown;
                                    break;
                            }
                        }
                    }
                }

                if (string.IsNullOrWhiteSpace(lesson.FileExtension))
                {
                    lesson.FileExtension = string.Concat(".", LessonType.Unknown.ToString());
                    lesson.LessonType = (int)LessonType.Unknown;
                }
            }

            this.DbContext.SaveChanges();
        }

        /// <summary>
        /// Migrate learning paths for localization
        /// </summary>
        /// <param name="orgConfigDbAccessor">Organization Database Config Accessor</param>
        public void MigrateLearningPathData(IOrganizationConfig orgConfigDbAccessor)
        {
            this.DbContext.Database.CommandTimeout = Constants.DbConnectionTimeoutForAsync;
            List<LearningPath> learningPaths = this.DbContext.LearningPath.ToList();
            var defaultLanguageCode = orgConfigDbAccessor.GetDefaultLanguageCode();
            try
            {
                foreach (LearningPath learningPath in learningPaths)
                {
                    string name = learningPath.Name;
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        LocalizedData localizedName = new LocalizedData
                        {
                            LanguageCode = defaultLanguageCode,
                            Value = name
                        };

                        List<LocalizedData> localizedNamesList = new List<LocalizedData>();
                        localizedNamesList.Add(localizedName);

                        string localizedNames = JsonConvert.SerializeObject(localizedNamesList);

                        learningPath.LocalizedNames = localizedNames;
                    }

                    string description = learningPath.Description;
                    if (!string.IsNullOrWhiteSpace(description))
                    {
                        LocalizedData localizedDescription = new LocalizedData
                        {
                            LanguageCode = defaultLanguageCode,
                            Value = description
                        };

                        List<LocalizedData> localizedDescriptionsList = new List<LocalizedData>();
                        localizedDescriptionsList.Add(localizedDescription);

                        string localizedDescriptions = JsonConvert.SerializeObject(localizedDescriptionsList);

                        learningPath.LocalizedDescriptions = localizedDescriptions;
                    }

                    learningPath.DefaultLanguageCode = defaultLanguageCode;

                    int certificateTemplateId = learningPath.CertificateTemplateId;
                    LocalizedCertificateTemplateData localizedCertificateTemplateId = new LocalizedCertificateTemplateData
                    {
                        LanguageCode = defaultLanguageCode,
                        CertificateTemplateId = certificateTemplateId
                    };

                    List<LocalizedCertificateTemplateData> localizedCertificateTemplateIdsList = new List<LocalizedCertificateTemplateData>();
                    localizedCertificateTemplateIdsList.Add(localizedCertificateTemplateId);

                    string localizedCertificateTemplateIds = JsonConvert.SerializeObject(localizedCertificateTemplateIdsList);

                    learningPath.LocalizedCertificateTemplateIds = localizedCertificateTemplateIds;
                }

                this.DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.MigrateLearningPathNamesAndDescriptions));
            }
        }

        /// <summary>
        /// Migrates the category names for localization
        /// </summary>
        /// <param name="orgConfigDbAccessor">Organization Database Config Accessor</param>
        public void MigrateCategoryNames(IOrganizationConfig orgConfigDbAccessor)
        {
            this.DbContext.Database.CommandTimeout = Constants.DbConnectionTimeoutForAsync;
            List<Offer> offers = this.DbContext.Offer.ToList();

            var defaultLanguageCode = orgConfigDbAccessor.GetDefaultLanguageCode();
            try
            {
                foreach (Offer offer in offers)
                {
                    string name = offer.OfferName;
                    if (name != null)
                    {
                        LocalizedData localizedName = new LocalizedData { LanguageCode = defaultLanguageCode, Value = name };
                        List<LocalizedData> localizedNamesList = new List<LocalizedData>();
                        localizedNamesList.Add(localizedName);
                        string localizedNames = JsonConvert.SerializeObject(localizedNamesList);
                        offer.LocalizedOfferNames = localizedNames;
                    }

                    offer.DefaultLanguageCode = defaultLanguageCode;
                }

                this.DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.MigrateCategoryNames));
            }
        }

        /// <summary>
        /// Sanitize Groups and learning paths assigned to them.
        /// </summary>
        public async Task SanitizeGroupLearningPathOrganizationRelationshipAsync()
        {
            await this.DbContext.Database.ExecuteSqlCommandAsync("DELETE lpga FROM [MSLCatalog].[LearningPathGroupAssignment] lpga " +
                        "JOIN [MSLCatalog].[Group] g ON g.GroupID = lpga.GroupID AND g.OrgId != 1 " +
                        "JOIN [MSLCatalog].[LearningPath] lp ON " +
                        (ConfigHelper.IsGlobalContentEnabled ? "lp.OrgId != 1 AND " : string.Empty) +
                        "lp.LearningPathID = lpga.LearningPathID " +
                        "WHERE lp.OrgId != g.OrgId");
        }

        /// <summary>
        /// Sanitize Groups and courses assigned to them.
        /// </summary>
        public async Task SanitizeGroupCourseOrganizationRelationshipAsync()
        {
            await this.DbContext.Database.ExecuteSqlCommandAsync("DELETE cg FROM [MSLCatalog].[CourseGroup] cg " +
                        "JOIN[MSLCatalog].[Course] c ON " +
                        (ConfigHelper.IsGlobalContentEnabled ? "c.OrgId != 1 AND " : string.Empty) +
                        "c.CourseID = cg.CourseID " +
                        "JOIN[MSLCatalog].[Group] g ON g.GroupID = cg.GroupID " +
                        "WHERE g.OrgId != c.OrgId AND g.OrgId != 1");
        }

        /// <summary>
        /// Sanitize Learning paths and courses assigned to them.
        /// </summary>
        public async Task SanitizeLearningPathCourseOrganizationRelationshipAsync()
        {
            await this.DbContext.Database.ExecuteSqlCommandAsync("DELETE lpcm FROM [MSLCatalog].[LearningPathCourseMap] lpcm " +
                        "JOIN[MSLCatalog].[Course] c ON " +
                        (ConfigHelper.IsGlobalContentEnabled ? "c.OrgId != 1 AND " : string.Empty) +
                        "c.CourseID = lpcm.CourseID " +
                        "JOIN[MSLCatalog].[LearningPath] lp ON " +
                        (ConfigHelper.IsGlobalContentEnabled ? "lp.OrgId != 1 AND " : string.Empty) +
                        "lp.LearningPathID = lpcm.LearningPathID " +
                        "WHERE lp.OrgId != c.OrgId");
        }

        /// <summary>
        /// Sanitize groups and users assigned to them.
        /// </summary>
        public void SanitizeGroupUserOrganizationRelationship()
        {
            this.DbContext.spOrgSanitizationGroupUser(MigrationBatchSize);
        }

        /// <summary>
        /// Sanitize learning path and users assigned to them.
        /// </summary>
        public void SanitizeLearningPathUserOrganizationRelationship()
        {
            this.DbContext.spOrgSanitizationLearningPathUserActivity(MigrationBatchSize, ConfigHelper.IsGlobalContentEnabled);
        }

        /// <summary>
        /// Sanitize course and users assigned to them.
        /// </summary>
        public void SanitizeCourseUserOrganizationRelationship()
        {
            this.DbContext.spOrgSanitizationCourseUserActivity(MigrationBatchSize, ConfigHelper.IsGlobalContentEnabled);
        }

        /// <inheritdoc />        
        public async Task MigrateCustomProfileFieldOptionsOrValidationLogicAsync(IOrganizationConfigNew orgConfigNewDao)
        {
            string customProfileFieldsJson = this.DbContext.OrganizationConfigNew.FirstOrDefault()?.CustomProfileFields ?? string.Empty;

            if (!string.IsNullOrEmpty(customProfileFieldsJson))
            {
                // since the model object changed, we need to parse as JArray
                var customPFArray = JArray.Parse(customProfileFieldsJson);

                foreach (var customPF in customPFArray)
                {
                    // every profile field data is a json object
                    if (customPF.Type == JTokenType.Object)
                    {
                        var profileFieldType = (ProfileFieldTypes)Enum.Parse(typeof(ProfileFieldTypes), customPF.Value<string>("type"));

                        switch (profileFieldType)
                        {
                            case ProfileFieldTypes.DropdownType:

                            case ProfileFieldTypes.MultiselectType:

                                var possibleValues = customPF.Value<JArray>("possibleValues");
                                GetMigratedSelectTypeOptions(customPF, possibleValues);

                                break;

                            case ProfileFieldTypes.TextfieldType:

                                var validationLogic = customPF.Value<JObject>("validationLogic");
                                GetMigratedValidationLogic(customPF, validationLogic);

                                break;

                            default:
                                var errorMessage = string.Format("Unknown profile field type encountered. This is unexpected. Type: {0}", profileFieldType);
                                logger.LogError(new Exception(errorMessage), LoggerHelper.PrepareLogMessage(new Exception(errorMessage), null, ScenarioTags.MigrateCustomProfileFieldOptionsOrValidationLogic));
                                break;
                        }
                    }
                }

                try
                {
                    // try deserializing the cpf json string to check for json errors while manipulating the same above.
                    var migratedCustomProfileFields = JsonConvert.DeserializeObject<List<ProfileField>>(customPFArray.ToJsonString());

                    var orgConfigNew = await this.DbContext.OrganizationConfigNew.FindAsync(Constants.DefaultOrganizationId);
                    if (orgConfigNew != null)
                    {
                        orgConfigNew.CustomProfileFieldsV3 = JsonConvert.SerializeObject(migratedCustomProfileFields);
                        await this.DbContext.SaveChangesAsync();
                    }
                }
                catch (JsonException ex)
                {
                    logger.LogError(ex, LoggerHelper.PrepareLogMessage(ex, null, ScenarioTags.MigrateCustomProfileFieldOptionsOrValidationLogic));
                }
            }
        }

        /// <inheritdoc />
        public async Task ValidationLogicDataFixAsync()
        {
            var orgConfigNew = await this.DbContext.OrganizationConfigNew.FirstOrDefaultAsync();

            if (orgConfigNew == null)
            {
                return;
            }

            var customProfileFieldsString = orgConfigNew.CustomProfileFieldsV3;

            if (!string.IsNullOrEmpty(customProfileFieldsString))
            {
                var customPFs = JsonConvert.DeserializeObject<List<ProfileField>>(customProfileFieldsString);

                // iterate for each text field type custom PF
                foreach (var customPF in customPFs)
                {
                    if (customPF is TextfieldType textfieldTypeCPF)
                    {
                        var validationLogicList = new List<ValidationLogic>();

                        // if validation logic property is null
                        // set validation logic to empty list
                        if (textfieldTypeCPF.ValidationLogic == null)
                        {
                            textfieldTypeCPF.ValidationLogic = validationLogicList;
                        }
                        else if (textfieldTypeCPF.ValidationLogic.Any())
                        {
                            // remove any null validation logic unit entries in the validation logic list
                            foreach (var validationLogicUnit in textfieldTypeCPF.ValidationLogic)
                            {
                                if (validationLogicUnit != null && !DefaultValidationLogicObject(validationLogicUnit))
                                {
                                    validationLogicList.Add(validationLogicUnit);
                                }
                            }

                            textfieldTypeCPF.ValidationLogic = validationLogicList;
                        }
                    }
                }

                orgConfigNew.CustomProfileFieldsV3 = JsonConvert.SerializeObject(customPFs);
                await this.DbContext.SaveChangesAsync();
            }
        }

        /// <inheritdoc />
        public async Task MigrateMSLearnCourseURLsAsync()
        {
            List<DataAccess.Entities.Course> MSLearnCourses = await this.DbContext.Course
                                                                .Where(c => c.ImportContentType == (int)ImportContentType.MsLearn)
                                                                .ToListAsync();

            for (int index = 0; index < MSLearnCourses.Count(); index++)
            {
                if (!string.IsNullOrWhiteSpace(MSLearnCourses[index].ImportContentURL) && MSLearnCourses[index].ImportContentURL.Contains(Constants.MsLearnPathV1))
                {
                    MSLearnCourses[index].ImportContentURL = MSLearnCourses[index].ImportContentURL.Replace(Constants.MsLearnPathV1, Constants.MsLearnPathV2);
                }

                if (!string.IsNullOrWhiteSpace(MSLearnCourses[index].CourseIconFileURL) && MSLearnCourses[index].CourseIconFileURL.Contains(Constants.MsLearnPathV1))
                {
                    MSLearnCourses[index].CourseIconFileURL = MSLearnCourses[index].CourseIconFileURL.Replace(Constants.MsLearnPathV1, Constants.MsLearnPathV2);
                }
            }

            await this.DbContext.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task<int> MigrateCourseUserEntriesAsync(int offset, int batchSize)
        {
            var spReturnValueParameter = new SqlParameter()
            {
                ParameterName = "@returnValue",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC @returnValue = [MSLCatalog].[spMigrateCourseUserEntries] @offset, @batchSize",
                new SqlParameter("@offset", offset),
                new SqlParameter("@batchSize", batchSize),
                spReturnValueParameter);

            return (int)spReturnValueParameter.Value;
        }
        
        /// <inheritdoc />
        public async Task<int> MigrateCourseCompletionDateAsync(int offset, int batchSize)
        {
            var spReturnValueParameter = new SqlParameter()
            {
                ParameterName = "@returnValue",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC @returnValue = [MSLCatalog].[spRectifyCourseCompletionDate] @offset, @batchSize",
                new SqlParameter("@offset", offset),
                new SqlParameter("@batchSize", batchSize),
                spReturnValueParameter);

            return (int)spReturnValueParameter.Value;
        }

        /// <summary>
        /// For populating the ContentUuid column values
        /// </summary>
        /// <returns>Task</returns>
        public async Task<int> MigrateOfflineContentUuidAsync()
        {
            return await this.DbContext.Database.ExecuteSqlCommandAsync("UPDATE [MSLCatalog].[OfflineContent] set ContentUuid = CourseUuid where ContentUuid is NULL");
        }

        /// <inheritdoc />
        public async Task<int> MigrateUserContactCaseAsync(int offset, int batchSize)
        {
            // TODO
            var spReturnValueParameter = new SqlParameter()
            {
                ParameterName = "@returnValue",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            await this.DbContext.Database.ExecuteSqlCommandAsync(
                "EXEC @returnValue = [MSLCatalog].[spConvertContactToLowerCase] @offset, @batchSize",
                new SqlParameter("@offset", offset),
                new SqlParameter("@batchSize", batchSize),
                spReturnValueParameter);

            return (int)spReturnValueParameter.Value;
        }

        #region Private methods

        /// <summary>
        /// Get migrated options from possible option strings
        /// </summary>
        private void GetMigratedSelectTypeOptions(JToken customPF, JArray possibleValues)
        {
            var migratedPossibleValues = new List<Option>();
            foreach (var value in possibleValues)
            {
                migratedPossibleValues.Add(new Option { Value = value.ToString() });
            }

            customPF["possibleValues"] = JArray.FromObject(migratedPossibleValues);
        }

        /// <summary>
        /// Get migrated validation logic
        /// </summary>
        private void GetMigratedValidationLogic(JToken customPF, JObject validationLogic)
        {
            var migratedValidationLogic = new List<ValidationLogic>();
            migratedValidationLogic.Add(JsonConvert.DeserializeObject<ValidationLogic>(validationLogic.ToJsonString()));

            customPF["validationLogic"] = JArray.FromObject(migratedValidationLogic);
        }

        /// <summary>
        /// Checks whether the validation logic object is set to default values
        /// regex: "", errorMessage: [ { language: "", value: "", description: "" } ] 
        /// </summary>
        private bool DefaultValidationLogicObject(ValidationLogic validationLogicUnit)
        {
            return string.IsNullOrWhiteSpace(validationLogicUnit.Regex)
                    && string.IsNullOrWhiteSpace(validationLogicUnit.AssociationValue)
                    && (validationLogicUnit.ErrorMessages == null || validationLogicUnit.ErrorMessages.Count == 1)
                    && string.IsNullOrWhiteSpace(validationLogicUnit.ErrorMessages[0]?.LanguageCode)
                    && string.IsNullOrWhiteSpace(validationLogicUnit.ErrorMessages[0]?.Value)
                    && string.IsNullOrWhiteSpace(validationLogicUnit.ErrorMessages[0]?.Description);
        }

        #endregion
    }
}
