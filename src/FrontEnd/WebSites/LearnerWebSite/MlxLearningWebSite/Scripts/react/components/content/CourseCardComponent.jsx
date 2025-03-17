import React from 'react';
import {
  IconButton,
  TextField,
  Icon,
  DefaultButton,
  TagPicker,
  ProgressIndicator,
  DirectionalHint,
  TooltipHost,
  ActionButton,
  Checkbox,
} from '@fluentui/react';
import { OverlayProgressBanner } from './OverlayProgressBanner';

const { supportedUploadContentFileExtensions, CourseMap } = window;

const Tooltip = ({ children, text }) => (
  <TooltipHost
    hostClassName="FullWidth-Tooltip"
    tooltipProps={{
      onRenderContent: () => (
        <div className="custom-Tooltip">
          <Icon iconName="Info" className="Icon-Info" />
          <span>{text}</span>
        </div>
      )
    }}
    directionalHint={DirectionalHint.bottomLeftEdge}
    closeDelay={100}
    calloutProps={{ gapSpace: 0 }}
  >
    {children}
  </TooltipHost>
);

const CourseCardComponent = ({
  isEditCard,
  lessonNameRef,
  titleChange,
  cancelCard,
  getErrorMessage,
  lessonTitle,
  imageUploadRef,
  fileInputChange,
  files,
  externalLinkRef,
  externalLinkChange,
  externalText,
  onResolveSuggestions,
  tagPickerChange,
  lessonTags,
  percentCompleteDescription,
  percentComplete,
  activelessonId,
  disablesavebutton,
  handleSave,
  hideProgress,
  contenturl,
  showIsScormZipFile,
  isSCORMZipFile,
  updateScormFlag,
  isProcessing,
  translate,
}) => {
  const showUploadBlockScreen = (percentComplete != 0 && percentComplete <= 1 && !isProcessing) ? true : false;
  const uploadDivStyle = {
    display: showUploadBlockScreen ? 'block' : 'none'
  };
  const overlayImgSrc = percentComplete < 1 ? "/Content/images/launcher.png" : "/Content/images/tick.png";
  const overlayImgCSS = percentComplete < 1 ? "bg-Overlap-Img img-Animation" : "bg-Overlap-Img";

  return (
    <>
      <div className='add-lesson-header'>
        <h5 className='width-100'>{translate(isEditCard ? 'EditLesson' : 'NewLesson')}</h5>
        <IconButton className="pull-right" iconProps={{ iconName: 'Cancel' }} title={translate('CancelSmall')} ariaLabel="Cancel" onClick={(() => cancelCard())} />
      </div>
      <div className='new-lesson-sub-header marginTop-40'>{translate('LessonName')}</div>
      <div className="list-edit edit-card">
        <TextField
          ref={lessonNameRef}
          id="txtLessonName"
          placeholder={translate('LessonName')}
          onChange={titleChange}
          validateOnFocusOut={true}
          validateOnFocusIn={true}
          validateOnLoad={false}
          onGetErrorMessage={getErrorMessage}
          value={lessonTitle}
          required={true}
          autoFocus={!isEditCard}
          ariaLabel="Lesson name"
        />
        {hideProgress ? (
          <div className="ms-Grid-row list-upload">
            <div className='new-lesson-sub-header paddingLeft-8'>
              {translate('AddContent')}
            </div>
            <div className="ms-Grid-col ms-sm12 ms-md12 ms-lg12 d-flex marginBottom-15">
              <div className="ms-sm5 ms-md5 ms-lg5 add-lesson-card">
                <div className='card-header'>
                  <Icon iconName='BulkUpload' className='marginRight-10' />
                  {translate('UploadFromComputer')}
                </div>
                <p className='description'>
                  {translate('UploadSupportedFiles')}
                  <Tooltip text={translate('SupportedFormatsLabel')}>
                    <Icon iconName='Info' />
                  </Tooltip>
                </p>
                <p className='description'>
                  {translate('UploadSCORMZip')}
                </p>
                <input id="file-input" className="hidden-input" ref={imageUploadRef} type="file" onChange={fileInputChange} accept={supportedUploadContentFileExtensions} />
                <div className="file-upload">
                  <Tooltip text={translate('SupportedFormatsLabel')}>
                    <DefaultButton
                      ariaLabel="Upload button, Supported formats include video, audio, pdf, doc, ppt, xls, epub and html"
                      text={translate('Upload')}
                      className="file-upload-button"
                      onClick={() => imageUploadRef.current.click()}
                      aria-controls="file-input"
                      data-automation-id="upload-lesson-data-btn"
                      disabled={files.length > 0}
                    />
                  </Tooltip>
                </div>
              </div>
              <div className="ms-sm1 ms-md1 ms-lg1 ms-textAlignCenter add-lesson-or-position">
                <span className="middle-or">{translate('OR')}</span>
              </div>
              <div className="ms-sm6 ms-md6 ms-lg6 add-lesson-card">
                <div className='d-flex-column-space-between'>
                  <div className='card-header'>
                    <Icon iconName='Link' className='marginRight-10' />
                    {translate('Pastealink')}
                  </div>
                  <p className='description'>{translate('CopyPasteLink')}</p>
                </div>
                <TextField
                  ref={externalLinkRef}
                  id="txtExternalLink"
                  onChange={externalLinkChange}
                  value={externalText}
                  ariaLabel="Paste a link"
                  placeholder={translate('Pastealink')}
                />
              </div>
            </div>
            <div className='new-lesson-sub-header paddingLeft-8 marginTop-10'>{translate('AddTags')}</div>
            <div className="ms-Grid-col ms-sm12 ms-md12 ms-lg12 marginBottom-10">
              <TagPicker
                onResolveSuggestions={onResolveSuggestions}
                onChange={tagPickerChange}
                defaultSelectedItems={lessonTags}
                removeButtonAriaLabel="Removing the tag"
                inputProps={{ placeholder: translate('AddTags'), 'aria-label': 'Lesson Tag Picker' }}
                aria-activedescendant="combobox"
              />
            </div>
          </div>
        ) : (
          <div className="list-upload ms-clearfix">
            <div className="progressStatus">
              <ProgressIndicator label={translate('ProcessingVideo')} description={percentCompleteDescription} percentComplete={percentComplete} />
            </div>
            <OverlayProgressBanner uploadDivStyle={uploadDivStyle} overlayImgCSS={overlayImgCSS} overlayImgSrc={overlayImgSrc} percentComplete={percentComplete} />
          </div>
        )}
        <span id="videoUploadProgressHeader" className="text-error ms-fontColor-red ms-font-xs hide"></span>
        <TextField className="hide" value={activelessonId} />
        <div className="ms-fontColor-red error-msg coursecontenterrormsg hide" role="alert">
          {translate('SelectCourseContent', { 0: translate(CourseMap) })}
        </div>
      </div>
      <div className="list-right marginTop-0-imp">
        <IconButton
          title={translate(isEditCard ? 'UpdateLesson' : 'Home_CEditor_SaveLesson')}
          ariaLabel={isEditCard ? "Update lesson" : "Save lesson"}
          iconProps={{ iconName: 'Save' }}
          disabled={disablesavebutton}
          onClick={handleSave}
          data-automation-id="update-lesson-btn"
        />
      </div>
      {((files.length > 0) || !!contenturl) && (
        <div className='add-lesson-attached-files'>
          <div className='new-lesson-sub-header paddingLeft-8'>{translate('AttachedFiles')}</div>
          <div className='card'>
            <div className='d-flex'>
              <Icon iconName='BulkUpload' className='marginRight-10' />
              {(files.length > 0) ? (
                files.map((f, fileindex) => <span className='attached-file' aria-label={f.name} key={fileindex}>{f.name}</span>)
              ) : (
                <span className='attached-file' aria-label={contenturl}>{contenturl}</span>
              )}
            </div>
            <ActionButton
              text={translate('ReplaceFile')}
              onClick={() => imageUploadRef.current.click()}
              className="replace-file pull-right"
              ariaLabel="Replace file"
            />
          </div>
          {showIsScormZipFile && (
            <Checkbox
              styles={{ root: { margin: "10px 0 10px" } }}
              label={translate('SCORMZipFile')}
              aria-describedby='scormZipFile'
              checked={isSCORMZipFile}
              onChange={updateScormFlag}
              ariaLabel="This is a SCORM.zip file"
            />
          )}
        </div>
      )}
    </>
  )
};

export default CourseCardComponent;
