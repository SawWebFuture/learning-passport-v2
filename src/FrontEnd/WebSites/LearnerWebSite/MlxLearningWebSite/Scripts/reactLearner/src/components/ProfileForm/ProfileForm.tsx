import * as React from 'react';
import DOMPurify from 'dompurify';
import {
  reduxForm,
  InjectedFormProps,
  Field,
  WrappedFieldProps,
  FormStateMap
} from 'redux-form';
import { TooltipHost } from '@fluentui/react';
import { TFunction } from 'i18next';
import { ProfileFieldItem, FormWrapper } from './styles';
import {
  FieldTypes,
  IProfileField,
  IProfileObject
} from '../../redux/profile/models';
import { Dispatch } from 'redux';
import FabricTextInput from '../FabricTextInput';
import ProfileSelectField from './ProfileSelectField';
import { getProfileFieldTranslationIndex } from '../../utils/ProfileHelper';
import { IUser } from '../../redux/user/models';

interface IProps {
  dispatch?: Dispatch;
  profileFields: IProfileField[];
  profileData: IProfileObject;
  userDetails: IUser;
  currentLanguage?: string;
  profileFormState: FormStateMap
  translate: TFunction;
  isProfileFieldsEditable?: boolean;
}

interface IState { }

const formTranslationsKeyObject = {
  'First Name': 'FirstName',
  'Last Name': 'LastName',
  'Phone Number': 'PhoneUniqueID'
}

type FormProps = IProps & InjectedFormProps<IProfileObject, IProps>;
class ProfileForm extends React.Component<FormProps, IState> {
  constructor(props: FormProps) {
    super(props);
    this._RenderFormFields = this._RenderFormFields.bind(this);
  }
  private required = (value: string) => (value && value.trim() ? undefined : <div aria-live="polite">{this.props.translate("RequiredSingleField")}</div>);
  private requiredMultiSelect = (value: Array<string>) => (value && value!.length !== 0 ? undefined : <div aria-live="polite">{this.props.translate("RequiredSingleField")}</div>);

  private customValidation = (value: string, allValues: IProfileObject, props: FormProps, name: string) => {
    const filterData = props.profileFields.find((item: IProfileField) => {
      const defaultErrorNameIndex = getProfileFieldTranslationIndex(item.Name);
      return (item.Name?.[defaultErrorNameIndex]?.Value === name);
    });
    let validationIndex = 0;
    if (filterData && filterData.TopLevelMappingId) {
      const dependentField = props.profileFields.find(i => i.MappingId === filterData.TopLevelMappingId);
      const defaultAssociateNameIndex = dependentField && getProfileFieldTranslationIndex(dependentField.Name);
      const dependentFieldName = (dependentField && defaultAssociateNameIndex !== null && defaultAssociateNameIndex !== undefined) && dependentField.Name[defaultAssociateNameIndex].Value;
      const dependentValue = dependentFieldName && allValues[dependentFieldName];
      validationIndex = filterData?.ValidationLogic?.findIndex(i => i.AssociationValue === dependentValue) || validationIndex;
    }
    if (filterData?.ValidationLogic?.[validationIndex]?.Regex) {
      let fieldErrorNameIndex = getProfileFieldTranslationIndex(filterData?.ValidationLogic?.[validationIndex]?.ErrorMessage, props.currentLanguage);
      fieldErrorNameIndex = (fieldErrorNameIndex < 0) ? 0 : fieldErrorNameIndex;
      const RegularExp = new RegExp(filterData.ValidationLogic?.[validationIndex].Regex);
      if (filterData.Mandatory) {
        return (!!value && RegularExp.test(value)) ? undefined : <div aria-live="polite">{filterData?.ValidationLogic?.[validationIndex]?.ErrorMessage[fieldErrorNameIndex]?.Value || ''}</div>;
      } else {
        return value ? (RegularExp.test(value) ? undefined : <div aria-live="polite">{filterData?.ValidationLogic?.[validationIndex]?.ErrorMessage[fieldErrorNameIndex]?.Value || ''}</div>) : undefined;
      }
    } else {
      return undefined;
    }
  };

  public render(): JSX.Element {
    const { profileFields, profileData } = this.props;
    return (
      <FormWrapper>
        {profileFields &&
          profileData &&
          profileFields.map(this._RenderFormFields)}
      </FormWrapper>
    );
  }

  private _RenderTextField = (
    props: WrappedFieldProps & { disabled: boolean, mandatory: boolean, isEditable: boolean, placeholder: string, fieldLabel: string, hasAssociationValue: boolean }
  ) => {
    const localizedFormKey = formTranslationsKeyObject[props.input.name];
    return <FabricTextInput {...props} label={localizedFormKey ? this.props.translate(localizedFormKey) as string : props.fieldLabel} />;
  };

