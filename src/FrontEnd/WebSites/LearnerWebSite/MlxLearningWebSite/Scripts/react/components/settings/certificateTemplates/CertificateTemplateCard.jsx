import React, { useState, useContext, useMemo, useEffect, useRef } from 'react';
import { IconButton, PrimaryButton } from '@fluentui/react/lib/Button'; 
import { TextField } from '@fluentui/react/lib/TextField';
import { Dropdown } from '@fluentui/react/lib/Dropdown';
import { Toggle } from '@fluentui/react/lib/Toggle';
import { Icon } from "@fluentui/react/lib/Icon";
import { Link } from '@fluentui/react/lib/Link';
import { TooltipHost, DirectionalHint } from '@fluentui/react/lib/Tooltip';
import { Text } from '@fluentui/react/lib/Text';
import Dropzone from 'react-dropzone';
import Alert from 'react-s-alert';
import { isEqual } from 'lodash';
import CertificatePreviewModal from './CertificatePreviewModal';
import ConfirmDialog from './ConfirmDialog';
import { sampleCertificateTemplateFilePath, certificateTemplateStringInstructionsLink } from '../../utilities/constants';
import { CertificateContext } from '../../store/certificateStore/CertificateState';
import {
  fetchPreviewCertificateUrl,
  updateCertificateTemplate,
  deleteCertificateTemplate,
  addCertificateTemplate,
  getFileNameFromUrl
} from '../../utilities/CertificateHelper';
import uploadFile from '../../utilities/UploadHelper';
import { isNullorWhitespace } from "../../utilities/commonhelper";
import {
  iconStyles,
  buttonStyles,
  actionButtonStyles,
  tranparentActionButtonStyles,
  uploadFileTextStyles,
  closeButtonStyles,
  certificateTemplateTextFieldStyles
} from './styles';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../../utilities/AppInsighthelper';

