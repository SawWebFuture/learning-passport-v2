import React from "react";
import { Panel, PanelType } from "office-ui-fabric-react/lib/Panel";
import Dropzone from "react-dropzone";
import { Icon } from "office-ui-fabric-react/lib/Icon";
import { TextField } from "@fluentui/react/lib/TextField";
import {
  DefaultButton,
  PrimaryButton,
  Button
} from "office-ui-fabric-react/lib/Button";
import { setSampleCSV } from "../utilities/commonhelper.jsx";
import { ProgressIndicator } from "office-ui-fabric-react/lib/ProgressIndicator";
import { Dropdown } from '@fluentui/react/lib/Dropdown';
import { Label } from "@fluentui/react";
import ConfirmDialog from "../common/ConfirmDialog.jsx";

const { isMultiOrgDeployment } = window

class BulkUploadUsers extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      showUploadPanel: this.props.showUploadPanel,
      groupId: this.props.groupId,
      sampleCsvFilePath: "",
      files: [],
      csvUploadLoading: false,
      csvUploadError: undefined,
      csvUploadSuccess: undefined,
      contact: this.props.contact,
      BulkUploadUserType: this.props.BulkUploadUserType,
      courseId: this.props.courseId,
      selectedOrganization: null,
      showOrganizationChangeWarning: false,
      groupAdministratorOrganizationName: ""
    };
    this.onOrganizationChange = this.onOrganizationChange.bind(this);
    this.bulkuploadclick;
    this.parameter;
  }

  componentDidMount() {
    let sampleCsvPath = "";
    sampleCsvPath = setSampleCSV();
    this.setState({
      sampleCsvFilePath: sampleCsvPath
    })
    if (
      SuperAdministrator === "False" &&
      GroupAdministrator === "True" &&
      OrganizationAdministrator === "False" &&
      this.state.groupAdministratorOrganizationName === ""
    ) {
      this.setState({
        groupAdministratorOrganizationName:
          this.props?.state?.currentGroup?.OrganizationName,
      })
    }
  }

  panelHeader = () => {
    const { translate } = this.props;
    const uploadUsersTitle = translate('BulkUploadName', { 0: translate('Users') });
    const uploadUsersSubtitle = translate('BulkUploadFileByTypeAndName', { 0: 'CSV', 1: translate('Users') });
    const {
      title = uploadUsersTitle,
      subtitle = uploadUsersSubtitle
    } = this.props;
    return (
      <div className="panel-header ms-fontColor-white">
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">{title}</h2>
        <span className="ms-fontSize-l ms-fontWeight-semibold">{subtitle}</span>
      </div>
    );
  }

  handleOrgnizationChangeWarning = () => {
      this.setState({ showOrganizationChangeWarning: true });
  };
  handleBulkUploadAction = () => {
    const { translate } = this.props;
    if (this.state.BulkUploadUserType === translate("AllUsersWithoutSpace")) {
      this.props?.OrganizationList
        ? this.bulkuploadclick(this.state.selectedOrganization)
        : this.bulkuploadclick();
    } else {
      this.bulkuploadclick(this.props.files, this.parameter, this.state);
    }
    this.setState({
      selectedOrganization: null,
      showOrganizationChangeWarning: false,
    });
  };
  onCancelOrganizationChange = () => {
    this.setState({ showOrganizationChangeWarning: false });
  };

  panelFooter(dismiss, bulkuploadclick) {
    const { translate, BulkUploadUserType } = this.props;
    this.bulkuploadclick = bulkuploadclick
    this.parameter = (BulkUploadUserType == translate('GroupUser')) ? this.props.groupId.GroupId : this.state.courseId;
    const isUploadStarted = this.state.csvUploadLoading || this.state.csvUploadSuccess || this.state.csvUploadError;
    const disableWithOrg =  ( this.props.files && !!this.state.selectedOrganization && this.props.files.length > 0 ? false:true);
    const disableWithoutOrg = ( this.props.files && this.props.files.length > 0 ? false:true)
    if (BulkUploadUserType == translate('AllUsersWithoutSpace')) {
      return (
        <div className="ms-Panel-footerInner ms-textAlignRight btn-custom-bgcolor">
          {!isUploadStarted ? (
            <DefaultButton
              data-automation-id="group-bulk-upload-users-cancel-btn"
              onClick={dismiss}
            >
              {translate("CancelSmall")}
            </DefaultButton>
          ) : null}
          <PrimaryButton
            data-automation-id="group-bulk-upload-users-upload-btn"
            disabled={
              this.props.csvUploadLoading ||
              (this.props.files && this.props.files.length <= 0) ||
              !this.props.disableOrganization
                ? disableWithOrg
                : disableWithoutOrg
            }
            className="ms-button-yellow"
            onClick={this.handleOrgnizationChangeWarning}
          >
            {translate("Upload")}
          </PrimaryButton>
        </div>
      );
    } else {
      return (
        <div className="ms-Panel-footerInner ms-textAlignRight btn-custom-bgcolor">
          {!isUploadStarted ? (
            <DefaultButton
              data-automation-id="group-bulk-upload-users-cancel-btn"
              onClick={dismiss}
            >
              {translate("CancelSmall")}
            </DefaultButton>
          ) : null}
          <PrimaryButton
            data-automation-id="group-bulk-upload-users-upload-btn"
            disabled={
              this.props.csvUploadLoading ||
              (this.props.files && this.props.files.length <= 0) ||
              !this.props.disableOrganization
                ? disableWithOrg
                : disableWithoutOrg
            }
            className="ms-button-yellow"
            onClick={this.handleOrgnizationChangeWarning}
          >
            {translate("Upload")}
          </PrimaryButton>
        </div>
      );
    }
  }

  onOrganizationChange(event, option) {
    this.setState({ selectedOrganization: option.key })
  }
  render() {
    const { translate } = this.props;
    return (
      <Panel
        className="custom-panel"
        closeButtonAriaLabel="Close panel"
        isFooterAtBottom={true}
        isLightDismiss={true}
        onRenderHeader={() =>
          this.panelHeader()
        }
        onRenderFooter={() =>
          this.panelFooter(this.props.closeUploadPanel, this.props.SaveUserData)
        }
        isOpen={this.props.showUploadPanel}
        onDismiss={this.props.closeUploadPanel}
        type={PanelType.medium}
      >
        <div className="panel-content-body">
          {this.props.csvUploadLoading ? (
            <React.Fragment>
              <div className="panel-error-container">
                <ProgressIndicator label={translate('Home_CEditor_Uploading')} />
              </div>
            </React.Fragment>
          ) : (
            <React.Fragment>
              {this.props.csvUploadError ? (
                <Dropzone
                  onClick={this.props._ClearUploadError}
                  onDrop={this.props.onUploadDrop}
                  accept=".csv"
                  className="ms-table-middle ms-fontColor-neutralTertiary ms-textAlignCenter"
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
              ) : this.props.csvUploadSuccess ? (
                <div className="panel-error-container">
                  <Icon iconName="CheckMark" className="upload-success-icon" />
                  <p className="panel-info-text">
                    {translate('BulkUploadSuccess')}
                  </p>
                </div>
              ) : (
                <Dropzone
                  onDrop={this.props.onUploadDrop}
                  accept=".csv"
                  className="panel-upload-icon ms-table-middle ms-fontColor-neutralTertiary ms-textAlignCenter"
                >
                  <Icon
                    iconName="CloudUpload"
                    className="ms-IconExample ms-fontSize-su"
                  />
                  <span aria-describedby="uploadbtn">
                    {translate('BulkUploadDragDropUploadFileType', { 0: "CSV" })}
                  </span>
                  <PrimaryButton role="button" ariaLabel={translate('Browse')} text={translate('Browse')} className="btn-browse" />
                  <ul className="fileuploadlist">
                    {this.props.files &&
                      this.props.files.map(f => (
                        <li key={f.name}>{f.name} </li>
                      ))}
                  </ul>
                </Dropzone>
              )}
              <h5 className="panel-txtBottom ms-fontColor-neutralTertiary ms-font-m">
                {translate('Click')}{" "}
                <a href={this.state.sampleCsvFilePath} role="button">
                  {translate('Here')}
                </a>{" "}
                {translate('BulkUploadSampleDownloadType', {0: 'CSV' })}{" "}
              </h5>
              {(this.props?.OrganizationList &&  !this.props.csvUploadSuccess && isMultiOrgDeployment) && (
                  <div className="width-100">
                    <div className="bulkUpload-organization">
                      {this.props?.disableOrganization ? (
                        <Label>{translate("Organization")}</Label>
                      ) : (
                        <Label>{translate("AddToOrganizationText")}</Label>
                      )}
                      <div>
                        {SuperAdministrator === "False" &&
                        GroupAdministrator === "True" &&
                        OrganizationAdministrator === "False" ? (
                          <TextField
                            style={{ textAlign: "center" }}
                            disabled
                            defaultValue={
                              this.state.groupAdministratorOrganizationName
                            }
                            data-automation-id="organization-name-input"
                          />
                        ) : (
                          <Dropdown
                            placeholder={translate("SelectOrganization")}
                            options={this.props?.OrganizationList}
                            onChange={this.onOrganizationChange}
                            data-automation-id="organization-dropdown"
                            disabled={this.props?.disableOrganization}
                            selectedKey={this.props?.selectedOrganization}
                            aria-label="Organization Combo-box control"
                            dropdownWidth="auto"
                          />
                        )}
                      </div>
                    </div>
                  </div>
                )}
            </React.Fragment>
          )}
        </div>
        {this.state.showOrganizationChangeWarning && (
          <ConfirmDialog
            primaryActionText={"proceed"}
            headerTitle={translate("OrganizationChangeText")}
            title={translate("AddBulkuserOrganizationWarningText")}
            confirmDialogProp={false}
            saveDialog={this.handleBulkUploadAction}
            dismissDialog={this.onCancelOrganizationChange}
          />
        )}
      </Panel>
    );
  }
}
export default BulkUploadUsers;
