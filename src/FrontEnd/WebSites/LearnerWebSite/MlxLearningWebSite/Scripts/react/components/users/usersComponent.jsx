import React from 'react';
import { BrowserRouter as Router, Route } from "react-router-dom";
import { withLocalize } from 'react-localize-redux';
import UserSidebar from './usersNavbarComponent.jsx';
import { Link } from 'office-ui-fabric-react/lib/Link';
import { Dialog, DialogType, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { Shimmer, ShimmerElementsGroup, ShimmerElementType } from '@fluentui/react/lib/Shimmer';
import { Panel, PanelType } from 'office-ui-fabric-react/lib/Panel';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import UsersEditor from './usersEditorComponent.jsx';
import AllUsers from './AllUsersComponent.jsx';
import Administrators from './administratorsComponent.jsx';
import ConfirmDialog from './../common/ConfirmDialog.jsx';
import { getFormattedPhoneNumber, setSampleCSV, contactString, contactOnChange, adminContactErrorMessage, _sortItems, setGroupAdminColumns, processContact, getTextFieldErrorMessage } from '../utilities/commonhelper.jsx';
import { IdentityInput } from '../utilities/IdentityInput.jsx';
import { DetailsList, DetailsListLayoutMode, SelectionMode } from 'office-ui-fabric-react/lib/DetailsList';
import {
  UpdateRulesInGroup,
  GetProfileFields,
  syncGroupsForAdminAjax,
  getGroupsForAdminAjax,
  addGroupAjax,
  deleteGroupAjax,
  addGroupAdminAjax,
  editGroupDetailsAjax,
  addUserToGroupAjax,
  bulkCSVImportUserToGroupAjax,
  deleteUserFromGroupAjax,
  getAdminsInGroupAjax,
  deleteAdminFromGroup,
  getGroupsSyncStatus
} from './../utilities/grouphelper.jsx';
import Alert from 'react-s-alert';
import CalloutCommandBar from './../content/calloutCommandBar.jsx';
import AddRule from './AddRule.jsx';
import * as constants from './../utilities/constants.jsx';
import BulkUploadUsers from './BulkUploadUsers.jsx';
import AddSingleUser from './AddSingleUser.jsx';
import ErrorBoundary from '../utilities/ErrorBoundary.jsx';
import { OrganizationProvider } from '../store/organizationStore/OrganizationState';
import OrganizationAdmin from './OrganizationAdmin/OrganizationAdmin';
import { Label } from '@fluentui/react/lib/Label';
import { Dropdown } from '@fluentui/react/lib/Dropdown';
import { fetchOrganizationsForAdmin } from '../utilities/OrganizationAdminHelper';
import { AuthenticationIdentityType_Phone,userActions} from '../utilities/constants';
import { groupNameTextFieldStyles } from '../utilities/styles';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper.jsx';
import { GetByContact } from '../utilities/allUsershelper.jsx';
import { errorCodeConstants } from '../utilities/ErrorCodeConstants.jsx';
import { toastHelper, toastType } from '../utilities/toastHelper.jsx';
import { addTrackingIdForUserAction } from '../utilities/AsyncWebJobHelper.js';

const {
  SuperAdministrator,
  GroupAdministrator,
  OrganizationAdministrator,
  idpType,
  isMultiOrgDeployment,
  isGlobalContentEnabled
} = window;
let selectedItem = '';
let addSingleUserwithGroupCreationFlow =  false;
let addBulkUserwithGroupCreationFlow =  false;
let selectedAdminItem = '';
let _groupUserItems = [];
let _adminItems = [];
const pageLimit = 50;
const groupPageLImit = 1000;
const defaultQuery = [
  {
    field: '',
    fieldKey: 0,
    expr: {
      operator: 'or',
      operands: []
    }
  }
]

const organizationLabelStyles = {
  root: {
    paddingTop: 16
  }
};

const contactLabelStyles = {
  root: {
    paddingTop: 16,
    paddingBottom: 10
  }
};

const getCustomShimmerElemets = () => (
  <ShimmerElementsGroup
    width="100%"
    shimmerElements={[
      { type: ShimmerElementType.line, width: "100%", height: 32 }
    ]}
  />
);

class Users extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      organizationsForAdmin: [],
      isLoadingOrganizations: false,
      groups: [],
      hideDialog: true,
      hideUserDialog: true,
      hideAdminDialog: true,
      showUploadPanel: false,
      files: [],
      groupId: '',
      activeGroup: {},
      editorcomponentstate: '',
      sampleCsvFilePath: '',
      contact: '',
      refreshContent: false,
      showUserPanel: false,
      showAdminPanel: false,
      Columns: [],
      AdminColumns: [],
      GroupUserItems: _groupUserItems,
      Items: [],
      confirmGroupUserDialog: true,
      confirmGroupAdminDialog: true,
      AdminItems: _adminItems,
      syncingGroupsForAdmin: false,
      hideAddUserDialog: true,
      hideAutomaticDialog: true,
      rules: defaultQuery,
      dropdownOptions: [],
      groupID: '',
      hideManuallyAddUserDialog: true,
      nextPageLink: null,
      currentPage: 0,
      csvUploadLoading: false,
      csvUploadError: undefined,
      csvUploadSuccess: undefined,
      activeGroupName: '',
      isEditGroup: false,
      showOrganizationChangeWarning: false,
      groupAdministratorOrganizationName: null
    }
    this.OrganizationChangePopUpText = null;
    this.processedContact = null;
    this.isAddUserActionDisabled = false;
    this.currentGroup = null;
    this._closeGroupDialog = this._closeGroupDialog.bind(this);
    this._exportUserDataClicked = this._exportUserDataClicked.bind(this);
    this._importUserDataClicked = this._importUserDataClicked.bind(this);
    this._openGroupDialog = this._openGroupDialog.bind(this);
    this._openUserDialog = this._openUserDialog.bind(this);
    this._openNewUserDialog = this._openNewUserDialog.bind(this);
    this._closeUserDialog = this._closeUserDialog.bind(this);
    this._openAdminDialog = this._openAdminDialog.bind(this);
    this._closeAdminDialog = this._closeAdminDialog.bind(this);
    this._openEditGroupDialog = this._openEditGroupDialog.bind(this);
    this._ClearUploadError = this._ClearUploadError.bind(this);
    this.openUploadPanel = this.openUploadPanel.bind(this);
    this.openBulkUploadPanel = this.openBulkUploadPanel.bind(this);
    this.closeUploadPanel = this.closeUploadPanel.bind(this);
    this.onUploadDrop = this.onUploadDrop.bind(this);
    this.addNewGroup = this.addNewGroup.bind(this);
    this.DeleteGroup = this.DeleteGroup.bind(this);
    this.AddGroupAdmin = this.AddGroupAdmin.bind(this);
    this.AddUser = this.AddUser.bind(this);
    this.getAdminContactErrorMessage = this.getAdminContactErrorMessage.bind(this);
    this.manageAdminPanel = this.manageAdminPanel.bind(this);
    this._onColumnClick = this._onColumnClick.bind(this);
    this._onAdminGridColumnClick = this._onAdminGridColumnClick.bind(this);
    this.getAdminData = this.getAdminData.bind(this);
    this.DeleteAdminFromGroup = this.DeleteAdminFromGroup.bind(this);
    this.Deleteuser = this.Deleteuser.bind(this);
    this.syncGroupsForAdmin = this.syncGroupsForAdmin.bind(this);
    this.manualAddUser = this.manualAddUser.bind(this);
    this.automaticAddUser = this.automaticAddUser.bind(this);
    this.closeAddUserDialog = this.closeAddUserDialog.bind(this);
    this.closeManuallyAddUserDialog = this.closeManuallyAddUserDialog.bind(this);
    this.closeManuallyAddUserDialogToBack = this.closeManuallyAddUserDialogToBack.bind(this);
    this.bulkUploadClick = this.bulkUploadClick.bind(this);
    this.closeAutomaticDialog = this.closeAutomaticDialog.bind(this);
    this.addRule = this.addRule.bind(this);
    this.removeRule = this.removeRule.bind(this);
    this.submitProfile = this.submitProfile.bind(this);
    this._showRulesDialog = this._showRulesDialog.bind(this);
    this.updateTextField = this.updateTextField.bind(this);
    this.onGroupOrganizationChange = this.onGroupOrganizationChange.bind(this);
    this.getOrganizationsForAdmin = this.getOrganizationsForAdmin.bind(this);
    this.saveNewRules = this.saveNewRules.bind(this);
    this.hasAssociationValue = this.hasAssociationValue.bind(this);
    this.updatedDropdownOptions = this.updatedDropdownOptions.bind(this);
  }
  componentDidMount() {
    getGroupsForAdminAjax(this);
    this.getOrganizationsForAdmin();
    let sampleCsvPath = '';
    sampleCsvPath = setSampleCSV();
    this.setState({
      sampleCsvFilePath: sampleCsvPath
    });
  }

  async getOrganizationsForAdmin() {
    this.setState({ isLoadingOrganizations: true });
    const organizationsForAdmin = await fetchOrganizationsForAdmin().then(res => res.map(d => ({ key: d.id, text: d.name })));

    // if there are no organizations available for current admin
    // let the orgs for admin be empty
    if (organizationsForAdmin.length > 0) {
      organizationsForAdmin.push((isMultiOrgDeployment && isGlobalContentEnabled) ? constants.AppConfig.commonOrganization : constants.AppConfig.defaultOrganization);
    }

    const initialOrganizationId = organizationsForAdmin.length > 0 ? organizationsForAdmin[0].key : null;
    this.setState({ organizationsForAdmin, isLoadingOrganizations: false, activeGroup: { OrganizationId: initialOrganizationId } });
  }

  componentDidUpdate(prevProps, prevState) {
    if (this.props.location && this.props.location.pathname === '/users/-1') {
      var groupArray = this.state.groups;
      if (groupArray && groupArray.length > 0) {
        var newGroupId = groupArray[0].GroupId;
        window.location.assign(newGroupId);
      }
    }

    if ((prevState.AdminItems != null && this.state.AdminItems != null) && prevState.AdminItems.length != this.state.AdminItems.length || this.state.refreshContent == true) {

      _adminItems = [];
      for (let i = 0; i < this.state.AdminItems.length; i++) {
        _adminItems.push({
          Id: this.state.AdminItems[i].Id,
          ContactInfo: this.state.AdminItems[i].ContactInfo,
          Name: this.state.AdminItems[i].Name

        });
      }

      this.setState({
        AdminItems: _adminItems,
        refreshContent: false
      });
    }
  }

  onGroupOrganizationChange(event, option) {
    this.setState(prevState => {
      return {
        ...prevState,
        activeGroup: { ...prevState.activeGroup, OrganizationId: option.key }
      }
    })
  }

  updateTextField(value) {
    this.setState({ contact: value });
    if (value) {
      contactOnChange(value, this);
    }
  }
  // Unused code
  // updateGropuTextField(value) {
  //     var value = this.refs.txtAdminContact.props.value;
  //     contactOnChange(value, this);
  // }
  getAdminContactErrorMessage(value) {
    return adminContactErrorMessage(value, idpType, this.props.translate);
  }
  _openGroupDialog() {
    this.setState({ isEditGroup: false, hideDialog: false,activeGroup:{} });
  }

  _importUserDataClicked() {
    if (this.fileInputRef) {
      this.fileInputRef.click();
    }
  }

  _exportUserDataClicked() {
    Alert.success("Initiating Download. Please wait...");
    const reqHeaders = new Headers();
    reqHeaders.append(window.AntiforgeryHeaderName, window.Antiforgerytoken);
    fetch('/api/v1/users/progress', {
      method: 'GET',
      headers: reqHeaders
    })
      .then(response => response.blob())
      .then(blob => {
        // There is no clean way to download a file
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.style.display = 'none';
        a.href = url;
        a.download = 'users-progress.json';
        document.body.appendChild(a);
        a.click();
        window.URL.revokeObjectURL(url);
      });
  }

  _closeGroupDialog() {
    this.setState({
      hideDialog: true,
      contact: '',
      showUploadPanel: false
    })
  }
  _openUserDialog(item,clickedFrom) {
    if(clickedFrom && (clickedFrom === constants.addSigleUserClickFromSelectedGroup || clickedFrom === constants.addSingleUserClickFromSideBar)){
      addSingleUserwithGroupCreationFlow =  false;
    }
    this.setState({ hideUserDialog: false, groupId: item });
  }
  _openNewUserDialog() {
    this.setState({ hideUserDialog: false, hideManuallyAddUserDialog: true });
  }
  _closeUserDialog() {
    this.setState({
      hideUserDialog: true,
      contact: ''
    })
  }
  closeAddUserDialog() {
    this.setState({ hideAddUserDialog: true });
  }
  closeManuallyAddUserDialog() {
    this.setState({ hideManuallyAddUserDialog: true });
  }
  closeManuallyAddUserDialogToBack() {
    this.setState({ hideAddUserDialog: false });
    this.setState({ hideManuallyAddUserDialog: true });
  }
  closeAutomaticDialog() {
    this.setState({
      hideAutomaticDialog: true,
      rules: defaultQuery
    });
  }
  _openAdminDialog(item) {
    this.setState({ hideAdminDialog: false, groupId: item });
  }
  _openEditGroupDialog(item) {
    this.setState({ isEditGroup: true, hideDialog: false, activeGroup: item });
  }
  _closeAdminDialog() {
    this.setState({
      hideAdminDialog: true,
      contact: ''
    });
  }
  openUploadPanel(item) {
    trackEvent({
      name: IEventNames.bulkUploadUsersClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: item }
    });
    addBulkUserwithGroupCreationFlow = false;
    this.setState({ showUploadPanel: true, groupId: item });
  }
  openBulkUploadPanel() {
    addBulkUserwithGroupCreationFlow = true;
    this.setState({ showUploadPanel: true, hideManuallyAddUserDialog: true });
  }
  closeUploadPanel() {
    this.setState({
      showUploadPanel: false,
      files: [],
      csvUploadError: undefined,
      csvUploadLoading: false,
      csvUploadSuccess: undefined
    }, () => {
      if (this.closeUploadPanelTimeout) {
        clearTimeout(this.closeUploadPanelTimeout);
      }
    });
  }
  onUploadDrop(files) {
    if (files.length != 0) {
      this.setState({ files });
    } else {
      Alert.error(this.props.translate('Upload'));
    }
  }
  updateTextField(value) {
    this.setState({ contact: value });
    if (value) {
      contactOnChange(value, this);
    }
  }
  getAdminContactErrorMessage(value) {
    return adminContactErrorMessage(value, idpType, this.props.translate);
  }
  addNewGroup() {
    let contact = this.state.contact;
    if (contact && idpType == constants.AuthenticationIdentityType_Phone) {
      contact = getFormattedPhoneNumber(contact, this.props.translate);
      if (!contact) {
        return;
      }
    }

    if (!this.state.isEditGroup) {
      trackEvent({
        name: IEventNames.addGroupClick,
        pageName: IEventPages.groupUsers,
        eventType: IEventTypes.click
      });
      addGroupAjax(this, contact);
    } else {
      this.setState({ isEditGroup: false });
      editGroupDetailsAjax(this, this.state.activeGroup.GroupId);
    }

  }
  manualAddUser() {
    addSingleUserwithGroupCreationFlow =  true;
    this.setState({ hideAddUserDialog: true, hideManuallyAddUserDialog: false });
  }
  automaticAddUser() {
    GetProfileFields(this.state.activeGroup.OrganizationId, this.props.translate, this.getProfileData.bind(this));
  }
  getProfileData(data) {
    const { rules } = this.state;
    const curr = data.filter(d => (d.MappingId > 0));
    const dropdownOptions = curr.map(c => {
      let disabled = false;
      if (c.TopLevelMappingId && !rules.some(i => i.fieldKey === c.TopLevelMappingId)) {
        disabled = true;
      }
      return ({
        ...c, key: c.MappingId, text: c.Name, disabled: disabled, possibleValues: c.PossibleValues, type: c.Type
      })
    });
    this.setState({
      dropdownOptions,
      hideAutomaticDialog: false,
      hideAddUserDialog: true
    });
  }
  dismissGroupDialog() {
    this.setState({ confirmGroupDialog: true });
  }
  confirmGroupDialog() {
    this.setState({ confirmGroupDialog: true });
    deleteGroupAjax(selectedItem.GroupId, this);
  }
  DeleteGroup(item) {
    trackEvent({
      name: IEventNames.removeGroupClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: selectedItem?.GroupId }
    });
    selectedItem = item;
    this.setState({ confirmGroupDialog: false });
  }
  AddGroupAdmin() {
    let contact = processContact(this.state.contact, this.props.translate);
    if (!contact) return;
    trackEvent({
      name: IEventNames.addGroupAdminClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.groupId.GroupId }
    });
    addGroupAdminAjax(this.state.groupId.GroupId, this, null, contact);
  }

  async AddUser(childContext) {
    let contact = processContact(this.state.contact, this.props.translate);
    if (!contact) return;
    this.processedContact = contact;
    trackEvent({
      name: IEventNames.addSingleUserClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.groupId.GroupId}
    });
    const res =  await GetByContact(contact);
    if( res && res.OrganizationId && this.currentGroup.OrganizationId !== res.OrganizationId) {
      this.OrganizationChangePopUpText = 'User already exist in different organization. Unable to add User';
      this.setState({showOrganizationChangeWarning: true})
    }
    else if(res && res.ErrorCode === errorCodeConstants.noSearchedUser || res && res.OrganizationId && this.currentGroup.OrganizationId == res.OrganizationId)
    this.postAddUserToGroupAjax();
    else if(res && res?.error?.code===errorCodeConstants.resourseNotFound){
      this.postAddUserToGroupAjax();
    }
    else{
      toastHelper(translate('ErrorUpdating'),toastType.error);
    }
  }
  postAddUserToGroupAjax = () => {
    addUserToGroupAjax(this.state.groupId.GroupId, this, this.processedContact, groupPageLImit, (items, data) => {
      this.setState({
        hideUserDialog: true,
        refreshcontent: true,
        GroupUserItems: (items == null || items.length == 0) ? [] : items,
        Items: (items == null || items.length == 0) ? [] : items,
        nextPageLink: data.NextPageLink,
        currentPage: 0,
        showOrganizationChangeWarning: false
      })
    });
  }
  onCancelOrganizationChange = () => {
    this.setState({ showOrganizationChangeWarning: false })
  }
  UpdateEditorState(state, self) {
    self.setState({ editorcomponentstate: state });
  }
  _onAdminGridColumnClick(ev, column) {
    const { AdminColumns, AdminItems } = this.state;
    let newItems = AdminItems.slice();
    const newColumns = AdminColumns.slice();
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
      AdminColumns: newColumns,
      AdminItems: newItems,
    });
  }
  _onColumnClick(ev, column) {
    const { Columns, GroupUserItems } = this.state;
    let newItems = GroupUserItems.slice();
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
      GroupUserItems: newItems,
    });
  }

  manageAdminPanel(e, group) {
    const { translate } = this.props;
    this.setState({
      AdminItems: []
    });
    getAdminsInGroupAjax(group.GroupId, this);
    setGroupAdminColumns(this, translate('Contact'), translate('Name'), translate('RemoveAdmin'));
    this.setState({
      showAdminPanel: true,
      activeGroup: group
    });
  }

  manageAdminClosePanel() {
    this.setState({ showAdminPanel: false });
  }
  dismissGroupUserDialog() {
    this.setState({ confirmGroupUserDialog: true });
  }

  //Conformation dialogue for delete group user..
  confirmGroupUserDialog() {

    this.setState({ confirmGroupUserDialog: true });
    deleteUserFromGroupAjax(selectedItem.Id, this.state.activeGroup.GroupId, this, groupPageLImit, () => {
    });
  }

  Deleteuser(item) {
    selectedItem = item;
    this.setState({ confirmGroupUserDialog: false });
  }

  dismissGroupAdminDialog() {
    this.setState({ confirmGroupAdminDialog: true });
  }
  confirmGroupAdminDialog() {
    trackEvent({
      name: IEventNames.deleteGroupAdminClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.activeGroup.GroupId }
    });
    this.setState({ confirmGroupAdminDialog: true });
    deleteAdminFromGroup(selectedAdminItem.Id, this.state.activeGroup.GroupId, this);
  }

  DeleteAdminFromGroup(item) {
    selectedAdminItem = item;
    this.setState({ confirmGroupAdminDialog: false });
  }

  getAdminData(uContact, childContext) {
    trackEvent({
      name: IEventNames.addGroupAdminClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.activeGroup.GroupId }
    });
    addGroupAdminAjax(this.state.activeGroup.GroupId, this, childContext, uContact);
  }

  // unused code
  // getUserData(uContact, childContext) {
  //     if ($.trim(uContact).length == 0) {
  //         $("#childContext.refs.txtContact._id").focus();
  //         return false;
  //     }

  //     addUserToGroupAjax(this.state.activeGroup.GroupId, this, childContext, childContext.state.contact, groupPageLImit, (items, data) => {
  //         this.setState({
  //             hideUserDialog: true,
  //             refreshcontent: true,
  //             GroupUserItems: (items == null || items.length == 0) ? [] : items,
  //             Items: (items == null || items.length == 0) ? [] : items,
  //             nextPageLink: data.NextPageLink,
  //             currentPage: 0
  //         })
  //     });

  // }

  bulkUploadClick(files, groupId, self) {
    this.BulkUploadUsers.setState({
      csvUploadLoading: true,
      csvUploadSuccess: undefined
    });
    bulkCSVImportUserToGroupAjax(files[0], this.state.groupId.GroupId, this, groupPageLImit, (data) => {
      this.setState({
        files: [],
        contact: '',
        currentPage: 0,
      });
      this.BulkUploadUsers.setState({
        csvUploadLoading: false,
        csvUploadError: undefined,
        csvUploadSuccess: true
      });
      this.closeUploadPanelTimeout = setTimeout(() => {
        this.closeUploadPanel();
      }, 20000);
    });
  }

  importUserData(files, childContext) {
    var fileRef = files[0];
    bulkCSVImportUserToGroupAjax(fileRef, this.state.activeGroup.GroupId, this, childContext, pageLimit, (data) => {
      this.setState({ files: [] });
      this.closeUploadPanel();
    });
  }

  _ClearUploadError() {
    this.setState({ csvUploadError: undefined });
  }

  handleGroupNameChange = (text) => {
    this.setState({
      activeGroup: {
        ...this.state.activeGroup,
        GroupName: text.target.value
      }
    });
  }

  _OnUserProgressFileSelected(event) {
    event.preventDefault();
    if (event.target.files && event.target.files.length) {
      var fd = new FormData();
      fd.append("file", event.target.files[0]);
      $.ajax({
        url: '/api/v1/users/progress',
        type: 'POST',
        data: fd,
        processData: false,
        contentType: false,
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
          if (jqXHR.status == 202) {
            Alert.success("Accepted");
            const traceId = jqXHR.getResponseHeader('x-trace-id');
            traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UploadProgress)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
          }
          else {
            Alert.error(jqXHR.responseText);
          }
        },
        error: function (jqXHR, textStatus, errorThrown) {
          Alert.error(jqXHR.responseText);
        }
      });
    }
    event.target.value = "";
  }
  renderUsersByGroupId = (match) => {
    if (SuperAdministrator === 'False' && GroupAdministrator === 'True' && OrganizationAdministrator === 'False' && this.state.groups.length > 0 && this.state.groupAdministratorOrganizationName === null) {
      let groupAdministratorId = match.params.groupId
      let groupAdministratorOrganizationName = this.state.groups.filter((item) => item.GroupId == groupAdministratorId)[0]?.OrganizationName;
      this.setState({ groupAdministratorOrganizationName })
    }

    const groupPathparam = this.state.groups.find(
      (g) => g.GroupId == match.params.groupId
    );
    if (groupPathparam) {
      this.currentGroup = groupPathparam;
    }
    return this.currentGroup && groupPathparam ? (
      <UsersEditor
        showRulesDialog={this._showRulesDialog}
        openUploadPanel={this.openUploadPanel}
        openNewUserDialog={this._openUserDialog}
        groupId={this.state.groups.find(
          (g) => g.GroupId == match.params.groupId
        )}
        manageGroupUser={this.manageGroupUserPanel}
        editGroup={this._openEditGroupDialog}
        deleteGroup={this.DeleteGroup}
        manageAdmin={this.manageAdminPanel}
        editorstate={this.UpdateEditorState}
        parentContext={this}
        state={this}
        saveNewRules={this.saveNewRules}
        translate={this.props.translate}
        activeLanguage={this.props.activeLanguage.code}
      />
    ) : (
      ""
    );
  };

  render() {
    const { groups, showUploadPanel, GroupUserItems, Columns, showUserPanel, showAdminPanel, AdminItems, AdminColumns, rules } = this.state;
    const { translate, activeLanguage } = this.props;

    return (
      <div>
        { (window.isOfflineCloud || window.isHubDevice) && <input
          style={{ display: 'none' }}
          ref={r => this.fileInputRef = r}
          type="file"
          accept=".json"
          onChange={this._OnUserProgressFileSelected}
        />}
        <Router>
          <div>
            <UserSidebar
              syncing={this.state.syncingGroupsForAdmin}
              syncGroupsForAdmin={this.syncGroupsForAdmin}
              groupItems={groups}
              exportUserDataClicked={this._exportUserDataClicked}
              importUserDataClicked={this._importUserDataClicked}
              openNewGroupDialog={this._openGroupDialog}
              openNewUserDialog={this._openUserDialog}
              openNewAdminDialog={this._openAdminDialog}
              openEditGroupDetailsDialog={this._openEditGroupDialog}
              openUploadPanel={this.openUploadPanel}
              DeleteGroup={this.DeleteGroup}
              translate={translate}
            />
            {groups.length > 0 &&
              <ErrorBoundary>
                <Route exact path="/users" render={() => <UsersEditor
                  showRulesDialog={this._showRulesDialog}
                  openUploadPanel={this.openUploadPanel}
                  openNewUserDialog={this._openUserDialog}
                  groupId={groups[0]}
                  manageGroupUser={this.manageGroupUserPanel}
                  manageAdmin={this.manageAdminPanel}
                  editGroup={this._openEditGroupDialog}
                  deleteGroup={this.DeleteGroup}
                  editorstate={this.UpdateEditorState}
                  parentContext={this}
                  state={this}
                  saveNewRules={this.saveNewRules}
                  translate={translate}
                  activeLanguage={activeLanguage.code}
                />} />
              </ErrorBoundary>}
            {groups.length > 0 &&
              <ErrorBoundary>
                <Route path="/users/:groupId" render={({ match }) =>this.renderUsersByGroupId(match)}
                />
              </ErrorBoundary>}
            <ErrorBoundary>
              <Route path="/users/allusers" render={() => (<AllUsers parentContext={this} translate={translate} activeLanguage={activeLanguage.code} />)}/>
            </ErrorBoundary>
            <ErrorBoundary>
              <Route path="/users/managesuperadmins" component={Administrators} />
            </ErrorBoundary>
            <OrganizationProvider>
              <ErrorBoundary>
                <Route exact path="/users/organizationadministrators" component={OrganizationAdmin} />
              </ErrorBoundary>
            </OrganizationProvider>
          </div>
        </Router>

        {!this.state.hideDialog &&
          <Dialog
            hidden={this.state.hideDialog}
            onDismiss={this._closeGroupDialog}
            dialogContentProps={{ type: DialogType.normal, title: this.state.isEditGroup ? `${translate('Edit')} ${translate('Group')}` : `${translate('New')} ${translate('Group')}` }}
            modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }} >
            <TextField
              ariaLabel="Group Name"
              maxLength={255}
              required={true}
              value={this.state.activeGroup.GroupName}
              label={translate('GroupName')}
              ref="txtGroupName"
              onChange={this.handleGroupNameChange}
              onKeyPress={(ev) => this.keyPressed(ev)}
              styles={groupNameTextFieldStyles}
              onGetErrorMessage={(value) => getTextFieldErrorMessage(value, translate('EnterValidGroupName'))}
              data-automation-id="group-name-input"
            />
            {!this.state.isEditGroup && !window.isHubDevice &&
              <React.Fragment>
                {idpType == AuthenticationIdentityType_Phone &&
                  <Label styles={contactLabelStyles}>{`${translate('Group')} ${translate('Admin')} ${contactString(translate)}`}</Label>
                }
                <IdentityInput
                  label={`${translate('Group')} ${translate('Admin')} ${contactString(translate)}`}
                  required={false}
                  contact={this.state.contact}
                  updateTextField={this.updateTextField.bind(this)}
                  errorMessage={this.getAdminContactErrorMessage}
                />
              </React.Fragment>
            }

            {window.isMultiOrgDeployment &&
              <React.Fragment>
                <Label styles={organizationLabelStyles}>{translate('Organization')}</Label>
                {this.state.isEditGroup ?
                  (
                    <TextField
                      disabled
                      defaultValue={this.state.activeGroup.OrganizationName}
                      data-automation-id="organization-name-input"
                      ariaLabel='Organization'
                    />
                  ) :
                  (SuperAdministrator === 'False' && GroupAdministrator === 'True' && OrganizationAdministrator === 'False') ?
                    (
                      <TextField
                        disabled
                        defaultValue={this.state.groupAdministratorOrganizationName}
                        data-automation-id="organization-name-input"
                        ariaLabel='Organization'
                      />
                    )
                    :
                    (
                    <Shimmer
                      customElementsGroup={getCustomShimmerElemets()}
                      isDataLoaded={!this.state.isLoadingOrganizations}
                      ariaLabel="Loading content"
                    >
                      <Dropdown
                        placeholder={translate('SelectOrganization')}
                        options={this.state.organizationsForAdmin}
                        styles={{ root: { width: "100%" } }}
                        selectedKey={this.state.activeGroup.OrganizationId}
                        onChange={this.onGroupOrganizationChange}
                        data-automation-id="organization-dropdown"
                        aria-label="Organization Combo-box control"
                      />
                    </Shimmer>
                  )
                }
              </React.Fragment>
            }
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton ariaLabel="Cancel" role="button" onClick={this._closeGroupDialog} text={translate('CancelSmall')} data-automation-id="group-cancel-btn" />
              <PrimaryButton disabled={this.state.isLoadingOrganizations || !(this.state.activeGroup.GroupName && this.state.activeGroup.GroupName.trim())} ariaLabel={!this.state.isEditGroup ? "Add new group" : "Update group"} role="button" className="ms-button-yellow" onClick={this.addNewGroup} text={!this.state.isEditGroup ? translate('Add') : translate('Update')} data-automation-id="group-save-btn" />
            </DialogFooter>
          </Dialog>
        }
        {!this.state.hideAddUserDialog &&
          <Dialog
            hidden={this.state.hideAddUserDialog}
            onDismiss={this.closeAddUserDialog}
            dialogContentProps={{ type: DialogType.normal, title: "Add Users", }}
            modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride ms-DialogAdduser' }} >
            <Link ariaLabel="Manually add users" onClick={this.manualAddUser} className="colBox" data-automation-id="manually-add-users-btn">
              <Icon ariaLabel="Manually add users" iconName="Group" className="ms-IconExample ms-fontSize-su" />
              <span>{translate('ManuallyAddUsers')}</span>
            </Link>
            {(SuperAdministrator === "True" || GroupAdministrator === "True" || OrganizationAdministrator === "True") &&
              <Link ariaLabel="Automatically add users" onClick={this.automaticAddUser} className="colBox" data-automation-id="automatically-add-users-btn">
                <Icon ariaLabel="Automatically add users" iconName="LightningBolt" className="ms-IconExample ms-fontSize-su" />
                <span>{translate('AutomaticallyAddUsers')}</span>
              </Link>
            }
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton ariaLabel="Skip" onClick={this.closeAddUserDialog} text="Skip" data-automation-id="skip-btn" />
            </DialogFooter>
          </Dialog>
        }
        {!this.state.hideManuallyAddUserDialog &&
          <Dialog
            hidden={this.state.hideManuallyAddUserDialog}
            onDismiss={this.closeManuallyAddUserDialog}
            dialogContentProps={{ type: DialogType.normal, title: "Manually add Users", }}
            modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride ms-DialogAdduser' }} >
            <Link ariaLabel="Add single user" onClick={this._openNewUserDialog} className="colBox" data-automation-id="add-single-user-btn">
              <Icon ariaLabel="Add single user" iconName="AddFriend" className="ms-IconExample ms-fontSize-su" />
              <span>Add Single User</span>
            </Link>
            <Link ariaLabel="Open bulk upload users" onClick={this.openBulkUploadPanel} className="colBox" data-automation-id="bulk-upload-users-btn">
              <Icon ariaLabel="Open bulk upload users" iconName="CloudUpload" className="ms-IconExample ms-fontSize-su" />
              <span>Bulk Upload Users</span>
            </Link>
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton ariaLabel="Back" onClick={this.closeManuallyAddUserDialogToBack} text={translate('Back')} data-automation-id="back-btn" />
              <DefaultButton ariaLabel="Skip" onClick={this.closeManuallyAddUserDialog} text={translate('Skip')} data-automation-id="skip-btn" />
            </DialogFooter>
          </Dialog>
        }
        {!this.state.hideAutomaticDialog &&
          <Dialog
            hidden={this.state.hideAutomaticDialog}
            onDismiss={this.closeAutomaticDialog}
            dialogContentProps={{ type: DialogType.normal, title: translate('AutomaticallyAddUsers') }}
            modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMain600' }} >
            {rules.map((rule, index) =>
              <AddRule
                key={index}
                ruleIdx={index + 1}
                rule={rule}
                rules={rules}
                removeRule={this.removeRule}
                options={this.state.dropdownOptions}
                updateOptions={this.updateOptions.bind(this)}
                UpdateTags={this.UpdateTags.bind(this)}
                selectedItem={this.state.SelectedItem}
              />
            )}
            <div className="ms-btnAddRule">
              <DefaultButton role="button" ariaLabel="Add Rule" text={`+ ${translate('AddRule')}`} onClick={this.addRule} data-automation-id="add-rule-btn" disabled={rules.length >= this.state.dropdownOptions.length} />
            </div>
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton role="button" ariaLabel="Cancel" onClick={this.closeAutomaticDialog} text={translate('CancelSmall')} data-automation-id="cancel-rules-btn" />
              <PrimaryButton role="button" ariaLabel="Done" className="ms-button-yellow" text={translate('CEDone')} onClick={this.submitProfile} data-automation-id="submit-rules-btn" />
            </DialogFooter>
          </Dialog>
        }
        {!this.state.hideUserDialog &&
          <AddSingleUser
            hideUserDialog={this.state.hideUserDialog}
            groupId={this.state.groupId.GroupId}
            AddUser={this.AddUser}
            _closeUserDialog={this._closeUserDialog}
            updateTextField={this.updateTextField}
            getAdminContactErrorMessage={this.getAdminContactErrorMessage}
            contact={this.state.contact}
            translate={translate}
            organizationsForAdmin={this.state.organizationsForAdmin}
            selectedOrganization={addSingleUserwithGroupCreationFlow?this.state.activeGroup.OrganizationId:this.state.groupId.OrganizationId}
            disableOrganization={true}
            currentGroup={this.currentGroup}
          >
          </AddSingleUser>
        }
        {this.state.showOrganizationChangeWarning && (
          <ConfirmDialog
            primaryActionText={"proceed"}
            headerTitle={'Organization Change'}
            title={this.OrganizationChangePopUpText}
            confirmDialogProp={false}
            saveDialog={this.postAddUserToGroupAjax}
            dismissDialog={this.onCancelOrganizationChange}
            isActionDisabled={true}
          />
        )}
        {!this.state.hideAdminDialog &&
          <Dialog
            hidden={this.state.hideAdminDialog}
            onDismiss={this._closeAdminDialog}
            dialogContentProps={{ type: DialogType.normal, title: translate('AddGroupAdmin') }}
            modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }} >
            <IdentityInput className="padding-top-med" label={`${translate('Admin')} ${contactString(translate)}`} contact={this.state.contact} errorMessage={this.getAdminContactErrorMessage} updateTextField={this.updateTextField.bind(this)} />
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton role="button" ariaLabel="Cancel" onClick={this._closeAdminDialog} text="Cancel" data-automation-id="add-admin-cancel-btn" />
              <PrimaryButton role="button" ariaLabel="Add group admin" className="ms-button-yellow" onClick={this.AddGroupAdmin} text={translate('AddSmall')} data-automation-id="add-admin-submit-btn" />
            </DialogFooter>
          </Dialog>
        }

        <ConfirmDialog confirmDialogProp={this.state.confirmGroupAdminDialog} title={translate('DeleteGroupAdminConfirmation')} dismissDialog={this.dismissGroupAdminDialog.bind(this)} saveDialog={this.confirmGroupAdminDialog.bind(this)} />
        <ConfirmDialog confirmDialogProp={this.state.confirmGroupUserDialog} title={translate('DeleteUserFromGroupConfirmation')} dismissDialog={this.dismissGroupUserDialog.bind(this)} saveDialog={this.confirmGroupUserDialog.bind(this)} />
        <ConfirmDialog confirmDialogProp={this.state.confirmGroupDialog} title={translate('DeleteGroupConfirmation')} dismissDialog={this.dismissGroupDialog.bind(this)} saveDialog={this.confirmGroupDialog.bind(this)} />
        {this.state.showUploadPanel && <BulkUploadUsers
          ref={(element) => { this.BulkUploadUsers = element; }}
          onUploadDrop={this.onUploadDrop}
          showUploadPanel={this.state.showUploadPanel}
          BulkUploadUserType={translate('GroupUser')}
          groupId={this.state.groupId.GroupId}
          state={this}
          files={this.state.files}
          contact={this.state.contact}
          SaveUserData={this.bulkUploadClick}
          closeUploadPanel={this.closeUploadPanel}
          sampleCsvFilePath={this.state.sampleCsvFilePath}
          _ClearUploadError={this._ClearUploadError}
          csvUploadSuccess={this.state.csvUploadSuccess}
          csvUploadLoading={this.state.csvUploadLoading}
          translate={translate}
          OrganizationList = {this.state.organizationsForAdmin}
          selectedOrganization={addBulkUserwithGroupCreationFlow?this.state.activeGroup.OrganizationId: this.state.groupId.OrganizationId}
          disableOrganization={true}
        />
        }
        <Panel
          className="custom-panel"
          closeButtonAriaLabel="Close Panel"
          isFooterAtBottom={true}
          isLightDismiss={true}
          onRenderHeader={this.panelHeader.bind(this, translate('ManageAdmin'), this.state.activeGroup.GroupName, "Badge")}
          onRenderFooterContent={this.panelForUserFooter.bind(this, this.manageAdminClosePanel.bind(this))}
          isOpen={showAdminPanel}
          onDismiss={this.manageAdminClosePanel.bind(this)}
          type={PanelType.medium}>
          <CalloutCommandBar firstTab={true} adminData={this.getAdminData} adminContactErrorMessage={this.getAdminContactErrorMessage} translate={translate} />
          <div className="admin-panel-content-body">
            <h4 className="ms-fontSize-l ms-fontWeight-regular text-ftcolor-regular">{translate('Administrators')}({AdminItems.length})</h4>
            {AdminItems.length > 0 ? <DetailsList
              setKey='set'
              items={AdminItems}
              columns={AdminColumns}
              layoutMode={DetailsListLayoutMode.justified}
              selectionMode={SelectionMode.none}
              ariaLabelForSelectionColumn="Toggle selection"
              ariaLabelForSelectAllCheckbox="Toggle selection for all items"
              checkButtonAriaLabel="Row checkbox"
              ariaLabelForGrid="Admin-list-Grid"
            /> : <div>{translate('NoAdminsInGroups')}</div>}
          </div>
        </Panel>
      </div>
    );
  }

  saveNewRules(groupId, data) {
    UpdateRulesInGroup(groupId, JSON.stringify(data), this.submitedProfile.bind(this), this, pageLimit);
  }

  submitProfile() {
    let { rules } = this.state;
    let flag = false;
    rules.map(rule => {
      if ((!rule.field || (rule.expr.operands.length == 0 || rule.expr.operands == null)) && !flag) {
        flag = true;
        Alert.error(this.props.translate('EmptyRuleError'));
        return;
      }
    });
    trackEvent({
      name: IEventNames.addRulesSmartGroupClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.groupID }
    });
    if (!flag) {
      const jsonData = { RulesObject: { query: [...this.state.rules], queryOp: 'and' }, Scenario: constants.RulesScenarios.create };
      UpdateRulesInGroup(this.state.groupID, JSON.stringify(jsonData), this.submitedProfile.bind(this), this, pageLimit);
    }
  }
  submitedProfile() {
    this.setState({
      rules: defaultQuery
    });
  }
  hasDependentValue = (obj) => {
    const { dropdownOptions, rules } = this.state;
    const dependentField = obj.fieldKey ? dropdownOptions.find(i => (i?.TopLevelMappingId && i.TopLevelMappingId === obj?.fieldKey))?.MappingId : null;
    return dependentField ? rules.some(i => i.fieldKey === dependentField) : false;
  }
  hasAssociationValue(option, rulesObj) {
    return (option?.TopLevelMappingId ? rulesObj.some(i => (i.fieldKey === option.TopLevelMappingId) && (i.expr.operands.length > 0)) : true);
  }
  updatedDropdownOptions(ruleObj) {
    let { dropdownOptions } = this.state;
    dropdownOptions.forEach(item => {
      if (ruleObj.some(rule => item.key === rule.fieldKey) || !this.hasAssociationValue(item, ruleObj)) {
        item.disabled = true;
      } else {
        item.disabled = false;
      }
    });
    return dropdownOptions;
  }
  UpdateTags(item, id) {
    let { rules } = this.state;
    const ruleObj = [];
    rules.map((rule, i) => (i === id - 1) ? ruleObj.push({ ...rule, expr: { ...rule.expr, operands: item.map(tag => tag.name) } }) : ruleObj.push({ ...rule }));
    this.setState({ rules: ruleObj });
  }
  updateOptions(option, id) {
    let { rules } = this.state;
    const ruleObj = [];
    rules.map((item, i) => (i === id - 1) ? ruleObj.push({ ...item, field: option.text, fieldKey: option.key, expr: { operator: 'or', operands: [] } }) : ruleObj.push({ ...item }));
    const dropdownOptions = this.updatedDropdownOptions(ruleObj);
    this.setState({
      rules: ruleObj,
      dropdownOptions
    });
  }
  addRule() {
    const { rules } = this.state;
    if (rules.some(i => (i.expr.operands.length === 0) || !i.fieldKey)) {
      toastHelper(this.props.translate('FillAllFields'));
      return false;
    }
    const dropdownOptions = this.updatedDropdownOptions(rules);
    rules.push({ field: '', fieldKey: 0, expr: { operator: 'or', operands: [] } });
    this.setState({ rules, dropdownOptions });
  }
  removeRule(idx, obj) {
    const { rules } = this.state;
    if (this.hasDependentValue(obj)) {
      toastHelper(this.props.translate('AssociateFieldErrorText'));
      return false;
    }
    rules.splice((idx - 1), 1);
    trackEvent({
      name: IEventNames.removeUserRuleClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { id: idx }
    });
    const dropdownOptions = this.updatedDropdownOptions(rules);
    this.setState({ dropdownOptions, rules });
  }
  keyPressed(ev) {
    if (ev.key === 'Enter') {
      this.setState({
        showUploadPanel: false
      });
      this.addNewGroup();
    }
  }

  panelForUserFooter(dismiss) {
    const { translate } = this.props;
    return (
      <div className="ms-textAlignRight btn-custom-bgcolor">
        <PrimaryButton ariaLabel="Done" className="ms-button-yellow" onClick={dismiss}>{translate('Done')}</PrimaryButton>
      </div>
    )
  }
  panelHeader(title, itemName) {
    return (
      <div className="panel-header ms-fontColor-white">
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight" ariaLabel={title}>{title}</h2>
        <span className="ms-fontSize-l ms-fontWeight-semibold" ariaLabel={itemName}>{itemName}</span>
      </div>
    )
  }

  _getGroupsSyncStatus(timeout) {
    this.groupSyncPoll = setTimeout(() => {
      getGroupsSyncStatus(
        (data) => {
          if (data !== 'Done') {
            this._getGroupsSyncStatus(10000)
          }
          else {
            // Make a call to update to groups lists
            getGroupsForAdminAjax(this);

            // Enable sync button
            this.setState({ syncingGroupsForAdmin: false })
          }
        },
        (error) => {
          Alert.error(this.props.translate('ErrorUpdating'))
          this.setState({ syncingGroupsForAdmin: false })
        }
      )
    }, timeout)
  }
  syncGroupsForAdmin(event) {
    event.preventDefault();
    this.setState({ syncingGroupsForAdmin: true })
    syncGroupsForAdminAjax(
      (data) => {
        if (data && !data.Error) {
          if (data !== 'Done') {
            this._getGroupsSyncStatus(0);
          } else {
            this.setState({ syncingGroupsForAdmin: false })
            getGroupsForAdminAjax(this);
          }
        } else {
          this.setState({ syncingGroupsForAdmin: false });
          Alert.error(this.props.translate('ErrorUpdating'));
        }
      },
      (error) => {
        Alert.error(this.props.translate('ErrorUpdating'));
        this.setState({ syncingGroupsForAdmin: false })
      }
    )
  }
  _showRulesDialog(item, organizationId) {
    this.setState({ hideAutomaticDialog: false, groupID: item });
    GetProfileFields(organizationId, this.props.translate, this.getProfileData.bind(this));
  }
  componentWillUnmount() {
    this.groupSyncPoll && clearTimeout(this.groupSyncPoll);
  }
}

export default withLocalize(Users);
