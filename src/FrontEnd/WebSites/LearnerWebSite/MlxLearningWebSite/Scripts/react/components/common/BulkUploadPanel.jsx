import React from "react";
import { Panel, PanelType } from "office-ui-fabric-react/lib/Panel";
import Dropzone from "react-dropzone";
import { Icon } from "office-ui-fabric-react/lib/Icon";
import {
  DefaultButton,
  PrimaryButton,
  Button
} from "office-ui-fabric-react/lib/Button";
import { ProgressIndicator } from "office-ui-fabric-react/lib/ProgressIndicator";

class BulkUploadPanel extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      showUploadPanel: this.props.showUploadPanel,
      files: [],
      isUploading: false,
      uploadError: undefined,
      uploadSuccess: undefined,
      contact: this.props.contact,
      courseId: this.props.courseId
    };
  }

  renderHeader = () => {
    const {
      uploadType,
      subtitle = '',
      translate
    } = this.props;
    return (
      <div className="panel-header ms-fontColor-white">
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">{translate('BulkUploadName', { 0: uploadType })}</h2>
        <span className="ms-fontSize-l ms-fontWeight-semibold">{subtitle}</span>
      </div>
    );
  }

  renderFooter = () => {
    const { onDismisClick, onUploadClick, translate } = this.props;
    return (
      <div className="ms-Panel-footerInner ms-textAlignRight btn-custom-bgcolor">
        <DefaultButton onClick={onDismisClick} data-automation-id="bulk-upload-cancel-btn" >{translate('CancelSmall')}</DefaultButton>
        <PrimaryButton
          disabled={
            this.props.isUploading ||
            (this.props.files && this.props.files.length <= 0)
          }
          className="ms-button-yellow"
          onClick={onUploadClick}
          data-automation-id="bulk-upload-done-btn"
        >
          {translate('Upload')}
        </PrimaryButton>
      </div>
    );
  };
  render() {
    const { uploadFileType = "CSV", sampleFilePath = "", translate, acceptType = ".zip" } = this.props;
    return (
      <Panel
        className="custom-panel"
        closeButtonAriaLabel="Close panel"
        isFooterAtBottom={true}
        isLightDismiss={true}
        onRenderHeader={this.renderHeader}
        onRenderFooter={this.renderFooter}
        isOpen={this.props.showUploadPanel}
        onDismiss={this.props.onDismisClick}
        type={PanelType.medium}
      >
        <div className="panel-content-body">
          {this.props.isUploading ? (
            <React.Fragment>
              <div className="panel-error-container">
                <ProgressIndicator label={translate('Home_CEditor_Uploading')} />
              </div>
            </React.Fragment>
          ) : (
            <React.Fragment>
              {this.props.uploadError ? (
                <Dropzone
                  onClick={this.props._ClearUploadError}
                  onDrop={this.props.onUploadDrop}
                  accept={acceptType}
                  className="ms-table-middle ms-fontColor-neutralTertiary ms-textAlignCenter"
                  data-automation-id="bulk-upload-dropzone"
                >
                  <div className="panel-error-container">
                    <Icon iconName="AlertSolid" className="upload-fail-icon" />
                    <p className="panel-error-text">
                      {translate('BulkUploadFail')}
                    </p>
                    <Button>{translate('BulkUploadRetry')}</Button>
                    <ul className="fileuploadlist">
                      {this.props.files &&
                        this.props.files.map(f => (
                          <li key={f.name}>{f.name} </li>
                        ))}
                    </ul>
                  </div>
                </Dropzone>
              ) : this.props.uploadSuccess ? (
                <div className="panel-error-container">
                  <Icon iconName="CheckMark" className="upload-success-icon" />
                  <p className="panel-info-text">
                    {translate('BulkUploadSuccess')}
                  </p>
                </div>
              ) : (
                <Dropzone
                  onDrop={this.props.onUploadDrop}
                  accept={acceptType}
                  className="panel-upload-icon ms-table-middle ms-fontColor-neutralTertiary ms-textAlignCenter"
                >
                  <Icon
                    iconName="CloudUpload"
                    className="ms-IconExample ms-fontSize-su"
                  />
                  <span aria-describedby="uploadbtn">
                    {translate('BulkUploadDragDropUploadFileType', { 0: uploadFileType })}
                  </span>
                  <PrimaryButton role="button" ariaLabel={translate('Browse')} text={translate('Browse')} className="btn-browse" data-automation-id="bulk-upload-browse-btn" />
                  <ul className="fileuploadlist">
                    {this.props.files &&
                      this.props.files.map(f => (
                        <li key={f.name}>{f.name} </li>
                      ))}
                  </ul>
                </Dropzone>
              )}
              {sampleFilePath && (
                <h5 className="panel-txtBottom ms-fontColor-neutralTertiary ms-font-m">
                  {translate('Click')}{" "}
                  <a href={sampleFilePath} role="button" aria-label="Click here to download sample CSV">
                    {translate('Here')}
                  </a>{" "}
                  {translate('BulkUploadSampleDownloadType', { 0: uploadFileType })}
                </h5>
              )}
            </React.Fragment>
          )}
        </div>
      </Panel>
    );
  }
}
export default BulkUploadPanel;