  /**
   * Render Form Field
   *
   * @private
   * @param {IProfileField} field
   * @param {number} index
   * @returns {JSX.Element}
   * @memberof ProfileForm
   */
  private _RenderFormFields(field: IProfileField, index: number): JSX.Element {
    const { translate, userDetails, profileFields, change, profileFormState: { profileForm }, isProfileFieldsEditable } = this.props;
    const validations: any = [];
    let inputPlaceholder: string = '';
    if (field.Type !== FieldTypes.multiselect) {
      field.Mandatory && validations.push(this.required);
    } else {
      field.Mandatory && validations.push(this.requiredMultiSelect);
    }
    const fieldType = !field.Editable ? FieldTypes.string : field.Type;
    const fieldNameIndex = getProfileFieldTranslationIndex(field.Name, this.props.currentLanguage);
    const defaultNameIndex = getProfileFieldTranslationIndex(field.Name);
    const defaultLabel = field.Name[defaultNameIndex]?.Value || '';
    const fieldLabel = field.Name[fieldNameIndex]?.Value || defaultLabel;
    const isCustomInput = field.MappingId > 0;
    const dependentField = field.TopLevelMappingId ? profileFields.find(i => i.MappingId === field.TopLevelMappingId) : null;
    const defaultAssociateNameIndex = dependentField && getProfileFieldTranslationIndex(dependentField.Name);
    const dependentFieldName = (dependentField && defaultAssociateNameIndex !== null && defaultAssociateNameIndex !== undefined) && dependentField.Name[defaultAssociateNameIndex].Value;
    const dependentValue = dependentFieldName && profileForm?.values?.[dependentFieldName];
    if (field.Type === FieldTypes.string) {
      let validationIndex = 0;
      if (field.TopLevelMappingId) {
        validationIndex = field?.ValidationLogic?.findIndex(i => i.AssociationValue === dependentValue) || validationIndex;
      }
      const fieldErrorNameIndex = getProfileFieldTranslationIndex(field?.ValidationLogic?.[validationIndex]?.ErrorMessage, this.props.currentLanguage);
      const fieldErrorDefaultIndex = getProfileFieldTranslationIndex(field?.ValidationLogic?.[validationIndex]?.ErrorMessage);
      inputPlaceholder = field?.ValidationLogic?.[validationIndex]?.ErrorMessage[fieldErrorNameIndex]?.Description || field?.ValidationLogic?.[validationIndex]?.ErrorMessage[fieldErrorDefaultIndex]?.Description || '';
      if (field?.ValidationLogic?.[validationIndex]?.Regex) {
        validations.push(this.customValidation);
      }
    }
    switch (fieldType) {
      case FieldTypes.string:
        return (
          <ProfileFieldItem key={index} className={isCustomInput ? 'custom-input' : ''}>
            <TooltipHost
              content={(field.TopLevelMappingId) ? translate("AssociateFieldTooltip", { 0: dependentFieldName }) : ''}
              calloutProps={{ gapSpace: 0 }}
            >
              <Field
                validate={validations}
                disabled={!((isProfileFieldsEditable!==undefined?isProfileFieldsEditable:true) && field.Editable)}
                isEditable={((isProfileFieldsEditable!==undefined?isProfileFieldsEditable:true) && field.Editable) }
                component={this._RenderTextField}
                name={DOMPurify.sanitize(defaultLabel)}
                fieldLabel={DOMPurify.sanitize(fieldLabel)}
                mandatory={field.Mandatory}
                validations={field?.ValidationLogic}
                placeholder={inputPlaceholder}
                hasAssociationValue={field.TopLevelMappingId ? dependentValue : true}
              />
            </TooltipHost>
          </ProfileFieldItem>
        );
      case FieldTypes.dropdown:
      case FieldTypes.multiselect:
        return (
          <ProfileFieldItem key={index} className={isCustomInput ? 'custom-input' : ''}>
            <TooltipHost
              content={field.TopLevelMappingId ? translate("AssociateFieldTooltip", { 0: dependentFieldName }) : ''}
              calloutProps={{ gapSpace: 0 }}
            >
              <Field
                validate={validations}
                disabled={!field.Editable}
                isEditable={isProfileFieldsEditable && field.Editable}
                component={(props: WrappedFieldProps) => (
                  <ProfileSelectField
                    {...props}
                    label={DOMPurify.sanitize(fieldLabel)}
                    isMandatory={field.Mandatory}
                    translate={translate}
                    field={field}
                    userDetails={userDetails}
                    associationValue={dependentValue}
                    profileFields={profileFields}
                    formChange={change}
                    isProfileEditable={isProfileFieldsEditable}
                  />
                )}
                name={DOMPurify.sanitize(defaultLabel)}
                fieldLabel={DOMPurify.sanitize(fieldLabel)}
                mandatory={field.Mandatory}
              />
            </TooltipHost>
          </ProfileFieldItem>
        );
      default:
        return <span key={index} />;
    }
  }
}

export default reduxForm<IProfileObject, IProps>({
  form: 'profileForm',
  enableReinitialize: true
})(ProfileForm);
