import React from 'react';
import DOMPurify from 'dompurify';
import { Dropdown } from '@fluentui/react';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { toastHelper } from '../../utilities/toastHelper';
import { ProfileFieldTypes, defaultValidationData } from '../../utilities/constants';

const hiddenTextField = { root: { visibility: 'hidden', position: 'absolute' } };

class FieldOption extends React.Component {
  constructor(props) {
    super(props)
    this.RemoveOption = this.RemoveOption.bind(this);
    this.showValidationPanel = this.showValidationPanel.bind(this);
    this.updateDependentOption = this.updateDependentOption.bind(this);
  }

  handleOptionTitleChange(event, value) {
    const { dependentValue, optionkey } = this.props;
    if (this.props.profilefield.TopLevelMappingId && dependentValue) {
      const dependentIndex = this.props.profilefield.dependentOptions.findIndex(i => i.value === dependentValue.value);
      this.props.profilefield.dependentOptions[dependentIndex].dependentValues[optionkey] = { ...this.props.profilefield.dependentOptions[dependentIndex].dependentValues[optionkey], value: value };
      if (this.props.profilefield?.dependentOptions?.length > 0) {
        let dependentOpts = [];
        for (var i of this.props.profilefield.dependentOptions) {
          dependentOpts = [...dependentOpts, ...i.dependentValues];
        }
        this.props.profilefield.PossibleValues = [...dependentOpts];
      }
    } else {
      this.props.profilefield.PossibleValues[optionkey] = { ...this.props.profilefield.PossibleValues[optionkey], value: value };
    }
    this.props.self.setState({
      noNewChanges: false
    });
  }

  getErrorMessage = (value) => {
    const { translate } = this.props;
    return $.trim(value).length > 0
      ? ''
      : translate('CEPleaseEnterOptionText', { 0: translate('Option') });
  }

  showValidationPanel(evt) {
    evt.stopPropagation();
    this.props.toggleValidationPanel && this.props.toggleValidationPanel(true);
  }

  RemoveOption(evt, optionkey) {
    evt.stopPropagation();
    const { dependentValue, showDropdown, self, profilefield } = this.props;
    let deletedOption;
    if (showDropdown && profilefield.dependentOptions) {
      let options = this.props.profilefield.dependentOptions;
      deletedOption=options[optionkey];
      options.splice(optionkey, 1);
    } else if (this.props.profilefield.TopLevelMappingId && dependentValue) {
      const dependentIndex = this.props.profilefield.dependentOptions.findIndex(i => i.value === dependentValue.value);
      let options = this.props.profilefield.dependentOptions[dependentIndex].dependentValues;
      deletedOption=options[optionkey];
      options.splice(optionkey, 1);
    } else {
      let options = this.props.profilefield.PossibleValues;
      deletedOption=options[optionkey];
      options.splice(optionkey, 1);
    }
    if(showDropdown && this.props.profilefield.TopLevelMappingId){
      const dependentParentIndex=self.state.profilefields.findIndex(i => i.MappingId === profilefield.TopLevelMappingId);
      const dropdownValuesIndex= this.props.profilefield.dependentDropdownOptions.findIndex(i=>i.key===deletedOption.value);
      const dropdownValues=this.props.profilefield.dependentDropdownOptions;
      dropdownValues.splice(dropdownValuesIndex,1)
      const parentElement=self.state.profilefields[dependentParentIndex];
      const possibleValueIndex=parentElement?.PossibleValues?.findIndex(i=>i.value===deletedOption.value);
      const options= self.state.profilefields[dependentParentIndex].PossibleValues;
      options.splice(possibleValueIndex,1);
      if(parentElement.TopLevelMappingId>0){
        const dependentOptionsIndex=parentElement?.dependentOptions?.findIndex(i=>i.value===deletedOption.associationValue)
        const depentIndex=parentElement?.dependentOptions[dependentOptionsIndex]?.dependentValues?.findIndex(i=>i.value===deletedOption.value)
        const dependentOptions=self.state.profilefields[dependentParentIndex].dependentOptions[dependentOptionsIndex].dependentValues;
        dependentOptions.splice(depentIndex,1);
      }
    }
    if (profilefield.TopLevelMappingId && profilefield.dependentOptions) {
      if (this.props.profilefield.Type !== ProfileFieldTypes.string) {
        if (this.props.profilefield.dependentOptions.length > 0) {
          let dependentOpts = [];
          for (var i of this.props.profilefield.dependentOptions) {
            dependentOpts = [...dependentOpts, ...i.dependentValues];
          }
          this.props.profilefield.PossibleValues = [...dependentOpts];
        } else {
          this.props.profilefield.PossibleValues = [];
        }
      }
      this.props.profilefield.dependentDropdownOptions = this.props.profilefield?.dependentDropdownOptions?.map(i => ({ ...i, disabled: this.props.profilefield.dependentOptions.some(j => j.value === i.text) }));
    }
    if (this.props.profilefield.Type === ProfileFieldTypes.string) {
      this.props.profilefield.ValidationLogic = this.props.profilefield.ValidationLogic.filter((i, index) => (optionkey !== index));
    }
    this.props.self.setState({
      profilefields: this.props.self.state.profilefields,
      noNewChanges: false
    });
  }

