import * as React from "react";
import * as DOMPurify from "dompurify";
import { TextField } from "@fluentui/react/lib/TextField";
import { OptionalLabel, OptionalLabelSpan } from "../ProfileForm/styles";
import { Stack } from "@fluentui/react";
import { ProfileConfig, ProfileFormTranslationKeys } from "../../../utilities/constants";
import { getProfileFieldTranslationIndex } from '../../../utilities/settingshelper';

class ProfileTextField extends React.Component {
  constructor(props) {
    super(props);
    this.onChange = this.onChange.bind(this);
    this._onRenderLabel = this._onRenderLabel.bind(this);
  }

  getErrorMessage = (isMandatoryField, valueOfField, error = '', regex) => {
    if (!isMandatoryField && !regex) return undefined;
    if (!!regex) {
      const RegularExp = new RegExp(regex);
      if (isMandatoryField) {
        return (!!valueOfField && RegularExp.test(valueOfField)) ? undefined : error;
      }
      return !!valueOfField ? (RegularExp.test(valueOfField) ? undefined : error) : undefined;
    }
    return valueOfField.length !== 0 ? undefined : error;
  };

  onChange = (fieldName, valueOfField) => {
    const { ValidationLogic, profileData, changeState, mappingId } = this.props;
    let newProfileDataObj = { ...profileData };

    newProfileDataObj[fieldName] = valueOfField;
    if (valueOfField === "") newProfileDataObj[fieldName] = null;
    
    let validInput = true;
    if (!!valueOfField && ValidationLogic?.Regex) {
      const RegularExp = new RegExp(ValidationLogic.Regex);
      validInput = RegularExp.test(valueOfField);
    }
    changeState(newProfileDataObj, mappingId, validInput);
  };

  render() {
    const { translate, label, value, isMandatory, isEditable, ValidationLogic, activeLanguage, fieldName, isMasked, hasAssociationValue } = this.props;
    const fieldNameIndex = getProfileFieldTranslationIndex(ValidationLogic?.ErrorMessage, activeLanguage);
    const fieldError = ValidationLogic?.ErrorMessage?.[fieldNameIndex]?.Value || translate('RequiredField');

    return (
      <TextField
        onRenderLabel={this._onRenderLabel}
        label={ProfileFormTranslationKeys[label] ? translate(ProfileFormTranslationKeys[label]) : label}
        ariaLabel={label}
        disabled={ProfileConfig.PrimaryContactKeys.includes(label) || !isEditable || isMasked || !hasAssociationValue}
        autoComplete="new-password"
        placeholder={ValidationLogic?.ErrorMessage?.[fieldNameIndex]?.Description || ''}
        value={value}
        onChange={(event, value) =>
          this.onChange(fieldName, DOMPurify.sanitize(value))
        }
        onGetErrorMessage={(value) =>
          this.getErrorMessage(
            isMandatory,
            DOMPurify.sanitize(value),
            fieldError,
            ValidationLogic?.Regex
          )
        }
        validateOnLoad
      />
    );
  }

  _onRenderLabel = (props, defaultRender) => {
    const { isMandatory, translate } = this.props;
    return (
      <Stack horizontal verticalAlign="center">
        {defaultRender(props)}
        <OptionalLabel>
          {!isMandatory && (
            <OptionalLabelSpan>&nbsp;{`(${translate('Optional')})`}</OptionalLabelSpan>
          )}
        </OptionalLabel>
      </Stack>
    );
  };
}

export default ProfileTextField;
