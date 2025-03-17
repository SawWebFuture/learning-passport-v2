import React from 'react';
import { withLocalize } from 'react-localize-redux';
import { Spinner, SpinnerSize } from '@fluentui/react';
import { CommandBar } from 'office-ui-fabric-react/lib/CommandBar';
import { Dialog, DialogType, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { MessageBar } from 'office-ui-fabric-react/lib/MessageBar';
import { styles } from './../utilities/styles.jsx';
import ProfileFields from './profileFieldsComponent.jsx';
import {
  GetCustomProfileFields, UpdateCustomProfileFields, ValidateCustomProfileFields, SortProfileFields,
} from '../utilities/settingshelper.jsx';
import Alert from 'react-s-alert';
import { ProfileFieldTypes, MaxCustomProfileFieldOptions, defaultProfileFieldPossibleValue, newIndependentProfileFieldsLength } from '../utilities/constants';
import { SpinnerStyles } from '../styles';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';
import { toastHelper, toastType } from '../utilities/toastHelper';

const divStyle = {
  background: styles.background,
}

class Extendedprofile extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      existingdata: [],
      profilefields: [],
      basicfieldslength: 5,
      maxfieldscount: 15,
      hideDialog: true,
      PublishText: '',
      ShowZeroStateHelpText: false,
      ShowZeroStateHelpTextWithPublish: false,
      noNewChanges: true,
      unmount: false,
      isLoading: true,
    };
    this.publishTextRef = React.createRef();
    this.PublishCustomProfileFields = this.PublishCustomProfileFields.bind(this);
    this.Publish = this.Publish.bind(this);
    this._closeDialog = this._closeDialog.bind(this);
  }

  componentDidMount() {
    GetCustomProfileFields(this);
  }

  AddNewField(type) {
    const { translate, activeLanguage } = this.props;
    const { profilefields, maxfieldscount } = this.state;
    const length = profilefields.length;
    if (length < maxfieldscount) {
      trackEvent({
        name: IEventNames.addNewProfileFieldClick,
        eventType: IEventTypes.click,
        pageName: IEventPages.extendedProfileSettings,
        metadata: { fieldType: type },
      });
      SortProfileFields(profilefields);
      const displayorder = length > 0 ? profilefields[length - 1].DisplayOrder : this.state.basicfieldslength;
      let newMappingId = -1;
      if (!profilefields.every(i => i.MappingId > 0)) {
        newMappingId = Math.min(...profilefields.map(j => j.MappingId)) - 1;
      }
      let fieldobject = {
        DefaultValue: null,
        DisplayOrder: displayorder + 1,
        Editable: true,
        Expand: true,
        Hidden: false,
        Mandatory: false,
        MappingId: newMappingId,
        Name: [{ LanguageCode: activeLanguage.code, Value: '', IsDefault: true }],
        Type: ProfileFieldTypes.string,
        ValidationLogic: null,
        newField: true,
      };
      if (type === ProfileFieldTypes.string) {
        fieldobject = {
          ...fieldobject,
          Type: ProfileFieldTypes.string,
          ValidationLogic: [],
          automationId:"single-text-field"
        };
      }
      else if (type === ProfileFieldTypes.dropdown) {
        fieldobject = { ...fieldobject, Type: ProfileFieldTypes.dropdown, PossibleValues: Array(newIndependentProfileFieldsLength).fill(defaultProfileFieldPossibleValue), PossibleValuesFileUri: '' ,automationId:"single-choice-text-field",optionAutomationId:"single-choice"};
      }
      else if (type === ProfileFieldTypes.multiselect) {
        fieldobject = { ...fieldobject, Type: ProfileFieldTypes.multiselect, PossibleValues: Array(newIndependentProfileFieldsLength).fill(defaultProfileFieldPossibleValue), PossibleValuesFileUri: '',automationId:"multiple-choice-text-field" , optionAutomationId:"multi-choice" };
      }
      profilefields.push(fieldobject);
      this.setState({
        profilefields: this.state.profilefields,
        ShowZeroStateHelpText: false,
        noNewChanges: false
      })
    } else {
      Alert.warning(translate('ExtendedProfilesHelpMessage'));
    }
  }

  Publish() {
    const { translate, activeLanguage } = this.props;
    const { profilefields } = this.state;
    const valid = ValidateCustomProfileFields();
    const useBulkUploadFields = profilefields.find(field => (!field.PossibleValuesFileUri && field?.PossibleValues?.length > MaxCustomProfileFieldOptions));
    console.log(useBulkUploadFields)
    if (!valid) {
      toastHelper(translate('FillAllFieldsErrorMessage'), toastType.error);
    }
    if (valid && !useBulkUploadFields) {
      trackEvent({
        name: IEventNames.showPublishProfileFieldsClick,
        eventType: IEventTypes.click,
        pageName: IEventPages.extendedProfileSettings,
      });
      this.setState({ hideDialog: false, PublishText: '' });
    }
    if (useBulkUploadFields) {
      this.setState({
        noNewChanges: false,
        profilefields: profilefields.map(field => (field.MappingId === useBulkUploadFields.MappingId) ? { ...field, Expand: true } : { ...field, Expand: false })
      });
      const profileName = useBulkUploadFields?.Name?.find(item => item.LanguageCode === activeLanguage.code);
      toastHelper(`${translate('DownloadOptionsHelperText')} ${profileName?.Value || ''}`, toastType.error);
    }
  }
  _closeDialog() {
    this.setState({ hideDialog: true, PublishText: '' });
  }
  PublishCustomProfileFields() {
    var publishtext = this.publishTextRef.current.props.value;
    if (publishtext === "Publish") {
      trackEvent({
        name: IEventNames.confirmPublishProfileFieldsClick,
        eventType: IEventTypes.click,
        pageName: IEventPages.extendedProfileSettings,
      });
      UpdateCustomProfileFields(this);
      this.setState({ ShowZeroStateHelpTextWithPublish: false, noNewChanges: true })
    } else {
      this.setState({ PublishText: '' })
      this.publishTextRef.current.focus();
    }
  }

  getErrorMessage = (value) => {
    return $.trim(value).length > 0
      ? ''
      : this.props.translate('TypePublishError');
  }

  handlePublishTextChange(event, value) {
    this.setState({ PublishText: value });
  }

  render() {
    const { translate, activeLanguage } = this.props;
    const itemsNonFocusable = [
      {
        key: 'textfield',
        name: translate('TextFieldToolTip'),
        iconProps: {
          iconName: 'InsertTextBox'
        },
        onClick: () => this.AddNewField(ProfileFieldTypes.string),
        title: translate('TextFieldToolTip'),
        'data-automation-id': 'profile-text-field'
      },
      {
        key: 'dropdown',
        name: translate('SingleChoice'),
        iconProps: {
          iconName: 'ReceiptCheck'
        },
        onClick: () => this.AddNewField(ProfileFieldTypes.dropdown),
        title: translate('SingleSelectToolTip'),
        'data-automation-id': 'profile-choice-field'
      },
      {
        key: 'Multiselect',
        name: translate('MultipleChoice'),
        iconProps: {
          iconName: 'MultiSelect'
        },
        onClick: () => this.AddNewField(ProfileFieldTypes.multiselect),
        title: translate('MultiSelectToolTip'),
        'data-automation-id': 'profile-multiselect-field'
      }
    ];
    const { profilefields, hideDialog, PublishText, ShowZeroStateHelpText, ShowZeroStateHelpTextWithPublish, noNewChanges, unmount, isLoading } = this.state;

    return (
      <div className="main-wrapper ms-bgColor-white">
        <div className="main-top-head-sticky">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-container ms-clearfix">
              <div className="pull-left">
                <div className="captionTitle">
                  <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate">{translate('ExtendedProfiles')}</h4>
                </div>
              </div>
              <div className="pull-right btn-custom-bgcolor">
                {(!ShowZeroStateHelpText || ShowZeroStateHelpTextWithPublish) &&
                  <PrimaryButton disabled={noNewChanges} ariaLabel={translate('Publish')} onClick={this.Publish} iconProps={{ iconName: 'PublishContent' }} className="ms-button-yellow ms-hiddenMdDown" text={translate('Publish')} data-automation-id="publish-btn" />
                }
              </div>
            </div>
          </div>
          <div className="head-commandbar">
            <div className="ms-container">
              <CommandBar isSearchBoxVisible={false} items={itemsNonFocusable} />
            </div>
          </div>
        </div>
        <div className="main-body-content">
          <div className="ms-container">
            {isLoading && (<Spinner styles={SpinnerStyles} size={SpinnerSize.large} />)}
            {profilefields.length > 0 && !unmount &&
              <div>
                <MessageBar className="messageBox">{translate('ExtendedProfilesHelpMessage')}</MessageBar>
                <ProfileFields self={this} profilefields={profilefields} activeLanguage={activeLanguage} translate={translate} />
              </div>
            }
            {ShowZeroStateHelpText &&
              <div className="ms-textAlignCenter field-intialstate">
                <img src="/Content/images/arrow-up.png" alt={translate('EditNote')} />
                <Icon ariaLabel={translate('EditNote')} iconName='EditNote' className='ms-IconExample ms-fontSize-su text-ftcolor-regular' />
                <h4>{translate('ExtendedProfileZeroStateNote1')}</h4>
                <p>{translate('ExtendedProfileZeroStateNote2')}</p>
              </div>
            }
          </div>
        </div>
        <Dialog
          hidden={hideDialog}
          onDismiss={this._closeDialog}
          dialogContentProps={{
            type: DialogType.normal,
            title: translate('ReadyToPublish'),
            subText: translate('ExtendedProfilePublishConfirmMessage')
          }}
          modalProps={{
            titleAriaId: 'myLabelId',
            subtitleAriaId: 'mySubTextId',
            isBlocking: false,
            containerClassName: 'ms-dialogMainOverride'
          }}
        >
          {isLoading && (<Spinner styles={SpinnerStyles} size={SpinnerSize.large} />)}
          <TextField ariaLabel={translate('TypePublishLabel')} onChange={this.handlePublishTextChange.bind(this)} ref={this.publishTextRef} className="txtpublish" value={PublishText} label={translate('TypePublishLabel')} validateOnFocusOut={true} validateOnFocusIn={true} validateOnLoad={false} onGetErrorMessage={this.getErrorMessage} onKeyDown={(event) => (event.which === 13 || event.keyCode === 13) && this.PublishCustomProfileFields()} data-automation-id="publish-text-input" />
          <DialogFooter>
            <DefaultButton role="button" ariaLabel={translate('CancelSmall')} onClick={this._closeDialog} text={translate('CancelSmall')} data-automation-id="cancel-profile-fields-btn" />
            <PrimaryButton role="button" ariaLabel={translate('Publish')} className="ms-button-yellow" onClick={this.PublishCustomProfileFields} text={translate('Publish')} data-automation-id="save-profile-fields-btn" />
          </DialogFooter>
        </Dialog>
      </div>
    );
  }
}

export default withLocalize(Extendedprofile);
