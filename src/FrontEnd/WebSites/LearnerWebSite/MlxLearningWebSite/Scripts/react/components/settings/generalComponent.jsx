import React from 'react';
import Alert from 'react-s-alert';
import { withLocalize } from 'react-localize-redux';
import { Text, DirectionalHint,TooltipHost } from '@fluentui/react';
import { PrimaryButton, IconButton } from 'office-ui-fabric-react/lib/Button';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { Toggle } from 'office-ui-fabric-react/lib/Toggle';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { GeneralUpdatePrivacyTerms, GetOrganizationConfig, decodeString, getGlobalDefaultSettings, updateGlobalDefaultSettings, UserAuthMigration, getMigrationLinks } from '../utilities/settingshelper.jsx';
import { IsWebUrlValid } from '../utilities/courseContentHelper';
import { Checkbox } from 'office-ui-fabric-react/lib/Checkbox';
import { Dialog, DialogType} from 'office-ui-fabric-react/lib/Dialog';
import { trackEvent, IEventNames, IEventTypes, IEventPages } from '../utilities/AppInsighthelper';
import { styles } from './../utilities/styles.jsx';
import Dropzone from 'react-dropzone';
import "./style.css";

var LanguagesSupported = {};
const divStyle = {
  background: styles.background,
}

