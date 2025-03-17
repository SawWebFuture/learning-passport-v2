// <copyright file="ProfileServiceValidationHelper.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.SAL.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons;
    using Microsoft.Learning.Mlx.Commons.Enums;
    using Microsoft.Learning.Mlx.Commons.Exception;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.ProfileFields;
    using rm.Trie;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Contains ProfileService validation helper methods. 
    /// </summary>
    public static class ProfileServiceValidationHelper
    {
        #region Update User Custom Profile Fields Static Helper Functions.

        /// <summary>
        /// Checks if mandatory field value is passed..
        /// </summary>
        public static void CustomProfileFieldTypeUpdateCheck(ProfileFieldTypes exitingType, ProfileFieldTypes newType, string profileFieldName)
        {
            if (exitingType != newType)
            {
                throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFCanNotUpdateProfileFieldType, exitingType, newType, profileFieldName));
            }
        }

        /// <summary>
        /// Checks if mandatory field value is passed..
        /// </summary>
        public static void MandatoryProfileFieldCheck(bool isMandatory, string value, string profileFieldName)
        {
            if (isMandatory)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, profileFieldName));
                }
            }
        }

        /// <summary>
        /// Checks if mandatory field value is passed..
        /// </summary>
        public static void MandatoryProfileFieldCheck(bool isMandatory, List<string> values, string profileFieldName)
        {
            if (isMandatory && values?.Any() != true)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFMendatoryProfileFieldMissing, profileFieldName));
            }
        }

        /// <summary>
        /// Checks if user is trying to edit non editable fields.
        /// </summary>
        public static bool EditableProfileFieldCheck(bool isAdmin, bool isEditable, string existingValue, string newValue, string profileFieldName)
        {
            if (!isAdmin && !isEditable)
            {
                // Note treating null and empty string as same.
                var msg = string.Format(ErrorResource.ErrorCPFNonEditableProfileFieldUpdated, profileFieldName);

                // If existingValue was null or empty
                //      If newValue is null or empty
                //          Return both the values are either null or empty.
                //      Raise exception. User is trying to update non editable field.
                // Else existingValue was not null and empty.
                //      If newValue is not null or empty
                //          Raise exception. User is trying to update non editable field.
                //      existingValue and newValue are not empty.
                //      Compare both the values.
                //      If equal return.
                //      Raise exception. User is trying to update non editable field.
                if (string.IsNullOrWhiteSpace(existingValue))
                {
                    if (string.IsNullOrWhiteSpace(newValue))
                    {
                        return true;
                    }

                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: msg);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(newValue))
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: msg);
                    }

                    if (string.Equals(existingValue, newValue, StringComparison.InvariantCulture))
                    {
                        return true;
                    }

                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: msg);
                }
            }

            return true;
        }

        /// <summary>
        /// Checks if user is trying to edit non editable fields.
        /// </summary>
        public static bool EditableProfileFieldCheck(bool isAdmin, bool isEditable, List<string> existingValues, List<string> newValues, string profileFieldName)
        {
            if (!isAdmin && !isEditable)
            {
                // Note treating null and empty array as same.
                var msg = string.Format(ErrorResource.ErrorCPFNonEditableProfileFieldUpdated, profileFieldName);

                // If existingValues were null
                //      If newValues are null or empty
                //          Return both the values are either null or empty.
                //      Raise exception. User is trying to update non editable field.
                // Else preViousValue was not null.
                //      If existingValues were empty
                //          If newValues are null or empty
                //              Return both the values are either null or empty.
                //          Raise exception. User is trying to update non editable field.
                //      existingValues and newValues are not empty.
                //      Doing sequential compare since the profile field is supposed to be non editable.
                //      If equal return.
                //      Raise exception. User is trying to update non editable field.
                if (existingValues?.Any() != true)
                {
                    if (newValues?.Any() != true)
                    {
                        return true;
                    }

                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: msg);
                }
                else
                {
                    if (newValues?.Any() != true)
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: msg);
                    }

                    if (existingValues.SequenceEqual(newValues))
                    {
                        return true;
                    }

                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: msg);
                }
            }

            return true;
        }

        /// <summary>
        /// Checks if user is trying to update hidden fields.
        /// </summary>
        public static void HiddenProfileFieldCheck(bool hiddenField, bool isAdmin)
        {
            if (hiddenField && !isAdmin)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: ErrorResource.ErrorCPFHiddenProfileFieldUpdated); 
            }
        }

        /// <summary>
        /// Checks whether all options of a top level field
        /// has atleast 1 dependent option
        /// </summary>
        public static void ValidateAssociations(SelectType dependentCPF, DropdownType topLevelCPF)
        {
            foreach (var option in topLevelCPF.PossibleValues)
            {
                if (!dependentCPF.PossibleValues.Any(o => o.AssociationValue == option.Value))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFAssociationValueCount, option.Value)); 
                }
            }
        }

        /// <summary>
        /// Checks whether all options of a top level field
        /// has atleast 1 dependent option
        /// </summary>
        public static void ValidateAssociations(TextfieldType dependentCPF, DropdownType topLevelCPF)
        {
            foreach (var option in topLevelCPF.PossibleValues)
            {
                if (!dependentCPF.ValidationLogic.Any(o => o.AssociationValue == option.Value))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFAssociationValueCount, option.Value));
                }
            }
        }

        /// <summary>
        /// Checks whether any stray value is used 
        /// as association value in select type dependent fields
        /// </summary>
        public static void ValidateOrphanAssociations(SelectType dependentCPF, DropdownType topLevelCPF)
        {
            foreach (var option in dependentCPF.PossibleValues)
            {
                if (!topLevelCPF.PossibleValues.Any(o => o.Value == option.AssociationValue))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFStrayAssociationValue, option.AssociationValue));
                }
            }
        }

        /// <summary>
        /// Checks whether any stray value is used 
        /// as association value in text field type dependent fields
        /// </summary>
        public static void ValidateOrphanAssociations(TextfieldType dependentCPF, DropdownType topLevelCPF)
        {
            foreach (var validationLogic in dependentCPF.ValidationLogic)
            {
                if (!topLevelCPF.PossibleValues.Any(o => o.Value == validationLogic.AssociationValue))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFStrayAssociationValue, validationLogic.AssociationValue));
                }
            }
        }

        /// <summary>
        /// Checks whether the nested fields are editable
        /// </summary>
        public static void ValidateDependentFieldEditableProperty(ProfileField dependentCPF, ProfileField topLevelCPF)
        {
            if (!dependentCPF.Editable || !topLevelCPF.Editable)
            {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: ErrorResource.ErrorCPFNestedFieldsAlwaysEditable); 
            }
        }

        /// <summary>
        /// Checks whether the nested fields are non-hidden
        /// </summary>
        public static void ValidateDependentFieldHiddenProperty(ProfileField dependentCPF, ProfileField topLevelCPF)
        {
            if (dependentCPF.Hidden || topLevelCPF.Hidden)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: ErrorResource.ErrorCPFNestedFieldsAlwaysVisible);
            }
        }

        /// <summary>
        /// Checks whether the nested fields' mandatory property is inherited from top level to dependent field
        /// </summary>
        public static void ValidateDependentFieldMandatoryProperty(ProfileField dependentCPF, ProfileField topLevelCPF)
        {
            if (dependentCPF.Mandatory != topLevelCPF.Mandatory)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFDependentFieldInheritMandatory, dependentCPF.MappingId));
            }
        }

        /// <summary>
        /// Checks if the value passed for textfield type pass validation regex.
        /// </summary>
        public static bool TextfieldValueValidation(string value, TextfieldType tft, string languageCode, string associationValue = default)
        {
            if (value != null && tft.ValidationLogic != null && tft.ValidationLogic.Count > 0)
            {
                var validationLogic = tft.ValidationLogic.FirstOrDefault(v => v.AssociationValue == associationValue);
                if (!string.IsNullOrWhiteSpace(validationLogic.Regex))
                {
                    // Run validation regex.
                    if (!Regex.Match(value, validationLogic.Regex).Success)
                    {
                        // If error message is not found for respective local. Send default error message.
                        var errMsg = string.Format(ErrorResource.ErrorCPFInvalidTextfieldValue, value, validationLogic.Regex);

                        // If error message is not found for respective local. Send default error message.
                        if (string.IsNullOrWhiteSpace(languageCode) || (validationLogic.ErrorMessages != null && validationLogic.ErrorMessages.Count > 0))
                        {
                            var localizedErrMsg = validationLogic.ErrorMessages.Where(em => string.Equals(em.LanguageCode, languageCode)).FirstOrDefault();
                            if (localizedErrMsg != null)
                            {
                                errMsg = localizedErrMsg.Value;
                            }
                        }

                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: errMsg);
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Check if the value is present in options.
        /// </summary>
        public static bool ValidValueCheck(ITrieMap<Option> options, string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }

            if (!options.HasKey(value.ToLower()))
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, value));
            }

            return true;
        }

        /// <summary>
        /// Check if the values are present in options.
        /// </summary>
        public static bool ValidValuesCheck(ITrieMap<Option> options, List<string> values)
        {
            if (values == null)
            {
                return true;
            }

            var duplicateList = values.GroupBy(x => x).Where(g => g.Count() > 1).Select(y => y.Key).ToList();
            if (duplicateList.Count() > 0)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFDuplicateValues, string.Join(",", duplicateList.ToArray())));
            }

            foreach (var value in values)
            {
                if (string.IsNullOrWhiteSpace(value) || !options.HasKey(value.ToLower()))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, value));
                }
            }

            return true;
        }

        /// <summary>
        /// Validate dependent custom profile fields
        ///     1. Check whether top level CPF is dropdown type only
        ///     2. Check for all associations present
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="requestCPFs">The list of custom profile fields sent in request</param>
        public static void ValidateDependentCustomProfileFields(ILogger logger, List<ProfileField> requestCPFs)
        {
            foreach (var dependentCPF in requestCPFs.Where(cpf => cpf.TopLevelMappingId != 0))
            {
                // check if valid top level cpf exists in request cpf list
                var topLevelCPF = requestCPFs.FirstOrDefault(cpf => cpf.MappingId == dependentCPF.TopLevelMappingId);
                if (topLevelCPF == null)
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFTopLevelFieldNotSpecified, dependentCPF.TopLevelMappingId));
                }

                // check if top level field is of dropdown type only
                if (!(topLevelCPF is DropdownType dropdownTypeCPF))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFInvalidTopLevelFieldType, topLevelCPF.Type));
                }

                ValidateDependentFieldEditableProperty(dependentCPF, topLevelCPF);
                ValidateDependentFieldHiddenProperty(dependentCPF, topLevelCPF);
                ValidateDependentFieldMandatoryProperty(dependentCPF, topLevelCPF);

                switch (dependentCPF)
                {
                    case SelectType selectTypeCPF:
                        ValidateAssociations(selectTypeCPF, dropdownTypeCPF);
                        ValidateOrphanAssociations(selectTypeCPF, dropdownTypeCPF);
                        break;

                    case TextfieldType textfieldTypeCPF:
                        ValidateAssociations(textfieldTypeCPF, dropdownTypeCPF);
                        ValidateOrphanAssociations(textfieldTypeCPF, dropdownTypeCPF);
                        break;

                    default:
                        var errMsg = string.Format("Invalid operation on profile field type: {0}", dependentCPF.Type);
                        logger.LogError(new Exception(errMsg), LoggerHelper.PrepareLogMessage(new Exception(errMsg), null, ScenarioTags.CustomProfileAdminUpdate));
                        break;
                }
            }
        }

        /// <summary>
        /// Validate association value of the user selected value option
        /// </summary>        
        public static void ValidateAssociationValues(ITrieMap<Option> options, List<string> values, string associationValue = default)
        {
            if (values != null)
            {
                foreach (var value in values)
                {
                    var option = options.ValueBy(value.ToLower());
                    if (option.AssociationValue != associationValue)
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, value));
                    }
                }
            }
        }

        /// <summary>
        /// Validate association values of the user selected value option
        /// </summary>        
        public static void ValidateAssociationValuesCheck(ITrieMap<Option> options, List<string> values, List<string> associationValues)
        {
            if (values != null)
            {
                foreach (var value in values)
                {
                    var option = options.ValueBy(value.ToLower());
                    if (!associationValues.Contains(option.AssociationValue))
                    {
                        throw new HttpException(
                        httpStatus: HttpStatusCode.BadRequest,
                        code: ErrorCode.InvalidRequest.ToString(),
                        message: string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, value));
                    }
                }
            }
        }

        /// <summary>
        /// Validate association value of the user selected value option
        /// </summary>        
        public static void ValidateAssociationValue(ITrieMap<Option> options, string value, string associationValue = default)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                var option = options.ValueBy(value.ToLower());
                if (option.AssociationValue != associationValue)
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFInvalidSelectTypeValue, value));
                }
            }
        }

        #endregion

        #region Create/Update Custom Profile Fields Static Helper Methods

        /// <summary>
        /// Validated custom profile fields mapping ids.
        /// </summary>
        public static void ValidatedMappingIds(ProfileField profileField, List<int> mappingIdTracker)
        {
            if (profileField.MappingId != 0)
            {
                if (mappingIdTracker.Contains(profileField.MappingId))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFDuplicateMappingId, profileField.MappingId));
                }

                mappingIdTracker.Add(profileField.MappingId);
            }
        }

        /// <summary>
        /// Creating a dictionary of language codes and corresponding names of standard ProfileFields.
        /// </summary>
        public static HashSet<string> GetProfileFieldNamesSet(List<ProfileField> standardPF)
        {
            var namesSet = new HashSet<string>();
            foreach (var pf in standardPF)
            {
                namesSet.Add(pf.Name[0].Value.ToLower());
            }

            return namesSet;
        }

        /// <summary>
        /// ProfileField.Name validation:
        ///    Ensure ProfielField name has a value
        ///    Assume first value inside name object to be default.
        ///    Ensure name is unique across all the languages.
        /// </summary>
        public static void ValidateProfileFieldName(ProfileField profileField, HashSet<string> namesSet)
        {
            // Ensure ProfielField name has a value
            if (profileField.Name.Count == 0)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFNameMissing, profileField.MappingId));
            }

            bool isDefaultLanguagePresent = false;

            // Ensure name is unique across all the languages.
            foreach (var name in profileField.Name)
            {
                if (name.IsDefault)
                {
                    isDefaultLanguagePresent = true;
                }

                // Removing leading and trailing white spaces.
                name.LanguageCode = name.LanguageCode.Trim();
                name.Value = name.Value.Trim();

                ValidateLanguageCodeAndName(profileField.MappingId, name.LanguageCode, name.Value);

                // Ensure name does not contains any special characters.
                DisallowedCharsCheck(name.Value);

                // Ensure name does not collide with any existing name for profile fields.
                if (!namesSet.Add(name.Value.ToLower()))
                {
                    throw new HttpException(
                    httpStatus: HttpStatusCode.BadRequest,
                    code: ErrorCode.InvalidRequest.ToString(),
                    message: string.Format(ErrorResource.ErrorCPFDuplicateName, name.Value, name.LanguageCode));
                }
            }

            if (!isDefaultLanguagePresent)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFDefaultNameMissing, profileField.Name[0].Value));
            }
        }

        /// <summary>
        /// Validate if name is not null or empty.
        /// </summary>
        public static void ValidateLanguageCodeAndName(int mappingId, string languageCode, string name)
        {
            if (string.IsNullOrWhiteSpace(languageCode))
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFLanguageCodeMissing, mappingId));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFNameMissing, mappingId));
            }
        }

        /// <summary>
        /// Validate name if special characters are present.
        /// </summary>
        public static void DisallowedCharsCheck(string value)
        {
            // List for special characters validation
            string[] splCharactersList = { ".", "," };
            if (splCharactersList.Any(value.Contains))
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: ErrorResource.ErrorCPFNameContainSplCharacters);
            }
        }

        /// <summary>
        /// Validated display order of ProfileFields.
        /// </summary>
        public static void ValidateDisplayOrder(ProfileField customPF, int standardPFsCount, int customPFsCount, bool[] displayOrderTracker)
        {
            // Ensures
            // DisplayOrder is less then number of default ProfileFields + 1.
            // And
            // DisplayOrder is greater then the number of default ProfileFields count + total number of custom ProfileFields count.
            // And
            // None of the custom ProfileFields has same display order.
            // Raise error.
            if (customPF.DisplayOrder < (standardPFsCount + 1))
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFDisplayOrderInvalidStart, standardPFsCount + 1));
            }

            if (customPF.DisplayOrder > (standardPFsCount + customPFsCount))
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFDisplayOrderInvalidEnd, standardPFsCount + customPFsCount));
            }

            if (displayOrderTracker[customPF.DisplayOrder - (standardPFsCount + 1)] == true)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFDuplicateDisplayOrder, customPF.DisplayOrder));
            }

            // Updates displayOrderTracker
            // Setting corresponding position to current profile field value to true.
            // Indicating this place is taken by current profile field.
            displayOrderTracker[customPF.DisplayOrder - (standardPFsCount + 1)] = true;
        }

        /// <summary>
        /// Validate maximum count of custom profile fields
        /// </summary>
        /// <param name="requestCPFs">The list of profile field objects sent in request</param>
        public static void ValidateMaximumCustomProfileFieldsCount(List<ProfileField> requestCPFs)
        {
            if (requestCPFs.Count > Constants.MaxCustomProfilefieldCount)
            {
                throw new HttpException(
                httpStatus: HttpStatusCode.BadRequest,
                code: ErrorCode.InvalidRequest.ToString(),
                message: string.Format(ErrorResource.ErrorCPFMaxCountLimitReached, Constants.MaxCustomProfilefieldCount));
            }
        }

        #endregion
    }
}
