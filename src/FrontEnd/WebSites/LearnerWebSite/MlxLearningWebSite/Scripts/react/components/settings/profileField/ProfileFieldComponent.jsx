import React, { useEffect, useState, useMemo, useRef } from 'react';
import DOMPurify from 'dompurify';
import Alert from 'react-s-alert';
import { IconButton, TextField, MessageBar, TooltipHost } from '@fluentui/react';
import * as constants from '../../utilities/constants.jsx';
import TogglePropertiesComponent from './TogglePropertiesComponent';
import FieldGroup from './fieldGroupComponent';
import ValidationPanel from './ValidationPanel';
import MultiLanguagePanel from './MultiLanguagePanel';
import BulkUploadPanel from '../../common/BulkUploadPanel';
import AddMoreLanguagesComponent from './AddMoreLanguagesComponent';
import AddDependencyComponent from './AddDependencyComponent';
import { getProfileFieldTranslationIndex, uploadOptionsFile, getDownloadCsvUrl,getDependentParentName } from '../../utilities/settingshelper';
import { EditBtnCSS } from './styles';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../../utilities/AppInsighthelper';
import { toastHelper } from '../../utilities/toastHelper';
import FieldOption from './fieldOption';
import AddOption from './AddOption';

const defaultLanguageData = { LanguageCode: '', Value: '', IsDefault: false };
const defaultUploadFileObject = { files: [], uploadError: undefined, uploadLoading: false, uploadSuccess: undefined };

const getImageTypeData = (type, translate) => {
  switch (type) {
    case constants.ProfileFieldTypes.multiselect:
      return {
        iconClassName: 'multiselectProfileFieldIconType',
        imgSrc: "/Content/images/Multiple_Choice.svg",
        imgAlt: translate('MCPFImage'),
        hiddenImageAlt: translate('HiddenMCPFImage'),
        mandatoryImageAlt: translate('MandatoryMCPFImage'),
        nonEditImageAlt: translate('NonEditableMCPFImage'),
      };
    case constants.ProfileFieldTypes.dropdown:
      return {
        iconClassName: 'dropdownProfileFieldIconType',
        imgSrc: "/Content/images/Single_Choice.svg",
        imgAlt: translate('SCPFImage'),
        hiddenImageAlt: translate('HiddenSCPFImage'),
        mandatoryImageAlt: translate('MandatorySCPFImage'),
        nonEditImageAlt: translate('NonEditableSCPFImage'),
      };
    case constants.ProfileFieldTypes.string:
    default:
      return {
        iconClassName: 'textProfileFieldIconType',
        imgSrc: "/Content/images/textfield.png",
        imgAlt: translate('TPFImage'),
        hiddenImageAlt: translate('HiddenTPFImage'),
        mandatoryImageAlt: translate('MandatoryTPFImage'),
        nonEditImageAlt: translate('NonEditableTPFImage'),
      };
  }
};

