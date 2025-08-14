import React, { useState, useRef, useEffect } from "react";
import { withLocalize } from "react-localize-redux";
import { Toggle, PrimaryButton, IconButton, DirectionalHint,TooltipHost} from "@fluentui/react";
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import {
  trackEvent,
  IEventNames,
  IEventTypes,
  IEventPages,
} from "../utilities/AppInsighthelper";
import {
  getGlobalDefaultSettings,
  updateGlobalDefaultSettings,
  UserAuthMigration,
  getMigrationLinks
} from "../utilities/settingshelper";
import { Dialog, DialogType} from 'office-ui-fabric-react/lib/Dialog';
import Dropzone from 'react-dropzone';
import { styles, migrationStyles } from "./../utilities/styles.jsx";

const divStyle = {
  background: styles.background,
};

const GlobalDefaultSettings = ({ translate }) => {
  const [whiteList, setWhiteList] = useState(false);
  const [restrictedGroup, setRestrictedGroup] = useState(false);
  const [isApplyChageDisabled, setIsApplyChageDisabled] = useState(true);
  const [migrationCSVfile , setMigrationCSVfile] = useState({});
  const [migrationCSVstatus , setMigrationCSVstatus ] = useState({ csvUploadLoading : false, csvUploadError: undefined, csvUploadSuccess: false });
  const [isMigrationSubmitDisabled , setIsMigrationSubmitDisabled] = useState(false);
  const [isMigrationDialogHidden , setIsMigrationDialogHidden] = useState(true);
  const [migrationLinks, setMigrationLinks] = useState([]);
  const toggleValue = useRef();
  const restrictedGroupToggleValue = useRef();

  useEffect(() => {
    globalDefaultSettingsGetter();
    loadMigrationLinks();
  }, []);

  useEffect(()=>{
    if (Object.keys(migrationCSVfile).length) {
      setIsMigrationSubmitDisabled(false);
    } else {
      setIsMigrationSubmitDisabled(true);
    }
  },[migrationCSVfile]);

  useEffect(()=>{
    if (migrationCSVstatus.csvUploadSuccess) {
      setIsMigrationDialogHidden(false);
    } else {
      return;
    }
  },[migrationCSVstatus])

  const globalDefaultSettingsGetter = () => {
    getGlobalDefaultSettings(translate, (response) => {
      if (response.Whitelist) {
        toggleValue.current = translate("Enabled");
        setWhiteList(true);
      }
      if (!response.Whitelist) {
        toggleValue.current = translate("Disabled");
        setWhiteList(false);
      }

      if (response.RestrictedGroup) {
        restrictedGroupToggleValue.current = translate("Enabled");
        setRestrictedGroup(true);
      }
      if (!response.RestrictedGroup) {
        restrictedGroupToggleValue.current = translate("Disabled");
        setRestrictedGroup(false);
      }
    });
    setIsApplyChageDisabled(true);
  };

  const loadMigrationLinks = async () => {
    const links = await getMigrationLinks(() => {});
    setMigrationLinks(links);
  };

  const checkUserAccess = (checked) => {
    trackEvent({
      name: IEventNames.restrictedUserAccessToggleChange,
      eventType: IEventTypes.change,
      pageName: IEventPages.generalSettings,
    });
    if (checked) {
      toggleValue.current = translate("Enabled");
      setWhiteList(true);
    } else {
      toggleValue.current = translate("Disabled");
      setWhiteList(false);
    }
    setIsApplyChageDisabled(false);
  };

  const restrictedGroupAccess = (checked) => {
    trackEvent({
      name: IEventNames.restrictedCourseAssignmentToggleChange,
      eventType: IEventTypes.change,
      pageName: IEventPages.generalSettings,
    });
    if (checked) {
      restrictedGroupToggleValue.current = translate("Enabled");
      setRestrictedGroup(true);
    } else {
      restrictedGroupToggleValue.current = translate("Disabled");
      setRestrictedGroup(false);
    }
    setIsApplyChageDisabled(false);
  };
  const applyChanges = async () => {
    const payload = {
      Whitelist: whiteList,
      RestrictedGroup: restrictedGroup,
    };
    await updateGlobalDefaultSettings(payload, translate);
    globalDefaultSettingsGetter();
  };

  const handleImportCSV = (fileContent) => {
    const uploadedFile = fileContent[0];
    if(uploadedFile) {
      setMigrationCSVfile(uploadedFile)
    } else {
      Alert.error(translate('BulkUploadFileType', { 0: "csv" }));
    }
  };

  const handleSubmitCSV = async () => {
    setMigrationCSVstatus({
      csvUploadLoading : true,
      csvUploadError : undefined,
      csvUploadSuccess : false
    });
    const isSuccess = await UserAuthMigration(migrationCSVfile, translate);
    if (isSuccess) {
      setMigrationCSVstatus({
        csvUploadLoading : false,
        csvUploadError : undefined,
        csvUploadSuccess : true
      });
    } else {
      setMigrationCSVstatus({
        csvUploadLoading : false,
        csvUploadError : true,
        csvUploadSuccess : false
      });
    }
  }

  const getMigrationDialogText = () => {
    if(migrationCSVstatus.csvUploadSuccess) {
      return translate("MigrationUploadSuccess");
    } else if (migrationCSVstatus.csvUploadError) {
      return translate("MigrationUploadFailure");
    } else {
      return;
    }
  }; 

  const handleMigrationDialogClose = () => {
    if(migrationCSVstatus.csvUploadSuccess) {
        setIsMigrationSubmitDisabled(true);
        setMigrationCSVfile({});
    }
    setIsMigrationDialogHidden(true);
  };

  return (
    <div className="main-wrapper-small ms-bgColor-white">
      <div className="main-top-head-sticky main-top-head-sticky-small">
        <div className="head-title-top ms-fontColor-white" style={divStyle}>
          <div className="ms-container ms-clearfix">
            <div className="pull-left">
              <div className="captionTitle">
                <h4
                  className="ms-fontSize-xl ms-fontWeight-regular text-trucate"
                  aria-label="SettingsCustomizeBranding"
                >
                  {translate("General")}
                </h4>
              </div>
            </div>
            <div className="pull-right btn-custom-bgcolor">
              <IconButton
                className="ms-hiddenLgUp"
                iconProps={{ iconName: "Save" }}
                disabled={true}
                title="button"
                ariaLabel="Save"
                role="button"
              />
              <PrimaryButton
                aria-label="Apply Changes"
                role="button"
                iconProps={{ iconName: "Save" }}
                className="ms-button-yellow ms-hiddenMdDown"
                onClick={applyChanges}
                disabled={isApplyChageDisabled}
                data-automation-id="global-general-settings-apply-btn"
                text={translate("SettingsApplyChanges")}
              />{" "}
            </div>
          </div>
        </div>
      </div>
      <div className="main-body-content ms-bgColor-white">
        <div className="ms-container">
          <div className="list-column-group">
            <h2
              tabIndex="0"
              className="ms-fontSize-xl ms-fontWeight-regular marginTop-0"
              aria-label="Restricted User Access"
            >
              {translate("RestrictedUserAccess")}
            </h2>
            <span
              tabIndex="0"
              className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-suvaGrey"
              aria-label="If enabled, only users you have added will be allowed to sign up and access your portal"
            >
              {translate("RestrictedUserAccessMessage")}
            </span>
            <h6
              className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-suvaGrey marginTop-10"
              aria-label="Restricted access"
            >
              {translate("RestrictedAccess")}
              <Toggle
                ariaLabel={translate("ToggleWhitelist")}
                role={translate("checkbox")}
                checked={whiteList}
                onChanged={checkUserAccess}
                className="ms-custom-toggle"
                data-automation-id="restrict-users-assign-toggle"
              />
              <span className="paddingLeft-10" aria-label="Toggle Whitelist">
                {toggleValue.current}
              </span>
            </h6>
          </div>

          <div className="list-column-group">
            <h2
              tabIndex="0"
              className="ms-fontSize-xl ms-fontWeight-regular marginTop-0"
              aria-label="Restricted Course Assignment Access"
            >
              {translate("RestrictedCourseAdministratorAccess")}
            </h2>
            <span
              tabIndex="0"
              className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-suvaGrey"
              aria-label="If enabled, only courses you mark relevant will be enabled for assignment to a user group"
            >
              {translate("RestrictedCourseAdministratorAccessMessage")}
            </span>
            <h6
              className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-suvaGrey marginTop-10"
              aria-label="Restricted access"
            >
              {translate("RestrictedAccess")}
              <Toggle
                ariaLabel={translate("ToggleRestrictedGroup")}
                role={translate("checkbox")}
                checked={restrictedGroup}
                onChanged={restrictedGroupAccess}
                className="ms-custom-toggle"
                data-automation-id="restrict-course-assign-toggle"
              />
              <span
                className="paddingLeft-10"
                aria-label="Toggle RestrictedGroup"
              >
                {restrictedGroupToggleValue.current}
              </span>
            </h6>
          </div>
          {window.PhoneAuthMigrationEnabledDate && 
            <div className="list-column-group migration-container">
              <h2
                tabIndex="0"
                className="ms-fontSize-xl ms-fontWeight-regular marginTop-0"
                aria-label="Migration Identity"
              >
                {translate("MigrationIdentity")}
              </h2>
              <h3 className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-neutralSecondary" style={migrationStyles.migrationCompletedSubHeader}>
                {translate("CompletedMigrationsHeader")}
              </h3>
              <h3 className="ms-fontSize-m ms-fontWeight-regular ms-fontColor-neutralSecondary" style={migrationStyles.migrationCompletedText}>
                {translate("MigrationLinksHeader")}
                <b>&nbsp;{translate("MigrationLinksMessage")}</b>
              </h3>
              <div style={migrationStyles.migrationLinksBox} className="ms-depth-8">
                {migrationLinks.length > 0 ? (
                  <ul style={migrationStyles.migrationLinksList}>
                    {migrationLinks.map((link, index) => (
                      <li key={index} style={migrationStyles.migrationLinksListItem}>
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
              <h3 className="ms-fontSize-l ms-fontWeight-regular ms-fontColor-neutralSecondary" style={migrationStyles.migrationNewSubHeader}>
                {translate("NewMigrationsHeader")}
              </h3>
              <div>
                <Dropzone 
                  onDrop={handleImportCSV} 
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
              <div className={(Object.keys(migrationCSVfile).length > 0) ? "migration-file" : "migration-file no-display"}>
                <TooltipHost
                  closeDelay={100}
                  calloutProps={{ gapSpace: 0}}
                  directionalHint={DirectionalHint.topAutoEdge}
                  content= {migrationCSVfile.name}
                >
                  <p>{migrationCSVfile.name}</p>
                </TooltipHost>
              </div>
              <div className="migration-alert">
                <Icon iconName="Info" className="ms-Icon" />
                <p>{translate("MigrationAlert")}</p>
              </div>
              <PrimaryButton 
                className="migration-submit" 
                role="button" 
                disabled = {isMigrationSubmitDisabled}
                ariaLabel={translate('Submit')} 
                onClick={handleSubmitCSV} 
                text={'Submit'} 
              />
            </div>
          }
        </div>
      </div>
      <Dialog
        hidden = {isMigrationDialogHidden}
        dialogContentProps={{
          showCloseButton : false,
          type : DialogType.normal,
          subText : getMigrationDialogText()
        }}
        modalProps={{isBlocking : true, containerClassName: 'ms-dialogMainOverride migration-dialog' }}
      >
        <PrimaryButton onClick={()=> handleMigrationDialogClose()} text={translate('Ok')} data-automation-id="ok-btn" />
      </Dialog>
    </div>
  );
};
export default withLocalize(GlobalDefaultSettings);