const CertificateTemplateCard = ({ template, index, languages, translate }) => {
  const [state, dispatch] = useContext(CertificateContext);
  const cardRef = useRef();

  // State
  const [editMode, setEditMode] = useState(template.editMode);
  const [showPreview, setShowPreview] = useState(false);
  const [hideSaveDialog, toggleHideSaveDialog] = useState(true);
  const [hideDeleteDialog, toggleHideDeleteDialog] = useState(true);
  const [previewUrl, setPreviewUrl] = useState("");
  const [templateState, setTemplateState] = useState(template);
 
  useEffect(() => {
    if (editMode) {
      cardRef.current.scrollIntoView({ behavior: "smooth", block: "center" });
      cardRef.current.focus();
    }
  }, [editMode]);

  const onClickPreview = event => {
    event.stopPropagation();
    trackEvent({
      name: IEventNames.previewCertificateClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.certificateSettings,
      metadata: { templateId: templateState.templateId, templateLang: templateState.language },
    });
    fetchPreviewCertificateUrl(templateState, (response) => {
      setPreviewUrl(response);
      setShowPreview(true);
    });
  }

  const onConfirmDelete = event => {
    event.stopPropagation();
    trackEvent({
      name: IEventNames.deleteCertificateClick, 
      eventType: IEventTypes.click,
      pageName: IEventPages.certificateSettings,
      metadata: { templateId: template.templateId },
    });
    deleteCertificateTemplate(template.templateId, translate, (templateId) => {
      dispatch({
        type: 'DELETE_TEMPLATE',
        payload: templateId
      });
    });
    toggleHideDeleteDialog(true);
  }

  const onConfirmSave = event => {
    event.stopPropagation();

    if (template.templateId === -1) {
      trackEvent({
        name: IEventNames.addNewCertificateClick, 
        eventType: IEventTypes.click,
        pageName: IEventPages.certificateSettings,
      });
      addCertificateTemplate(templateState, translate, (templateData) => {
        templateState.name = templateState.name?.trim();
        dispatch({ type: 'ADD_TEMPLATE', payload: { ...templateData, editMode: false } });
      });
    } else {
      trackEvent({
        name: IEventNames.updateCertificateClick, 
        eventType: IEventTypes.click,
        pageName: IEventPages.certificateSettings,
        metadata: { templateId: template.templateId, templateLang: templateState.language },
      });
      updateCertificateTemplate(template.templateId, templateState, translate, (templateData) => {
        templateState.name = templateState.name?.trim();
        setEditMode(false);
        dispatch({
          type: 'UPDATE_TEMPLATE',
          payload: templateData
        });
      });
    }
    toggleHideSaveDialog(true);
  }

  const onClickCancel = event => {
    event.stopPropagation();
    if (template.templateId === -1) {
      trackEvent({
        name: IEventNames.hideAddCertificateClick,
        eventType: IEventTypes.click,
        pageName: IEventPages.certificateSettings,
      });
      dispatch({ type: 'HIDE_ADD_CARD' });
    } else {
      trackEvent({
        name: IEventNames.cancelEditCertificateClick,
        eventType: IEventTypes.click,
        pageName: IEventPages.certificateSettings,
        metadata: { templateId: template.templateId },
      });
      setEditMode(false);
      setTemplateState(template)
    }
  }

  const handleTemplateFileChange = (files) => {
    trackEvent({
      name: IEventNames.changeTemplateCertificateFileClick,
      eventType: IEventTypes.click,
      pageName: IEventPages.certificateSettings,
    });
    if (files[0].size > window.MaxCertificateTemplateFileSizeBytes) {
      Alert.error(translate('CertificateTemplateInvalidUploadSizeAlert'));
      return;
    }

    uploadFile(files[0], "Certificate", (response) => {
      setTemplateState(prevState => { return { ...prevState, templateUrl: response.Url } });
    });
  }

  const updateCertificateName = (e, newValue) => {
    setTemplateState(prevState => { return { ...prevState, name: newValue } });
  };

  const updateCertificateLanguage = (e, option) => {
    setTemplateState(prevState => { return { ...prevState, language: option.key } });
  };

  const toggleCustomizeCertificateText = (e, checked) => {
    setTemplateState(prevState => { return { ...prevState, useTemplateString: checked } });
  };

  const updateCustomizeCerificateText = (e, newValue) => {
    setTemplateState(prevState => { return { ...prevState, templateString: newValue } });
  };

  const fileName = useMemo(() => getFileNameFromUrl(templateState.templateUrl), [templateState.templateUrl]);

  return (
    <React.Fragment>
      <div
        ref={cardRef}
        tabIndex={0}
        className={`ms-card ms-fontColor-black ${editMode ? 'ms-card-edit' : 'ms-card-view'}`}
        onClick={() => setEditMode(true)}
        onKeyPress={event => event.key === "Enter" && setEditMode(true)}
      >
        <div className="ms-card-body">
          <span className={`index ms-font-mi ms-fontColor-white ${editMode && "index-align-top"}`}>{index + 1}</span>
          {!editMode &&
            <React.Fragment>
              <img
                className="ms-card-body-image"
                src="/Content/images/certificateIcon.svg"
                alt={template.name}
              />
              <div className="ms-card-body-text">
                <h5
                  tabIndex={0}
                  aria-label={template.name}
                  className="ms-card-body-title ms-font-m"
                  data-automation-id = "cert-template-name"
                >
                  {template.name}
                </h5>
                <span
                  tabIndex={0}
                  aria-label={state.languagesSupported[template.language]}
                  className="ms-card-body-subtitle ms-font-s"
                >
                  {state.languagesSupported[template.language]}
                </span>
              </div>
              <IconButton
                ariaLabel="Delete uploaded template"
                title={translate('DeleteUploadedCertificateTemplate')}
                iconProps={{ iconName: "Delete" }}
                data-automation-id="Delete-certificate-uploaded-template"
                styles={iconStyles}
                onClick={(e) => {
                  e.stopPropagation();
                  trackEvent({
                    name: IEventNames.deleteCertificateIconClick,
                    eventType: IEventTypes.click,
                    pageName: IEventPages.certificateSettings,
                    metadata: { templateId: template.templateId },
                  });
                  toggleHideDeleteDialog(false)
                }}
                onKeyPress={e => {
                  e.stopPropagation();
                  trackEvent({
                    name: IEventNames.deleteCertificateIconClick,
                    eventType: IEventTypes.click,
                    pageName: IEventPages.certificateSettings,
                    metadata: { templateId: template.templateId },
                  });
                  e.key === "Enter" && toggleHideDeleteDialog(false)
                }}
              />
            </React.Fragment>
          }
          {editMode &&
            <React.Fragment>
              <IconButton
                ariaLabel="Cancel"
                iconProps={{ iconName: "Cancel" }}
                styles={closeButtonStyles}
                onClick={onClickCancel}
              />
              <div className="ms-card-body-text">
                <TextField
                  underlined
                  required
                  validateOnFocusOut
                  styles={{ root: { width: "85%" } }}
                  value={templateState.name}
                  description={translate('UniqueCertificateNameInfoString')}
                  data-automation-id="certificate-name-input"
                  ariaLabel="Enter Certificate Name"
                  placeholder={translate('CertificateNamePlaceholder')}
                  onClick={(e) => e.stopPropagation()}
                  onChange={updateCertificateName}
                  onRenderDescription={(props) => <Text>{props.description}</Text>}
                />
                <div className="ms-template-action">
                  <div className="ms-download-template-wrapper">
                    <p className="ms-certificate-text-tags">
                      {translate('DownloadSampleCertificateTemplate')}
                    </p>
                    <TooltipHost
                      content={translate('DownloadPowerPointTemplate')}
                      calloutProps={{ gapSpace: 0 }}
                      directionalHint={DirectionalHint.bottomLeftEdge}
                    >
                      <Link className="download-template-link" data-automation-id="download-certificate-template-link" aria-label="Download PowerPoint template" href={sampleCertificateTemplateFilePath} download>
                        <Icon iconName="Download" className="download-template-icon" />
                        {translate('DownloadPowerPointTemplate')}
                      </Link>
                    </TooltipHost>
                  </div>
                  <Dropdown
                    styles={{ root: { width: 170 } }}
                    ariaLabel="Select Language"
                    placeholder={translate('CertificateLanguagePlaceholder')}
                    options={languages}
                    data-automation-id = "cert-lang-dropdown"
                    selectedKey={templateState.language}
                    onChange={updateCertificateLanguage}
                    onRenderOption = {(props , defaultRender)=> (
                      <span data-automation-id={`cert-lang-${props.key}`} 
                        className={defaultRender(props)?.props?.className}>{props.text}</span>
                    )}
                  />
                </div>
                <div className="ms-template-action">
                  <div className="ms-template-wrapper">
                    <div data-automation-id= 'customize-txt-info' className="ms-certificate-text-tags ms-fontWeight-semibold ms-fontColor-neutralPrimary margin-Top0">{translate('CertificateTemplateCustomizeCertificateText')}
                      <Toggle
                        role="checkbox"
                        data-automation-id= 'customize-txt-toggle-btn'
                        className="ms-customText-toggle"
                        onChange={toggleCustomizeCertificateText}
                        checked={templateState.useTemplateString}
                        ariaLabel="Customize Certificate Text"
                      />
                    </div>
                    <div hidden={!templateState.useTemplateString} className="ms-certificate-text-bottomMargin ms-fontSize-m ms-fontWeight-regular ms-card-body-subtitle" aria-label="Custom Text Description"> {translate('CertificateTemplateEditHtmlToCustomizeText')} </div>
                    <div hidden={!templateState.useTemplateString} className="ms-certificate-text-bottomMargin ms-fontSize-m ms-fontWeight-regular ms-fontColor-suvaGrey">
                      <a className="ms-fontSize-m" href={certificateTemplateStringInstructionsLink} target="_blank" aria-label="Custom Text Instructions Link"> {translate('CertificateTemplateSeeInstructions')} </a>
                    </div>
                    <div className="pull-left " hidden={!templateState.useTemplateString}>
                      <TextField
                        multiline
                        rows={13}
                        readOnly={!templateState.useTemplateString}
                        maxLength={4000}
                        data-automation-id="certificate-custom-text"
                        onClick={(e) => e.stopPropagation()}
                        onChange={updateCustomizeCerificateText}
                        value={templateState.templateString ? templateState.templateString : ""}
                        styles={certificateTemplateTextFieldStyles}
                        ariaLabel="Edit the text field in HTML format to customize the certificate as per your requirement"
                      />
                    </div>
                  </div>
                </div>
                <div className="ms-template-action">
                  <div className="ms-download-template-wrapper">
                    <p
                      aria-label="Drag and drop customized PDF template or click the replace button to upload the template."
                      className="ms-certificate-text-tags"
                    >
                      {translate('DragUploadTemplate')}
                    </p>
                    {templateState.templateUrl === "" &&
                      <Dropzone
                        accept={".pdf"}
                        className="certificate-template-dropzone"
                        onDrop={handleTemplateFileChange}
                      >
                        <TooltipHost
                          content={translate('DragAndDropValidFile')}
                          calloutProps={{ gapSpace: 0 }}
                          directionalHint={DirectionalHint.bottomCenter}
                        >
                          <PrimaryButton
                            ariaLabel="Upload custom PDF template"
                            className="ms-button-certbutton"
                            iconProps={{ iconName: 'Upload' }}
                            styles={buttonStyles}
                            data-automation-id="upload-custom-pdf-template"
                          >
                            {translate('UploadTemplate')}
                          </PrimaryButton>
                        </TooltipHost>
                      </Dropzone>
                    }
                    {templateState.templateUrl !== "" &&
                      <div className="post-upload-wrapper">
                        <Dropzone
                          accept={".pdf"}
                          className="certificate-template-dropzone"
                          onDrop={handleTemplateFileChange}
                        >
                          <TextField
                            borderless readOnly
                            value={fileName}
                            styles={uploadFileTextStyles}
                            ariaLabel="Upload custom PDF template"
                          />
                        </Dropzone>
                        <div className="certificate-upload-buttons">
                          <TooltipHost
                            content={translate('PreviewString')}
                            calloutProps={{ gapSpace: 0 }}
                            directionalHint={DirectionalHint.bottomCenter}
                          >
                            <PrimaryButton
                              onClick={onClickPreview}
                              iconProps={{ iconName: 'RedEye' }}
                              styles={tranparentActionButtonStyles}
                            >
                              {translate('PreviewString')}
                            </PrimaryButton>
                          </TooltipHost>
                          <TooltipHost
                            content={translate('CertificateTemplateReplaceString')}
                            calloutProps={{ gapSpace: 0 }}
                            directionalHint={DirectionalHint.bottomCenter}
                          >
                            <Dropzone
                              accept={".pdf"}
                              className="replace-file-btn"
                              onDrop={handleTemplateFileChange}
                            >
                              <PrimaryButton
                                ariaLabel="Replace"
                                styles={tranparentActionButtonStyles}
                                iconProps={{ iconName: 'PageEdit' }}
                              >
                                {translate('ReplaceString')}
                              </PrimaryButton>
                            </Dropzone>
                          </TooltipHost>
                        </div>
                      </div>
                    }
                  </div>
                  <PrimaryButton
                    disabled={
                      isEqual(templateState, template) || templateState.name === "" ||
                      templateState.templateUrl === "" || templateState.language === "" || 
                      (templateState.useTemplateString === true && isNullorWhitespace(templateState.templateString))
                    }
                    ariaLabel="Ready to save?"
                    styles={actionButtonStyles}
                    onClick={() => toggleHideSaveDialog(false)}
                    data-automation-id = "cert-template-save"
                  >
                    {translate('SaveSmall')}
                  </PrimaryButton>
                </div>
              </div>
            </React.Fragment>
          }
        </div>
      </div >
      <CertificatePreviewModal
        isOpen={showPreview}
        url={previewUrl}
        closeModal={() => setShowPreview(false)}
        translate={translate}
      />
      <ConfirmDialog
        title={translate('CertificateTemplateSaveString')}
        content={translate('SaveCertificateWarning')}
        hideDialog={hideSaveDialog}
        onConfirm={onConfirmSave}
        onDismiss={() => toggleHideSaveDialog(true)}
      />
      <ConfirmDialog
        title={translate('DeleteCertificateString')}
        content={translate('DeleteCertificateWarning')}
        hideDialog={hideDeleteDialog}
        onConfirm={onConfirmDelete}
        onDismiss={() => toggleHideDeleteDialog(true)}
      />
    </React.Fragment>
  );
};

export default CertificateTemplateCard;