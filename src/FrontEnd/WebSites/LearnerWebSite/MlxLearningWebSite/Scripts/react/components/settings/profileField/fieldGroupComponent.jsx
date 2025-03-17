import React from 'react';
import DOMPurify from 'dompurify';
import FieldOption from './fieldOption.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../../utilities/AppInsighthelper';
import { MaxCustomProfileFieldOptions, defaultProfileFieldPossibleValue } from '../../utilities/constants';
import AddOption from './AddOption';
import AssociateField from './AssociateField';

class FieldGroup extends React.Component {
  constructor(props) {
    super(props)
    this.state = {
      refreshcontent: false,
    }
    this.addoptionclick = this.addoptionclick.bind(this);
    this.onUpdate = this.onUpdate.bind(this);
  }

  onUpdate(e, associationValue = null, dependentIndex=-1,nestedIndex=-1){
    e.stopPropagation();
    const { profilefield, self} = this.props;
    const profileFileds=[...self.state.profilefields];
    const existingDropDownValues=[...profileFileds[dependentIndex].dependentDropdownOptions];
      const parentValue=profilefield?.PossibleValues?.find(i=>i?.value && existingDropDownValues.findIndex(x=>x.key===i.value)===-1)
      if(parentValue && dependentIndex >=0){
        if(nestedIndex >=0 && !profilefield.TopLevelMappingId){
          profilefield.PossibleValues[nestedIndex].isDelete=false;
        }else if(nestedIndex >=0){
          const findIndex=profilefield?.dependentOptions[nestedIndex]?.dependentValues?.findIndex(x=>x.value===parentValue.value)
          if(findIndex>=0){
            profilefield.dependentOptions[nestedIndex].dependentValues[findIndex].isDelete=false;
          }
        }
    
      const existingdependentOptions=[...profileFileds[dependentIndex].dependentOptions];
      const hasUpdatedParentValue=existingdependentOptions.find(i=>profilefield?.PossibleValues?.findIndex(x=>x.value===i.value)===-1)
      if(!hasUpdatedParentValue){
      profileFileds[dependentIndex].dependentDropdownOptions = [...existingDropDownValues,{ key: parentValue.value, text: parentValue.value }];
      profileFileds[dependentIndex].dependentOptions=[...existingdependentOptions, { associationValue: associationValue, value: parentValue.value,dependentValues:[{associationValue: parentValue.value, value: '', isEdit: true,isDelete: true, isNew: true}]}]
     }else{
    const findDropDownindex=existingDropDownValues.findIndex(x=>x.key===hasUpdatedParentValue.value)
    const findDependentOptionindex=existingdependentOptions.findIndex(x=>x.value===hasUpdatedParentValue.value)
    const nestedIndex=self?.state?.profilefields?.findIndex(i => i?.TopLevelMappingId === profileFileds[dependentIndex]?.MappingId);
    if(nestedIndex >=0){
      const dependentOptions= profileFileds[nestedIndex]?.dependentOptions?.map(value=>{
      if(value.associationValue===hasUpdatedParentValue.value){
        return {...value,associationValue: parentValue.value}
      }
      return value
    })
    profileFileds[nestedIndex].dependentOptions=dependentOptions;
    }

    const possibleValues= profileFileds[dependentIndex]?.PossibleValues?.map((value)=>{
      if(value.associationValue===hasUpdatedParentValue.value){
        return {...value,associationValue: parentValue.value}
      }
      return value
    })
    const previouseDependentOptions=profileFileds[dependentIndex].dependentOptions[findDependentOptionindex]
    const dependentValues=previouseDependentOptions?.dependentValues?.map(values=>{
      return {...values, associationValue: parentValue.value}
    })
    profileFileds[dependentIndex].PossibleValues=possibleValues;
    profileFileds[dependentIndex].dependentDropdownOptions[findDropDownindex] = { key: parentValue.value, text: parentValue.value };
    profileFileds[dependentIndex].dependentOptions[findDependentOptionindex]={...previouseDependentOptions, value: parentValue.value,dependentValues}
  }
      self.setState({
      profilefields: [...profileFileds],
    });
  }
  }

