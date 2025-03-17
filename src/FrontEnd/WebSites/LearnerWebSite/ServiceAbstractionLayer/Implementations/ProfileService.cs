// <copyright file="ProfileService.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Implementations
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using CsvHelper;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.DAL;
    using Microsoft.Learning.Mlx.DAL.Contracts;
    using Microsoft.Learning.Mlx.DAL.Helpers;
    using Microsoft.Learning.Mlx.DAL.Offline;
    using Microsoft.Learning.Mlx.DataAccess.Entities;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using Microsoft.Learning.Mlx.Models.QueueContract;
    using Microsoft.Learning.Mlx.SAL.Async;
    using Microsoft.Learning.Mlx.SAL.Async.Operations;
    using Microsoft.Learning.Mlx.SAL.Helpers;
    using Microsoft.Learning.Mlx.SAL.Interfaces;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Class ProfileServiceInternal
    /// </summary>
    /// <seealso cref="IProfileService" />
    public class ProfileService : IProfileService
    {
        /// <summary>
        /// Logger.
        /// </summary>
        private readonly ILogger<ProfileService> logger;

        /// <summary>
        /// Private instance of the injected DataAccessFactory
        /// </summary>
        private readonly IDataAccessFactory dataAccessFactory;

        /// <summary>
        /// The common task helper
        /// </summary>
        private readonly CommonTaskHelper commonTaskHelper;

        /// <summary>
        /// Instance of SecureAccessHelper
        /// </summary>
        private readonly SecureAccessHelper secureAccessHelper;

        /// <summary>
        /// Private instance of the injected AsyncOperationOrchestrator
        /// </summary>
        private readonly AsyncOperationOrchestrator asyncOrchestrator;

        /// <summary>
        /// Instance of LearnerSmartGroupMembershipUpdateAsyncProcessor class.
        /// </summary>
        private readonly LearnerSmartGroupMembershipUpdateAsyncProcessor learnerSmartGroupMembershipUpdateAsyncProcessor;

        /// <summary>
        /// Instance of CourseNotificationGenerationAsyncProcessor class.
        /// </summary>
        private readonly CourseNotificationGenerationAsyncProcessor courseNotificationGenerationAsyncProcessor;

        /// <summary>
        /// Instance of CertificateServiceInternal class.
        /// </summary>
        private readonly ICertificateServiceInternal certificateServiceInternal;

        /// <summary>
        /// Org setting Async processor
        /// </summary>
        private readonly OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess;

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileService"/> class.
        /// </summary>
        /// <param name="logger">The logger.</param>
        /// <param name="dataAccessFactory">The data access factory.</param>
        /// <param name="commonTaskHelper">The common task helper.</param>
        /// <param name="secureAccessHelper">The secure access helper.</param>
        /// <param name="asyncOrchestrator">Async Operation Orchestrator</param>
        /// <param name="learnerSmartGroupMembershipUpdateAsyncProcessor">Instance of LearnerSmartGroupMembershipUpdateAsyncProcessor class.</param>
        /// <param name="courseNotificationGenerationAsyncProcessor">Instance of CourseNotificationGenerationAsyncProcessor class.</param>
        /// <param name="certificateServiceInternal">Instance of CertificateServiceInternal class.</param>
        /// <param name="orgSettingSyncAsyncProcess">Instance of org setting Sync processor</param>
        public ProfileService(
            ILogger<ProfileService> logger, 
            IDataAccessFactory dataAccessFactory, 
            CommonTaskHelper commonTaskHelper, 
            SecureAccessHelper secureAccessHelper, 
            AsyncOperationOrchestrator asyncOrchestrator, 
            LearnerSmartGroupMembershipUpdateAsyncProcessor learnerSmartGroupMembershipUpdateAsyncProcessor, 
            CourseNotificationGenerationAsyncProcessor courseNotificationGenerationAsyncProcessor, 
            ICertificateServiceInternal certificateServiceInternal,
            OrgSettingSyncAsyncProcess orgSettingSyncAsyncProcess)
        {
            this.logger = logger;
            this.dataAccessFactory = dataAccessFactory;
            this.commonTaskHelper = commonTaskHelper;
            this.secureAccessHelper = secureAccessHelper;
            this.asyncOrchestrator = asyncOrchestrator;
            this.learnerSmartGroupMembershipUpdateAsyncProcessor = learnerSmartGroupMembershipUpdateAsyncProcessor;
            this.courseNotificationGenerationAsyncProcessor = courseNotificationGenerationAsyncProcessor;
            this.certificateServiceInternal = certificateServiceInternal;
            this.orgSettingSyncAsyncProcess = orgSettingSyncAsyncProcess;
        }

        /// <inheritdoc/>
        public async Task<List<ProfileField>> GetUserProfileAsync(int orgId, int userId, MlxUser callingUser, bool isSuperAdminOrGroupAdmin, string userContact = "")
        {
            bool shouldMaskInputFields = ConfigHelper.IsProfileFieldsMaskEnabled && callingUser.Id != userId;

            MLXUser user = default;
            IUser userDAO = this.dataAccessFactory.GetUserInstance();

            // User is cached based on contact
            if (!string.IsNullOrWhiteSpace(userContact))
            {
                user = await userDAO.GetAsync(userContact);
            }
            else
            {
                user = userDAO.Get(userId);
            }

            // At this point userPFUs contains stand ProfileFields + their respective values.
            var userPFUs = CreateAndPopulateStandardProfileFieldUnits(user);

            // Add custom ProfileFields and their respective values to userPFUs.
            userPFUs.AddRange(await CreateAndPopulateCustomProfileFieldUnitsAsync(orgId, user));

            // Filter out hidden fields in case user is not admin.
            userPFUs = ProfileServiceHelper.RemoveHiddenProfileFields(userPFUs, isSuperAdminOrGroupAdmin);

            // Mask profile fields in case profile data is for a different user.
            if (shouldMaskInputFields)
            {
                userPFUs = ProfileServiceHelper.MaskProfileFields(userPFUs);
            }

            return userPFUs.OrderBy(pfu => pfu.DisplayOrder).ToList();
        }

        /// <inheritdoc/>
        public async Task<List<ProfileField>> UpdateUserProfileAsync(int orgId, string languageCode, int userId, List<ProfileField> newProfileFieldValues, MlxUser callingUser, bool isSuperAdminOrGroupAdmin)
        {
            MlxUser newUser = new MlxUser() { Id = userId };
            var currentProfileFields = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetProfileFieldsAsync(orgId, ServiceHelper.GetUniqueIdName());

            IUser userDAO = this.dataAccessFactory.GetUserInstance();            
            MLXUser existingUser = userDAO.Get(userId);

            // Find standard ProfileFields -> update corresponding values in newUser
            PopulateUserStandardProfileFields(newProfileFieldValues, existingUser, newUser);

            // Find custom ProfileFields -> populate corresponding values in MLXUser.CustomProfileFields
            // Check if all the mandatory fields are filled. Mark is complete to true.
            (JObject userCPFValues, JObject userUpdatedCPFValues) = await PopulateUserCustomProfileFieldsAsync(orgId, languageCode, newProfileFieldValues, existingUser, isSuperAdminOrGroupAdmin);

            bool? isExistingProfileComplete = existingUser.IsComplete;

            userDAO.UpdateProfileV2(existingUser.EmailAddress, newUser, JsonConvert.SerializeObject(userCPFValues));

            // if admin and user's name changes, mark user's certifcates for regeneration
            if (isSuperAdminOrGroupAdmin && (newUser.FirstName != existingUser.FirstName || newUser.LastName != existingUser.LastName))
            {
                await certificateServiceInternal.MarkAllCertificatesDirtyForUserAsync(userId);
            }

            LearnerSmartGroupMembershipUpdateMessage learnerSmartGroupMembershipUpdateMessage = new LearnerSmartGroupMembershipUpdateMessage
            {
                CallerId = callingUser.Id,
                UserId = userId,
                UpdatedCPFValues = userUpdatedCPFValues,
                CurrentCPFValues = currentProfileFields
            };

            await asyncOrchestrator.ProcessAsync(learnerSmartGroupMembershipUpdateAsyncProcessor, learnerSmartGroupMembershipUpdateMessage, AsyncTaskActionType.LearnerSmartGroupMembershipUpdate);

            // generate notifications corresponding to all published auto enroll courses in the system when the user first completes profile
            if (isExistingProfileComplete != true)
            {
                // Get the list of published auto enroll courses in system
                ICourse courseDataAccess = dataAccessFactory.GetCourseInstance();
                List<CourseInfo> publishedAutoCourses = courseDataAccess.GetPublishedAutoEnrollCourses();
                List<int> userIdList = new List<int> { userId };

                // Generate notification for published auto enroll courses in system for the user
                CourseNotificationGenerationMessage courseNotificationGenerationMessage = new CourseNotificationGenerationMessage
                {
                    CallerId = callingUser.Id,
                    UserIds = userIdList,
                    Courses = publishedAutoCourses,
                    Message = LocResources.GlobalResource.NotificationMessage1,
                    CourseRegistrationFlow = (byte)CourseRegistrationFlow.OpenToAll
                };

                await asyncOrchestrator.ProcessAsync(courseNotificationGenerationAsyncProcessor, courseNotificationGenerationMessage, AsyncTaskActionType.CourseNotificationGeneration);
            }

            return await GetUserProfileAsync(orgId, userId, callingUser, isSuperAdminOrGroupAdmin);
        }

        /// <inheritdoc/>
        public Task<List<ProfileField>> GetCustomProfileFieldsAsync(int orgId)
        {
            return this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);
        }

        /// <inheritdoc/>
        public async Task<List<ProfileField>> UpsertCustomProfileFieldsAsync(int orgId, List<ProfileField> requestCPFs, MlxUser caller, HashSet<string> userRoles)
        {
            // ProfileField.Name and ProfileField.DisplayOrder validation:
            ValidateProfileFields(requestCPFs);

            // Get existing current custom ProfileFields.
            // Get added, updated and deleted ProfileFields.
            // Added case: if mapping id is missing or 0 in new ProfileFields.
            // Updated case: if mapping id is present in both the lists, Existing profile field and new ProfileFields.
            // Deleted case: if mapping id is present in existing ProfileFields but is missing from new ProfileFields.
            var existingCPFs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);

            // Get list of deleted ProfileFields.
            var deletedCPFs = this.GetDeletedCustomProfileFields(existingCPFs, requestCPFs);

            // Get list of updated ProfileFields.
            var updatedCPFs = await this.GetUpdatedCustomProfileFieldsAsync(existingCPFs, requestCPFs, secureAccessHelper);

            // Get list of newly added ProfileFields.
            var addedCPFs = await this.GetAddedCustomProfileFieldsAsync(requestCPFs);

            // Validate dependent profile field options
            ProfileServiceValidationHelper.ValidateDependentCustomProfileFields(logger, requestCPFs);

            await this.dataAccessFactory.GetOrganizationConfigNewInstance().UpdateCustomProfileFieldsAsync(orgId, ProfileServiceHelper.ToDataLayerProfileField(logger, requestCPFs));

            if (updatedCPFs.Count > 0)
            {
                List<string> updatedProfileFields = updatedCPFs.Select(x => x.Name).ToList().SelectMany(x => x).ToList().Where(x => x.IsDefault.Equals(true)).Select(x => x.Value).ToList();
                commonTaskHelper.LogOperationInAuditLog(caller.Id, orgId, "Update Custom Profile Fields", "UpdateCustomProfileFields", updatedProfileFields.ToJsonString());
            }

            if (addedCPFs.Count > 0)
            {
                List<string> addedProfileFields = addedCPFs.Select(x => x.Name).ToList().SelectMany(x => x).ToList().Where(x => x.IsDefault.Equals(true)).Select(x => x.Value).ToList();
                commonTaskHelper.LogOperationInAuditLog(caller.Id, orgId, "Add Custom Profile Fields", "AddCustomProfileFields", addedProfileFields.ToJsonString());
            }

            if (deletedCPFs.Count > 0)
            {
                List<string> deletedProfileFields = deletedCPFs.Select(x => x.Name).ToList().SelectMany(x => x).ToList().Where(x => x.IsDefault.Equals(true)).Select(x => x.Value).ToList();
                commonTaskHelper.LogOperationInAuditLog(caller.Id, orgId, "Delete Custom Profile Fields", "DeleteCustomProfileField", deletedProfileFields.ToJsonString());
            }

            // update the org setting sync blob file for Offline Sync
            _ = orgSettingSyncAsyncProcess.UploadOrgBrandingDataToBlobAsync();

            return await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);
        }

        /// <inheritdoc/>
        public async Task<ListOptions> ListCustomProfileFieldsOptionsAsync(
            int orgId,
            int mappingId,
            int skipToken = 0,
            int pageSize = 10,
            string associationValue = default)
        {
            var listOptions = new ListOptions();

            var customPFs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);
            var customPF = customPFs.FirstOrDefault(cpf => cpf.MappingId == mappingId);

            // Validate mapping id
            if (customPF == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMappingIdNotFound, mappingId));
            }

            // Check if profile field type at 'mappingId' is select type
            if (!(customPF is SelectType selectType))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFUnsupportedOperationOnProfileFieldType, customPF.Type));
            }

            // if select type field is a dependent field
            // and association value is not passed in request, send bad request
            if (selectType.TopLevelMappingId != 0 && string.IsNullOrWhiteSpace(associationValue))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorCPFAssociationValueNotSpecified);
            }

            // filter possible values based on association value
            // for non-dependent field, association value for all options will be null
            // so all options are received.
            var options = selectType.PossibleValues.Where(x => x.AssociationValue == associationValue);

            // project the options' value and return in response
            listOptions.Value = options.Skip(skipToken).Take(pageSize).Select(x => x.Value).ToList();

            skipToken += pageSize;

            // check if the option count after filtering the values based on association value
            // is greater than skip token
            if (skipToken >= options.Count())
            {
                listOptions.NextPageLink = null;
            }
            else
            {
                listOptions.NextPageLink = string.Concat("?skipToken=", skipToken, "&pageSize=", pageSize);
            }

            return listOptions;
        }

        /// <inheritdoc/>
        public async Task<(string, byte[])> CustomProfileFieldsOptionsCsvFileAsync(int orgId, int mappingId)
        {
            byte[] content = null;
            string fileName = "sample-options-file.csv";

            using var memoryStream = new MemoryStream();
            using var streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
            using var csvWriter = new CsvWriter(streamWriter, CultureInfo.InvariantCulture);

            var records = new List<OptionsCSV>();
            bool isDependentProfileField = false;

            if (mappingId > 0)
            {
                // Fetch custom profile fields
                var cpfs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);

                // Check if mapping id exists. Else throw exception.
                var cpf = cpfs.FirstOrDefault(cpf => cpf.MappingId == mappingId);
                if (cpf == null)
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorCPFMappingIdNotFound, mappingId));
                }

                fileName = cpf.Name[0].Value + "-options-file.csv";

                // if any other type than select type, request is invalid
                if (!(cpf is SelectType st))
                {
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorCPFUnsupportedOperationOnProfileFieldType, cpf.Type));
                }

                foreach (var option in st.PossibleValues)
                {
                    OptionsCSV optionRecord = new OptionsCSV(option);
                    records.Add(optionRecord);
                }

                isDependentProfileField = st.TopLevelMappingId != 0;
            }

            // Return empty csv file with headers. In case options file is requested
            // for a CPF which has not been yet save on the server. That is mappingId <= 0.
            csvWriter.Context.RegisterClassMap(new OptionsCsvMap(isDependentProfileField));
            csvWriter.WriteRecords(records);
            await csvWriter.FlushAsync();
            content = memoryStream.ToArray();
            return (fileName, content);
        }

        /// <inheritdoc/>
        public async Task<List<string>> SearchSelectTypeProfileFieldOptionsAsync(
            int orgId,
            int mappingId,
            string query,
            int resultCount = 10,
            string associationValue = default)
        {
            var customPFs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);
            var customPF = customPFs.FirstOrDefault(cpf => cpf.MappingId == mappingId);

            // Validate mapping id
            if (customPF == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMappingIdNotFound, mappingId));
            }

            if (!(customPF is SelectType selectType))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFUnsupportedOperationOnProfileFieldType, customPF.Type));
            }

            // if select type field is a dependent field
            // and association value is not passed in request, send bad request
            if (selectType.TopLevelMappingId != 0 && string.IsNullOrWhiteSpace(associationValue))
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorCPFAssociationValueNotSpecified);
            }

            // filter possible values based on association value
            // for non-dependent field, association value for all options will be null
            // so all options are received.
            IEnumerable<string> results = selectType.OptionsTrieMap.ValuesBy(query.ToLower())
                                                                   .Where(x => x.AssociationValue == associationValue)
                                                                   .Select(x => x.Value);

            return results.Take(resultCount).ToList();
        }

        /// <inheritdoc/>
        public List<StandardFormat> DataTypeStandardFormats(string dataType)
        {
            var standardFormats = new List<StandardFormat>();
            switch (dataType)
            {
                case "Date":
                    standardFormats.Add(new StandardFormat()
                    {
                        Format = "DD/MM/YYYY",
                        ValidationRegex = Constants.DateDDMMYYYRegex,
                    });
                    break;

                case "Numerals":
                    standardFormats.Add(new StandardFormat()
                    {
                        Format = "Numerals",
                        ValidationRegex = Constants.Numerals0To9AnyNumberRegex,
                    });
                    break;

                default:
                    throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorCPFUnknownDataType, dataType));
            }

            return standardFormats;
        }

        #region Get User Profile Methods

        /// <summary>
        /// Creates standard profile fields from User entity.
        /// </summary>
        public List<ProfileField> CreateAndPopulateStandardProfileFieldUnits(MLXUser user)
        {
            // Standard ProfileFields
            List<ProfileField> standardPFs = this.dataAccessFactory.GetOrganizationConfigNewInstance().GetStandardProfileFields(ServiceHelper.GetUniqueIdName());

            var standardPFUnits = new List<ProfileField>();

            foreach (ProfileField spf in standardPFs)
            {
                // Since all the StandardProfileFields are of type TextfieldType
                // Casting directly
                var pfu = new TextfieldUnit((TextfieldType)spf);

                // Populate StandardProfileFieldUnit with corresponding values from MLXUser properties.
                switch (spf.MappingId)
                {
                    case Constants.FirstNameMappingId:
                        pfu.Value = user.FirstName;
                        break;

                    case Constants.LastNameMappingId:
                        pfu.Value = user.LastName;
                        break;

                    case Constants.EmailAddressMappingId:
                        pfu.Value = user.EmailAddress;
                        break;

                    case Constants.ProfilePicUrlMappingId:
                        pfu.Value = secureAccessHelper.GetBlobSasUri(user.ProfilePicUrl);
                        break;

                    case Constants.PrivacyTermsMappingId:
                        pfu.Value = GetPrivacyTerms(user.OrganizationID);
                        break;
                }

                standardPFUnits.Add(pfu);
            }

            return standardPFUnits;
        }

        /// <summary>
        /// Fetch CustomProfileFields and their corresponding values from MLXUser.CustomProfileFields.
        /// Create and populate ProfileFieldUnits with CustomProfileFields and their respective values.
        /// </summary>
        public async Task<List<ProfileField>> CreateAndPopulateCustomProfileFieldUnitsAsync(int orgId, MLXUser user)
        {
            // Custom ProfileFields created by admin for an organization.
            List<ProfileField> customPFs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);
            var customPFUnits = new List<ProfileField>();
            JObject userCPFValues = new JObject();

            // If user custom ProfileFields property have values stored.
            // Else we will work with default JObject.
            // For each CustomProfileField we will be missing corresponding value.
            //      When value is missing we will create a ProfileFieldUnit with default value.
            if (!string.IsNullOrWhiteSpace(user.CustomProfileFields))
            {
                userCPFValues = JObject.Parse(user.CustomProfileFields);
            }

            foreach (var cpf in customPFs)
            {
                // Check if MLXUser.CustomProfileFields has corresponding CustomProfileField value populated.
                JToken token = userCPFValues[cpf.MappingId.ToString()];

                string associationValue = default;

                if (customPFs.Any(x => x.MappingId == cpf.TopLevelMappingId))
                {
                    associationValue = TokenIsNotNull(token) && token.ToString() != string.Empty ? userCPFValues[cpf.TopLevelMappingId.ToString()].ToString() : null;
                }

                // CustomProfileField is present and has a value assigned to it.
                // If customProfileField is present and has a value assigned to it.
                //      Create new profile field object of appropriate type and populate it using Type class object and value(s)
                // Else fall back to default value.
                switch (cpf)
                {
                    case TextfieldType tft:

                        TextfieldUnit tfu;
                        tfu = TokenIsNotNull(token) && token.ToString() != string.Empty
                            ? new TextfieldUnit(tft, token.ToString())
                            : new TextfieldUnit(tft, tft.DefaultValue);

                        try
                        {
                            tft.ValidateValue(tfu.Value, associationValue);
                        }
                        catch (Exception)
                        {
                            tfu.Value = default;
                        }

                        customPFUnits.Add(tfu);
                        break;

                    case DropdownType ddt:

                        DropdownUnit ddu;
                        ddu = TokenIsNotNull(token) && token.ToString() != string.Empty
                        ? new DropdownUnit(ddt, token.ToString())
                        : new DropdownUnit(ddt);

                        try
                        {
                            ddt.ValidateValue(ddu.Value, associationValue);
                        }
                        catch (Exception)
                        {
                            ddu.Value = default;
                        }

                        customPFUnits.Add(ddu);

                        break;

                    case MultiselectType mst:

                        MultiselectUnit msu;
                        msu = new MultiselectUnit(mst);

                        if (TokenIsNotNull(token) && token.Type != JTokenType.Null && token.ToString() != string.Empty)
                        {
                            var values = JsonConvert.DeserializeObject<List<string>>(token.ToString());
                            var validSelectedValues = new List<string>();

                            foreach (var value in values)
                            {
                                try
                                {
                                    mst.ValidateValues(JsonConvert.SerializeObject(new string[] { value }), associationValue);
                                    validSelectedValues.Add(value);
                                }
                                catch (Exception)
                                {
                                }
                            }

                            msu.Values = validSelectedValues;
                        }

                        customPFUnits.Add(msu);

                        break;
                }
            }

            return customPFUnits;
        }

        /// <summary>
        /// Gets organization privacy terms.
        /// </summary>
        [ExcludeFromCodeCoverage]
        public string GetPrivacyTerms(int organizationId)
        {
            // Get the org setting for this org
            OrganizationSetting orgSetting = this.dataAccessFactory.GetOrganizationInstance().GetOrganizationSettings(organizationId);
            return orgSetting.PrivacyTerms;
        }

        #endregion Get User Profile Methods

        #region Update User Profile Methods

        /// <summary>
        /// Updated standard profile fields of existing user
        /// </summary>
        [ExcludeFromCodeCoverage]
        public void PopulateUserStandardProfileFields(List<ProfileField> profileFieldUnits, MLXUser existingUser, MlxUser updatedUser)
        {
            // Standard ProfileFields units.
            PopulateUserEmailAddress(profileFieldUnits, existingUser, updatedUser);
            PopulateUserFirstName(profileFieldUnits, existingUser, updatedUser);
            PopulateUserLastName(profileFieldUnits, existingUser, updatedUser);
        }

        /// <summary>
        /// Updated user email address.
        /// </summary>
        public void PopulateUserEmailAddress(List<ProfileField> profileFieldUnits, MLXUser existingUser, MlxUser newUser)
        {
            var emailAddressPF = profileFieldUnits.Where(pfu => pfu.MappingId == Constants.EmailAddressMappingId).FirstOrDefault();
            if (emailAddressPF == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, ServiceHelper.GetUniqueIdName()));
            }
            else
            {
                var emailAddressPFU = emailAddressPF as TextfieldUnit;
                ProfileServiceValidationHelper.MandatoryProfileFieldCheck(emailAddressPF.Mandatory, emailAddressPFU.Value, ServiceHelper.GetUniqueIdName());

                // TODO: Needs to be removed after Offline Identity has been developed.
                if (!ConfigHelper.HubDevice)
                {
                    if (!emailAddressPFU.Masked)
                    {
                        ProfileServiceValidationHelper.EditableProfileFieldCheck(false, emailAddressPF.Editable, existingUser.EmailAddress, emailAddressPFU.Value, ServiceHelper.GetUniqueIdName());
                    }
                }

                if (emailAddressPFU.Masked)
                {
                    newUser.EmailAddress = existingUser.EmailAddress;
                }
                else
                {
                    newUser.EmailAddress = emailAddressPFU.Value;
                }
            }
        }

        /// <summary>
        /// Updated user first name.
        /// </summary>
        public void PopulateUserFirstName(List<ProfileField> profileFieldUnits, MLXUser existingUser, MlxUser newUser)
        {
            var firstNamePF = profileFieldUnits.Where(pfu => pfu.MappingId == Constants.FirstNameMappingId).FirstOrDefault();
            if (firstNamePF == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, Constants.FirstName));
            }
            else
            {
                var firstNamePFU = firstNamePF as TextfieldUnit;
                ProfileServiceValidationHelper.MandatoryProfileFieldCheck(firstNamePF.Mandatory, firstNamePFU.Value, AppConstants.FirstNameProfileField);

                if (firstNamePFU.Masked)
                {
                    newUser.FirstName = existingUser.FirstName;
                }
                else
                {
                    newUser.FirstName = firstNamePFU.Value;
                }
            }
        }

        /// <summary>
        /// Updated user last name.
        /// </summary>
        public void PopulateUserLastName(List<ProfileField> profileFieldUnits, MLXUser existingUser, MlxUser newUser)
        {
            var lastNamePF = profileFieldUnits.Where(pfu => pfu.MappingId == Constants.LastNameMappingId).FirstOrDefault();
            if (lastNamePF == null)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, Constants.LastName));
            }
            else
            {
                var lastNamePFU = lastNamePF as TextfieldUnit;
                ProfileServiceValidationHelper.MandatoryProfileFieldCheck(lastNamePF.Mandatory, lastNamePFU.Value, Constants.LastName);
                if (lastNamePFU.Masked)
                {
                    newUser.LastName = existingUser.LastName;
                }
                else
                {
                    newUser.LastName = lastNamePFU.Value;
                }
            }
        }

        /// <summary>
        /// Updates user custom profile field values.
        /// </summary>
        public async Task<(JObject, JObject)> PopulateUserCustomProfileFieldsAsync(
            int orgId,
            string languageCode,
            List<ProfileField> newProfileFieldValues,
            MLXUser existingUser,
            bool isAdmin)
        {
            // Current custom profile fields.
            List<ProfileField> customPFs = await this.dataAccessFactory.GetOrganizationConfigNewInstance().GetCustomProfileFieldsAsync(orgId);

            // Custom ProfileFields units. Sent as part of request.
            List<ProfileField> newCPFValues = newProfileFieldValues.Where(pfu => pfu.MappingId > 0).ToList();

            // Current custom profile field values. As fetched from MLXUser.CustomProfileFields.
            JObject existingCPFValues = new JObject();

            // Object to keep track of updated profile fields. Will be used later in smart group flow.
            JObject updatedCPFValuesTracker = new JObject();

            // If user custom ProfileFields property have values stored.
            // Else we will work with default JObject.
            // For each CustomProfileField we will be missing corresponding value.
            //      When value is missing we will create a ProfileFieldUnit with default value.
            if (!string.IsNullOrWhiteSpace(existingUser.CustomProfileFields))
            {
                existingCPFValues = JObject.Parse(existingUser.CustomProfileFields);
            }

            foreach (ProfileField newCPFValue in newCPFValues)
            {
                ProfileField existingCPF = customPFs.FirstOrDefault(cpf => cpf.MappingId == newCPFValue.MappingId);
                if (existingCPF == null)
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMappingIdNotFound, newCPFValue.MappingId));
                }

                // get association value from the list of values specified in the request
                // if the field in independent, the association value will be null and it will filter out the values correctly
                string associationValue = (newCPFValues.FirstOrDefault(cpf => cpf.MappingId == newCPFValue.TopLevelMappingId) as DropdownUnit)?.Value ?? null;

                // Check if normal user is trying to update a hidden field.
                ProfileServiceValidationHelper.HiddenProfileFieldCheck(existingCPF.Hidden, isAdmin);
                existingCPFValues.TryGetValue(existingCPF.MappingId.ToString(), out JToken token);
                switch (newCPFValue)
                {
                    case TextfieldUnit newTFValue:
                        var existingTFValue = ProfileServiceHelper.JTokenToString(token);
                        if (!newCPFValue.Masked)
                        {
                            PopulateUserTextfieldTypeCustomProfileFieldValues(
                                languageCode,
                                existingCPF,
                                newTFValue,
                                existingTFValue,
                                existingCPFValues,
                                updatedCPFValuesTracker,
                                isAdmin,
                                associationValue);
                        }

                        break;

                    case DropdownUnit newDDValue:
                        var existingDDValue = ProfileServiceHelper.JTokenToString(token);
                        if (!newCPFValue.Masked)
                        {
                            PopulateUserDropdownTypeCustomProfileFieldValues(
                                existingCPF,
                                newDDValue,
                                existingDDValue,
                                existingCPFValues,
                                updatedCPFValuesTracker,
                                isAdmin,
                                associationValue);
                        }

                        break;

                    case MultiselectUnit newMSValue:
                        var existingMSValues = ProfileServiceHelper.JTokenToListOfString(token);
                        if (!newCPFValue.Masked)
                        {
                            PopulateUserMultiselectTypeCustomProfileFieldValues(
                                existingCPF,
                                newMSValue,
                                existingMSValues,
                                existingCPFValues,
                                updatedCPFValuesTracker,
                                isAdmin,
                                associationValue);
                        }

                        break;

                    default:
                        var errMsg = string.Format("Unknown custom profile unit encountered. This should never happen. Type: {0}", newCPFValue.Type);
                        logger.LogError(new Exception(errMsg), LoggerHelper.PrepareLogMessage(new Exception(errMsg), null, ScenarioTags.CustomProfileAdminUpdate));
                        break;
                }
            }

            return (existingCPFValues, updatedCPFValuesTracker);
        }

        #endregion Update User Profile Methods

        #region Create/Update Custom Profile Fields Private Methods

        /// <summary>
        /// Check if JToken value corresponding to user input value is valid non-null token
        /// </summary>
        /// <param name="token">The JToken object representing the user entered/selected value</param>
        /// <returns>true if the token is not null</returns>
        private bool TokenIsNotNull(JToken token)
        {
            return token != null && token.Type != JTokenType.Null;
        }

        /// <summary>
        /// ProfileField.Name and ProfileField.DisplayOrder validation
        /// 1. Check total count of custom PF not more than 15
        /// 2. For each custom PF validate:
        ///     a. Unique mapping Id
        ///     b. Properly formatted name + name uniqueness
        ///     c. Unique display order within allowed bounds (total count of custom PF + standard PF)
        /// </summary>
        /// <param name="requestCPFs">List of ProfileFields.</param>
        private void ValidateProfileFields(List<ProfileField> requestCPFs)
        {
            // maximum allowed additional profile fields is 15
            ProfileServiceValidationHelper.ValidateMaximumCustomProfileFieldsCount(requestCPFs);

            var standardPFs = this.dataAccessFactory.GetOrganizationConfigNewInstance().GetStandardProfileFields(ServiceHelper.GetUniqueIdName());

            // Creating a dictionary to store language codes(keys) and corresponding names(values) of ProfileFields.
            // Eg: If we have 3 PFs "City", "Phone Number"and "Age" all the PF names localized for
            // 'en-US' will be stored like [en-US] -> ["City", "Phone Number", "Age"].
            // For each language code if a ProfileField is found to have same name as an existing profile field error will be raised.
            // TODO: Qasim:- Find a way to get localized strings of standard ProfileFiled names stored in the language localization files.
            // Right now only supporting [en-US].
            // 'var namesMap' should be populated with standard ProfileFields for all the supported languages.
            // So that once we check for duplicate names it will consider default ProfileField.Names as well.
            var namesMap = ProfileServiceValidationHelper.GetProfileFieldNamesSet(standardPFs);

            // Tracked to track display order of custom ProfileFields.
            bool[] displayOrdersTracker = new bool[requestCPFs.Count()];

            List<int> mappingIdTracker = new List<int>();

            foreach (var requestCPF in requestCPFs)
            {
                ProfileServiceValidationHelper.ValidatedMappingIds(requestCPF, mappingIdTracker);

                ProfileServiceValidationHelper.ValidateProfileFieldName(requestCPF, namesMap);

                ProfileServiceValidationHelper.ValidateDisplayOrder(requestCPF, standardPFs.Count, requestCPFs.Count, displayOrdersTracker);
            }
        }

        /// <summary>
        /// Updates users textfield type custom profile field values.
        /// </summary>
        private void PopulateUserTextfieldTypeCustomProfileFieldValues(
            string languageCode,
            ProfileField existingCPF,
            TextfieldUnit newTFValue,
            string existingTFValue,
            JObject existingCPFValues,
            JObject updatedCPFValuesTracker,
            bool isAdmin,
            string associationValue = default)
        {
            // properties validation
            ProfileServiceValidationHelper.CustomProfileFieldTypeUpdateCheck(existingCPF.Type, ProfileFieldTypes.TextfieldType, existingCPF.Name[0].Value);
            ProfileServiceValidationHelper.MandatoryProfileFieldCheck(existingCPF.Mandatory, newTFValue.Value, existingCPF.Name[0].Value);
            ProfileServiceValidationHelper.EditableProfileFieldCheck(isAdmin, existingCPF.Editable, existingTFValue, newTFValue.Value, existingCPF.Name[0].Value);

            // values validations
            ProfileServiceValidationHelper.TextfieldValueValidation(newTFValue.Value, (TextfieldType)existingCPF, languageCode, associationValue);

            // Existing value and updated value.
            ProfileServiceHelper.TrackProfileFieldValueChange(updatedCPFValuesTracker, newTFValue.MappingId, existingTFValue, newTFValue.Value);

            existingCPFValues[newTFValue.MappingId.ToString()] = newTFValue.Value;
        }

        /// <summary>
        /// Updates users dropdown type custom profile field values.
        /// </summary>
        private void PopulateUserDropdownTypeCustomProfileFieldValues(
            ProfileField existingCPF,
            DropdownUnit newDDUValue,
            string existingDDValue,
            JObject existingCPFValues,
            JObject updatedCPFValuesTracker,
            bool isAdmin,
            string associationValue = default)
        {
            // properties validation
            ProfileServiceValidationHelper.CustomProfileFieldTypeUpdateCheck(existingCPF.Type, ProfileFieldTypes.DropdownType, existingCPF.Name[0].Value);
            ProfileServiceValidationHelper.MandatoryProfileFieldCheck(existingCPF.Mandatory, newDDUValue.Value, newDDUValue.Name[0].Value);
            ProfileServiceValidationHelper.EditableProfileFieldCheck(isAdmin, existingCPF.Editable, existingDDValue, newDDUValue.Value, newDDUValue.Name[0].Value);

            // values validations
            ProfileServiceValidationHelper.ValidValueCheck(((DropdownType)existingCPF).OptionsTrieMap, newDDUValue.Value);
            ProfileServiceValidationHelper.ValidateAssociationValue(((DropdownType)existingCPF).OptionsTrieMap, newDDUValue.Value, associationValue);

            // Existing value and updated value.
            ProfileServiceHelper.TrackProfileFieldValueChange(updatedCPFValuesTracker, newDDUValue.MappingId, existingDDValue, newDDUValue.Value);

            existingCPFValues[newDDUValue.MappingId.ToString()] = newDDUValue.Value;
        }

        /// <summary>
        /// Updates users multiselect type custom profile field values.
        /// </summary>ErrorResource.ErrorCPF
        private void PopulateUserMultiselectTypeCustomProfileFieldValues(
            ProfileField existingCPF,
            MultiselectUnit newMSValue,
            List<string> existingMSValues,
            JObject existingCPFValues,
            JObject updatedCPFValuesTracker,
            bool isAdmin,
            string associationValue = default)
        {
            // properties validation
            ProfileServiceValidationHelper.CustomProfileFieldTypeUpdateCheck(existingCPF.Type, ProfileFieldTypes.MultiselectType, existingCPF.Name[0].Value);
            ProfileServiceValidationHelper.MandatoryProfileFieldCheck(existingCPF.Mandatory, newMSValue.Values, newMSValue.Name[0].Value);
            ProfileServiceValidationHelper.EditableProfileFieldCheck(isAdmin, existingCPF.Editable, existingMSValues, newMSValue.Values, newMSValue.Name[0].Value);

            // values validations
            ProfileServiceValidationHelper.ValidValuesCheck(((MultiselectType)existingCPF).OptionsTrieMap, newMSValue.Values);
            ProfileServiceValidationHelper.ValidateAssociationValues(((MultiselectType)existingCPF).OptionsTrieMap, newMSValue.Values, associationValue);

            // Existing value and updated value.
            ProfileServiceHelper.TrackProfileFieldValuesChange(updatedCPFValuesTracker, newMSValue.MappingId, existingMSValues, newMSValue.Values);

            // In case of null value in updatedMSU.Values JsonConvert.SerializeObject converts it to a string 'null' value not actual null.
            if (newMSValue.Values == null)
            {
                existingCPFValues[newMSValue.MappingId.ToString()] = null;
            }
            else
            {
                existingCPFValues[newMSValue.MappingId.ToString()] = JArray.FromObject(newMSValue.Values);
            }
        }

        /// <summary>
        /// Added case: if mapping id is equal to 0 in new custom ProfileFields.
        /// Generate mapping ids for new custom ProfileFields.
        /// Populate possible values for all the custom profile field of selectType.
        /// </summary>
        private async Task<List<ProfileField>> GetAddedCustomProfileFieldsAsync(List<ProfileField> requestCPFs)
        {
            var organizationConfigNewDao = this.dataAccessFactory.GetOrganizationConfigNewInstance();
            var addedCPFs = new List<ProfileField>();

            // we iterate through the requestCPF List as all changes to be done in-situ
            foreach (var requestCPF in requestCPFs)
            {
                // associated profile fields will have mappingId as -x
                // regular profile fields will have mappingId as 0
                // this is done to set the associated mapping id field in the top level profile field
                // and maintain the relationship.
                if (requestCPF.MappingId <= 0)
                {
                    int nextMappingId = organizationConfigNewDao.GetNextMappingId();

                    // if current processed CPF is a dependency on another CPF,
                    // fill the topLevelMappingId with next mappingId generated here
                    foreach (var dependentCPF in requestCPFs.Where(cpf => cpf.TopLevelMappingId != 0 && cpf.TopLevelMappingId == requestCPF.MappingId))
                    {
                        dependentCPF.TopLevelMappingId = nextMappingId;
                    }

                    requestCPF.MappingId = nextMappingId;
                    if (requestCPF is SelectType selectTypeCPF)
                    {
                        // populate options from file if possibleValuesFileUri is not empty
                        if (!string.IsNullOrWhiteSpace(selectTypeCPF.PossibleValuesFileUri))
                        {
                            await ProfileServiceHelper.ReadOptionsFromFileAsync(selectTypeCPF, secureAccessHelper);
                        }
                        else
                        {
                            ProfileServiceHelper.ReadOptions(selectTypeCPF);
                        }
                    }

                    addedCPFs.Add(requestCPF);
                }
            }

            return addedCPFs;
        }

        /// <summary>
        /// Updated case: if custom profile field with same mapping id is present in both the lists,
        /// existing custom profile field and new custom ProfileFields.
        /// Check if the type of both the existing new custom ProfileFields is same.
        /// Populate possible values for all the custom profile field of selectType.
        /// </summary>
        private async Task<List<ProfileField>> GetUpdatedCustomProfileFieldsAsync(List<ProfileField> existingCPFs, List<ProfileField> requestCPFs, SecureAccessHelper secureAccessHelper)
        {
            var updatedCPFs = new List<ProfileField>();

            foreach (var requestCPF in requestCPFs)
            {
                var existingCPF = existingCPFs.FirstOrDefault(existingCPF => existingCPF.MappingId == requestCPF.MappingId);

                // updated CPFs will always have a positive mappingId number
                if (requestCPF.MappingId > 0 && existingCPF == null)
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMappingIdNotFound, requestCPF.MappingId));
                }

                if (existingCPF != null)
                {
                    // Changing type of custom profile field is not supported.
                    if (!existingCPF.Type.Equals(requestCPF.Type))
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorCPFCanNotUpdateProfileFieldType, existingCPF.Type, requestCPF.Type, existingCPF.Name[0].Value));
                    }

                    if (requestCPF is SelectType selectTypeCPF)
                    {
                        await ProfileServiceHelper.PopulateOptionsAsync((SelectType)existingCPF, selectTypeCPF, secureAccessHelper);
                    }

                    updatedCPFs.Add(requestCPF);
                }
            }

            return updatedCPFs;
        }

        /// <summary>
        /// Deleted case: if mapping id is present in existing custom ProfileFields but is missing from new custom ProfileFields.<br />
        /// For nested fields: cannot delete field if there exists any field dependent on it.
        /// </summary>
        private List<ProfileField> GetDeletedCustomProfileFields(List<ProfileField> existingCPFs, List<ProfileField> requestCPFs)
        {
            var deleted = new List<ProfileField>();

            foreach (var existingCPF in existingCPFs)
            {
                if (requestCPFs.Any(requestCPF => requestCPF.MappingId == existingCPF.MappingId))
                {
                    continue;
                }
                else
                {
                    // check if the cpf is a dependency of another cpf
                    // in such case, block delete for this field
                    if (requestCPFs.Any(cpf => cpf.TopLevelMappingId == existingCPF.MappingId))
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorCPFCannotDeleteNestedField, existingCPF.MappingId));
                    }

                    deleted.Add(existingCPF);
                }
            }

            return deleted;
        }
        #endregion Create/Update Custom Profile Fields Private Methods
    }
}