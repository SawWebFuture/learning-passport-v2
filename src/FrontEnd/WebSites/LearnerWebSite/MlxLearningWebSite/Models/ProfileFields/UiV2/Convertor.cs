// <copyright file="Convertor.cs" company="Microsoft Corporation">
// Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>

namespace Microsoft.Learning.Mlx.FrontEnd.Models.ProfileFields.UiV2
{
    using System;
    using System.Collections.Generic;
    using Microsoft.Extensions.Logging;
    using Microsoft.Learning.Mlx.Commons.Helpers;
    using Microsoft.Learning.Mlx.Diagnostics;
    using Microsoft.Learning.Mlx.Models.ProfileFields;

    using static Microsoft.Learning.Mlx.Diagnostics.LoggingConstants;

    /// <summary>
    /// Contains conversion functions to transform UiProfileField to service layer profile fields and vice versa.
    /// </summary>
    public static class Convertor
    {
        /// <summary>
        /// Converts list UiProfileFild to list service layer ProfileField.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="uiProfileFields">UI layer profile fields.</param>
        /// <returns>List of ProfileFields.</returns>
        public static List<ProfileField> ToProfileFields(ILogger logger, List<UiProfileField> uiProfileFields)
        {
            var profileFields = new List<ProfileField>();

            foreach (var uiPF in uiProfileFields)
            {
                switch (uiPF)
                {
                    case UiTextfieldUnit uiTFU:
                        var tfu = new TextfieldUnit();
                        CopyUiTextFieldUnit(uiTFU, tfu);
                        profileFields.Add(tfu);

                        break;
                    case UiDropdownUnit uiDDU:
                        var ddu = new DropdownUnit();
                        CopyUiDropdownUnit(uiDDU, ddu);
                        profileFields.Add(ddu);

                        break;
                    case UiMultiselectUnit uiMSU:
                        var msu = new MultiselectUnit();
                        CopyUiMultiselectUnit(uiMSU, msu);
                        profileFields.Add(msu);

                        break;
                    case UiTextfieldType uiTFT:
                        var tft = new TextfieldType();
                        CopyUiTextFieldType(uiTFT, tft);
                        profileFields.Add(tft);

                        break;
                    case UiDropdownType uiDDT:
                        var ddt = new DropdownType();
                        CopyUiDropdownType(uiDDT, ddt);
                        profileFields.Add(ddt);

                        break;
                    case UiMultiselectType uiMST:
                        var mst = new MultiselectType();
                        CopyUiMultiselectType(uiMST, mst);
                        profileFields.Add(mst);

                        break;
                    default:
                        var errMsg = string.Format("Unknown profile field encountered. This should never happen. Type: {0}", uiPF.Type);
                        logger.LogError(new Exception(errMsg), LoggerHelper.PrepareLogMessage(new Exception(errMsg), null, ScenarioTags.CustomProfileAdminUpdate));
                        break;
                }
            }

            return profileFields;
        }

        /// <summary>
        /// Converts list ProfileField to list Ui ProfileField.
        /// </summary>
        /// <param name="logger">Logger.</param>
        /// <param name="profileFields">UI layer profile fields.</param>
        /// <param name="optionsLimit">Number of option to be returned in UI object.</param>
        /// <returns>List of ProfileFields.</returns>
        public static List<UiProfileField> ToUiProfileFields(ILogger logger, List<ProfileField> profileFields, int optionsLimit)
        {
            var uiProfileFields = new List<UiProfileField>();

            foreach (var pf in profileFields)
            {
                switch (pf)
                {
                    case TextfieldUnit textfieldUnit:
                        var uiTextfieldUnit = new UiTextfieldUnit(textfieldUnit);
                        uiProfileFields.Add(uiTextfieldUnit);

                        break;
                    case DropdownUnit dropdownUnit:
                        var uIDropdownUnit = new UiDropdownUnit(dropdownUnit, optionsLimit);
                        uiProfileFields.Add(uIDropdownUnit);

                        break;
                    case MultiselectUnit multiselectUnit:
                        var uiMultiselectUnit = new UiMultiselectUnit(multiselectUnit, optionsLimit);
                        uiProfileFields.Add(uiMultiselectUnit);

                        break;
                    case TextfieldType textfieldType:
                        var uiTextfieldType = new UiTextfieldType(textfieldType);
                        uiProfileFields.Add(uiTextfieldType);

                        break;
                    case DropdownType dropdownType:
                        var uiDropdownType = new UiDropdownType(dropdownType, optionsLimit);
                        uiProfileFields.Add(uiDropdownType);

                        break;
                    case MultiselectType multiselectType:
                        var uiMultiselectType = new UiMultiselectType(multiselectType, optionsLimit);
                        uiProfileFields.Add(uiMultiselectType);

                        break;
                    default:
                        var errMsg = string.Format("Unknown profile field encountered. This should never happen. Type: {0}", pf.Type);
                        logger.LogError(new Exception(errMsg), LoggerHelper.PrepareLogMessage(new Exception(errMsg), null, ScenarioTags.CustomProfileAdminUpdate));
                        break;
                }
            }

            return uiProfileFields;
        }