  addoptionclick(e, associationValue = null, isDependentField = false) {
    e.stopPropagation();
    const { profilefield, self } = this.props;
    const dependentField = self.state.profilefields.find(i => i.MappingId === profilefield.TopLevelMappingId);
    trackEvent({
      name: IEventNames.addProfileFieldOptionClick,
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
    });
      if (associationValue !== null) {
        profilefield.dependentOptions.map(i => {
          if (i.value === associationValue) {
            i.dependentValues.push({ ...defaultProfileFieldPossibleValue, "associationValue": associationValue,isEdit: true, isDelete: true,isNew: true });
          }
        });
      }
      if (isDependentField) {
        profilefield.dependentOptions.push({ ...defaultProfileFieldPossibleValue, dependentValues: [{ ...defaultProfileFieldPossibleValue, "associationValue": defaultProfileFieldPossibleValue.value, isEdit: true }] });
      }
      if(!dependentField){
      profilefield.PossibleValues.push({ ...defaultProfileFieldPossibleValue, "associationValue": associationValue,isEdit: true, isDelete: true,isNew: true });
      }
      this.setState({
        refreshcontent: true
      });
      self.setState({
        noNewChanges: false,
        profilefields: self.state.profilefields,
      });
  }

  render() {
    const { profilefield, self, isDropDown, hasDependentField, translate } = this.props;
    const parentField = profilefield.TopLevelMappingId ? self.state.profilefields.find(i => i.MappingId === profilefield.TopLevelMappingId) : null;
    const dependentChildrenIndex=self.state.profilefields.findIndex(i => i.TopLevelMappingId === profilefield.MappingId);
    return (
      <div className="field-options">
        {(profilefield.TopLevelMappingId && profilefield?.dependentOptions?.length > 0) ? (
          profilefield.dependentOptions.map((value, index) => (
            <React.Fragment key={index}>
              <FieldOption
                isDelete={!value.dependentValues.length}
                self={self}
                isDropDown={true}
                profilefield={profilefield}
                dependentValue={value}
                optionkey={index}
                optionvalue={DOMPurify.sanitize(value.value)}
                hasDependentField={hasDependentField}
                translate={translate}
                showDropdown={true}
              />
              <AssociateField
                onUpdate={dependentChildrenIndex>=0 ? (e) => this.onUpdate(e, value.value,dependentChildrenIndex,index) : null}
                dependentValue={value}
                profilefield={profilefield}
                self={self}
                isDropDown={isDropDown}
                addNewOption={this.addoptionclick}
                hasDependentField={hasDependentField}
                translate={translate}
              />
            </React.Fragment>
          ))
        ) : (
          profilefield.PossibleValues.map((value, index) => (
            <FieldOption
              onUpdate={dependentChildrenIndex>=0 ? (e) => this.onUpdate(e, null,dependentChildrenIndex,index) : null}
              key={index}
              self={self}
              isDropDown={isDropDown}
              profilefield={profilefield}
              optionkey={index}
              isDelete={value?.isDelete}
              isEdit={value?.isEdit}
              isNew={value?.isNew}
              optionvalue={DOMPurify.sanitize(value.value)}
              placeholder={`${translate('CEOptionLabel')} ${(1 + index)}`}
              hasDependentField={hasDependentField}
              translate={translate}
            />
          ))
        )}
        {(profilefield.PossibleValues.length === 0) ? (
          <label className={"ms-fontColor-red"}>
            {!parentField?.PossibleValuesFileUri ? translate('CECreateAtLeastOneOption') : `${translate('BulkUploadDependencyText')} ${translate('DependencyTooltipText')}`}
          </label>
        ) : null
        }
        <AddOption
          showAddOption={!profilefield.TopLevelMappingId}
          profilefield={profilefield}
          addNewOption={(e) => this.addoptionclick(e, null, (profilefield.newField && profilefield.TopLevelMappingId))}
          isDisabled={(MaxCustomProfileFieldOptions <= profilefield.PossibleValues.length) || (profilefield?.TopLevelMappingId ? (!profilefield.newField || profilefield.dependentDropdownOptions?.length <= profilefield.dependentOptions?.length || !hasDependentField) : false)}
          translate={translate}
        />
      </div>
    )
  }
}

export default FieldGroup;