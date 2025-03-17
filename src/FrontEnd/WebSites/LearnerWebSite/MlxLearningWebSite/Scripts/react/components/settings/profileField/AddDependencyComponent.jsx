import React, { useState, useEffect } from 'react';
import { Checkbox, Dropdown, TooltipHost } from '@fluentui/react';
import { AddDependencyWrapper } from './styles';
import {
  ProfileFieldTypes, defaultValidationData, profileFieldDependency, defaultProfileFieldPossibleValue, newDependentProfileFieldsLength, newIndependentProfileFieldsLength,
} from '../../utilities/constants';
import { getProfileFieldTranslationIndex } from '../../utilities/settingshelper';
import ConfirmDialog from '../../common/ConfirmDialog';

const AddDependencyComponent = ({ self, profilefield, currentLanguage, translate }) => {
  const [isChecked, setIsChecked] = useState(false);
  const [confirmType, setConfirmType] = useState(null);
  const [confirmVal, setConfirmVal] = useState(null);
  const [hideConfirmDialog, setHideConfirmDialog] = useState(true);
  const [selectedVal, setSelectedVal] = useState(null);

  useEffect(() => {
    if (profilefield.TopLevelMappingId) {
      setIsChecked(true);
      setSelectedVal(profilefield.TopLevelMappingId);
    }
  }, [profilefield]);

  const showConfirmDialog = (value, confirmType) => {
    setConfirmVal(value);
    setConfirmType(confirmType);
    setHideConfirmDialog(false);
  };

  const saveConfirmation = () => {
    if (confirmType === profileFieldDependency.dropdown) {
      setSelectedVal(confirmVal);
      if (confirmVal) {
        const dependentField = self.state.profilefields.find(i => i.MappingId === confirmVal);
        const findIndex=self.state.profilefields.findIndex(i => i.MappingId === confirmVal);
        const associationValues = dependentField?.PossibleValues || [];
        const updateDeleteOptions=associationValues?.map(value=>{
          return {...value,isDelete: false}
        })
        self.state.profilefields[findIndex].PossibleValues=updateDeleteOptions;
        if (profilefield.Type === ProfileFieldTypes.string) {
          profilefield.dependentOptions = Array(associationValues.length).fill(defaultProfileFieldPossibleValue);
          profilefield.ValidationLogic = profilefield.dependentOptions.map(i => ({
            ...defaultValidationData, "AssociationValue": i.value
          }));
          profilefield.PossibleValues = [];
        } else {
          profilefield.PossibleValues = (dependentField.PossibleValuesFileUri) ? [] : Array(associationValues.length).fill(defaultProfileFieldPossibleValue);
          profilefield.PossibleValuesFileUri = null;
          profilefield.dependentOptions = Array(associationValues.length).fill(defaultProfileFieldPossibleValue).map(i => ({ ...i, dependentValues: [{ ...defaultProfileFieldPossibleValue, "associationValue": i.value }] }));
        }
        profilefield.dependentDropdownOptions = associationValues.map(i => ({ key: i.value, text: i.value }));
        profilefield.Editable = dependentField.Editable;
        profilefield.Hidden = dependentField.Hidden;
        profilefield.Mandatory = dependentField.Mandatory;
        profilefield.TopLevelMappingId = confirmVal;
        self.setState({
          noNewChanges: false,
        });
      }
    } else {
      setIsChecked(confirmVal);
      if (!confirmVal) {
        setSelectedVal(null);
        profilefield.dependentOptions = [];
        profilefield.PossibleValuesFileUri = null;
        profilefield.TopLevelMappingId = 0;
        profilefield.PossibleValues = Array(newIndependentProfileFieldsLength).fill(defaultProfileFieldPossibleValue);
        if (profilefield.Type === ProfileFieldTypes.string) {
          profilefield.ValidationLogic = [];
        }
        self.setState({
          noNewChanges: false,
        });
      }
    }
    resetStateValues();
  }

  const dismissConfirmation = () => {
    if (confirmType === profileFieldDependency.dropdown) {
      setSelectedVal(profilefield.TopLevelMappingId);
    } else {
      setIsChecked(!confirmVal);
    }
    resetStateValues();
  }

  const resetStateValues = () => {
    setHideConfirmDialog(true);
    setConfirmType(null);
    setConfirmVal(null);
  }

  const checkNestedLevel = (field, level = 0) => {
    if (field.TopLevelMappingId) {
      level = level + 1;
      const dependentField = self.state.profilefields.find(i => i.MappingId === field.TopLevelMappingId);
      return checkNestedLevel(dependentField, level);
    } else {
      return level;
    }
  };

  const dependencies = self.state.profilefields.filter(i => (i.Type === ProfileFieldTypes.dropdown) && (i.MappingId !== profilefield.MappingId) && i.Editable && !i.Hidden);
  const dropdownOptions = dependencies.map(item => {
    const defaultProfileFieldNameIndex = getProfileFieldTranslationIndex(item.Name);
    const profileFieldNameIndex = getProfileFieldTranslationIndex(item.Name, currentLanguage);
    return ({
      key: item.MappingId,
      text: item.Name[profileFieldNameIndex]?.Value || item.Name[defaultProfileFieldNameIndex]?.Value,
      disabled: self.state.profilefields.some(i => (i.TopLevelMappingId === item.MappingId)) || (checkNestedLevel(item) >= window.associateProfileFieldMaxNestedLevel)
    })
  });
  // It contains parent dependency for already saved field only
  const hasParentDependencyField = !profilefield.newField && (profilefield.TopLevelMappingId > 0);

  return (
    <>
      <TooltipHost
        content={hasParentDependencyField ? translate('DependencyTooltipText') : ''}
        calloutProps={{ gapSpace: 0 }}
      >
        <AddDependencyWrapper onClick={e => e.stopPropagation()}>
          <Checkbox
            label={translate('AddDependency')}
            checked={isChecked}
            onChange={(e, checked) => showConfirmDialog(checked, profileFieldDependency.checkBox)}
            disabled={hasParentDependencyField || !profilefield.newField}
          />
          <Dropdown
            selectedKey={selectedVal}
            onChange={(e, value) => showConfirmDialog(value.key, profileFieldDependency.dropdown)}
            placeholder={translate('ChooseDependency')}
            options={dropdownOptions}
            disabled={!isChecked || hasParentDependencyField || !profilefield.newField}
            styles={{ dropdown: { width: 180 } }}
            ariaLabel='Choose dependency'
          />
        </AddDependencyWrapper>
      </TooltipHost>
      {!hideConfirmDialog && (
        <ConfirmDialog
          confirmDialogProp={hideConfirmDialog}
          title={translate('ChangeDependencyConfirmationText')}
          dismissDialog={dismissConfirmation}
          saveDialog={saveConfirmation}
        />
      )}
    </>
  );
};

export default AddDependencyComponent;
