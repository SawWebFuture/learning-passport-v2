import React, { useEffect, useMemo, useState } from 'react';
import { withLocalize } from 'react-localize-redux';
import * as constants from './../utilities/constants.jsx';
import { fetchAllTemplates } from '../utilities/CertificateHelper';
import { BrowserRouter as Router, Route } from "react-router-dom";
import {
  GetLearningPathsForAdmin, UpsertLearningPath, CreateLearningPath, RemoveLearningPath,
  GetAdminsForLearningPath, AddLearningPathAdmin, DeleteLearningPathAdmin, AddLearningPathUser,
  ManageLearningPathUsers, SearchLearningPathUser, RemoveLearningPathUser, GetLearningPathGroups,
  fetchLanguageOptions, getLearningPathData, getLearningPathLanguages, getLanguagesToAdd, getAddedLanguages,
  getLpDataForSpecificLanguage, updateLanguageData, clearLanguage, addLanguageData
} from '../utilities/learningPathHelper.jsx'
import SideNavbar from './../common/sideNavbarComponent.jsx';
import { Dialog, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import ConfirmDialog from './../common/ConfirmDialog.jsx';
import { Checkbox } from 'office-ui-fabric-react/lib/Checkbox';
import { Dropdown, ResponsiveMode, IconButton,Text } from '@fluentui/react';
import Alert from 'react-s-alert';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import FileUpload from '../utilities/fileUploadComponent.jsx';
import { Label } from 'office-ui-fabric-react/lib/Label';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import { getAdminColumns, getUserColumns, getGroupColumns } from '../utilities/commonContentHelper.jsx';
import { Panel, PanelType } from 'office-ui-fabric-react/lib/Panel';
import CalloutCommandBar from './calloutCommandBar.jsx';
import { DetailsList, DetailsListLayoutMode, SelectionMode } from 'office-ui-fabric-react/lib/DetailsList';
import { validateIdpContact, _sortItems, adminContactErrorMessage, getUpdatedItemsAndColumnsAfterSort } from '../utilities/commonhelper.jsx';
import ContentUsersPanel from './contentUsersPanel.jsx';
import LearningPathEditor from './learningPathEditorComponent.jsx';
import ErrorBoundary from '../utilities/ErrorBoundary.jsx';
import { fetchOrganizationsForAdmin } from '../utilities/OrganizationAdminHelper';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';
import {fetchLanguagesEnabled} from '../utilities/categoryhelper.jsx'

const {
  maxthumbnailsize,
  supportedThumbnailsArray,
  supportedThumbnails,
  currentUserContact,
  idpType,
  isMultiOrgDeployment,
  isGlobalContentEnabled,
  languagesEnabled,
  LanguagesSupported
} = window;
const PageLImit = 1;

class LearningPaths extends React.Component {

  constructor(props) {
    super(props);

    this.state = {
      organizationsForAdmin: [],
      certificateTemplates: [
        constants.AppConfig.systemDefaultTemplate
      ],
      activeTab: "learningpath",
      learningPaths: [],
      currentLearningPath: {},
      displayAddlpPanel: false,
      isEditLanguages: false,
      learningPathId: 0,
      hideDialog: true,
      errorMessage: '',
      activeLearningPath: {},
      learningPathToEdit: {},
      menuSelectedLearningPath: {},
      isEditLearningPath: false,
      disableLearningPathBtn: true,
      hideConfirmDialog: true,
      hideConfirmUserDialog: true,
      showAdminPanel: false,
      showUserPanel: false,
      headerTitle: '',
      items: [],
      userItems: [],
      columns: [],
      userColumns: [],
      adminCount: 0,
      selectedItem: null,
      confirmAdminDialog: true,
      nextPageLink: null,
      currentPage: 0,
      loading: true,
      deleteUserContext: null,
      isSearchLoading: false,
      searchValue: '',
      learningPathGroups: [],
      groupColumns: [],
      orgSupportedLanguages : []
    };
    this.currentLearningCourse = null;
    this._OnTabClick = this._OnTabClick.bind(this);
    this._showCreateLearningPathDialog = this._showCreateLearningPathDialog.bind(this);
    this._closeLearningPathDialog = this._closeLearningPathDialog.bind(this);
    this._showEditLearningPathDialog = this._showEditLearningPathDialog.bind(this);
    this.onRenderTooltipContent = this.onRenderTooltipContent.bind(this);
    this.UpsertLearningPath = this.UpsertLearningPath.bind(this);
    this.changeDisabledButton = this.changeDisabledButton.bind(this);
    this._showDeleteLearningPathDialog = this._showDeleteLearningPathDialog.bind(this);
    this._dismissDeleteLearningPathDialog = this._dismissDeleteLearningPathDialog.bind(this);
    this.deleteLearningPath = this.deleteLearningPath.bind(this);
    this.manageAdminPanel = this.manageAdminPanel.bind(this);
    this.manageAdminClosePanel = this.manageAdminClosePanel.bind(this);
    this.getAdminContactErrorMessage = this.getAdminContactErrorMessage.bind(this);
    this.manageLearningPathAdminData = this.manageLearningPathAdminData.bind(this);
    this.DeleteAdmin = this.DeleteAdmin.bind(this);
    this.dismissAdminDialog = this.dismissAdminDialog.bind(this);
    this.manageUserPanel = this.manageUserPanel.bind(this);
    this.getFirstNameErrorMessage = this.getFirstNameErrorMessage.bind(this);
    this.getLastNameErrorMessage = this.getLastNameErrorMessage.bind(this);
    this.getUserData = this.getUserData.bind(this);
    this.dismissUserDialog = this.dismissUserDialog.bind(this);
    this._onUserColumnClick = this._onUserColumnClick.bind(this);
    this._onGroupColumnClick = this._onGroupColumnClick.bind(this);
    this.getOrgSupportedLanguages = this.getOrgSupportedLanguages.bind(this);
  }

  async componentDidMount() {
    GetLearningPathsForAdmin(this, 0);
    const organizationsForAdmin = await fetchOrganizationsForAdmin().then(res => res.map(d => ({ key: d.id, text: d.name })));

    // if there are no organizations available for current admin
    // let the orgs for admin be empty
    if (organizationsForAdmin.length > 0) {
      organizationsForAdmin.push((isMultiOrgDeployment && isGlobalContentEnabled) ? constants.AppConfig.commonOrganization : constants.AppConfig.defaultOrganization);
    }

    fetchAllTemplates(response => {
      const certificateTemplates = this.state.certificateTemplates;
      response.map(t => {
        certificateTemplates.push({ key: t.templateId, text: t.name });
      });
      this.setState({ certificateTemplates });
    });
    this.setState({ organizationsForAdmin });
  }

  onRenderTooltipContent(text) {
    return (
      <div className="custom-Tooltip">
        <Icon iconName="Info" className="Icon-Info" />
        <Text>{text}</Text>
      </div>
    );
  }

  _OnTabClick(item) {
    if (item && item.props && item.props.itemKey) {
      window.location.assign('/' + item.props.itemKey + '/home');
    }
  }

  getOrgSupportedLanguages = async (activeOrgId)=> {
    let orgId = '';
    if(activeOrgId){
      orgId = activeOrgId
    } else {
      const { organizationsForAdmin } = this.state;
      if (organizationsForAdmin?.length) {
        orgId = organizationsForAdmin[0].key;
      } else {
        orgId = window.defaultOrganizationId || 1
      }
    }
    const orgLanguages = await fetchLanguagesEnabled(orgId);
    if (orgLanguages) {
      this.setState({ orgSupportedLanguages: orgLanguages });
    }
  }

  _showCreateLearningPathDialog() {
    const { organizationsForAdmin } = this.state;
    this.getOrgSupportedLanguages();
    const initialOrganizationId = organizationsForAdmin.length > 0 ? organizationsForAdmin[0].key : (window.defaultOrganizationId || 1);
    this.setState({ hideDialog: false, activeLearningPath: { OrganizationId: initialOrganizationId }, errorMessage: '' });
  }

  _closeLearningPathDialog() {
    this.setState({ hideDialog: true, disableLearningPathBtn: true, isEditLearningPath: false, isImageUpdated: true });
  }

  _showEditLearningPathDialog(learningPath) {
    const {
      CertificateStatus, DefaultLanguageCode, HasEditAccess,
      Logo, Id, OrderRestrictionEnabled, OrganizationId, OrganizationName
    } = learningPath;
    const templateId = getLearningPathData(learningPath, DefaultLanguageCode, "CertificateTemplateIds", "CertificateTemplateId");
    const learningPathData = {
      CertificateStatus,
      language: DefaultLanguageCode,
      CertificateTemplateId: !!CertificateStatus ? templateId : null,
      Description: getLearningPathData(learningPath, DefaultLanguageCode, "Descriptions"),
      HasEditAccess,
      Id,
      Logo,
      Name: getLearningPathData(learningPath, DefaultLanguageCode, "Names"),
      OrderRestrictionEnabled,
      OrganizationId,
      OrganizationName,
    };
    this.getOrgSupportedLanguages(OrganizationId);
    this.setState({ isImageUpdated: true, currentLearningPath: { ...learningPath }, activeLearningPath: { ...learningPathData }, isEditLearningPath: true, hideDialog: false, errorMessage: '', learningPathToEdit: { ...learningPathData } });
  }
  
  _showDeleteLearningPathDialog(learningPathId) {
    this.setState({ selectedLearningpathId: learningPathId, hideConfirmDialog: false });
  }

  _dismissDeleteLearningPathDialog() {
    this.setState({ hideConfirmDialog: true });
  }

  deleteLearningPath() {
    trackEvent({
      name: IEventNames.deleteLearningPathClick,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.click,
      metadata: { learningpath_id: this.state.selectedLearningpathId }
    });
    this._dismissDeleteLearningPathDialog();
    RemoveLearningPath(this.state.selectedLearningpathId, this);
  }

  changeDisabledButton(category, valChange) {
    const { activeLearningPath, isEditLearningPath, learningPathToEdit, disableLearningPathBtn } = this.state;
    const isFieldsValid = this.checkIsValid(activeLearningPath, isEditLearningPath, learningPathToEdit);
    const valid = valChange ? !activeLearningPath.Logo : false;
    this.setState({
      disableLearningPathBtn: isEditLearningPath ? (valChange ? !activeLearningPath.Logo : valChange && !isFieldsValid) : disableLearningPathBtn,
      isImageUpdated: valid
    });
  }

  getErrorMessage = (value) => {
    return $.trim(value).length > 0 ? '' : this.props.translate("ErrorMissingLearningPathName");
  }

  UpsertLearningPath() {
    this.setState({ disableLearningPathBtn: true });
    this.state.isEditLearningPath ? UpsertLearningPath(this) : CreateLearningPath(this);
  }

  hadleLanguageSave = (lp = {}) => {
    const {
      CertificateStatus, HasEditAccess,
      Logo, Id, OrderRestrictionEnabled, OrganizationId, OrganizationName
    } = this.state.currentLearningPath;
    const obj = {
      ...lp,
      CertificateStatus,
      HasEditAccess,
      Id,
      Logo,
      OrderRestrictionEnabled,
      OrganizationId,
      OrganizationName,
    };
    const updatedLearningPath = addLanguageData(obj, this.state.currentLearningPath);
    this.hideAddLpPanel();
    this.setState({
      disableLearningPathBtn : false,
      currentLearningPath : updatedLearningPath 
    });
  };

  handleLanguageUpdate = (modifiedLearningPath) => {
    const updatedLearningPath = updateLanguageData(modifiedLearningPath, this.state.currentLearningPath);
    this.hideAddLpPanel();
    this.setState({
      disableLearningPathBtn : false,
      currentLearningPath : updatedLearningPath 
    })
  };

  confirmLanguageDelete = (lang, callback) => {
    const updatedLearningPath = clearLanguage(this.state.currentLearningPath, lang);
    this.hideAddLpPanel();
    this.setState({
      disableLearningPathBtn : false,
      currentLearningPath : updatedLearningPath 
    })
    callback && callback();
  }

  checkIsValid = (lp, isEditLearningPath, activeLP) => {
    let isValid;
    if (isEditLearningPath) {
      const validFields = (Object.keys(lp) || []).filter(key => lp[key] != activeLP[key]);
      isValid = !!validFields.length ? true : !this.state.isImageUpdated;
    } else {
      isValid = !!lp.Name;
    }
    return isValid;
  };

  handleChange(attributeName, event, value) {
    const { activeLearningPath, isEditLearningPath, learningPathToEdit } = this.state;
  
    if (attributeName === "CertificateTemplateId") {
      value = value.key;
    }
    if (attributeName === "OrganizationId") {
      this.getOrgSupportedLanguages(value.key);
      value = value.key;
    }
    let newEntry = {};
    if(attributeName === 'CertificateStatus') {
      newEntry[attributeName] = Number(value);
      newEntry.CertificateTemplateId = value ? 0 : null;
    } else {
      newEntry[attributeName] = value;
    }
    const lp = {
      ...activeLearningPath,
      ...newEntry
    };
    this.setState({
      disableLearningPathBtn: !this.checkIsValid(lp, isEditLearningPath, learningPathToEdit),
      activeLearningPath: { ...lp }
    });
  }

  manageAdminPanel(e, learningPath) {
    const { translate } = this.props;
    this.setState({ items: [], menuSelectedLearningPath: learningPath });
    const columns = getAdminColumns(this, translate('Contact'), translate('Dateadded'), translate('RemoveAdmin'));
    GetAdminsForLearningPath(this, learningPath.Id);
    this.setState({ headerTitle: learningPath.Name, showAdminPanel: true, columns });
  }

  manageAdminClosePanel() {
    this.setState({ showAdminPanel: false });
  }

  getAdminContactErrorMessage(value) {
    return adminContactErrorMessage(value, idpType, this.props.translate);
  }

  manageLearningPathAdminData(userContact, childContext) {
    trackEvent({
      name: IEventNames.manageLearningPathAdminClick,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.click,
      metadata: { learningpath_id: this.state.menuSelectedLearningPath.Id}
    });
    if ($.trim(userContact).length == 0) {
      $("." + childContext.refs.txtContact.props.className).focus();
      return false;
    }
    this.setState({ contact: userContact });
    if (validateIdpContact(userContact, true, this.props.translate)) {
      if (childContext != null) {
        childContext.setState({
          isOpenfisrtCallout: false,
          contact: ''
        });
      }
      AddLearningPathAdmin(this.state.menuSelectedLearningPath.Id, userContact, this, childContext);
    }
  }

  DeleteAdmin(item) {
    trackEvent({
      name: IEventNames.deleteAdministratorLearningPathClick,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.click,
      metadata: { learningpath_id: this.state.menuSelectedLearningPath.Id}
    });
    this.setState({ selectedItem: item, confirmAdminDialog: false });
  }

  getFirstNameErrorMessage(value) {
    return $.trim(value).length > 0
      ? ''
      : this.props.translate('EnterFirstName');
  }
  getLastNameErrorMessage(value) {
    return $.trim(value).length > 0
      ? ''
      : this.props.translate('EnterLastName');
  }

  DeleteUser(item, context) {
    this.setState({ selectedItem: item, hideConfirmUserDialog: false, deleteUserContext: context });
  }

  dismissUserDialog() {
    this.setState({ hideConfirmUserDialog: true });
  }

  confirmUserDialog() {
    var that = this;
    this.setState({ hideConfirmUserDialog: true });
    let currentUsers = this.state.userItems;
    let currentusersCount = this.state.usersCount;
    let selectedUserId = this.state.selectedItem.key;
    trackEvent({
      name: IEventNames.deleteLearningPathClick,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.click,
      metadata: { userId: selectedUserId }
    });
    RemoveLearningPathUser(this.state.menuSelectedLearningPath.Id, selectedUserId, this.state.deleteUserContext, this.props.translate, function (res) {
      that.setState({
        userItems: res.Users,
        usersCount: res.TotalUsers,
        nextPageLink: res.NextPageLink
      });
    });
  }

    manageUserPanel(e, selectedlearningPath, displayFlag = true) {
    const { translate } = this.props;
    const userColumns = getUserColumns(this, '', translate('Contact'), translate('Dateadded'), translate('RemoveUser'), translate('Name'));
    let that = this;
    this.setState({
      menuSelectedLearningPath: selectedlearningPath,
      headertitle: selectedlearningPath.Name,
      userColumns
    });

    ManageLearningPathUsers(function (res) {
      that.setState({
        userItems: res.Users,
        usersCount: res.TotalUsers,
        nextPageLink: res.NextPageLink
      });
    }, selectedlearningPath.Id, null, this.state.currentPage, PageLImit, translate);

    GetLearningPathGroups(selectedlearningPath.Id).then((res) => {
      this.setState({ learningPathGroups: res, groupColumns: getGroupColumns(translate, false, this._onGroupColumnClick) });
    });

    if (displayFlag) {
        this.setState({ showUserPanel: true });
    }
  }

  _onUserColumnClick(ev, column) {
    const { userColumns, userItems } = this.state;
    const [newItems, newColumns] = getUpdatedItemsAndColumnsAfterSort(userItems, userColumns, column);
    this.setState({
      userColumns: newColumns,
      userItems: newItems,
    });
  }

  _onGroupColumnClick(ev, column) {
    const { learningPathGroups, groupColumns } = this.state;
    const [newItems, newColumns] = getUpdatedItemsAndColumnsAfterSort(learningPathGroups, groupColumns, column);
    this.setState({
      learningPathGroups: newItems,
      groupColumns: newColumns,
    });
  }

  manageUserClosePanel() {
    this.setState({ showUserPanel: false, nextPageLink: null, currentPage: 0, searchValue: '' });
  }

  getUserData(userContact, childContext) {
    let that = this;
    let selectedLearningpathId = this.state.menuSelectedLearningPath.Id;
    if ($.trim(userContact).length == 0) {
      return false;
    }
    trackEvent({
      name: IEventNames.addUserLearningPathClick,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.click,
      metadata: { learningpath_id: selectedLearningpathId}
    });
    this.setState({ contact: userContact });
    if (validateIdpContact(userContact, true, this.props.translate)) {
      if (childContext != null) {
        childContext.setState({
          isOpenfisrtCallout: false,
          isOpensecondCallout: false,
          isOpenthirdCallout: false,
          contact: ''
        });
      }
      AddLearningPathUser(selectedLearningpathId, userContact, function (res) {
        that.setState({
          userItems: res.Users,
          usersCount: res.TotalUsers,
          nextPageLink: res.NextPageLink
        });
      }, childContext, this.props.translate);
    }
  }

  scrollAppendItems() {
    let that = this;
    let page = this.state.currentPage + 1;
    let currentUsers = this.state.userItems;
    let selectedLearningpathId = this.state.menuSelectedLearningPath.Id;
    ManageLearningPathUsers(function (res) {
      that.setState({
        userItems: currentUsers.concat(res.Users),
        usersCount: res.TotalUsers,
        nextPageLink: res.NextPageLink,
        currentPage: page,
      });
    }, selectedLearningpathId, null, page, PageLImit, this.props.translate);
  }

  _onSearch(val) {
    let that = this;
    trackEvent({
      name: IEventNames.userSearchChange,
      pageName: IEventPages.learningpath,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      this.setState({ isSearchLoading: true });
      SearchLearningPathUser(val, this.state.menuSelectedLearningPath.Id, this.props.translate, function (data) {
        that.setState({
          userItems: data.Users,
          isSearchLoading: false
        })
      }, () => { this.setState({ isSearchLoading: false }) });
    } else {
      Alert.error(this.props.translate('EnterThreeCharacters'));
    }
  }

  _onchangeSearch(val) {
    let that = this;
    this.setState({ searchValue: val });
    if (val == "" || val == undefined) {
      this.setState({ isSearchLoading: true });
      ManageLearningPathUsers(function (res) {
        that.setState({
          userItems: res.Users,
          usersCount: res.TotalUsers,
          nextPageLink: res.NextPageLink,
          isSearchLoading: false,
        });
      }, this.state.menuSelectedLearningPath.Id, null, 0, PageLImit, this.props.translate, () => { this.setState({ isSearchLoading: false }) });
    }
  }

  dismissAdminDialog() {
    this.setState({ confirmAdminDialog: true });
  }

  confirmAdminDeleteDialog() {
    DeleteLearningPathAdmin(this.state.menuSelectedLearningPath.Id, this.state.selectedItem.Id, this);
    this.dismissAdminDialog();
  }

  panelHeader(title, itemName, iconName) {
    return (
      <div className="panel-header ms-fontColor-white">
        <Icon iconName={iconName} className='ms-fontSize-su pull-left' />
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">{title}</h2>
        <span className="ms-fontSize-l ms-fontWeight-semibold">{itemName}</span>
      </div>
    )
  }
  panelFooter(dismiss) {
    return (
      <div className="ms-textAlignRight btn-custom-bgcolor">
        <PrimaryButton className="ms-button-yellow" onClick={dismiss}>{this.props.translate('Done')}</PrimaryButton>
      </div>
    )
  }

  getOrganizationName = () => {
    if (this.state.activeLearningPath.OrganizationId === constants.DefaultOrganizationKey) {
      return (isMultiOrgDeployment && isGlobalContentEnabled) ? constants.AppConfig.commonOrganization.text : constants.AppConfig.defaultOrganization.text;
    }
    return this.state.activeLearningPath.OrganizationName;
  }

  renderLearningPathById = (match) => {
    const learningIdPathparam = this.state.learningPaths.find(
      (g) => g.Id == match.params.learningpathId
    );
    if (learningIdPathparam) {
      this.currentLearningCourse = learningIdPathparam;
    }
    return this.currentLearningCourse ? (
      <LearningPathEditor
        selectedLanguage={this.props.selectedLanguage}
        editLearningPath={this._showEditLearningPathDialog}
        DeleteLearningPath={this._showDeleteLearningPathDialog}
        manageUser={this.manageUserPanel}
        users={this.state.userItems}
        manageAdmin={this.manageAdminPanel}
        parentContext={this}
        translate={this.props.translate}
        learningPath={this.currentLearningCourse}
      />
    ) : (
      ""
    );
  };

  updateLanguage = (lang) => {
    this.setState({
      activeLearningPath: {
        ...this.state.activeLearningPath,
        language: lang
      }
    });
  };

  handleAddLpInAnotherLanguage = () => {
    this.setState({ displayAddlpPanel: true, isEditLanguages: false })
  }

  handleEditLanguages = () => {
    this.setState({ displayAddlpPanel: true, isEditLanguages: true })
  }

  hideAddLpPanel = () => {
    this.setState({ displayAddlpPanel: false, isEditLanguages: false })
  }

  isAddAnotherLangDisabled = () => {
    return this.state.currentLearningPath.Names.length  === (this.state.orgSupportedLanguages)?.split?.(';')?.length
  };

  render() {
    const { translate } = this.props;
    const { loading, headerTitle, nextPageLink, usersCount, adminCount, items, columns, userItems, userColumns, showAdminPanel, showUserPanel, hideDialog, disableLearningPathBtn, learningPaths, currentLearningPath } = this.state;
    const languageOptionsToBeAdded = getAddedLanguages(currentLearningPath) || [];
    return (
      <div>
        {(SuperAdministrator == 'True' || LearningPathAdministrator == 'True') &&
          <Router>
            <div>
              <SideNavbar
                selectedLanguage={this.props.selectedLanguage}
                parentlist={this.state.learningPaths}
                componentstate={this.state}
                EditParentDetails={this._showEditLearningPathDialog}
                DeleteParentDetails={this._showDeleteLearningPathDialog}
                AddNewParent={this._showCreateLearningPathDialog}
                lbladdnewparent={translate('NewLearningPath')}
                lbladdnewIcon="FabricNewFolder"
                manageAdmin={this.manageAdminPanel}
                manageUser={this.manageUserPanel}
                isLearningPath={true}
                activeTab="learningpath"
                loading={loading}
                translate={translate}
              />
              {(loading || learningPaths.length > 0) &&
                <ErrorBoundary>
                  <Route exact path="/learningpath/home"
                    render={() => (learningPaths.length > 0 ?
                        <LearningPathEditor
                          selectedLanguage={this.props.selectedLanguage}
                          editLearningPath={this._showEditLearningPathDialog}
                        DeleteLearningPath={this._showDeleteLearningPathDialog}
                          manageUser={this.manageUserPanel}
                          users={this.state.userItems}
                          manageAdmin={this.manageAdminPanel}
                          parentContext={this}
                          translate={translate}
                        learningPath={learningPaths[0]} /> : '')} />
                </ErrorBoundary>}
              {learningPaths.length > 0 ?
                <ErrorBoundary>
                  <Route path="/learningpath/:learningpathId(\d+)"
                    render={({ match }) => this.renderLearningPathById(match)} />
                </ErrorBoundary>
                :
                <div className="no-lp-no-content-main">
                  <img src="/Content/images/noCourses.svg" alt={translate('NoCourses')} />
                  <div className="no-content-title">{translate('NoCourseTextAdmin')}</div>
                  <div className="no-content-subtitle">{translate('NoCourseNoLearningPathText')}</div>
                  </div>
              }
            </div>
          </Router>
        }
        {!hideDialog &&
          <Dialog
            maxWidth={450}
            minWidth={450}
            hidden={hideDialog}
            onDismiss={this._closeLearningPathDialog}
            className="learning-path-add-dialog"
            dialogContentProps={{
              title: (
                <CreateLearningPathHeader
                  currentLearningPath={this.state.currentLearningPath}
                  updateLanguage={this.updateLanguage}
                  isEditLearningPath={this.state.isEditLearningPath}
                  translate={this.props.translate}
                  orgSupportedLanguages={this.state.orgSupportedLanguages}
                />
              ),
            }}
            modalProps={{ isBlocking: true, containerClassName: 'ms-override-dialog' }}
          >
            <TextField
              required
              validateOnFocusOut
              ref="txtName"
              className="label-text-field"
              value={this.state.activeLearningPath.Name}
              onChange={this.handleChange.bind(this, 'Name')}
              label={translate('LearningPathName')}
              onGetErrorMessage={this.getErrorMessage}
              data-automation-id="lp-name"
            />
            <TextField
              className="label-text-field"
              multiline
              rows={4}
              resizable={false}
              ref="txtDescription"
              value={this.state.activeLearningPath.Description}
              label={translate('LearningPathDescription')}
              onChange={this.handleChange.bind(this, 'Description')}
              data-automation-id="lp-description"
            />
            <TooltipHost
              hostClassName="FullWidth-Tooltip"
              directionalHint={DirectionalHint.bottomLeftEdge = 10}
              closeDelay={100}
              calloutProps={{ gapSpace: 0 }}
              tooltipProps={{ onRenderContent: () => this.onRenderTooltipContent(translate('CourseImageSize')) }}
            >
              <FileUpload
                ref="imagefile"
                imageurlprop={this.state.activeLearningPath.Logo}
                labelprop={translate('LearningPathThumbnail')}
                ariaLabelText="LearningPath thumbnail. Recommended size: 320 x 180 px"
                maxSize={maxthumbnailsize * 1000}
                supportedfileslist={supportedThumbnailsArray}
                supportedfiles={supportedThumbnails}
                changeDisabledButton={this.changeDisabledButton.bind(this)}
                isCategory={false}
                isEdit={this.state.isEditLearningPath}
                data_automation_id="lp-thumbnail-upload"
                translate={translate}
              />
            </TooltipHost>
            <Label  htmlFor={translate('LearningPathSettings')} data-is-focusable={true} style={{ paddingBottom: 0 }}>{translate('LearningPathSettings')}</Label>
            <TooltipHost
              hostClassName="FullWidth-Tooltip"
                directionalHint={DirectionalHint.bottomLeftEdge = 10}
              closeDelay={100}
              calloutProps={{ gapSpace: 0 }}
                tooltipProps={{ onRenderContent: () => this.onRenderTooltipContent(translate('CertificateToolTip')) }}
            >
              <Checkbox
                styles={{ root: { margin: "10px 0 10px" } }}
                  label={translate('EnableCertificate')}
                  aria-describedby='certificateID'
                checked={this.state.activeLearningPath.CertificateStatus}
                ref="chkCertificate"
                  onChange={this.handleChange.bind(this, 'CertificateStatus')}
                data-automation-id="lp-certificate-checkbox"
                  ariaLabel='Learning Path Settings - Enable Certificate CheckBox'
              />
            </TooltipHost>
            {!!this.state.activeLearningPath.CertificateStatus &&
              <Dropdown
                disabled={this.state.certificateTemplates.length <= 1}
                options={this.state.certificateTemplates}
                styles={{ root: { width: "100%" } }}
                selectedKey={this.state.activeLearningPath.CertificateTemplateId}
                defaultSelectedKey={this.state.activeLearningPath.CertificateTemplateId}
                onChange={this.handleChange.bind(this, 'CertificateTemplateId')}
                data-automation-id="lp-certificate-dropdown"
                ariaLabel='Enable Certificate'
              />
            }
            <TooltipHost
              hostClassName="FullWidth-Tooltip"
              directionalHint={DirectionalHint.bottomLeftEdge = 10}
              closeDelay={100}
              calloutProps={{ gapSpace: 0 }}
              tooltipProps={{ onRenderContent: () => this.onRenderTooltipContent(translate('ForceOrderingToolTip', { 0: translate('Courses') })) }}
            >
              <Checkbox
                styles={{ root: { margin: "10px 0 10px" } }}
                label={translate('RestrictOrdering')}
                aria-describedby='seqLearnID'
                checked={this.state.activeLearningPath.OrderRestrictionEnabled == 1 ? true : false}
                ref="chkSeqLearn"
                onChange={this.handleChange.bind(this, 'OrderRestrictionEnabled')}
                data-automation-id="lp-order-restriction"
                ariaLabel='Learning Path Settings - Restrict Ordering CheckBox'
              />
            </TooltipHost>

            {isMultiOrgDeployment &&
              <React.Fragment>
                {this.state.isEditLearningPath ?
                  (
                  <TextField
                    disabled
                      label={translate('Organization')}
                    defaultValue={this.getOrganizationName()}
                    data-automation-id="lp-org-name"
                  />
                ) : (
                  <Dropdown
                    disabled={this.state.organizationsForAdmin.length === 0}
                      label={translate('Organization')}
                      placeholder={translate('SelectOrganization')}
                    options={this.state.organizationsForAdmin}
                    styles={{ root: { width: "100%" } }}
                    selectedKey={this.state.activeLearningPath.OrganizationId}
                      onChange={this.handleChange.bind(this, 'OrganizationId')}
                    data-automation-id="lp-org-dropdown"
                  />
                  )
                }
                {isGlobalContentEnabled && <div className="custom-Tooltip common-content-info">
                    <Icon iconName="Info" className="Icon-Info" />
                    <Text>{translate("CommonContentSelectInfo")}</Text>
                </div>}
                {this.state.isEditLearningPath && <div className='edit-learning-path-btn-container'>
                  <a onClick={this.handleAddLpInAnotherLanguage} disabled={this.isAddAnotherLangDisabled()}>
                      <IconButton
                        styles={{ root: { paddingLeft: 0 } }}
                      iconProps={{ iconName: 'Add' }}
                      ariaLabel={'Add'}
                      />
                      <Text>{translate("AddInAnotherLanguage")}</Text>
                    </a>
                  {!!languageOptionsToBeAdded.length && <a onClick={this.handleEditLanguages}>
                        <IconButton
                          styles={{ root: { paddingLeft: 0 } }}
                      iconProps={{ iconName: 'Edit' }}
                      ariaLabel={'Edit'}
                        />
                        <Text>{translate("EditLanguages")}</Text>
                  </a>}
                </div>}
              </React.Fragment>
            }
            <DialogFooter>
              <DefaultButton className='learning-path-cancel-btn' onClick={this._closeLearningPathDialog} text={translate('CancelSmall')} />
              <PrimaryButton
                disabled={disableLearningPathBtn}
                className="ms-button-yellow"
                onClick={this.UpsertLearningPath}
                text={!this.state.isEditLearningPath ? translate('Create') : translate('Update')}
                data-automation-id="lp-done-button"
              />
            </DialogFooter>
            <div className="ms-loading coursespinner hide">
              <Spinner size={SpinnerSize.large} ariaLive='assertive' />
            </div>
          </Dialog>
        }
        <ConfirmDialog
          confirmDialogProp={this.state.hideConfirmDialog}
          title={translate('DeleteLearningPathConfirmation')}
          dismissDialog={this._dismissDeleteLearningPathDialog}
          saveDialog={this.deleteLearningPath} />
        <ConfirmDialog
          confirmDialogProp={this.state.confirmAdminDialog}
          title={translate('AdminConformation')}
          dismissDialog={this.dismissAdminDialog.bind(this)}
          saveDialog={this.confirmAdminDeleteDialog.bind(this)} />
        <ConfirmDialog
          confirmDialogProp={this.state.hideConfirmUserDialog}
          title={translate('UserConformation')}
          dismissDialog={this.dismissUserDialog.bind(this)}
          saveDialog={this.confirmUserDialog.bind(this)} />

        <Panel
          className="custom-panel"
          isFooterAtBottom={true}
          isLightDismiss={true}
          closeButtonAriaLabel="Close panel"
          onRenderHeader={this.panelHeader.bind(this, translate('ManageAdmin'), headerTitle, "Badge")}
          onRenderFooterContent={this.panelFooter.bind(this, this.manageAdminClosePanel)}
          isOpen={showAdminPanel}
          onDismiss={this.manageAdminClosePanel}
          type={PanelType.medium}
        >
          <CalloutCommandBar firstTab={true} adminData={this.manageLearningPathAdminData} adminContactErrorMessage={this.getAdminContactErrorMessage} translate={translate} />
          <div className="admin-panel-content-body admin-panel">
            <h4 className="ms-fontSize-l ms-fontWeight-regular text-ftcolor-regular">{translate('Administrators')}({adminCount})</h4>
            {items.length > 0 ?
              <DetailsList
                styles={{
                  root: {
                    selectors: {
                      '.ms-DetailsRow-cell': {
                        color: '#000000',
                      }
                    }
                  }
                }}
                setKey='set'
                items={items}
                columns={columns}
                layoutMode={DetailsListLayoutMode.justified}
                selectionMode={SelectionMode.none}
                ariaLabelForSelectionColumn="Toggle selection"
                ariaLabelForSelectAllCheckbox="Toggle selection for all items"
                checkButtonAriaLabel="Row checkbox"
                ariaLabelForGrid="CourseUsers-Grid"
              /> :
              <div>{translate('NoAdminsavailable')}</div>
            }
          </div>
        </Panel>

        {this.state.displayAddlpPanel && (
          <LearningPathEditPanel
            confirmLanguageDelete={this.confirmLanguageDelete}
            options={languageOptionsToBeAdded}
            handleLanguageUpdate={this.handleLanguageUpdate}
            isEditLanguages={this.state.isEditLanguages}
            hadleLanguageSave={this.hadleLanguageSave}
            certificateTemplates={this.state.certificateTemplates}
            translate={translate}
            currentLearningPath={this.state.currentLearningPath}
            hideAddLpPanel={this.hideAddLpPanel}
            orgSupportedLanguages={this.state.orgSupportedLanguages}
          />
        )}

        {showUserPanel &&
          <ContentUsersPanel
            open={showUserPanel}
            onDismiss={this.manageUserClosePanel.bind(this)}
            onRenderHeader={this.panelHeader.bind(this, translate('ManageUser'), this.state.menuSelectedLearningPath.Name, "Group")}
            onRenderFooterContent={this.panelFooter.bind(this, this.manageUserClosePanel.bind(this))}
            userData={this.getUserData}
            isAutoEnrolled={false}
            showBulkUpload={false}
            FirstNameErrorMessage={this.getFirstNameErrorMessage}
            LastNameErrorMessage={this.getLastNameErrorMessage}
            adminContactErrorMessage={this.getAdminContactErrorMessage}
            items={userItems}
            columns={userColumns}
            name={translate('Users')}
            count={usersCount}
            noUserText={translate('NoUserEnrolledLearningPath')}
            scrollBottomCall={() => this.scrollAppendItems()}
            nextPageLink={nextPageLink}
            onSearch={this._onSearch.bind(this)}
            onchangeSearch={this._onchangeSearch.bind(this)}
            isSearchLoading={this.state.isSearchLoading}
            searchValue={this.state.searchValue}
            translate={translate}
            groupData={this.state.learningPathGroups}
            groupDataColumns={this.state.groupColumns}
            noGroupDataText={translate('LearningPathNotAssignedGroup')}
            currentCourse={this.currentLearningCourse}
          />
        }
      </div>
    );
  }
}

const CreateLearningPathHeader = ({
  translate,
  isEditLearningPath,
  updateLanguage,
  currentLearningPath,
  orgSupportedLanguages
}) => {
  const [language, setLanguage] = useState(null);
  const updateSelectedLaguage = (lang) => {
    setLanguage(lang);
    updateLanguage(lang);
  };
  const orgEnabledLang = orgSupportedLanguages?.split?.(';')?.[0];
  useEffect(() => {
    const lang = isEditLearningPath ? currentLearningPath.DefaultLanguageCode : orgEnabledLang;
    updateSelectedLaguage(lang);
  }, [orgSupportedLanguages]);

  const onLanguageSelect = (e, option) => {
    updateSelectedLaguage(option.key);
  };
  const onRenderTooltipLanguageContent = (text) => {
    return <Text>{text}</Text>;
  };
  return (
    <div className="create-learning-path-header">
      <div className="learning-path-header">
      <Text style={{fontWeight:"bold",flex:"1"}}>
          {isEditLearningPath
            ? translate("EditLearningPath")
            : translate("NewLearningPath")}
        </Text>
        {!isEditLearningPath && (
          <Dropdown
            aria-label="select language"
            selectedKey={language}
            onChange={onLanguageSelect}
            placeholder={translate("DefaultDropdownOption")}
            options={fetchLanguageOptions(language, orgSupportedLanguages)}
            responsiveMode={ResponsiveMode.large}
            styles={{
              root: {
                marginRight: 20,
                width: "106px",
              },
            }}
          />
        )}
      </div>
      {isEditLearningPath &&
      getLearningPathLanguages(currentLearningPath, "Names").length <= 4 ? (
        <Text className="edit-learning-path-infomation">
          {translate("CurrentlyLocalizedLanguage")}
          <Text className="default-lang-class">
            {` ${
              LanguagesSupported[currentLearningPath.DefaultLanguageCode]
            }  (default)`}
            <Text>
              {getLearningPathLanguages(currentLearningPath, "Names").length >=
              1
                ? ", "
                : ""}
            </Text>
          </Text>
          <Text>
            {getLearningPathLanguages(currentLearningPath, "Names")?.toString()}
          </Text>
        </Text>
      ) : (
        <>
          <Text className="edit-learning-path-infomation">
            {translate("CurrentlyLocalizedLanguage")}
            <Text className="default-lang-class">{` ${
              LanguagesSupported[orgEnabledLang]
            }  (default)`}</Text>
          </Text>
        </>
      )}
    </div>
  );
}

const LearningPathEditPanel = ({
  hideAddLpPanel,
  currentLearningPath,
  translate,
  certificateTemplates,
  hadleLanguageSave,
  isEditLanguages,
  handleLanguageUpdate,
  confirmLanguageDelete,
  options = [],
  orgSupportedLanguages
}) => {
  const [learningPath, setLearningPath] = useState({ CertificateTemplateId: certificateTemplates[0].key });
  const [modifiedLearningPath, setModifiedLearningPath] = useState({});
  const [hideConfirmModal, setHideConfirmModal] = useState(true);

  const getErrorMessage = (value) => {
    return $.trim(value).length > 0 ? '' : translate("ErrorMissingLearningPathName");
  };

  const [editingLanguage, setEditingLanguage] = useState(options[0]?.key);

  useEffect(() => {
    const isLocalStateAvailable = modifiedLearningPath && modifiedLearningPath[editingLanguage];
    const data = isLocalStateAvailable ? { ...modifiedLearningPath[editingLanguage] } : { ...currentLearningPath };
    const {
      CertificateStatus, DefaultLanguageCode, HasEditAccess,
      Logo, Id, OrderRestrictionEnabled, OrganizationId, OrganizationName
    } = data;

    const learningPathData = {
      CertificateStatus,
      language: DefaultLanguageCode,
      CertificateTemplateId: isLocalStateAvailable ? data.CertificateTemplateId : getLpDataForSpecificLanguage(data, editingLanguage, "CertificateTemplateIds", "CertificateTemplateId"),
      Description: isLocalStateAvailable ? data.Description : getLpDataForSpecificLanguage(data, editingLanguage, "Descriptions"),
      HasEditAccess,
      Id,
      Logo,
      Name: isLocalStateAvailable ? data.Name : getLpDataForSpecificLanguage(data, editingLanguage, "Names"),
      OrderRestrictionEnabled,
      OrganizationId,
      OrganizationName,
    };
    setModifiedLearningPath({
      ...modifiedLearningPath,
      [editingLanguage]: { ...learningPathData }
    })
  }, [editingLanguage]);

  const OnLearningPathUpdate = () => {
    isEditLanguages ? handleLanguageUpdate(modifiedLearningPath) : hadleLanguageSave(learningPath);
  };

  const handleEditLanguageSelect = (e, value) => {
    setEditingLanguage(value.key);
  }

  const onRenderTooltipContent = (text) => {
    return (
      <div className="custom-Tooltip">
        <Icon iconName="Info" className="Icon-Info" />
        <Text>{text}</Text>
      </div>
    );
  }

  const handleEditLangChange = (value, key) => {
    setModifiedLearningPath({
      ...modifiedLearningPath,
      [editingLanguage]: {
        ...modifiedLearningPath[editingLanguage],
        [key]: value,
      }
    })
  }

  const handleChange = (value, key) => {
    setLearningPath({
      ...learningPath,
      [key]: value,
    })
  }
  
  const handleSelectChange = (value, key) => {
    setLearningPath({
      ...learningPath,
      [key]: value.key,
    })
  }

  const panelFooter = () => {
    const isDisabled = !validateFooterButton();
    return (
      <div className="text-align-left btn-custom-bgcolor">
        <TooltipHost
          hostClassName="FullWidth-Tooltip"
          tooltipProps={{ onRenderContent: () => onRenderTooltipContent(translate('saveLangChangesOnUpdate')) }}
          directionalHint={DirectionalHint.topLeftEdge = 0}
          closeDelay={5000}
          calloutProps={{ 
            gapSpace: 0,
            hidden : isDisabled
          }}
        >
          <PrimaryButton disabled={isDisabled} className={`lp-button-blue ${isDisabled && 'disabled-lp-add-btn'}`} onClick={OnLearningPathUpdate}>{translate('Done')}</PrimaryButton>
        </TooltipHost>
      </div>
    )
  }

  const validateFooterButton = () => {
    if (isEditLanguages) {
      if (!modifiedLearningPath[editingLanguage]) {
        return false;
      }
      const isValid = modifiedLearningPath[editingLanguage].CertificateTemplateId != getLpDataForSpecificLanguage(currentLearningPath, editingLanguage, "CertificateTemplateIds", "CertificateTemplateId")
      || modifiedLearningPath[editingLanguage].Name != getLpDataForSpecificLanguage(currentLearningPath, editingLanguage, "Names")
      || modifiedLearningPath[editingLanguage].Description != getLpDataForSpecificLanguage(currentLearningPath, editingLanguage, "Descriptions");
      return isValid;      
    }
    return !!learningPath.language && !!learningPath.Name;
  }

  const handleDelete = () => {
    setHideConfirmModal(false);
  };

  const onDeleteConfirm = () => {
    confirmLanguageDelete(editingLanguage, () => setHideConfirmModal(true));
  };

  const handleDimiss = () => {
    setHideConfirmModal(true);
  };

  const renderHeader = (props, defaultRenderer) => {
    return (
      <div className='header-lp-update'>
        {defaultRenderer(props)}
        {isEditLanguages ?
          options.length > 4 ? <Dropdown
            label={translate("CurrentlyLocalizedLanguage")}
            selectedKey={editingLanguage}
            onChange={handleEditLanguageSelect}
            placeholder={translate("DefaultDropdownOption")}
            options={options}
            responsiveMode={ResponsiveMode.large}
            styles={{
              root: {
                padding: '10px 24px 0 24px',
                margin: '0 20x 20px 0',
                display: 'flex',
                '.ms-Dropdown-title': {
                  width: '125px'
                },
                '.ms-Dropdown-label': {
                  flex: 1
                }
              }
            }}
          /> :
          <div className='languages-edit-links-container'>
            {options.map(obj => {
              return <a role='button' tabIndex={0} key={obj.key} className={`languages-edit-link ${editingLanguage === obj.key && 'selected-languages-edit-link'}`} onClick={(e) => handleEditLanguageSelect(e, obj)}>{obj.text}</a>
            })}
          </div>
          :
          <>
            <Dropdown
              label={translate("SelectNewLanguage")}
              selectedKey={learningPath.language}
              onChange={(e, value) => handleSelectChange(value, 'language')}
              placeholder={translate("DefaultDropdownOption")}
              options={getLanguagesToAdd(currentLearningPath, "Names" ,orgSupportedLanguages) || []}
              responsiveMode={ResponsiveMode.large}
              styles={{
                root: {
                  padding: '10px 24px 0 24px',
                  margin: '0 20x 20px 0',
                  marginBottom: learningPath.language ? 20 : 0,
                }
              }}
            />
            {!learningPath.language &&
              <Label
                style={{
                  fontSize: 12,
                  fontWeight: 400,
                  color: 'rgb(164, 38, 44)',
                  marginBottom: 10,
                  paddingLeft: 24
                }}
                role='alert'
                aria-label='Please select language'
              >{translate('RequiredField')}</Label>}
          </>
        }
      </div>
    )
  }
  
  return (
    <Panel
      className="learning-path-edit-panel"
      isFooterAtBottom={true}
      isLightDismiss={true}
      closeButtonAriaLabel="Close panel"
      headerText={isEditLanguages ? translate("EditLanguages") : translate("AddInAnotherLanguage")}
      onRenderHeader={renderHeader}
      onRenderFooterContent={panelFooter}
      isOpen={true}
      onDismiss={hideAddLpPanel}
      type={PanelType.medium}
      headerTextId="learning-path-edit-custom-header"
    >
      {(isEditLanguages ? (!!modifiedLearningPath && !!modifiedLearningPath[editingLanguage]) : !!learningPath) && <>
      <TextField
        required
        validateOnFocusOut
        className="label-text-field update-lp-name"
        value={isEditLanguages ? modifiedLearningPath[editingLanguage].Name : learningPath.Name}
        onChange={(e, value) => isEditLanguages ? handleEditLangChange(value, 'Name') : handleChange(value, 'Name')}
        label={translate('LearningPathName')}
        onGetErrorMessage={getErrorMessage}
        data-automation-id="add-lp-name"
      />
      <TextField
        className="label-text-field"
        multiline
        rows={4}
        resizable={false}
        value={isEditLanguages ? modifiedLearningPath[editingLanguage].Description : learningPath.Description}
        label={translate('LearningPathDescription')}
        onChange={(e, value) => isEditLanguages ?  handleEditLangChange(value, 'Description') : handleChange(value, 'Description')}
        data-automation-id="add-lp-description"
      />
      <Label  htmlFor={translate('LearningPathSettings')} data-is-focusable={true} style={{ paddingBottom: 0 }}>{translate('LearningPathSettings')}</Label>
        <TooltipHost
          hostClassName="FullWidth-Tooltip"
          directionalHint={DirectionalHint.bottomLeftEdge = 10}
          closeDelay={100}
          calloutProps={{ gapSpace: 0 }}
          tooltipProps={{ onRenderContent: () => onRenderTooltipContent(translate('CertificateToolTip')) }}
        >
          <Checkbox
            disabled={true}
            styles={{ root: { margin: "10px 0 10px" } }}
            label={translate('EnableCertificate')}
            aria-describedby='certificateID'
            checked={currentLearningPath.CertificateStatus}
            data-automation-id="add-lp-certificate-checkbox"
            ariaLabel='Learning Path Settings - Enable Certificate CheckBox'
          />
        </TooltipHost>
      {!!currentLearningPath.CertificateStatus &&
        <Dropdown
          disabled={certificateTemplates.length <= 1}
          options={certificateTemplates}
          styles={{ root: { width: "100%" } }}
          selectedKey={isEditLanguages ? modifiedLearningPath[editingLanguage].CertificateTemplateId : learningPath.CertificateTemplateId}
          onChange={(e, value) => isEditLanguages ?  handleEditLangChange(value?.key, 'CertificateTemplateId'): handleSelectChange(value, 'CertificateTemplateId')}
          data-automation-id="add-lp-certificate-dropdown"
          ariaLabel='Enable Certificate'
        />
      }
      <TooltipHost
        hostClassName="FullWidth-Tooltip"
        directionalHint={DirectionalHint.bottomLeftEdge = 10}
        closeDelay={100}
        calloutProps={{ gapSpace: 0 }}
        tooltipProps={{ onRenderContent: () => onRenderTooltipContent(translate('ForceOrderingToolTip', { 0: translate('Courses') })) }}
      >
        <Checkbox
          disabled={true}
          styles={{ root: { margin: "10px 0 10px" } }}
          label={translate('RestrictOrdering')}
          checked={currentLearningPath.OrderRestrictionEnabled == 1 ? true : false}
          data-automation-id="add-lp-order-restriction"
          ariaLabel='Learning Path Settings - Restrict Ordering CheckBox'
        />
      </TooltipHost>
      {isEditLanguages && <a onClick={handleDelete}>{translate("DeleteThisLanguage")}</a>}
      </>}
      <ConfirmDialog
        confirmDialogProp={hideConfirmModal}
        title={translate('DeleteLearningPathConfirmation')}
        dismissDialog={handleDimiss}
        saveDialog={onDeleteConfirm}
      />
    </Panel>
  );
};

export default withLocalize(LearningPaths);
