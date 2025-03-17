import React from 'react';
import { withLocalize } from 'react-localize-redux';
import { CommandBar } from 'office-ui-fabric-react/lib/CommandBar';
import { Dialog, DialogType, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { styles } from './../utilities/styles.jsx';
import { Selection, SelectionMode } from 'office-ui-fabric-react/lib/DetailsList';
import { contactString, contactOnChange, adminContactErrorMessage, _sortItems, processContact } from '../utilities/commonhelper.jsx';
import { getAdministratorsAjax, deleteAdministratorsItem, Adminscolumns, addAdminAjax } from './../utilities/Administratorshelper.jsx';
import ConfirmDialog from './../common/ConfirmDialog.jsx';
import DetailsView from './detailsView.jsx';
import { IdentityInput } from '../utilities/IdentityInput.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const divStyle = {
  background: styles.background,
}
let DeleteItem = {};
class Administrators extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      Items: [],
      Columns: [],
      selectionDetails: 0,
      confirmAdminDialog: true,
      hideAdminDialog: true,
      contact: '',
      administrationsListColumnWidth: 300,
    }
    this._selection = new Selection({
      onSelectionChanged: () => this.setState({ selectionDetails: this._selection.getSelectedCount() })
    });
    this._onColumnClick = this._onColumnClick.bind(this);
    this.getAdminContactErrorMessage = this.getAdminContactErrorMessage.bind(this);
    this.updateDataListDimensions = this.updateDataListDimensions.bind(this);
  }

  /** This will update Administrators details list column width
   * Based on Userlist container width (allocated 43% width for name, email columns), when the 
   * screen resolution is greater than 1366px otherwise default width 300px will apply for those columns
   */
  updateDataListDimensions() {
    const listContainerWidth = $('#adminstrators-list').width();
    const screenWidth = window.innerWidth;
    const maxColumnWidth = (screenWidth > 1366) ? ((listContainerWidth * 43) / 100) : 300;
    this.setState({ administrationsListColumnWidth: maxColumnWidth });
    Adminscolumns(this, maxColumnWidth);
  }

  componentDidMount() {
    this.updateDataListDimensions();
    getAdministratorsAjax(this);
    window.addEventListener("resize", this.updateDataListDimensions);
  }
  _onColumnClick(ev, column) {
    const { Columns, Items } = this.state;
    let newItems = Items.slice();
    const newColumns = Columns.slice();
    const currColumn = newColumns.filter((currCol, idx) => {
      return column.key === currCol.key;
    })[0];
    newColumns.forEach((newCol) => {
      if (newCol === currColumn) {
        currColumn.isSortedDescending = !currColumn.isSortedDescending;
        currColumn.isSorted = true;
      } else {
        newCol.isSorted = false;
        newCol.isSortedDescending = true;
      }
    });
    newItems = _sortItems(newItems, currColumn.fieldName, currColumn.isSortedDescending);
    this.setState({
      Columns: newColumns,
      Items: newItems,
    });
  }
  DeleteAdmin(item) {
    trackEvent({
      name: IEventNames.removeGlobalAdminClick,
      pageName: IEventPages.manageSuperAdministrators,
      eventType: IEventTypes.click
    });
    DeleteItem = item;
    this.setState({ confirmAdminDialog: false });
  }
  dismissUsersDialog() {
    this.setState({ confirmAdminDialog: true });
  }
  confirmAdminDialog() {
    this.setState({ confirmAdminDialog: true });
    deleteAdministratorsItem(DeleteItem.EmailAddress, this);
  }
  openNewAdminDialog() {
    this.setState({ hideAdminDialog: false });
  }
  _closeAdminDialog() {
    this.setState({ hideAdminDialog: true, contact: '' });
  }
  AddSiteAdmin() {
    let contact = processContact(this.state.contact, this.props.translate);
    if (!contact) return;
    trackEvent({
      name: IEventNames.addGlobalAdminClick,
      pageName: IEventPages.manageSuperAdministrators,
      eventType: IEventTypes.click
    });
    addAdminAjax(this, contact);
  }

  updateAdminTextField(value) {
    this.setState({ contact: value });
    if (value) {
      contactOnChange(value, this);
    }
  }
  getAdminContactErrorMessage(value) {
    return adminContactErrorMessage(value, window.idpType, this.props.translate);
  }

  componentWillUnmount() {
    window.removeEventListener("resize", this.updateDataListDimensions);
  }

  render() {
    const { translate } = this.props;
    const { Items, Columns, selectionDetails } = this.state;
    const itemsMembers = [
      {
        key: 'adduser',
        name: translate('GlobalAdministrator'),
        iconProps: {
          iconName: 'AddFriend'
        },
        onClick: () => this.openNewAdminDialog(),
        'data-automation-id' : 'add-global-admin'
      }
    ];
    return (
      <div className="main-wrapper ms-bgColor-neutralLighter">
        <div className="main-top-head-sticky">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-container ms-clearfix flex-box">
              <div className="captionTitle">
                <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate">
                {`${translate('GlobalAdministrators')} (${Items.length})`}
                </h4>
              </div>
            </div>
          </div>
          <CommandBar isSearchBoxVisible={false} items={itemsMembers} styles={{ root: { padding: '0px' } }} />
        </div>
        <div id="adminstrators-list" className="main-body-content pad-ver-10">
          <DetailsView
            rowItems={Items}
            columns={Columns}
            selectionMode={SelectionMode.multiple}
            selection={this._selection}
            Key={translate('SiteAdministrator')}
            emptyListTitle=""
          />
        </div>
        {!this.state.hideAdminDialog &&
          <Dialog
            hidden={this.state.hideAdminDialog}
            onDismiss={this._closeAdminDialog.bind(this)}
            dialogContentProps={{ type: DialogType.normal, title: translate('AddGlobalAdmin') }}
            modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }} >
            <IdentityInput className="padding-top-med" label={`${translate('User')} ${contactString(translate)}`} contact={this.state.contact} errorMessage={this.getAdminContactErrorMessage} updateTextField={this.updateAdminTextField.bind(this)} />
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton onClick={this._closeAdminDialog.bind(this)} text={translate('CancelSmall')} />
              <PrimaryButton className="ms-button-yellow" data-automation-id="global-admin-add-btn" onClick={this.AddSiteAdmin.bind(this)} text={translate('Add')} />
            </DialogFooter>
          </Dialog>
        }
        <ConfirmDialog
          confirmDialogProp={this.state.confirmAdminDialog}
          title={`${translate('SiteAdminPrivilege')} ${DeleteItem.EmailAddress} ?`}
          dismissDialog={this.dismissUsersDialog.bind(this)}
          saveDialog={this.confirmAdminDialog.bind(this)} />
      </div>
    )
  }
}

export default withLocalize(Administrators);
