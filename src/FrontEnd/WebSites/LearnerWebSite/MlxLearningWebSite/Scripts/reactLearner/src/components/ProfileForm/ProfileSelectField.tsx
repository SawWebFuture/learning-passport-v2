import React, { useState, useMemo } from "react";
import { Stack, Icon, getRTL, Text, ActionButton } from "@fluentui/react";
import { WithTranslation } from "react-i18next";
import { WrappedFieldInputProps, WrappedFieldMetaProps } from 'redux-form';
import { OptionalLabel, OptionalLabelSpan, DropdownBtnStyles, ErrorWrapper } from "./styles";
import OptionsPanel from './OptionsPanel';
import { IProfileField, FieldTypes } from '../../redux/profile/models';
import { IUser } from "../../redux/user/models";
import { getProfileFieldTranslationIndex } from '../../utils/ProfileHelper';

interface IProps {
  label: string;
  isMandatory: boolean;
  field: IProfileField;
  userDetails: IUser;
  associationValue?: string;
  profileFields: IProfileField[];
  formChange: (field: string, value: any) => void;
  translate: WithTranslation["t"];
  input: WrappedFieldInputProps;
  meta: WrappedFieldMetaProps;
  isProfileEditable?:boolean;
}

const ProfileSelectField = ({ input, label, isMandatory, userDetails, associationValue, profileFields, formChange, field, meta, translate,isProfileEditable }: IProps) => {
  const [openOptionsPanel, setOpenOptionsPanel] = useState(false);
  const fieldValue = useMemo(() => (field.Type === FieldTypes.dropdown) ? input?.value : (input?.value && input?.value?.join(', ')), [field, input]);

  const toggleOptionsPanel = (value: boolean) => {
    setOpenOptionsPanel(value);
  };

  const resetDependentFields = (option: IProfileField) => {
    const dependentField = profileFields.find(i => i.TopLevelMappingId === option.MappingId);
    if (dependentField) {
      const defaultIndex = getProfileFieldTranslationIndex(dependentField.Name);
      formChange(dependentField.Name[defaultIndex]?.Value, '');
      if (profileFields.some(i => i.TopLevelMappingId === dependentField.MappingId)) {
        resetDependentFields(dependentField);
      }
    }
  };

  const updateSelectedOptions = (value: string | string[]) => {
    input.onChange(value);
    if (profileFields.some(i => i.TopLevelMappingId === field.MappingId)) {
      resetDependentFields(field);
    }
    toggleOptionsPanel(false);
  }

  return (
    <>
      <Stack horizontal verticalAlign="center">
        <OptionalLabel>
          {label}{' '}
          {!isMandatory && (
            <OptionalLabelSpan>{`${translate('Optional')}`}</OptionalLabelSpan>
          )}
        </OptionalLabel>
      </Stack>
      <ActionButton
        styles={DropdownBtnStyles}
        className={(meta.error !== undefined) ? 'mandatory-field' : ''}
        onClick={() =>isProfileEditable?toggleOptionsPanel(true): undefined }
        data-automation-id={`${input.name}-select-btn`}
        aria-label={`select ${input.name}`}
        disabled={!!field.TopLevelMappingId && !associationValue}
      >
        <Text variant="medium" block nowrap>{fieldValue || ''}</Text>
        <Icon iconName={getRTL() ? 'ChevronLeft' : 'ChevronRight'} />
      </ActionButton>
      {(meta.error) && (
        <ErrorWrapper>
          <Text variant="small" className="error-message" block nowrap>{meta.error}</Text>
        </ErrorWrapper>
      )}
      {openOptionsPanel && (
        <OptionsPanel
          field={field}
          label={label}
          toggleOptionsPanel={toggleOptionsPanel}
          translate={translate}
          updateSelectedOptions={updateSelectedOptions}
          input={input}
          userDetails={userDetails}
          associationValue={associationValue}
        />
      )}
    </>
  );
};

export default ProfileSelectField;
