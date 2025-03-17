import * as React from "react";
import * as DOMPurify from "dompurify";
import { TooltipHost } from '@fluentui/react';
import { ProfileFieldItem, FormWrapper, ReadOnlyField, ReadOnlyFieldName, ReadOnlyFieldValue } from "./styles.jsx";
import { FieldTypes } from "../ProfilePanel/ProfileModels.jsx";
import ProfileTextField from "../ProfileTextField/ProfileTextField.jsx";
import ProfileSelectField from "../ProfileTextField/ProfileSelectField";
import { getProfileFieldTranslationIndex } from '../../../utilities/settingshelper';

class ProfileForm extends React.Component {
  constructor(props) {
    super(props);
    this._RenderFormFields = this._RenderFormFields.bind(this);
    this._RenderReadOnlyField = this._RenderReadOnlyField.bind(this);
  }

  render() {
    const { profileFields, profileData, isEditable } = this.props;
    const renderField = isEditable ? this._RenderFormFields : this._RenderReadOnlyField;
    return (
      <FormWrapper>
        {profileFields &&
          Object.keys(profileData).length !== 0 &&
          profileData.constructor === Object &&
          profileFields.map((field, index) =>
            renderField(profileData, field, index)
          )}
      </FormWrapper>
    );
  }

  _RenderFormFields(profileData, field, index) {
    if (field.MappingId !== -4) {
      const { isEditable = true, activeLanguage, translate, changeState, profileFields } = this.props;
      const isCustomInput = field.MappingId > 0;
      const fieldNameIndex = getProfileFieldTranslationIndex(field.Name, activeLanguage);
      const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
      const fieldName = field.Name[defaultNameIndex]?.Value;
      const fieldLabel = field.Name[fieldNameIndex]?.Value || fieldName;
      const dependentField = (field?.TopLevelMappingId) ? profileFields.find(i => i.MappingId === field.TopLevelMappingId) : null;
      const dependentFieldName = dependentField ? dependentField.Name[getProfileFieldTranslationIndex(dependentField.Name)]?.Value : '';
      const associationValue = dependentField ? (dependentField.Value || '') : null;
      switch (field.Type) {
        case FieldTypes.string:
          return (
            <ProfileFieldItem key={index} isBlockItem={isCustomInput}>
              <TooltipHost content={(field?.TopLevelMappingId && !associationValue) ? translate('AssociateFieldTooltip', { 0: dependentFieldName }) : ""} calloutProps={{ gapSpace: 0 }}>
                <ProfileTextField
                  label={DOMPurify.sanitize(fieldLabel)}
                  isMandatory={field.Mandatory}
                  isEditable={isEditable}
                  value={DOMPurify.sanitize(field.Value)}
                  profileData={profileData}
                  changeState={changeState}
                  mappingId={field.MappingId}
                  fieldName={fieldName}
                  ValidationLogic={field?.TopLevelMappingId ? field.ValidationLogic.find(v => v.AssociationValue === associationValue) : field?.ValidationLogic?.[0] }
                  activeLanguage={activeLanguage}
                  hasAssociationValue={!!field.TopLevelMappingId ? associationValue : true}
                  translate={translate}
                  isMasked={field.Masked}
                />
              </TooltipHost>
            </ProfileFieldItem>
          );
        case FieldTypes.dropdown:
        case FieldTypes.multiselect:
          return (
            <ProfileFieldItem key={index} isBlockItem={isCustomInput}>
              <TooltipHost content={(field?.TopLevelMappingId && !associationValue) ? translate('AssociateFieldTooltip', { 0: dependentFieldName }) : ""} calloutProps={{ gapSpace: 0 }}>
                <ProfileSelectField
                  label={DOMPurify.sanitize(fieldLabel)}
                  field={field}
                  isMandatory={field.Mandatory}
                  profileData={profileData}
                  changeState={changeState}
                  associationValue={associationValue}
                  profileFields={profileFields}
                  translate={translate}
                  isMasked={field.Masked}
                />
              </TooltipHost>
            </ProfileFieldItem>
          );
        default:
          return <span key={index} />;
      }
    }
  }

  _RenderReadOnlyField(profileData, field, index) {
    const { activeLanguage } = this.props;

    if (!field.Value && !field.Values) {
      return null;
    }
    
    let fieldLabel = '';
    const fieldNameIndex = getProfileFieldTranslationIndex(field.Name, activeLanguage);
    const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
    fieldLabel = field.Name[fieldNameIndex]?.Value || field.Name[defaultNameIndex]?.Value;
    return (
      <ReadOnlyField key={index}>
        <ReadOnlyFieldName>{fieldLabel}</ReadOnlyFieldName>
        <ReadOnlyFieldValue>
          {field.Type !== FieldTypes.multiselect
            ? field?.Value
            : field?.Values?.join(", ")}
        </ReadOnlyFieldValue>
      </ReadOnlyField>
    );
  }
}

export default ProfileForm;