  updateDependentOption(e, value) {
    const { optionkey } = this.props;
    if (this.props.profilefield.Type !== ProfileFieldTypes.string) {
      this.props.profilefield.dependentOptions[optionkey].value = value.text;
      this.props.profilefield.dependentOptions[optionkey].dependentValues = this.props.profilefield.dependentOptions[optionkey].dependentValues.map(i => ({ ...i, "associationValue": value.text }));
      if (this.props.profilefield?.dependentOptions?.length > 0) {
        let dependentOpts = [];
        for (var i of this.props.profilefield.dependentOptions) {
          dependentOpts = [...dependentOpts, ...i.dependentValues];
        }
        this.props.profilefield.PossibleValues = [...dependentOpts];
      }
    } else {
      this.props.profilefield.dependentOptions = this.props.profilefield.dependentOptions.map((i, index) => (optionkey === index) ? ({ ...i, value: value.text }) : ({ ...i }));
      this.props.profilefield.ValidationLogic = this.props.profilefield?.ValidationLogic?.map((i, index) => (optionkey === index) ? ({ ...i, "AssociationValue": value.text }) : ({ ...i }));
    }
    this.props.profilefield.dependentDropdownOptions = this.props.profilefield.dependentDropdownOptions.map(i => (i.text === value.text) ? ({ ...i, disabled: true }) : ({ ...i, disabled: this.props.profilefield.dependentOptions.some(j => j.value === i.text) }));
    this.props.self.setState({
      noNewChanges: false
    });
  }

  render() {
    const {
      optionvalue,
      placeholder,
      optionkey,
      isDropDown,
      translate,
      hasDependentField,
      profilefield,
      isNew,
      isDelete,
      showDropdown,
      onUpdate
    } = this.props;
    // It contains parent dependency for already saved field only
    const hasParentDependencyField = !profilefield.newField && (profilefield.TopLevelMappingId > 0);
    const disableValidationPanel = optionvalue === ""
    return (
      <TooltipHost
        content={(isDropDown) ? translate('SingleSelectToolTip') : translate('MultiSelectToolTip')}
        hostClassName="FullWidth-Tooltip"
        closeDelay={0}
        calloutProps={{ gapSpace: 0 }}
        directionalHint={DirectionalHint.topLeftEdge}
      >
        <div className="field-group">
          <label className={isDropDown ? "ms-radioBox" : "ms-checkBox"}></label>
          {showDropdown ? (
            <>
              <Dropdown
                selectedKey={optionvalue}
                onChange={this.updateDependentOption}
                options={profilefield.dependentDropdownOptions}
                onClick={(e) => e.stopPropagation()}
                styles={{ root: { flex: 1 } }}
                disabled={hasDependentField || hasParentDependencyField}
                ariaLabel={`option ${optionvalue}`}
              />
              <TextField value={DOMPurify.sanitize(optionvalue)} styles={hiddenTextField} />
            </>
          ) : (
            <TextField
              ariaLabel={`${DOMPurify.sanitize(placeholder)} ${isDropDown ? "Learners can select only one of the added options" : "Learner can select one or more of the added options"}`}
              className="txtfieldoption"
              onChange={this.handleOptionTitleChange.bind(this)}
              value={DOMPurify.sanitize(optionvalue)}
              placeholder={DOMPurify.sanitize(placeholder)}
              validateOnFocusOut={true}
              validateOnFocusIn={true}
              validateOnLoad={false}
              onBlur={onUpdate}
              onGetErrorMessage={this.getErrorMessage}
              onClick={(e) => e.stopPropagation()}
              data-automation-id={this.props?.profilefield?.optionAutomationId ?`option-input-${optionkey}-${this.props.profilefield.optionAutomationId}`: `option-input-${optionkey}`}
              disabled={!this.props.isEdit}
            />
          )}
          {(profilefield.Type === ProfileFieldTypes.string) && profilefield.TopLevelMappingId && (
            <IconButton
              onClick={this.showValidationPanel}
              iconProps={{ iconName: 'AlertSettings' }}
              title=""
              ariaLabel='Set validation criteria'
              disabled={disableValidationPanel || hasParentDependencyField}
              data-automation-id={`${optionvalue}-option-rules-btn`}
            />
          )}
          <IconButton
            onClick={((e) => this.RemoveOption(e, optionkey))}
            iconProps={{ iconName: 'Delete' }}
            title=""
            ariaLabel='delete'
            disabled={showDropdown || isNew ? !isDelete : hasDependentField}
            data-automation-id={`${optionvalue}-option-delete-btn`}
          />
        </div>
      </TooltipHost>
    )
  }
};

export default FieldOption;