        #region Textfield
        private static void CopyUiTextFieldUnit(UiTextfieldUnit uiTextfieldUnit, TextfieldUnit textfieldUnit)
        {
            textfieldUnit.Value = string.IsNullOrEmpty(uiTextfieldUnit.Value) ? null : uiTextfieldUnit.Value;
            CopyUiTextFieldType(uiTextfieldUnit, textfieldUnit);
        }

        private static void CopyUiTextFieldType(UiTextfieldType uiTextfieldType, TextfieldType textfieldType)
        {
            textfieldType.ValidationLogic = CopyUiValidationLogic(uiTextfieldType.ValidationLogic);
            textfieldType.DefaultValue = uiTextfieldType.DefaultValue;
            CopyUiProfileField(uiTextfieldType, textfieldType);
        }

        private static List<ValidationLogic> CopyUiValidationLogic(List<UIValidationLogic> uiValidationLogics)
        {
            var validationLogic = new List<ValidationLogic>();

            if (uiValidationLogics == null)
            {
                return validationLogic;
            }

            foreach (var uiValidationLogic in uiValidationLogics)
            {
                validationLogic.Add(new ValidationLogic()
                {
                    Regex = string.IsNullOrEmpty(uiValidationLogic.Regex) ? null : uiValidationLogic.Regex,
                    AssociationValue = uiValidationLogic.AssociationValue,
                    ErrorMessages = CopyUiErrorMessage(uiValidationLogic.ErrorMessages)
                });
            }

            return validationLogic;
        }

        private static List<ErrorMessage> CopyUiErrorMessage(List<UiErrorMessage> uiErrorMessages)
        {
            if (uiErrorMessages == null)
            {
                return null;
            }

            var errorMessages = new List<ErrorMessage>();
            foreach (var uiErrorMessage in uiErrorMessages)
            {
                errorMessages.Add(new ErrorMessage()
                {
                    LanguageCode = uiErrorMessage.LanguageCode,
                    Description = uiErrorMessage.Description,
                    Value = uiErrorMessage.Value,
                });
            }

            return errorMessages;
        }

        #endregion

        #region Dropdown

        private static void CopyUiDropdownUnit(UiDropdownUnit uiDropdownUnit, DropdownUnit dropdownUnit)
        {
            dropdownUnit.Value = string.IsNullOrEmpty(uiDropdownUnit.Value) ? null : uiDropdownUnit.Value;
            CopyUiDropdownType(uiDropdownUnit, dropdownUnit);
        }

        private static void CopyUiDropdownType(UiDropdownType uiDropdownType, DropdownType dropdownType)
        {
            dropdownType.DefaultValue = uiDropdownType.DefaultValue;
            CopyUiSelectType(uiDropdownType, dropdownType);
        }

        #endregion

        #region Multiselect

        private static void CopyUiMultiselectUnit(UiMultiselectUnit uiMultiselectUnit, MultiselectUnit multiselectUnit)
        {
            if (uiMultiselectUnit.Values != null)
            {
                if (uiMultiselectUnit.Values.Count > 0)
                {
                    multiselectUnit.Values = new List<string>(uiMultiselectUnit.Values);
                }
            }

            CopyUiMultiselectType(uiMultiselectUnit, multiselectUnit);
        }

        private static void CopyUiMultiselectType(UiMultiselectType uiMultiselectType, MultiselectType multiselectType)
        {
            if (uiMultiselectType.DefaultValues != null)
            {
                if (uiMultiselectType.DefaultValues.Count > 0)
                {
                    multiselectType.DefaultValues = new List<string>(uiMultiselectType.DefaultValues);
                }
            }

            CopyUiSelectType(uiMultiselectType, multiselectType);
        }

        #endregion

        #region Common

        private static void CopyUiProfileField(UiProfileField uiProfileField, ProfileField profileField)
        {
            profileField.MappingId = uiProfileField.MappingId;
            profileField.Name = CopyUiNames(uiProfileField.Name);
            profileField.DisplayOrder = uiProfileField.DisplayOrder;
            profileField.Editable = uiProfileField.Editable;
            profileField.Mandatory = uiProfileField.Mandatory;
            profileField.Hidden = uiProfileField.Hidden;
            profileField.Masked = uiProfileField.Masked;
            profileField.TopLevelMappingId = uiProfileField.TopLevelMappingId;
        }

        private static List<Name> CopyUiNames(List<UiName> uiNames)
        {
            var names = new List<Name>();
            foreach (var uiName in uiNames)
            {
                names.Add(new Name()
                {
                    LanguageCode = uiName.LanguageCode,
                    Value = uiName.Value,
                    IsDefault = uiName.IsDefault,
                });
            }

            return names;
        }

        private static void CopyUiSelectType(UiSelectType uiSelectType, SelectType selectType)
        {
            if (!string.IsNullOrEmpty(uiSelectType.PossibleValuesFileUri))
            {
                selectType.PossibleValuesFileUri = ContentDeliveryHelper.GetAbsoluteContentUrl(uiSelectType.PossibleValuesFileUri);
            }
            else if (uiSelectType.PossibleValues != null)
            {
                selectType.PossibleValues = new List<Option>(uiSelectType.PossibleValues);
            }

            CopyUiProfileField(uiSelectType, selectType);
        }

        #endregion
    }
}