const ProfileFieldComponent = ({
  fieldindex,
  profilefield,
  width,
  EditField,
  onDragStart,
  onDropItem,
  DeleteFieldItem,
  CheckToggleReadOnly,
  CheckToggleHidden,
  CheckToggleMandatory,
  HideToolTip,
  showToolTip,
  self,
  StopPropagation,
  translate,
  currentLanguage,
  supportedLanguages,
  updateProfileFieldData,
  automationId
}) => {
  const [openValidationPanel, setOpenValidationPanel] = useState(false);
  const [uploadOptionsPanel, setUploadOptionsPanel] = useState(false);
  const [languagesPanel, setLanguagesPanel] = useState(false);
  const [validationOption, setValidationOption] = useState(null);
  const [uploadFiles, setUploadFiles] = useState(defaultUploadFileObject);
  const labelInputRef = useRef(null);

  const hasDependentField = self.state.profilefields.some(i => (i?.TopLevelMappingId === profilefield.MappingId));
  // It contains parent dependency for already saved field only
  const hasParentDependencyField = !profilefield.newField && (profilefield.TopLevelMappingId > 0);
  const parentDependencyField = profilefield.TopLevelMappingId ? self.state.profilefields.find(i => i.MappingId === profilefield.TopLevelMappingId) : null;
  const imageData = useMemo(() => getImageTypeData(profilefield.Type, translate), [profilefield.Type, translate]);
  const defaultProfileFieldNameIndex = useMemo(() => getProfileFieldTranslationIndex(profilefield.Name), [profilefield]);
  const profileFieldNameIndex = useMemo(()=> {
    const foundIndex = getProfileFieldTranslationIndex(profilefield.Name, currentLanguage);
    return (foundIndex !== -1) ? foundIndex : defaultProfileFieldNameIndex
  }, [JSON.stringify(profilefield), currentLanguage]);
  const profileFieldName = DOMPurify.sanitize(profilefield.Name[profileFieldNameIndex]?.Value || profilefield.Name[defaultProfileFieldNameIndex]?.Value);
  const dependentParentName=profilefield.TopLevelMappingId  ? getDependentParentName(parentDependencyField, self.state.profilefields) : null;
  useEffect(() => {
    labelInputRef.current && labelInputRef.current.focus();
  }, []);

  const showFieldValidationPanel = (value, option) => {
    setValidationOption(option.value);
    toggleValidationPanel(value);
  };

  const toggleValidationPanel = (value) => {
    setOpenValidationPanel(value);
  };

  const toggleLanguagesPanel = (value) => {
    setLanguagesPanel(value);
  };

  const toggleBulkUploadPanel = (value) => {
    setUploadOptionsPanel(value);
  };

  const addMoreLanguages = (e) => {
    e.stopPropagation();
    if (!profilefield.Name?.[profileFieldNameIndex]?.Value?.trim()) {
      labelInputRef.current.focus();
    } else {
      trackEvent({
        name: IEventNames.addMoreLanguageTranslationsClick,
        eventType: IEventTypes.click,
        pageName: IEventPages.extendedProfileSettings,
      });
      toggleLanguagesPanel(true);
    }
  };

  const addNewOptionFun = (e, isDependentField = false) => {
    e.stopPropagation();
    if (hasDependentField) {
      toastHelper(translate('AssociateFieldErrorText'));
      return false;
    }
    trackEvent({
      name: IEventNames.addProfileFieldOptionClick,
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
    });
    if (isDependentField) {
      profilefield.dependentOptions.push({ ...constants.defaultProfileFieldPossibleValue });
    }
    if (profilefield.Type === constants.ProfileFieldTypes.string) {
      profilefield.ValidationLogic.push({ ...constants.defaultValidationData, "AssociationValue": null });
    }
    self.setState({
      noNewChanges: false,
      profilefields: self.state.profilefields,
    });
  }

  const handleUploadOptions = (e) => {
    !!profilefield.Expand && e.stopPropagation();
    toggleBulkUploadPanel(true);
  };

  const handleFieldTitleChange = (value, profilefield) => {
    if (!profilefield.Name[profileFieldNameIndex]) {
      profilefield.Name[profileFieldNameIndex] = { IsDefault: true, LanguageCode: currentLanguage, Value: value };
    } else {
      profilefield.Name[profileFieldNameIndex].Value = value;
    }
    self.setState({ noNewChanges: false });
  };

  const updateProfileFieldTranslations = (languageData, refreshContent) => {
    const hasErrors = languageData.some(item => (supportedLanguages.some(lang => lang.code === item.LanguageCode) && !item?.Value?.trim()) || !item.LanguageCode);
    trackEvent({
      name: IEventNames.updateProfileFieldTranslationsClick,
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
      metadata: { hasErrors: hasErrors },
    });
    if (hasErrors) {
      Alert.error(translate('FillAllFields'));
    } else {
      profilefield.Name = [...languageData];
      profilefield.Expand = false;
      if (refreshContent) {
        updateProfileFieldData();
      }
      toggleLanguagesPanel(false);
    }
  };

  const submitProfileFieldValidationData = ({ format, ...data }, refreshContent) => {
    if (profilefield?.TopLevelMappingId) {
      profilefield.ValidationLogic.map(i => {
        if (i.AssociationValue === data.AssociationValue) {
          i.ErrorMessage = data.ErrorMessage;
          i.Regex = data.Regex;
        }
      })
    } else {
      profilefield.ValidationLogic = [data];
    }
    if (refreshContent) {
      updateProfileFieldData();
    }
    toggleValidationPanel(false);
  };

  const getErrorMessage = (value) => {
    if (value.includes('.') || value.includes(',')) {
      return translate('RemoveSplCharactersFromProfileName');
    } else {
      return value.trim().length > 0
        ? ''
        : translate("EnterFieldName");
    }
  }

  const selectUploadFiles = (files) => {
    if (files.length != 0) {
      setUploadFiles({ ...uploadFiles, files: files, uploadError: undefined });
    } else {
      Alert.error(translate('BulkUploadFileType', { 0: "csv" }));
    }
  };

  const submitSelectedFiles = () => {
    trackEvent({
      name: IEventNames.bulkUploadProfileFieldOptionsClick,
      pageName: IEventPages.extendedProfileSettings,
      eventType: IEventTypes.click,
    });
    setUploadFiles({ ...uploadFiles, uploadLoading: true });
    const url = uploadOptionsFile(uploadFiles.files[0], translate);
    profilefield.PossibleValuesFileUri = url;
    profilefield.PossibleValues = [];
    toggleBulkUploadPanel(false);
    self.setState({ noNewChanges: false });
  };

  const dismissUploadPanel = () => {
    setUploadFiles({ ...defaultUploadFileObject });
    toggleBulkUploadPanel(false);
  };

  const clearUploadError = () => {
    setUploadFiles({ ...uploadFiles, uploadError: undefined, uploadSuccess: undefined, uploadLoading: false });
  };

  return (
    <li
      data-displayorder={profilefield.DisplayOrder}
      className="ms-customProfile-listCard sortable ms-fontColor-black fieldlist"
      style={{ width }}
      onClick={(e) => EditField(profilefield, profileFieldNameIndex)}
      draggable={true}
      onDragStart={() => onDragStart(fieldindex)}
      onDragOver={(event) => event.preventDefault()}
      onDrop={() => onDropItem(fieldindex)}
    >
      <div className="list-set">
        <div className="list-subset" data-automation-id="profile-field-item">
          <div className="fieldNumber-wrapper-withOptions">
            <span className="index ms-font-mi ms-fontColor-white">{fieldindex + 1}</span>
          </div>
          <div className={profilefield.Hidden ? "hidden-list-image" : "list-image"} onClick={(e) => !!profilefield.Expand && StopPropagation(e, profilefield, profileFieldNameIndex)}>
            <div className="profileField-thumbnail-wrapper" aria-label={`${!profilefield.Expand ? 'Collpase' : 'Expand'} ${profileFieldName} profile field`} role="img" tabIndex={0} onKeyDown={(event) => (event.which === 13 || event.keyCode === 13) && EditField(profilefield, profileFieldNameIndex)}>
              {(profilefield.Hidden) ?
                <div className={imageData.iconClassName}>
                  <img className="profileField-icon-image" src={constants.HiddenIconImage} alt={imageData.hiddenImageAlt} />
                </div> :
                (profilefield.Mandatory) ?
                  <div className={imageData.iconClassName}>
                    <img className="profileField-icon-image" src={constants.MandatoryIconImage} alt={imageData.mandatoryImageAlt} />
                  </div> :
                  (!profilefield.Editable) ?
                    <div className={imageData.iconClassName}>
                      <img className="profileField-icon-image" src={constants.NonEditableIconImage} alt={imageData.nonEditImageAlt} />
                    </div> :
                    null
              }
              <img src={imageData.imgSrc} alt={imageData.imgAlt} />
            </div>
          </div>
          {!!profilefield.Expand ? (
            <div className="list-text list-text-expanded">
              <TextField
                componentRef={labelInputRef}
                ariaLabel={profilefield.Name[profileFieldNameIndex]?.Value}
                className="txtfieldname"
                onChange={(e, value) => handleFieldTitleChange(value, profilefield)}
                onClick={(e) => e.stopPropagation()}
                value={profilefield.Name[profileFieldNameIndex]?.Value}
                placeholder={translate('FieldName')}
                validateOnFocusOut={true}
                validateOnFocusIn={true}
                validateOnLoad={false}
                onGetErrorMessage={getErrorMessage}
                data-automation-id={automationId ? automationId : "profile-field-label-input"}
                disabled={hasDependentField || hasParentDependencyField}
                onRenderDescription={() => (
                  <AddMoreLanguagesComponent addMoreLanguages={addMoreLanguages} translate={translate} />
                )}
              />
              {!hasDependentField && (
                <AddDependencyComponent
                  self={self}
                  profilefield={profilefield}
                  currentLanguage={currentLanguage}
                  translate={translate}
                />
              )}
              {(profilefield.Type === constants.ProfileFieldTypes.dropdown || profilefield.Type === constants.ProfileFieldTypes.multiselect) ? (
                (profilefield.PossibleValuesFileUri || parentDependencyField?.PossibleValuesFileUri) ? (
                  <MessageBar className="messageBox">{translate('DownloadOptionsHelperText')}</MessageBar>
                ) : (
                  <FieldGroup
                    onClick={(e) => StopPropagation(e, profilefield, profileFieldNameIndex)}
                    self={self}
                    profilefield={profilefield}
                    fieldindex={fieldindex}
                    isDropDown={(profilefield.Type === constants.ProfileFieldTypes.dropdown) ? true : false}
                    hasDependentField={hasDependentField}
                    translate={translate}
                  />
                )
              ) : null}
              {((profilefield.Type === constants.ProfileFieldTypes.string) && (profilefield?.TopLevelMappingId)) ? (
                <div className="field-options">
                  {(profilefield.dependentOptions.map((opt, optIndex) => (
                    <FieldOption
                      key={`${profilefield.MappingId}-${optIndex}`}
                      self={self}
                      isDropDown={true}
                      isDelete={true}
                      profilefield={profilefield}
                      optionkey={optIndex}
                      optionvalue={DOMPurify.sanitize(opt.value)}
                      hasDependentField={hasDependentField}
                      translate={translate}
                      toggleValidationPanel={(value) => showFieldValidationPanel(value, opt)}
                      showDropdown={true}
                    />
                  )))}
                  <AddOption
                    profilefield={profilefield}
                    addNewOption={(e) => addNewOptionFun(e, (profilefield.newField && profilefield.TopLevelMappingId))}
                    isDisabled={(profilefield?.TopLevelMappingId ? (!profilefield.newField || profilefield.dependentDropdownOptions?.length <= profilefield.dependentOptions?.length || hasDependentField) : false)}
                    translate={translate}
                  />
                </div>
              ) : null}
            </div>
          ) : (
            <div className={profilefield.Hidden ? "hidden-list-text" : "list-text"}>
              <h5 className="ms-font-m">
                <p>
                  {profileFieldName}
                  <span className="required" hidden={!DOMPurify.sanitize(profilefield.Mandatory)} aria-label="Required Field">*</span>
                </p>
              </h5>
            </div>
          )}
          <div className={!!profilefield.Expand ? "profileList-textField-delete" : "profile-list-right"}>
            {(profilefield.Type === constants.ProfileFieldTypes.dropdown || profilefield.Type === constants.ProfileFieldTypes.multiselect) && (
              <>
                <TooltipHost
                  content={(profilefield.PossibleValues.length >= constants.MaxCustomProfileFieldOptions) ? translate('DownloadOptionsHelperText') : ''}
                  calloutProps={{ gapSpace: 0 }}
                >
                  <IconButton
                    className="profileField-action-button"
                    ariaLabel={(profilefield.PossibleValues.length >= constants.MaxCustomProfileFieldOptions) ? "Please download existing CSV and upload it after updating options. Uploading any other CSV will result in loosing existing options. Upload" : "Upload"}
                    onClick={handleUploadOptions}
                    iconProps={{ iconName: 'Upload' }}
                    title={translate('Upload')}
                    data-automation-id="upload-field-btn"
                  />
                </TooltipHost>
                <IconButton
                  className="profileField-action-button profileField-download-btn"
                  ariaLabel="Download"
                  onClick={(e) => e.stopPropagation()}
                  iconProps={{ iconName: 'Download' }}
                  title={translate('Downloadlist')}
                  href={getDownloadCsvUrl(profilefield.MappingId)}
                  download
                  target="_blank"
                  data-automation-id="download-field-btn"
                />
              </>
            )}
            <IconButton
              className="profileField-action-button"
              ariaLabel="Edit Translations"
              onClick={addMoreLanguages}
              iconProps={{ iconName: 'Edit' }}
              title={translate('Edit')}
              styles={EditBtnCSS}
              data-automation-id="edit-field-btn"
            />
            <TooltipHost content={hasDependentField ? translate('DependencyTooltipText') : ""} calloutProps={{ gapSpace: 0 }}>
              <IconButton
                className="profileField-action-button"
                ariaLabel="Delete"
                onClick={(e) => hasDependentField ? toastHelper(translate('AssociateFieldErrorText')) : DeleteFieldItem(e, fieldindex)}
                iconProps={{ iconName: 'Delete' }}
                title={translate('DeleteLabel')}
                disabled={hasDependentField}
                data-automation-id="delete-field-btn"
              />
            </TooltipHost>
          </div>
        </div>
        {!!profilefield.Expand && (
          <TogglePropertiesComponent
            dependentParentName={dependentParentName}
            profilefield={profilefield}
            hasDependentField={hasDependentField}
            CheckToggleReadOnly={CheckToggleReadOnly}
            CheckToggleHidden={CheckToggleHidden}
            CheckToggleMandatory={CheckToggleMandatory}
            HideToolTip={HideToolTip}
            showToolTip={showToolTip}
            toggleValidationPanel={toggleValidationPanel}
            translate={translate}
          />
        )}
        {uploadOptionsPanel && (
          <BulkUploadPanel
            showUploadPanel={uploadOptionsPanel}
            sampleFilePath=""
            uploadFileType="CSV"
            uploadType="options"
            acceptType=".csv"
            onUploadDrop={selectUploadFiles}
            files={uploadFiles.files}
            onUploadClick={submitSelectedFiles}
            onDismisClick={dismissUploadPanel}
            _ClearUploadError={clearUploadError}
            isLoading={uploadFiles.uploadLoading}
            uploadError={uploadFiles.uploadError}
            uploadSuccess={uploadFiles.uploadSuccess}
            translate={translate}
          />
        )}
        {languagesPanel && (
          <MultiLanguagePanel
            toggleLanguagesPanel={toggleLanguagesPanel}
            multiLanguageData={profilefield.Name}
            defaultDataIndex={defaultProfileFieldNameIndex}
            defaultData={defaultLanguageData}
            submitFieldTranslations={updateProfileFieldTranslations}
            supportedLanguages={supportedLanguages}
            headingSubText={translate('Heading')}
            translate={translate}
          />
        )}
        {openValidationPanel && (
          <ValidationPanel
            profilefield={profilefield}
            selectedValidationOption={validationOption}
            profileFieldName={profileFieldName}
            supportedLanguages={supportedLanguages}
            toggleValidationPanel={toggleValidationPanel}
            submitValidationData={submitProfileFieldValidationData}
            defaultLanguage={profilefield.Name[defaultProfileFieldNameIndex].LanguageCode}
            translate={translate}
          />
        )}
      </div>
    </li>
  );
};

export default ProfileFieldComponent;
