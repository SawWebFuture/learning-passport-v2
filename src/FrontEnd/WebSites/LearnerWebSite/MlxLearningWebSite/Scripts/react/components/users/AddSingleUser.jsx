import React from 'react';
import { Dialog, DialogType, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import { IdentityInput } from '../utilities/IdentityInput.jsx';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { contactString } from '../utilities/commonhelper.jsx';
import { Dropdown } from '@fluentui/react/lib/Dropdown';
import { Label } from '@fluentui/react/lib/Label';
import { TextField } from "@fluentui/react/lib/TextField";

const { isMultiOrgDeployment } = window
class AddSingleUser extends React.Component {

  constructor(props) {
    super(props);
    this.state = {
      hideUserDialog: this.props.hideUserDialog,
      groupId: this.props.groupId,
      contact: '',
      groupAdministratorOrganizationName: "",
    }
  }
  componentDidMount() {
    if (SuperAdministrator === 'False' && GroupAdministrator === 'True' && OrganizationAdministrator === 'False' && this.state.groupAdministratorOrganizationName ==="") {
      this.setState({ groupAdministratorOrganizationName: this.props?.state?.currentGroup?.OrganizationName })
    }
  }
  static getDerivedStateFromProps(nextProps) {
    return {
      hideUserDialog: nextProps.hideUserDialog,
      contact: nextProps.contact,
      groupId: nextProps.groupId
    }
  }
  render() {
    const { translate } = this.props;
    return (
      <Dialog
        hidden={this.state.hideUserDialog}
        onDismiss={this.props._closeUserDialog}
        dialogContentProps={{ type: DialogType.normal, title: this.props?.enrollUser? translate('EnrolUser'):translate('AddUser') }}
        modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }} >
        <IdentityInput className="padding-top-med" ariaLabel="Enter your contact number" label={`${translate('User')} ${contactString(translate)}`} required={true} contact={this.props.contact} errorMessage={this.props.getAdminContactErrorMessage} updateTextField={this.props.updateTextField} />
        {this.props?.organizationsForAdmin && isMultiOrgDeployment? (
          <React.Fragment>
            <Label>{translate("Organization")}</Label>
            {(SuperAdministrator === 'False' && GroupAdministrator === 'True' && OrganizationAdministrator === 'False') ?
              (
              <TextField
                disabled
                defaultValue={this.state.groupAdministratorOrganizationName}
                data-automation-id="organization-name-input"
              />
            ) : (
              <Dropdown
                placeholder={translate("SelectOrganization")}
                options={this.props?.organizationsForAdmin}
                onChange={this.props.onOrganizationChange}
                data-automation-id="organization-dropdown"
                aria-label="Organization Combo-box control"
                selectedKey={this.props?.selectedOrganization}
                disabled={this.props?.disableOrganization}
                onRenderOption = {(props, defaultRender)=> (
                  <span data-automation-id={`add-user-org-${props.key}`} 
                    className={defaultRender(props)?.props?.className}>{props.text}</span>
                )}
              />
            )}
          </React.Fragment>
        ) : (
          <React.Fragment />
        )}
        <DialogFooter className="btn-custom-bgcolor">
          <DefaultButton onClick={this.props._closeUserDialog} text={translate('CancelSmall')} data-automation-id="user-cancel-btn" />
          <PrimaryButton className="ms-button-yellow" disabled={!isMultiOrgDeployment?false:(this.props?.isActionDiabled?true:false)} onClick={this.props.AddUser} text={translate('Add')} data-automation-id="user-save-btn" />
        </DialogFooter>
      </Dialog>
    )
  }
}
export default AddSingleUser;