const { isMultiOrgDeployment } = window;
class General extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      checkedValue: false,
      appTitle: '',
      privacyTerms: '',
      OrgData: {},
      isApplyChangesDisabled: true,
      whiteList: false,
      toggleValue: '',
      restrictedGroup: false,
      restrictedGroupToggleValue: '',
      allLanguages: [],
      migrationCSVfile : {},
      migrationCSVstatus : { csvUploadLoading : false, csvUploadError: undefined, csvUploadSuccess: false },
      isMigrationSubmitDisabled : true,
      isMigrationDialogHidden : true,
      migrationLinks: []
    };
    this.txtPrivacyTermsRef = React.createRef();
    this.txtPortalNameRef = React.createRef();
    this.ApplyChanges = this.ApplyChanges.bind(this);
    this.languageSelectCheckBoxInput = React.createRef();
  }
  setGeneralSettings = () => {
    GetOrganizationConfig(this, this.props?.selectedOrganizationId);
    if(!isMultiOrgDeployment){
      getGlobalDefaultSettings(this.props.translate,(response)=>{
        this.setState({
          whiteList: response.Whitelist ? true : false,
            toggleValue: response.Whitelist ? this.props.translate('Enabled') : this.props.translate('Disabled'),
            restrictedGroup: (response.RestrictedGroup) ? true : false,
            restrictedGroupToggleValue: response.RestrictedGroup ? this.props.translate('Enabled') : this.props.translate('Disabled')
       })
      })
    }
  }

  loadMigrationLinks = () => {
    getMigrationLinks((links) => {
      this.setState({ migrationLinks: links });
    });
  };

 componentDidMount() {
  this.setGeneralSettings();
  this.loadMigrationLinks();
}

  componentDidUpdate(prevProps) {
    if(this.state.refreshcontent === true || (prevProps.selectedOrganizationId && this.props.selectedOrganizationId && prevProps.selectedOrganizationId !== this.props.selectedOrganizationId)){
      if(isMultiOrgDeployment){
        GetOrganizationConfig(this, this.props?.selectedOrganizationId);
      }
      else{
        this.setGeneralSettings()
      }
    }
  }

  ApplyChanges() {
    const { translate } = this.props;
    var PrivacyTerms = this.txtPrivacyTermsRef.current.props.value;
    var PortalName = this.txtPortalNameRef.current.props.value;
    let languagesEnabled = []
    this.state.allLanguages.map(element => {
      if (element.checked === true) {
        if (element.defaultLanguage === true) {
          languagesEnabled.unshift(element.key);
        } else {
          languagesEnabled.push(element.key);
        }
      }
    });
    languagesEnabled = languagesEnabled.join(';');
    const globalConfigPayload = {Whitelist:this.state.whiteList,RestrictedGroup:this.state.restrictedGroup};
    if (languagesEnabled === '') {
      Alert.error(translate('LanguageNoChoiceSelectedError'));
    } else if (PortalName == null || PortalName.trim() == "") {
      Alert.error(translate('PortalName_Error'));
    } else if (this.state.checkedValue == true && IsWebUrlValid(PrivacyTerms, translate)) {
      // checked code here
      Promise.all([ 
        GeneralUpdatePrivacyTerms(this, PrivacyTerms,this.state.whiteList, this.state.restrictedGroup, languagesEnabled, this.props?.selectedOrganizationId,false),
        (!isMultiOrgDeployment && updateGlobalDefaultSettings(globalConfigPayload,translate,false))
      ]).then(()=>{
        Alert.success(translate('SettingsUpdatedSuccessfully'));
      })
      .catch(
        () => Alert.error(translate('SettingsUpdateError'))
      )
    } else if (this.state.checkedValue == false) {
      // unchecked code here
      Promise.all([ 
        GeneralUpdatePrivacyTerms(this, "", this.state.whiteList, this.state.restrictedGroup, languagesEnabled, this.props?.selectedOrganizationId,false),
        (!isMultiOrgDeployment && updateGlobalDefaultSettings(globalConfigPayload,translate,false))
      ]).then(()=>{
        Alert.success(translate('SettingsUpdatedSuccessfully'));
      })
      .catch(
        () => Alert.error(translate('SettingsUpdateError'))
      )
    }
    trackEvent({
      name: IEventNames.generalSettingsUpdateClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.generalSettings,
      metadata: {
        AppTitle: this.txtPortalNameRef.current.props.value,
        LanguagesEnabled: languagesEnabled,
      }
    });
  }

  CheckToggle(checked) {
    trackEvent({
      name: IEventNames.privacyTermsToggleChange, 
      eventType: IEventTypes.change,
      pageName: IEventPages.generalSettings,
    });
    if (checked) {
      this.setState({
        checkedValue: true,
        isApplyChangesDisabled: false,

      });
    } else {
      this.setState({
        checkedValue: false,
        privacyTerms: "",
        isApplyChangesDisabled: false,

      });
    }
  }

  CheckUserAccess(checked) {
    trackEvent({
      name: IEventNames.restrictedUserAccessToggleChange, 
      eventType: IEventTypes.change,
      pageName: IEventPages.generalSettings,
    });
    if (checked) {
      this.setState({
        whiteList: true,
        toggleValue: this.props.translate('Enabled'),
        isApplyChangesDisabled: false,

      });
    } else {
      this.setState({
        whiteList: false,
        toggleValue: this.props.translate('Disabled'),
        isApplyChangesDisabled: false,

      });
    }
  }

  RestrictedGroupAccess(checked) {
    trackEvent({
      name: IEventNames.restrictedCourseAssignmentToggleChange, 
      eventType: IEventTypes.change,
      pageName: IEventPages.generalSettings,
    });
    if (checked) {
      this.setState({
        restrictedGroup: true,
        restrictedGroupToggleValue: this.props.translate('Enabled'),
        isApplyChangesDisabled: false,

      });
    } else {
      this.setState({
        restrictedGroup: false,
        restrictedGroupToggleValue: this.props.translate('Disabled'),
        isApplyChangesDisabled: false,

      });
    }
  }

  handleAppTitleChange(event, value) {
    const disableApplyBtn =  this.txtPrivacyTermsRef.current.props.value !== this.state.OrgData.OrganizationSetting.AppTitle ?{isApplyChangesDisabled: false}:{}
    this.setState({
       appTitle: value,
       ...disableApplyBtn
    });
  }

  handlePrivacyTermsChange(event, value) {
    const disableApplyBtn =  this.txtPortalNameRef.current.props.value !== this.state.OrgData.OrganizationSetting.PrivacyTerms ?{isApplyChangesDisabled: false}:{}
    if (this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.PrivacyTerms) {
      this.state.OrgData.OrganizationSetting.PrivacyTerms = '';
    }
    this.setState({
       privacyTerms: value,
       ...disableApplyBtn
    });
  }

  makeDefaultHandler(selectedIndex, evt) {
    let languages = [...this.state.allLanguages];
    let selectedLanguages = []
    let unSelectedLanguages = []

    selectedLanguages = languages.filter(item => item.checked === true);
    unSelectedLanguages = languages.filter(item => item.checked === false);

    selectedLanguages.map((item, index) => {
      if (index === selectedIndex) {
        item.defaultLanguage = true;
        trackEvent({
          name: IEventNames.defaultLanaguageChangeClick, 
          eventType: IEventTypes.click,
          pageName: IEventPages.generalSettings,
          metadata: { language: item },
        });
      } else {
        item.defaultLanguage = false;
      }
    })

    languages = selectedLanguages.concat(unSelectedLanguages);
    this.setState({
      allLanguages: languages,
      isApplyChangesDisabled: false
    });
  }

  _checkBoxRenderer(value, index) {
    let disabled = false;
    const { translate } = this.props;
    return (
      <div className="languages-checkbox" key={index}>
        <Checkbox
          onChange={this.onChangeCheckBoxHandler.bind(this, value)}
          checked={value.checked}
          disabled={disabled}
          label={value.value}
          inputProps={{ 'data-automation-id': `${value.value}-check-box` }}
          ariaLabel={value.defaultLanguage ? `${value.value} ${translate('DefaultString')}` : value.value}
        />
        {value.checked ? !value.defaultLanguage ? <Text variant="xSmall" as="button" tabIndex={0} role="button" aria-label="Mark as Default" className="mark-as-default" onClick={this.makeDefaultHandler.bind(this, index)}>{translate('MarkDefault')}</Text> :
          <span role="status" aria-label={translate('DefaultString')} className="default-language">{translate('DefaultString')}</span> : null}
      </div>
    );
  }

  onChangeCheckBoxHandler(selectedValue, evt, isChecked) {
    let languages = [...this.state.allLanguages];
    let selectedLanguages = []
    let unSelectedLanguages = []

    trackEvent({
      name: IEventNames.updateSelectedLanguagesClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.generalSettings,
    });
    languages.map((item) => {
      if (item.checked === true) {
        selectedLanguages.push(item);
      }
    })

    languages.find((language, index) => {
      if (language.value === selectedValue.value) {
        languages[index] = { key: selectedValue.key, value: selectedValue.value, checked: !selectedValue.checked, defaultLanguage: selectedValue.defaultLanguage };
        if (languages[index].checked === false) {
          let toRemoveIndex = selectedLanguages.findIndex(selectedLanguage => selectedLanguage.key === languages[index].key);
          selectedLanguages.splice(toRemoveIndex, 1);
          if (selectedLanguages.length !== 0 && languages[index].defaultLanguage) {
            selectedLanguages[0].defaultLanguage = true;
          }
        } else {
          if (selectedLanguages.length === 0) {
            languages[index].defaultLanguage = true;
          }
          selectedLanguages.push(languages[index])
        }
        return true;
      }
    });

    Object.keys(LanguagesSupported).map((item) => {
      if ((selectedLanguages.find(language => language.key === item)) === undefined) {
        unSelectedLanguages.push({ key: item, value: LanguagesSupported[item], checked: false, defaultLanguage: false });
      }
    })

    languages = selectedLanguages.concat(unSelectedLanguages)

    this.setState({
      allLanguages: languages,
      isApplyChangesDisabled: false ,
    });
    this.languageSelectCheckBoxInput.current.innerHTML = `${selectedValue.value} checkBox ${selectedValue.checked ?'unChecked':'checked'}`
  }


  handleImportCSV= (fileContent) => {
    const uploadedFile = fileContent?.[0];
    if(uploadedFile) {
      this.setState({
        migrationCSVfile : uploadedFile,
        isMigrationSubmitDisabled : false
      })
    } else {
      this.setState({
        isMigrationSubmitDisabled : true
      })
      Alert.error(this.props.translate('BulkUploadFileType', { 0: "csv" }));
    }
  };

  handleSubmitCSV = async ()=> {
    this.setState({
      migrationCSVstatus : {
        csvUploadLoading : true,
        csvUploadError : undefined,
        csvUploadSuccess : false
      }
    })
    const isSuccess = await UserAuthMigration( this.state.migrationCSVfile, this.props.translate);
    if (isSuccess) { 
      this.setState({
        isMigrationDialogHidden : false,
        migrationCSVstatus : {
          csvUploadLoading : false,
          csvUploadError : undefined,
          csvUploadSuccess : true
        }
      })
    } else {
      this.setState({
        migrationCSVstatus : {
          csvUploadLoading : false,
          csvUploadError : true,
          csvUploadSuccess : false
        }
      })
    }
  }

  getMigrationDialogText = () =>{
    if(this.state.migrationCSVstatus.csvUploadSuccess) {
      return this.props.translate("MigrationUploadSuccess");
    } else if (this.state.migrationCSVstatus.csvUploadError) {
      return this.props.translate("MigrationUploadFailure");
    } else {
      return;
    }
  };

  handleMigrationDialogClose = () => {
    if( this.state.migrationCSVstatus.csvUploadSuccess) {
      this.setState({
        isMigrationSubmitDisabled : true,
        migrationCSVfile: {}
      })
    } else {
      this.setState({
        isMigrationDialogHidden : true
      })
    }
  }

  render() {
    if(!this.props?.selectedOrganizationId && isMultiOrgDeployment)return <React.Fragment/>;
    const { translate } = this.props;
    if (Object.keys(LanguagesSupported).length === 0) {
      this.state.allLanguages.forEach((item) => {
        LanguagesSupported[item.key] = item.value;
      })
    }
    const { appTitle, privacyTerms, checkedValue, whiteList, toggleValue, restrictedGroup, restrictedGroupToggleValue} = this.state;

    let selected = [];
    let unselected = [];
    let currOptions = [...this.state.allLanguages];
    let searchBoxValues = []

    currOptions.map((value, index) => {
      if (value.checked === true) {
        selected.push(currOptions[index]);
        searchBoxValues.push(value.value);
      } else {
        unselected.push(value);
      }
    });

    const allLanguagesVisibilityFlag = unselected.length === 0 ? "none" : "block";
    const errorFlag = selected.length === 0 ? "block" : "none";
    const selectedLanguagesVisibilityFlag = selected.length === 0 ? "none" : "block";
    const languagesClassName = selected.length === 0 ? "languages-wrapper-error" : "languages-wrapper";
    const allLanguagesTextClassName = selected.length === 0 ? "all-languages-text-on-top" : "all-languages-text";

    return (
      <div className="main-wrapper-small ms-bgColor-white">
        <div className="main-top-head-sticky main-top-head-sticky-small">
          <div className="head-title-top ms-fontColor-white"  style={divStyle}>
            <div className="ms-container ms-clearfix">
              <div className="pull-left">
                <div className="captionTitle">
                  <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate" aria-label="Settings general">{translate('General')}</h4>
                </div>
              </div>
              <div className="pull-right btn-custom-bgcolor">
                <IconButton className="ms-hiddenLgUp" iconProps={{ iconName: 'Save' }} disabled={true} title="button" ariaLabel="Save" role="button" />
                <PrimaryButton aria-label="Apply Changes" role="button" onClick={() => this.ApplyChanges()} data-automation-id="org-general-settings-apply-btn" disabled={this.state.isApplyChangesDisabled} iconProps={{ iconName: 'Save' }} className="ms-button-yellow ms-hiddenMdDown" text={translate('SettingsApplyChanges')} />
              </div>
            </div>
          </div>
        </div>
        <div className="main-body-content top-padding-OrgMenu ms-bgColor-white">
          <div className="ms-container">
            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralSecondary marginTop-0">{translate('PortalName')}</h2>
              <span className="ms-fontSize-m ms-fontWeight-regular">{translate('PotalLableMessage')}</span>
              <div className="list-form-group ms-clearfix">
                <div className="pull-left ">
                  <TextField ref={this.txtPortalNameRef} ariaLabel="This is the name that will appear in all places of portal" maxLength={100} onChange={this.handleAppTitleChange.bind(this)} value={appTitle != '' ? appTitle : ((this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.AppTitle != null) ? decodeString(this.state.OrgData.OrganizationSetting.AppTitle) : '')} data-automation-id="portal-name-input" />
                </div>
              </div>
            </div>
            <div className="list-column-group">
              <h2 className="ms-fontSize-xl ms-fontWeight-regular ms-fontColor-neutralPrimary marginTop-0" aria-label={translate('ShowPrivacyTerms')}>{translate('ShowPrivacyTerms')}
                <Toggle ref="toggle1"
                  ariaLabel="Toggle privacy terms"
                  role={translate('checkbox')}
                  checked={checkedValue}
                  onChanged={this.CheckToggle.bind(this)}
                  className="ms-custom-toggle"
                  data-automation-id="show-privacy-toggle"
                />
              </h2>

              <span className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-suvaGrey" >{translate('PrivacyLabelMessage')}</span>
              <div className="list-form-group ms-clearfix">
                <div className="pull-left " hidden={!checkedValue}>
                  <TextField ref={this.txtPrivacyTermsRef} ariaLabel="Your users will be shown these privacy terms to use the platform. Privacy terms" readOnly={!checkedValue} maxLength={100} onChange={this.handlePrivacyTermsChange.bind(this)} value={privacyTerms != '' ? privacyTerms : ((this.state.OrgData && this.state.OrgData.OrganizationSetting && this.state.OrgData.OrganizationSetting.PrivacyTerms != null) ? this.state.OrgData.OrganizationSetting.PrivacyTerms : '')} data-automation-id="privacy-text-input" />
                </div>
              </div>
            </div>

            <div className="list-column-group">
              <h2 tabIndex="0" className="ms-fontSize-xl ms-fontWeight-regular marginTop-0" aria-label={translate('Languages')}>{translate('Languages')}</h2>
              <span tabIndex="0" className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-suvaGrey" aria-label={translate('LanguagesDescription')}>{translate('LanguagesDescription')}</span>
              {/* fake box to store user language checkBox click for screenReader to read */}
              <div ref={this.languageSelectCheckBoxInput} role="region" aria-live='polite' style={{position:'absolute',left:'-10000px'}}></div> 
              <div className="list-form-group ms-clearfix">
                <div className="pull-left ">
                  <div className={languagesClassName}>
                    <div className="options-wrapper">
                      <span tabIndex ="0" className="selected-languages-text" style={{ display: selectedLanguagesVisibilityFlag }}>{translate('SelectedLanguages')}</span>
                      {selected.map(this._checkBoxRenderer.bind(this))}
                      <span  tabIndex = "0" className={allLanguagesTextClassName} style={{ display: allLanguagesVisibilityFlag }}>{translate('AllLanguages')}</span>
                      {unselected.map(this._checkBoxRenderer.bind(this))}
                    </div>
                  </div>
                  <span className="language-selector-error-text" style={{ display: errorFlag }}>{translate('SelectAtleastOneLanguageError')}</span>
                </div>
              </div>
            </div>
            {!isMultiOrgDeployment && <div>
            <div className="list-column-group">
              <h2 tabIndex="0" className="ms-fontSize-xl ms-fontWeight-regular marginTop-0" aria-label="Restricted User Access">{translate('RestrictedUserAccess')}</h2>
              <span tabIndex="0" className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-suvaGrey" aria-label="If enabled, only users you have added will be allowed to sign up and access your portal">{translate('RestrictedUserAccessMessage')}</span>
              <h6 className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-suvaGrey marginTop-10" aria-label="Restricted access">{translate('RestrictedAccess')}
                <Toggle ref="toggle2"
                  ariaLabel={translate('ToggleWhitelist')}
                  role={translate('checkbox')}
                  checked={whiteList}
                  onChanged={this.CheckUserAccess.bind(this)}
                  className="ms-custom-toggle"
                  data-automation-id="restrict-users-assign-toggle"
                />
                <span className="paddingLeft-10" aria-label="Toggle Whitelist">{toggleValue}</span>
              </h6>
            </div>
            
            <div className="list-column-group">
              <h2 tabIndex="0" className="ms-fontSize-xl ms-fontWeight-regular marginTop-0" aria-label="Restricted Course Assignment Access">{translate('RestrictedCourseAdministratorAccess')}</h2>
              <span tabIndex="0" className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-suvaGrey" aria-label="If enabled, only courses you mark relevant will be enabled for assignment to a user group">{translate('RestrictedCourseAdministratorAccessMessage')}</span>
              <h6 className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-suvaGrey marginTop-10" aria-label="Restricted access">{translate('RestrictedAccess')}
                <Toggle ref="toggle3"
                  ariaLabel={translate('ToggleRestrictedGroup')}
                  role={translate('checkbox')}
                  checked={restrictedGroup}
                  onChanged={this.RestrictedGroupAccess.bind(this)}
                  className="ms-custom-toggle"
                  data-automation-id="restrict-course-assign-toggle"
                />
                <span className="paddingLeft-10" aria-label="Toggle RestrictedGroup">{restrictedGroupToggleValue}</span>
              </h6>
            </div>
              <div className="list-column-group migration-container">
                <h2
                  tabIndex="0"
                  className="ms-fontSize-xl ms-fontWeight-regular marginTop-0"
                  aria-label="Migration Identity"
                >
                  {translate("MigrationIdentity")}
                </h2>
                <h3 className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-neutralSecondary migrationCompletedSubHeader">
                  {translate("CompletedMigrationsHeader")}
                </h3>
                <h3 className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-neutralSecondary migrationCompletedText">
                  {translate("MigrationLinksHeader")}
                  <b>&nbsp;{translate("MigrationLinksMessage")}</b>
                </h3>
                <div className="migration-links-box ms-depth-8">
                  {this.state.migrationLinks.length > 0 ? (
                    <ul className="migration-links-list">
                      {this.state.migrationLinks.map((link, index) => (
                        <li key={index}>
                          <Icon iconName="Link" className="ms-IconExample ms-fontSize-16" />
                          <a 
                            href={link.url}
                            target="_blank"
                            rel="noopener noreferrer"
                            className="ms-Link paddingLeft-8"
                          >
                            {link.title}
                          </a>
                        </li>
                      ))}
                    </ul>
                  ) : (
                    <span className="ms-fontSize-m ms-fontColor-neutralSecondary">
                      {translate("NoMigrationLinksAvailable")}
                    </span>
                  )}
                </div>
                <h3 className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-neutralSecondary migrationNewSubHeader">
                  {translate("NewMigrationsHeader")}
                </h3>
                <div>
                  <Dropzone 
                    onDrop={this.handleImportCSV} 
                    accept=".csv" 
                    multiple = {false}
                    className="migration-upload">
                    <Icon
                      iconName="CloudUpload"
                      className="ms-IconExample ms-fontSize-20"
                    />
                      <span>{translate("UploadCsv")}</span>
                  </Dropzone>
                  <h5 className="ms-fontColor-neutralTertiary ms-font-m">
                    <a href={window.csvAuthMigration} role="button" aria-label="sample file">
                      {"samplefile.xlsx"}
                    </a>
                  </h5>
                </div>
                <div className={(Object.keys(this.state.migrationCSVfile).length > 0) ? "migration-file" : "migration-file no-display"}>
                  <TooltipHost
                    closeDelay={100}
                    calloutProps={{ gapSpace: 0}}
                    directionalHint={DirectionalHint.topAutoEdge}
                    content= {this.state.migrationCSVfile.name}
                  >
                    <p>{this.state.migrationCSVfile.name}</p>
                  </TooltipHost>
                </div>
                <div className="migration-alert">
                  <Icon iconName="Info" className="ms-Icon" />
                  <p>{translate("MigrationAlert")}</p>
                </div>
                <PrimaryButton 
                  className="migration-submit" 
                  role="button" 
                  disabled = {this.state.isMigrationSubmitDisabled}
                  ariaLabel={translate('Submit')} 
                  onClick={()=> this.handleSubmitCSV()} 
                  text={'Submit'} 
                />
              </div>
            </div>
            }
            {/* <div className="list-column-group">
              <div className="list-form-group ms-clearfix">
                <div className="pull-right btn-custom-bgcolor ">
                  <PrimaryButton aria-label="Apply Changes" role="button" onClick={() => this.ApplyChanges()} disabled={this.state.isApplyChangesDisabled} iconProps={{ iconName: 'Save' }} className="ms-button-yellow ms-hiddenMdDown" text={translate('SettingsApplyChanges')} data-automation-id="apply-btn" />
                </div>
              </div>
            </div> */}
          </div>
        </div>
        <Dialog
          hidden = {this.state.isMigrationDialogHidden}
          dialogContentProps={{
            showCloseButton : false,
            type : DialogType.normal,
            subText : this.getMigrationDialogText()
          }}
          modalProps={{isBlocking : true, containerClassName: 'ms-dialogMainOverride migration-dialog' }}
        >
          <PrimaryButton onClick={()=> handleMigrationDialogClose()} text={translate('Ok')} data-automation-id="ok-btn" />
        </Dialog>
      </div>
    );
  }
}

export default withLocalize(General);
