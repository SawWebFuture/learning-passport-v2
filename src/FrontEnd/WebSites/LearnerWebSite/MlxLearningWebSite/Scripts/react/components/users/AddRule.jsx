import React from 'react';
import { Dropdown } from 'office-ui-fabric-react/lib/Dropdown';
import { TagPicker } from 'office-ui-fabric-react/lib/Pickers';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { Translate } from 'react-localize-redux';
import { getProfileFieldTranslationIndex } from '../utilities/settingshelper';
import { ProfileFieldTypes, textFieldIcon, singleChoiceIcon, multiChoiceIcon } from '../utilities/constants';
import { getProfileFieldSearchOptions } from '../utilities/ProfileHelper';

class AddRule extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      hover: false
    }
  }

  _onResolveSuggestions = (filterText, currentSelected) => {
    let tags = [];
    tags.splice(0, 0, { key: filterText, name: filterText, state: 'new' });
    return tags ? tags
      .filter(tag => tag.name.toLowerCase().indexOf(filterText.toLowerCase()) === 0)
      .filter(tag => !this._listContainsDocument(tag, currentSelected))
      : [];
  }
  _listContainsDocument = (tag, tagList) => {
    if (!tagList || !tagList.length || tagList.length === 0) {
      return false;
    }
    return tagList.filter(compareTag => compareTag.key === tag.key).length > 0;
  }
  _getTextFromItem = (item) => {
    return item.name;
  }
  _onInputChange = (input) => {
    return input;
  }
  render() {
    const { options, rule, rules, updateOptions, ruleIdx, UpdateTags, removeRule, storedOptions = [] } = this.props;
    const dropdownOptions = options.map(i => {
      const translationIndex = getProfileFieldTranslationIndex(i.text);
      return ({ ...i, text: i.text[translationIndex].Value });
    });
    const ruleField = options.find(item => (item.key === parseInt(rule.fieldKey)));
    const optionsSelected = [...rule.expr.operands, ...storedOptions];
    const dependentField = (ruleField?.TopLevelMappingId) && rules.find(item => item.fieldKey == ruleField.TopLevelMappingId)?.expr.operands;
    const getTags = async (filter) => {
      let tagOptions = [];
      if (dependentField && dependentField.length > 0) {
        tagOptions = await dependentField.reduce(async (promise, field) => {
          return promise.then(async last => {
            const response = filter.trim() ? await getProfileFieldSearchOptions(filter, rule.fieldKey, 10, field) : null;
            if (response && response.length > 0) {
              for (let i = 0; i < optionsSelected.length; i++) {
                const index = response.indexOf(optionsSelected[i])
                if (index > -1) {
                  response.splice(index, 1);
                }
              }
            }
            return response && [ ...last, ...response.map(item => ({ key: item, name: item })) ]
          })
        }, Promise.resolve([]));
        return tagOptions;
      } else {
        const response = filter.trim() ? await getProfileFieldSearchOptions(filter, this.props.rule.fieldKey, 10) : null;
        if (response && response.length > 0) {
          for (let i = 0; i < optionsSelected.length; i++) {
            const index = response.indexOf(optionsSelected[i])
            if (index > -1) {
              response.splice(index, 1);
            }
          }
          tagOptions = response && response.map(item => ({ key: item, name: item }));
        }
        return tagOptions;
      }
    };
    const getEmptyTags = () => {
      const fieldDropDownOptions = (ruleField && ruleField.possibleValues) ? (dependentField ? [...ruleField.possibleValues.filter(i => dependentField.includes(i.associationValue))] : ((ruleField?.TopLevelMappingId > 0) ? [] : [...ruleField.possibleValues])) : [];
      let tagOptions = [];
      if (fieldDropDownOptions.length > 0) {
        for (let i = 0; i < optionsSelected.length; i++) {
          const index = fieldDropDownOptions.findIndex(opt => opt.value === optionsSelected[i]);
          if (index > -1) {
            fieldDropDownOptions.splice(index, 1);
          }
        }
        tagOptions = fieldDropDownOptions && fieldDropDownOptions.map(item => ({ key: item.value, name: item.value }));
      }
      return tagOptions;
    }
    const fieldType = ruleField && ruleField.type;
    const imageSource = (fieldType === ProfileFieldTypes.string) ? textFieldIcon : (fieldType === ProfileFieldTypes.dropdown) ? singleChoiceIcon : (fieldType === ProfileFieldTypes.multiselect) ? multiChoiceIcon : null;
    let pickerProps = (fieldType !== ProfileFieldTypes.string) ? {
      suggestionsHeaderText: <Translate id="SmartGroupDropDownOptionsText" />,
      noResultsFoundText: <Translate id="SmartGroupNoOptionsText" />
    } : {
      suggestionsHeaderText: <Translate id="SmartGroupTextFieldTagText" />,
      noResultsFoundText: <Translate id="SmartGroupNoOptionsText" />
    }

    return (
      <Translate>
        {({ translate }) => (
          <div className="row-rules">
            <span className="spanText">{translate('If')}</span>
            <div className="dropDown-wrapper">
              <div className={(this.state.hover) ? "groups-options-dropDown-hover" : "groups-options-dropDown"}>
                {(imageSource !== null) ?
                  <img src={imageSource} alt={translate('SmartGroupFieldImageAltText')} className="dropDown-icon-image" />
                  : null}
              </div>
              <Dropdown
                placeHolder={translate('SelectLabel')}
                options={dropdownOptions}
                onChanged={(e) => updateOptions && updateOptions(e, ruleIdx)}
                onMouseOver={() => this.setState({ hover: true })}
                onMouseLeave={() => this.setState({ hover: false })}
                ariaLabel="Dropdown Group Options"
                selectedKey={ruleField?.key || null}
                disabled={ruleField?.key}
                data-automation-id="profile-field-dropdown"
                aria-disabled="false"
              />
            </div>
            <span className="spanText">{translate('Is')}</span>
            <div className="tag-picker-wrapper">
              <TagPicker
                onResolveSuggestions={(ruleField && ruleField.possibleValues) ? ((fieldType !== ProfileFieldTypes.string) ? getTags : getEmptyTags) : this._onResolveSuggestions}
                onEmptyResolveSuggestions={(ruleField && ruleField.possibleValues) ? getEmptyTags : null}
                getTextFromItem={this._getTextFromItem}
                onInputChange={this._onInputChange}
                onChange={(item) => UpdateTags(item, ruleIdx)}
                pickerSuggestionsProps={pickerProps}
                inputProps={{ 'aria-label': 'Tag Picker', placeholder: translate('SearchProfileFieldPlaceholder'), 'data-automation-id': 'options-input' }}
                selectedItems={rule.expr.operands.map(item => ({ key: item, name: item, state: 'new' }))}
                ariaLabel="Add rule text input"
              />
            </div>
            {removeRule && (
              <span className="ms-hover-icon">
                <IconButton
                  iconProps={{ iconName: 'Delete' }}
                  title="Delete"
                  ariaLabel="Delete"
                  onClick={() => removeRule(ruleIdx, rule)}
                  data-automation-id="remove-rule-btn"
                />
              </span>
            )}
          </div>
        )}
      </Translate>
    )
  }
}

export default AddRule;
