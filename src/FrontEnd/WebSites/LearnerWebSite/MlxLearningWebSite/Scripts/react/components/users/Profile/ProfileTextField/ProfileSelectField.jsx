import React, { useState, useMemo } from "react";
import { Stack, Icon, getRTL, Text, ActionButton } from "@fluentui/react";
import { OptionalLabel, OptionalLabelSpan, DropdownBtnStyles, ErrorWrapper } from "../ProfileForm/styles";
import OptionsPanel from '../ProfileForm/OptionsPanel';
import { getProfileFieldTranslationIndex } from '../../../utilities/settingshelper';
import { FieldTypes } from '../ProfilePanel/ProfileModels';

const ProfileSelectField = ({
  field, label, isMandatory, profileData, changeState, associationValue, profileFields, translate, isMasked,
}) => {
  const [openOptionsPanel, setOpenOptionsPanel] = useState(false);
  const defaultNameIndex = useMemo(() => getProfileFieldTranslationIndex(field.Name), [field]);
  const fieldKey = useMemo(() => field.Name[defaultNameIndex]?.Value, [field, defaultNameIndex]);
  const fieldValue = useMemo(() => (field.Type === FieldTypes.dropdown) ? profileData[fieldKey] : profileData?.[fieldKey]?.join(', '), [field, fieldKey, profileData]);

  const toggleOptionsPanel = (value) => {
    setOpenOptionsPanel(value);
  };

  const resetDependentFields = (option, data) => {
    const dependentField = profileFields.find(i => i?.TopLevelMappingId === option.MappingId);
    if (dependentField) {
      const defaultIndex = getProfileFieldTranslationIndex(dependentField.Name);
      data = { ...data, [dependentField.Name[defaultIndex].Value]: (dependentField.Type === FieldTypes.multiselect) ? [] : '' };
      if (profileFields.some(i => i?.TopLevelMappingId === dependentField.MappingId)) {
        return resetDependentFields(dependentField, data);
      } else {
        return data;
      }
    }
  };

  const updateSelectedOptions = (value) => {
    let updatedProfileData = { ...profileData, [field.Name[defaultNameIndex].Value]: value };
    if (profileFields.some(i => i?.TopLevelMappingId === field.MappingId)) {
      updatedProfileData = resetDependentFields(field, updatedProfileData);
    }
    changeState(updatedProfileData, field.MappingId);
    toggleOptionsPanel(false);
  }

  return (
    <>
      <Stack horizontal verticalAlign="center">
        <OptionalLabel>
          {label}
          {!isMandatory && (
            <OptionalLabelSpan>{` (${translate('Optional')})`}</OptionalLabelSpan>
          )}
        </OptionalLabel>
      </Stack>
      <ActionButton
        styles={DropdownBtnStyles}
        className={(isMandatory && !fieldValue) ? 'mandatory-field' : ''}
        onClick={() => toggleOptionsPanel(true)}
        data-automation-id={`${fieldValue}-select-btn`}
        disabled={isMasked || (field?.TopLevelMappingId && !associationValue)}
        ariaLabel={label}
      >
        <Text variant="medium" nowrap block>{fieldValue || ''}</Text>
        <Icon iconName={getRTL() ? 'ChevronLeft' : 'ChevronRight'} />
      </ActionButton>
      {(isMandatory && !fieldValue) && (
        <ErrorWrapper>
          <Text className="error-message" variant="small" nowrap block>{translate('RequiredField')}</Text>
        </ErrorWrapper>
      )}
      {openOptionsPanel && (
        <OptionsPanel
          field={field}
          fieldKey={fieldKey}
          profileData={profileData}
          label={label}
          toggleOptionsPanel={toggleOptionsPanel}
          translate={translate}
          updateSelectedOptions={updateSelectedOptions}
          associationValue={associationValue}
        />
      )}
    </>
  );
};

export default ProfileSelectField;
