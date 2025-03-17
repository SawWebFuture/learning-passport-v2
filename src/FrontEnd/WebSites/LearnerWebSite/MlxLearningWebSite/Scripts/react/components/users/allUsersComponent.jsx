import React from 'react';
import { CommandBar } from 'office-ui-fabric-react/lib/CommandBar';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { styles } from './../utilities/styles.jsx';
import {
  _sortItems,
  DownloadReportsFromURL,
  setSampleCSV,
  contactOnChange,
  adminContactErrorMessage,
  processContact,
  getProfileViewEditIconProps,
  canEditProfile,
  downloadSelectedUsersList,
} from "../utilities/commonhelper.jsx";
import { Selection, CheckboxVisibility, SelectionMode } from 'office-ui-fabric-react/lib/DetailsList';
import { TooltipHost } from 'office-ui-fabric-react/lib/Tooltip';
import {
  NormalPeoplePicker,
  ValidationState,
  Stack,
  Text,
  Dropdown,
  CommandBarButton
} from '@fluentui/react';
import { getAllUsersAjax, deleteUsersItems, modalLearnerReportCard, getSearchBox, bulkCSVImportUserAjax, addUserOfflineAjax, addUserAjax, getUserGroups, getUserLearningPaths, GetByContact } from './../utilities/allUsershelper.jsx';
import ConfirmDialog from './../common/ConfirmDialog.jsx';
import ModalComponent from './../common/ModalComponent.jsx';
import * as constants from './../utilities/constants.jsx';
import DetailsView from './detailsView.jsx';
import { SearchBox } from 'office-ui-fabric-react/lib/SearchBox';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import Alert from 'react-s-alert';
import BulkUploadUsers from './BulkUploadUsers.jsx';
import AddSingleUser from './AddSingleUser.jsx';
import ProfilePanel from './Profile/ProfilePanel/ProfilePanel.jsx';
import { ProfileConfig, TeamsMaxParticipationLimit, AppConfig } from "../utilities/constants.jsx";
import { Spinner, SpinnerSize } from '@fluentui/react/lib/Spinner';
import MeetingDispatch from '../meeting/teams/src/MeetingDispatch';
import '../meeting/teams/src/Meeting.css';
import AddUserOffline from './AddUserOffline';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from './../utilities/AppInsighthelper';
import { fetchOrganizationsForAdmin } from '../utilities/OrganizationAdminHelper';
import { errorCodeConstants } from '../utilities/ErrorCodeConstants.jsx';
import { toastHelper, toastType } from '../utilities/toastHelper.jsx';
import { apiConstants } from '../utilities/ApiPathConstants.jsx';

const divStyle = {
  background: styles.background,
}
let farItems = [];
let _items = [];
let selectedUsersItem = [];
const organizationNameIdMap = {};
const PageLImit = 1000;
let selectedOrgFilterId;
const {
  CourseMap,
  CoursesMap,
  isHubDevice,
  disableProfileEditForNonSuperAdmin,
  isMultiOrgDeployment,
  isGlobalContentEnabled,
  IsProfileFieldsMaskEnabled,
  currentUserContact
} = window;
const superAdministrator = window.SuperAdministrator.toLowerCase() === "true" ? true : false;
const groupAdministrator = window.GroupAdministrator.toLowerCase() === "true" ? true : false;
const organizationAdministrator = window.OrganizationAdministrator.toLowerCase() === 'true'?true:false
  
class AllUsers extends React.Component {
  constructor(props) {
    super(props);
    this.tableColumnSortOrderIndicator = React.createRef();
    this.state = {
      allUsersCount: 0,
      currentPage: 0,
      Items: _items,
      Columns: [],
      EnrolledItems: [],
      EnrolledColumns: [],
      ReportCardData: {},
      ModalId: null,
      selectionDetails: 0,
      confirmUsersDialog: true,
      refreshContent: false,
      _isModal: false,
      nextPageLink: null,
      hideUserDialog: true,
      hideUserOfflineDialog: true,
      csvUploadLoading: false,
      csvUploadError: undefined,
      csvUploadSuccess: undefined,
      showUploadPanel: false,
      files: [],
      sampleCsvFilePath: '',
      contact: '',
      modalHeaderHeight: 0,
      hideProfilePanel: true,
      selectionItems: [],
      showIconId: -1,
      allUsersListColumnWidth: 200,
      isLoading: false,
      isDownloadDisabled: false,
      hideMeetingDialog: true,
      itemsSelected: [],
      hideSelectedUsers: true,
      enableMeetings: (window.enableMeetings.toLowerCase() === "true") ? true : false,
      userGroups: null,
      userLearningPaths: null,
      searchValue: null,
      organizationsForAdmin: [],
      selectedOrganization: null,
      showOrganizationChangeWarning: false
    }
    this.processedContact = null;
    this.OrganizationChangePopUpText = null;
    this.selectedEditProfileUser = null;
    this.updatedOrganizationId = null;
    this._selection = new Selection({
      onSelectionChanged: () => {
        this.setState({
          selectionItems: this._selection.getSelection(),
          selectionDetails: this._selection.getSelectedCount(),
        });
      },
    });
    this.isBottom = this.isBottom.bind(this);
    this._onColumnClick = this._onColumnClick.bind(this);
    this._onEnrolledColumnClick = this._onEnrolledColumnClick.bind(this);
    this._openUserDialog = this._openUserDialog.bind(this);
    this._openUploadPanel = this._openUploadPanel.bind(this);
    this._ClearUploadError = this._ClearUploadError.bind(this);
    this._closeUserDialog = this._closeUserDialog.bind(this);
    this._closeUserOfflineDialog = this._closeUserOfflineDialog.bind(this);
    this.onUploadDrop = this.onUploadDrop.bind(this);
    this.closeUploadPanel = this.closeUploadPanel.bind(this);
    this.bulkUploadClick = this.bulkUploadClick.bind(this);
    this.AddUser = this.AddUser.bind(this);
    this.panelHeader = this.panelHeader.bind(this);
    this.updateTextField = this.updateTextField.bind(this);
    this.getAdminContactErrorMessage = this.getAdminContactErrorMessage.bind(this);
    this._showProfilePanel = this._showProfilePanel.bind(this);
    this._closeProfilePanel = this._closeProfilePanel.bind(this);
    this._updateItem = this._updateItem.bind(this);
    this.updateDataListDimensions = this.updateDataListDimensions.bind(this);
    this.enableDownload = this.enableDownload.bind(this);
    this.createMeeting = this.createMeeting.bind(this);
    this.addSelection = this.addSelection.bind(this);
    this.getTextFromItem = this.getTextFromItem.bind(this);
    this.pickerOnChange = this.pickerOnChange.bind(this);
    this.validateInput = this.validateInput.bind(this);
    this.cancelMeeting = this.cancelMeeting.bind(this);
    this.handleFilterChange = this.handleFilterChange.bind(this);
  }

  /** This will update Users details list column width
   * Based on Userlist container width (allocated 27% width for name, contact and availability columns), when the 
   * screen resolution is greater than 1366px otherwise default width 200px will apply for those columns
   */
  updateDataListDimensions() {
    const listContainerWidth = $('#all-users-list').width();
    const screenWidth = window.innerWidth;
    this.setState({ allUsersListColumnWidth: (screenWidth > 1366) ? ((listContainerWidth * 27) / 100) : 200 });
  }

   componentDidMount = async ()  => {
    // This is needed so that, no group admin who knows the url to view all users can visit the page by entering the url directly
    let sampleCsvPath = '';
    sampleCsvPath = setSampleCSV();
    this.setState({
      sampleCsvFilePath: sampleCsvPath
    });
    if (groupAdministrator && !superAdministrator && !organizationAdministrator ) {
      window.location.assign('-1');
    }
    else {
      const { translate } = this.props;
      await this.updateDataListDimensions();
      await this.getOrganizationsForAdmin();
      var that = this;
      getAllUsersAjax(this.state.currentPage, PageLImit, this.props.translate, selectedOrgFilterId, function (items, data) {
        that.setState({
          Items: items,
          nextPageLink: data.NextPageLink,
          allUsersCount: data.TotalUsers,
        })
      });

      document.addEventListener('scroll', this.trackScroll.bind(this));
      let contactInfoHeader = translate('ContactInfo');
      if (isHubDevice) {
        contactInfoHeader = translate('OfflineContactInfo');
      }

      const Columns = this._getColumns();

      const EnrolledColumns = [
        {
          key: 'CourseStateForTheLearner',
          name: translate('IsBlocked'),
          headerClassName: 'DetailsListExample-header--FileIcon',
          className: 'DetailsListExample-cell--FileIcon',
          iconClassName: 'DetailsListExample-Header-FileTypeIcon',
          iconName: 'Accept',
          isIconOnly: true,
          fieldName: translate('IsBlocked'),
          minWidth: 32,
          maxWidth: 32,
          onRender: (item) => {
            return (
              item.IsBlocked &&
              <TooltipHost content={translate('ToolTipForBlockedCourses_UserAnalytics')} calloutProps={{ gapSpace: 0, calloutWidth: 200 }}>
                <Icon
                  tabIndex="0"
                  role="presentation"
                  ariaDescription={item.ModuleName + "is locked."}
                  ariaLabel={item.ModuleName}
                  iconName={"LockSolid"}
                  className='ms-IconExample ms-fontSize-m'
                />
              </TooltipHost>
            );
          }
        },
        {
          key: 'ModuleName',
          name: translate('CourseNameStatic'),
          fieldName: 'ModuleName',
          minWidth: 150,
          maxWidth: 220,
          isResizable: true,
          isSorted: true,
          isSortedDescending: false,
          data: 'string',
          onColumnClick: this._onEnrolledColumnClick,
          ariaLabel: 'Operations for name',
        },
        {
          key: 'ModuleCompletionPercentage',
          name: translate('CourseProgress', { 0: translate(CourseMap) }),
          fieldName: 'ModuleCompletionPercentage',
          minWidth: 150,
          maxWidth: 220,
          isResizable: true,
          data: 'number',
          onColumnClick: this._onEnrolledColumnClick,
          ariaLabel: 'Operations for value'
        },
        {
          key: 'NumberOfQuizzesTaken',
          name: translate('QuizzesCompleted'),
          fieldName: 'NumberOfQuizzesTaken',
          minWidth: 150,
          maxWidth: 220,
          isResizable: true,
          data: 'number',
          onColumnClick: this._onEnrolledColumnClick,
          ariaLabel: 'Operations for value'
        },
        {
          key: 'AverageQuizScorePercentage',
          name: translate('AverageQuizScorePercentage'),
          fieldName: 'AverageQuizScorePercentage',
          minWidth: 150,
          maxWidth: 220,
          isResizable: true,
          data: 'number',
          onColumnClick: this._onEnrolledColumnClick,
          ariaLabel: 'Operations for value'
        },
        {
          key: 'EnrolledOn',
          name: translate('EnrolledOn'),
          fieldName: 'EnrolledOn',
          minWidth: 150,
          maxWidth: 220,
          isResizable: true,
          data: 'number',
          onColumnClick: this._onEnrolledColumnClick,
          ariaLabel: 'Operations for value'
        },
        {
          key: 'CompletedOn',
          name: translate('CompletedOn'),
          fieldName: 'CompletedOn',
          minWidth: 150,
          maxWidth: 220,
          isResizable: true,
          data: 'number',
          onColumnClick: this._onEnrolledColumnClick,
          ariaLabel: 'Operations for value'
        },
        {
          key: 'CoursePriority',
          name: translate('Priority'),
          fieldName: 'CoursePriority',
          minWidth: 150,
          maxWidth: 220,
          isResizable: true,
          data: 'string',
          onColumnClick: this._onEnrolledColumnClick,
          ariaLabel: 'Operations for Priority',
        }
      ];

      this.setState({ Columns, EnrolledColumns });
      window.addEventListener("resize", this.updateDataListDimensions);
    }
  }
  componentWillUnmount() {
    document.removeEventListener('scroll', this.trackScroll.bind(this));
    window.removeEventListener("resize", this.updateDataListDimensions);
  }
  onOrganizationChange = (event, option) => {
    this.setState({selectedOrganization: option})
  }
  onCancelOrganizationChange = () => {
    this.setState({ showOrganizationChangeWarning: false })
  }
  getOrganizationsForAdmin = async () => {
    const { translate } = this.props;
    let allOrganizationsForAdmin = await fetchOrganizationsForAdmin();
    allOrganizationsForAdmin = allOrganizationsForAdmin.map((org) => {
      organizationNameIdMap[`${org.id}`] = org.name;
      return { key: org.id, text: org.name };
    });
    if (superAdministrator) {
      allOrganizationsForAdmin.push(
        isMultiOrgDeployment && isGlobalContentEnabled
          ? constants.AppConfig.commonOrganization
          : constants.AppConfig.defaultOrganization
      );
      selectedOrgFilterId = AppConfig.defaultOrganizationFilter;
    } if(!isMultiOrgDeployment){
      selectedOrgFilterId = constants.AppConfig.defaultOrganization.key
    }
    else {
      selectedOrgFilterId = allOrganizationsForAdmin[0].key;
    }
    this.setState({ organizationsForAdmin: allOrganizationsForAdmin });
  };
  isBottom(el) {
    return el && el.getBoundingClientRect().bottom <= window.innerHeight;
  }

  trackScroll(event) {
    if (this.isBottom(this.scrollContainer)) {
      if (this.state.nextPageLink !== null) {
        this.getMoreUser();
      }
    }
  }

  _openUserDialog() {
    this.setState({ hideUserDialog: false });
  }

  _openUploadPanel() {
    trackEvent({
      name: IEventNames.bulkUploadUsersClick,
      pageName: IEventPages.allUsers,
      eventType: IEventTypes.click
    });
    this.setState({ showUploadPanel: true });
  }

  updateTextField(value) {
    this.setState({ contact: value });
    if (value) {
      contactOnChange(value, this);
    }
  }
  async AddUser() {
    let contact = processContact(this.state.contact, this.props.translate);
    const translate = this.props.translate;
    if (!contact) return;
    this.processedContact = contact
    trackEvent({
      name: IEventNames.addSingleUserClick,
      pageName: IEventPages.allUsers,
      eventType: IEventTypes.click
    });
   const res =  await GetByContact(contact)
    if( res && res.OrganizationId) {
      if(this.state.selectedOrganization && this.state.selectedOrganization.key !== res.OrganizationId){
        this.OrganizationChangePopUpText = translate('DifferentOrganizationUpdateWarn');
      }
      else{
        this.OrganizationChangePopUpText = translate('SameOrganizationUpdateWarn');
      }
      this.setState({showOrganizationChangeWarning: true})
    }
    else if(res && res.ErrorCode === errorCodeConstants.noSearchedUser)
    this.postUserUpdateData();
    else if(res && res?.error?.code===errorCodeConstants.resourseNotFound){
      this.postUserUpdateData();
    }
    else{
      toastHelper(translate('ErrorUpdating'),toastType.error);
    }
  }
  postUserUpdateData = async () => {
    var that = this;
    const organization = !isMultiOrgDeployment?constants.AppConfig.defaultOrganization: this.state?.selectedOrganization;
    await addUserAjax(this, this.processedContact, organization?.key, PageLImit, () => {
      this.setState({
        showOrganizationChangeWarning: false,
        hideUserDialog: true,

      })
    })
    getAllUsersAjax(this.state.currentPage, PageLImit, this.props.translate, selectedOrgFilterId, function (items, data) {
      that.setState({
        Items: items,
          nextPageLink: data.NextPageLink,
          allUsersCount: data.TotalUsers,
      })
    });
  }

  getMoreUser() {
    var page = this.state.currentPage + 1;
    var that = this;
    var currentUser = this.state.Items;
    getAllUsersAjax(page, PageLImit, this.props.translate, selectedOrgFilterId, function (items, data) {
      that.setState({
        Items: items,
        currentPage: page,
        nextPageLink: data.NextPageLink,
        allUsersCount: data.TotalUsers,
        showOrganizationChangeWarning: false
      })
    });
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
    this.setState(
      {
        Columns: newColumns,
        Items: newItems,
      },
      () => {
        this.tableColumnSortOrderIndicator.current.setAttribute(
          "aria-live",
          "polite"
        );
        this.tableColumnSortOrderIndicator.current.innerHTML = `${
          column.name
        } is sorted in ${
          currColumn.isSortedDescending ? "descending" : "ascending"
        }`;
      }
    );
  }
  _onEnrolledColumnClick(ev, column) {
    const { EnrolledItems, EnrolledColumns } = this.state;
    let newItems = EnrolledItems.slice();
    const newColumns = EnrolledColumns.slice();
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
      EnrolledColumns: newColumns,
      EnrolledItems: newItems,
    });
  }
  dismissUsersDialog() {
    this.setState({ confirmUsersDialog: true });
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
  confirmUsersDialog() {
    this.setState({
      confirmUsersDialog: true,
      searchValue: null,
    });
    var that = this;
    var _items = this.state.Items;
    deleteUsersItems(
      selectedUsersItem,
      this,
      PageLImit,
      function (_items, data) {
        that.setState({
          Items: _items,
          nextPageLink: data.NextPageLink,
          allUsersCount: data.TotalUsers,
        });
      },
      selectedOrgFilterId
    );
  }
  DeleteAllUsers(items) {
    trackEvent({
      name: IEventNames.deleteUsersClick,
      pageName: IEventPages.allUsers,
      eventType: IEventTypes.click
    });
    var selectedIds = [];
    for (var i = 0; i < items.length; i++) {
      selectedIds.push(items[i].Id);
    }
    selectedUsersItem = selectedIds;
    this.setState({ confirmUsersDialog: false });
  }
  enableDownload() {
    this.setState({ isDownloadDisabled: false });
  }
  DownloadList() {
    trackEvent({
      name: IEventNames.downloadAllUsersClick,
      pageName: IEventPages.allUsers,
      eventType: IEventTypes.click
    });
    this.setState({ isDownloadDisabled: true });
    if (this.state.selectionItems.length) {
      const listSelectedUsers = this.state.selectionItems.map(
        (selectedItem) => selectedItem.EmailAddress
      );
      downloadSelectedUsersList(
        listSelectedUsers,
        selectedOrgFilterId,
        this.enableDownload,
        this.enableDownload
      );
    } else {
      var url_generating_pdf = '/api/v2/Reports/Users';
      if (selectedOrgFilterId !== AppConfig.defaultOrganizationFilter) {
        url_generating_pdf =
          url_generating_pdf + `?orgId=${selectedOrgFilterId}`;
      }
      DownloadReportsFromURL(
        url_generating_pdf,
        this.enableDownload,
        this.enableDownload
      );
    }
  }
  showAddUserOffline() {
    this.setState({ hideUserOfflineDialog: false });
  }
  addUserOffline(data) {
    var that = this;
    var page = this.state.currentPage;
    addUserOfflineAjax(data, PageLImit, this.props.translate, function (items, data) {
      that.setState({
        Items: items,
        currentPage: page,
        nextPageLink: data.NextPageLink,
        allUsersCount: data.TotalUsers,
        hideUserOfflineDialog: true
      })
    });
  }
  _showModal(rowDataItem) {
    let promises = [];
    promises.push(modalLearnerReportCard(rowDataItem, this));
    promises.push(getUserGroups(rowDataItem.Id, this));
    promises.push(getUserLearningPaths(rowDataItem.Id, this));
    Promise.all(promises).then((res) => {
      if (res[0] === "success" && $(".ms-modalExample-header").length > 0) {
        this.setState({
          modalHeaderHeight: $(".ms-modalExample-header").outerHeight()
        });
      }
    });
  }
  _closeModal() {
    this.setState({ _isModal: false });
  }
  _onSearch(val) {
    const { translate } = this.props;
    var that = this;
    trackEvent({
      name: IEventNames.userSearchChange,
      pageName: IEventPages.allUsers,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    this.setState({ searchValue: val });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      this.setState({ isLoading: true });
      getSearchBox(val, translate, selectedOrgFilterId, function (data) {
        that.setState({
          Items: data,
          isLoading: false
        });
      });
    } else {
      Alert.error(translate('EnterThreeCharacters'));
    }
  }
  _onchangeSearch(val) {
    var that = this;
    this.setState({ searchValue: val });
    if (val == "" || val == undefined) {
      this.setState({ isLoading: true });
      getAllUsersAjax(this.state.currentPage, PageLImit, this.props.translate, selectedOrgFilterId, function (items, data) {
        that.setState({
          Items: items,
          nextPageLink: data.NextPageLink,
          allUsersCount: data.TotalUsers,
          isLoading: false
        })
      }, () => { that.setState({ isLoading: false }) });
    }
  }
   handleFilterChange (event, option) {
    selectedOrgFilterId = option.key;
    this.setState({ isLoading: true });
    getAllUsersAjax(0, PageLImit, this.props.translate, selectedOrgFilterId, (items, data) => {
      this.setState({
        Items: items,
        nextPageLink: data.NextPageLink,
        allUsersCount: data.TotalUsers,
        currentPage: 0,
        searchValue: null,
        isLoading: false
      })
    });
  }
  panelHeader(title, itemName) {
    return (
      <div className="panel-header ms-fontColor-white">
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">{title}</h2>
        <span className="ms-fontSize-l ms-fontWeight-semibold">{itemName}</span>
      </div>
    )
  }

  getAdminContactErrorMessage(value) {
    return adminContactErrorMessage(value, window.idpType, this.props.translate);
  }

  bulkUploadClick(selectedOrganizations=null) {
    this.BulkUploadUsers.setState({
      csvUploadLoading: true,
      csvUploadSuccess: undefined
    });
    bulkCSVImportUserAjax(this.state.files[0], selectedOrganizations, this, PageLImit, (data) => {
      this.setState({ files: [], contact: '', refreshContent: true });
      this.closeUploadPanelTimeout = setTimeout(() => {
        this.closeUploadPanel();
      }, 20000);
    });
  }

  onUploadDrop(files) {

    if (files.length != 0) {
      this.setState({ files });
    }
    else {
      Alert.error(this.props.translate('Upload'));
    }

  }

  _ClearUploadError() {
    this.setState({ csvUploadError: undefined });
  }

  _closeUserDialog() {
    this.setState({
      hideUserDialog: true,
      contact: '',
      selectedOrganization: null
    })
  }

  _closeUserOfflineDialog() {
    this.setState({
      hideUserOfflineDialog: true,
      contact: ''
    });
  }

  _showProfilePanel(userId) {
    if (canEditProfile) {
      trackEvent({
        name: IEventNames.editUserClick,
        pageName: IEventPages.allUsers,
        eventType: IEventTypes.click
      });
    }
    this.setState({
      showIconId: userId,
      hideProfilePanel: false,
    });
  }
  getSelectedEditProfileUser = () => {
    if (this.state.selectionItems.length && this.state.showIconId !== -1) {
      this.selectedEditProfileUser = this.state.selectionItems.filter(
        (item) => item.Id === this.state.showIconId
      );
      return this.selectedEditProfileUser;
    } else return [];
  };
  setEditedUserOrganizationId = (organizationId) => {
    this.updatedOrganizationId = organizationId;
  }

  _closeProfilePanel() {
    let editedItems;
    let updateItems ={};
    if(this.updatedOrganizationId){
      editedItems = this.state.Items.map((item) => {
        if (item.Id === this.selectedEditProfileUser[0].Id) {
          item.OrganizationId = this.updatedOrganizationId;
        }
        return item;
      });
      updateItems = {...updateItems,Items:editedItems};
    }
    this.setState({
      hideProfilePanel: true,
      showIconId: -1,
      ...updateItems,
    });
    this.updatedOrganizationId = null;
    this._selection.setAllSelected(false);
  }

  _updateItem(userId, userProfileDataObj) {
    const newItems = this.state.Items.map((item) => {
      if (item.Id == userId) {
        item.FirstName = userProfileDataObj[ProfileConfig.FirstNameKey];
        item.LastName = userProfileDataObj[ProfileConfig.LastNameKey];
        item.Name = item.FirstName + " " + item.LastName;
      }

      return item;
    });
    this.setState({ Items: newItems });
  }

  _getColumns() {
    const { translate } = this.props;
    let contactInfoHeader = translate('ContactInfo');
    if (isHubDevice) {
      contactInfoHeader = translate('OfflineContactInfo');
    }
    const Columns = [
      {
        key: "column1",
        name: "File Type Image",
        headerClassName: "DetailsListExample-header--FileIcon",
        className: "DetailsListExample-cell--FileIcon",
        iconClassName: "DetailsListExample-Header-FileTypeIcon",
        iconName: "Accept",
        isIconOnly: true,
        fieldName: "Name",
        minWidth: 32,
        maxWidth: 32,
        onRender: (item) => {
          return (
            <img
              alt={item.Name.trim() ? item.Name : translate('NotAvailable')}
              src={
                item.ProfilePicUrl == null || item.ProfilePicUrl == ""
                  ? constants.defaultImage
                  : item.ProfilePicUrl
              }
              className="img-circle-rounded ms-grid-img"
            />
          );
        },
      },
      {
        key: "Name",
        name: translate('Name'),
        fieldName: "Name",
        minWidth: 100,
        maxWidth: this.state.allUsersListColumnWidth,
        isResizable: true,
        isSorted: true,
        isSortedDescending: false,
        data: "string",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate('Name'),
        onRender: (item) => {
          return (
            <div
              data-selection-invoke={true}
              onClick={this._showModal.bind(this, item)}
              className="col-text-purple"
            >
              {!item.Name.trim() ? translate('NotAvailable') : item.Name}
            </div>
          );
        },
      },
      {
        key: "contact",
        name: contactInfoHeader,
        fieldName: "EmailAddress",
        minWidth: 100,
        maxWidth: this.state.allUsersListColumnWidth,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: contactInfoHeader,
      },
      {
        key: "IsComplete",
        name: translate('Status'),
        fieldName: "IsComplete",
        minWidth: 100,
        maxWidth: this.state.allUsersListColumnWidth,
        isResizable: true,
        data: "string",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate('Status'),
        onRender: (item) => {
            let iconProps = getProfileViewEditIconProps();
          return (
            <div>
              {item.IsComplete == true ? translate('Registered') : translate('Unregistered')}
              {!isMultiOrgDeployment && <span className="ms-textAlignCenter ms-hover-icon">
                {!(window.deploymentType === constants.MicrosoftTeams) &&
                  (
                    <IconButton
                      styles={{ icon: { color: "black" } }}
                      role="button"
                      iconProps={{ iconName: iconProps.icon }}
                      title={translate(`${iconProps.title}`)}
                      ariaLabel={iconProps.ariaLabel}
                      onClick={() => this._showProfilePanel(item.Id)}
                    />
                  )}
              </span>}
            </div>
          );
        },
      },
      isMultiOrgDeployment && {
        key: "Organization",
        name: translate('Organization'),
        fieldName: "OrganizationId",
        minWidth: 100,
        maxWidth: this.state.allUsersListColumnWidth,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate('Organization'),
        onRender: (item) => {
          let iconProps = getProfileViewEditIconProps();
          return(
            <div>
              {organizationNameIdMap[`${item.OrganizationId}`] ? organizationNameIdMap[`${item.OrganizationId}`] : item.OrganizationId ===1 ? (isGlobalContentEnabled&&isMultiOrgDeployment? constants.AppConfig.commonOrganization.text:constants.AppConfig.defaultOrganization.text) : translate('NotAvailable')}
              <span className="ms-textAlignCenter ms-hover-icon">
                {!(window.deploymentType === constants.MicrosoftTeams) &&
                  (
                    <IconButton
                      styles={{ icon: { color: "black" } }}
                      role="button"
                      iconProps={{ iconName: iconProps.icon }}
                      title={translate(`${iconProps.title}`)}
                      ariaLabel={iconProps.ariaLabel}
                      onClick={() => this._showProfilePanel(item.Id)}
                    />
                  )}
              </span>
              </div>
          )
        }
      },
    ];

    return Columns;
  }

    createMeeting() {
        if (this.state.itemsSelected.length !== 0) {
            this.setState({
                hideMeetingDialog: false,
            });
        }
        else {
            this.setState({
                hideSelectedUsers: false,
            });
        }
    }

    addSelection() {
        this.setState({
            itemsSelected: [...new Set([...this.state.itemsSelected, ...this.state.selectionItems])],
        });
    }

    cancelMeeting() {
        this.setState({
            itemsSelected: [],
            hideSelectedUsers: true
        });
    }

    getTextFromItem(persona) {
        return persona.text;
    }

    pickerOnChange(selectedValues) {
        var searchTerm = selectedValues.filter((item) => { return item.ValidationState ? true : false });
        var keys = selectedValues.map((value) => { return value.key });
        var newItems = [];

        if (keys) {
            newItems = this.state.itemsSelected.filter((item) => { return keys.indexOf(item.Id) >= 0 });
        }

        this.setState({ itemsSelected: newItems })
    }

    validateInput(input) {
        if (input.indexOf('@') !== -1) {
            return ValidationState.valid;
        } else if (input.length > 1) {
            return ValidationState.warning;
        } else {
            return ValidationState.invalid;
        }
    }

    fetchRemoveUserItem = () => {
      const disableDeleteIcon = currentUserContact === this._selection?.getSelection()[0].EmailAddress;
      if (superAdministrator) {
        return [{
          key: 'removeuser',
          name: this.props.translate('Removeusers'),
          iconProps: {
            iconName: 'UserRemove'
          },
          disabled: disableDeleteIcon,
          className: 'red',
          onClick: this.DeleteAllUsers.bind(this, this._selection.getSelection()),
          commandBarButtonAs: (props) => (
            <TooltipHost content={disableDeleteIcon ? this.props.translate('SelfAdminRemoveInfo') : ''} calloutProps={{ gapSpace: 0 }}>
              <CommandBarButton {...props} />
            </TooltipHost>
          ),
        }];
      }
      return [];
    }

    render() {
        const { translate, activeLanguage } = this.props;
        const { allUsersCount, Items, EnrolledItems, EnrolledColumns, ReportCardData, selectionDetails, _isModal, ModalId, showUploadPanel, modalHeaderHeight, isDownloadDisabled, isLoading, hideUserOfflineDialog } = this.state;
        const isMsTeams = (window.deploymentType === constants.MicrosoftTeams);

        var itemsSelected = this.state.itemsSelected.map((item) => {
            return { key: item.Id, text: item.Name, imageUrl: item.ProfilePicUrl };
          });

        let downloadIcon = [{
            key: 'downloadlist',
            name: translate('Downloadlist'),
            iconProps: {
                iconName: 'Download'
            },
            onClick: this.DownloadList.bind(this),
            disabled: isDownloadDisabled,
            'data-automation-id': 'users-download-list',
            id: 'users-download-list'
        }];

        let Columns = this._getColumns();

        let addUser = [];
        if (superAdministrator || !disableProfileEditForNonSuperAdmin) {
          addUser = [
            {
              
              key: '',
              name: translate('AddUser'),
              iconProps: {
                iconName: 'Group'
              },
              'data-automation-id': 'all-users-add-user-link',
              id : 'all-users-add-user-link',
              subMenuProps: {
                className: 'ms-sidebar-callout',
                items: [
                  {
                    key: 'bulkUpload',
                    name: translate('ImportUsers'),
                    iconProps: {
                      iconName: 'CloudUpload'
                    },
                    'data-automation-id': 'all-users-bulk-upload-user-link',
                    onClick: (e) => this._openUploadPanel()
                  },
                  {
                    key: 'singleUser',
                    name: translate('AddSingleUser'),
                    iconProps: {
                      iconName: 'Add'
                    },
                    'data-automation-id': 'all-users-add-single-user-link',
                    id : 'all-users-add-single-user-link',
                    onClick: isHubDevice? this.showAddUserOffline.bind(this) : (e) => this._openUserDialog()
                  }
                ]
              }
            }
          ];
        }

        let createMeetingButton = this.state.enableMeetings ? [
            {
                key: 'CreateMeeting',
                iconOnly: false,
                tooltipHostProps: {
                    content: translate('CreateMeetingPrompt'),
                    calloutProps: {
                        gapSpace: 0
                    }
                },
                name: translate('CreateMeetingPrompt'),
                iconProps: {
                    iconName: 'TeamsLogo'
                },
                onClick: () => this.createMeeting()
            },
        ] : [];

        let addtoMeetingListButton = (this.state.enableMeetings && !this.state.hideSelectedUsers) ? [
            {
                key: 'AddtoMeetingList',
                iconOnly: false,
                tooltipHostProps: {
                    content: translate('AddToMeetingList'),
                    calloutProps: {
                        gapSpace: 0
                    }
                },
                name: translate('AddToMeetingList'),
                iconProps: {
                    iconName: 'Add'
                },
                onClick: () => this.addSelection()
            },
        ] : [];
    
    if (selectionDetails > 0) {
        farItems = !isMsTeams ? [
        ...addtoMeetingListButton,
        ...this.fetchRemoveUserItem(),
        ...addUser,
        ...downloadIcon,
        ...((this.state.itemsSelected.length > 0 && this.state.itemsSelected.length < TeamsMaxParticipationLimit) ? [createMeetingButton[0]] : [])
        ]
        :
        [
        ...addtoMeetingListButton,
        ...downloadIcon,
        ...((this.state.itemsSelected.length > 0 && this.state.itemsSelected.length < TeamsMaxParticipationLimit) ? [createMeetingButton[0]] : [])
        ];
    } else {
      farItems = !isMsTeams ? [
          ...addUser,
          ...downloadIcon,
          ...((this.state.enableMeetings && this.state.itemsSelected.length < TeamsMaxParticipationLimit) ? [createMeetingButton[0]] : [])
          ] :
          [...downloadIcon,
            ...((this.state.enableMeetings && this.state.itemsSelected.length < TeamsMaxParticipationLimit) ? [createMeetingButton[0]] : [])
        ];
    }

    return (
      <div className="main-wrapper ms-bgColor-neutralLighter">
        {this.state.showOrganizationChangeWarning && (
          <ConfirmDialog
            primaryActionText={"proceed"}
            headerTitle={translate("OrganizationChangeText")}
            title={this.OrganizationChangePopUpText}
            confirmDialogProp={false}
            saveDialog={this.postUserUpdateData}
            dismissDialog={this.onCancelOrganizationChange}
          />
        )}
        <div className="main-top-head-sticky">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-clearfix flex-box">
              <div className="captionTitle">
                <h4 className="ms-fontSize-xl ms-fontWeight-regular text-trucate">
                  {`${translate('Allusers')} (${allUsersCount})`}
                </h4>
              </div>
            </div>
          </div>
          <div className="ms-container-right-end">
            <CommandBar isSearchBoxVisible={false} farItems={farItems} styles={{ root: { padding: '0px' } }} />
          </div>
          <div className="ms-container-left-end">
            <CommandBar isSearchBoxVisible={false} items={farItems} styles={{ root: { padding: '0px' } }} />
          </div>
        </div>
            <div className="main-body-content pad-ver-10" ref={r => this.scrollContainer = r}>
                <div className="searchBox pad-hor-10">
                    {this.state.enableMeetings && !this.state.hideSelectedUsers &&
                        <div>
                            <Stack horizontal>
                                <Stack.Item align="stretch" grow>
                                    <Text
                                        block
                                        align="left"
                                        variant="medium">
                                        {translate('AllUserPageSelectUser')}
                                    </Text>
                                </Stack.Item>
                                <Stack.Item>
                                    <IconButton
                                        role="button"
                                        iconProps={{ iconName: "Cancel" }}
                                        title={translate("CancelSmall")}
                                        ariaLabel="Cancel"
                                        onClick={this.cancelMeeting}
                                    >
                                    </IconButton>
                                </Stack.Item>
                            </Stack>
                            <NormalPeoplePicker
                                getTextFromItem={this.getTextFromItem}
                                key='normal'
                                onValidateInput={this.validateInput}
                                inputProps={{
                                    placeholder: this.state.itemsSelected.length !== 0 ? '' : translate('AllUserPageNoUser'),
                                    'aria-label': 'Meeting list',
                                }}
                                resolveDelay={300}
                                selectedItems={itemsSelected}
                                onChange={this.pickerOnChange}
                                className='ms-PeoplePicker picker'
                                selectionAriaLabel='Selected contacts'
                                removeButtonAriaLabel='Remove'
                            />
                        </div>
                    }
            </div>
            {/* Fake box for screen reader to read table sorting order via column header */}
          <div role="region" aria-live='polite' style={{position:'absolute',left:'-10000px'} } ref={this.tableColumnSortOrderIndicator}></div>
          <div className="searchBox pad-hor-10 flex-space-between">
            <div className='width-85'>
              {!IsProfileFieldsMaskEnabled && <SearchBox
                placeholder={translate('SearchBoxPlaceholder')}
                value={this.state.searchValue}
                onSearch={newValue => this._onSearch(newValue)}
                onChange={(ev, newValue) => this._onchangeSearch(newValue)}
                ariaLabel="all users search"
                data-automation-id="users-search-input"
                />}
            </div>
            {isMultiOrgDeployment && <div className="allUser-search-filter">
              <div className="align-filter">
                <label>{translate("Filter")}</label>
              </div>
              <Dropdown
                className="language-dropdown"
                data-automation-id = "all-users-org-dropdown"
                options={
                  superAdministrator
                    ? [
                        {
                          key: "All",
                          text: translate("AllOrganization"),
                        },
                        ...this.state.organizationsForAdmin,
                      ]
                    : this.state.organizationsForAdmin
                }
                onChange={this.handleFilterChange}
                ariaLabel="Change Filter"
                styles={{ root: { width: "100%" } }}
                selectedKey={selectedOrgFilterId}
                dropdownWidth="auto"
                onRenderOption = {(props , defaultRender)=> (
                  <span data-automation-id={`org-${props.key}`} 
                    className={defaultRender(props)?.props?.className}>{props.text}</span>
                )}
              />
            </div>}
          </div>
          <div id="all-users-list">
            {isLoading ? <Spinner label={translate('Loading')} size={SpinnerSize.large} /> :
              <DetailsView
                rowItems={Items}
                columns={Columns}
                selectionMode={SelectionMode.multiple}
                selection={this._selection}
                Key={translate('Allusers')}
                checkboxVisibility={isMsTeams ? CheckboxVisibility.hidden : CheckboxVisibility.always}
                emptyListTitle={translate('NoUsersInGroups', { 0: translate(CoursesMap) })}
              />
            }
          </div>
        </div>
        { !this.state.hideProfilePanel &&
          <ProfilePanel
            selectedItem={this.getSelectedEditProfileUser()}
            closeProfilePanel={this._closeProfilePanel}
            updateItem={this._updateItem}
            translate={translate}
            isEditable={canEditProfile}
            activeLanguage={activeLanguage}
            organizationsForAdmin = {this.state.organizationsForAdmin}
            setEditedUserOrganizationId = {this.setEditedUserOrganizationId}
          />
        }
        {  !this.state.hideMeetingDialog &&
            <MeetingDispatch
                parentContext={this.props.parentContext}
                users={this.state.itemsSelected}
            />
        }
        <ConfirmDialog confirmDialogProp={this.state.confirmUsersDialog} title={translate('DeleteUserConfirmation')} dismissDialog={this.dismissUsersDialog.bind(this)} saveDialog={this.confirmUsersDialog.bind(this)} />
        {_isModal && <ModalComponent
          enrolledItems={EnrolledItems}
          enrolledColumns={EnrolledColumns}
          reportCardData={ReportCardData}
          isModal={_isModal}
          id={ModalId}
          dismissModal={this._closeModal.bind(this)}
          modalHeaderHeight={modalHeaderHeight}
          translate={translate}
          groupAndLearningPathData={{
              userGroups: this.state.userGroups,
              userLearningPaths: this.state.userLearningPaths
          }}
        />}

        {!this.state.hideUserDialog &&
          <AddSingleUser
            hideUserDialog={this.state.hideUserDialog}
            groupId={''}
            AddUser={this.AddUser}
            _closeUserDialog={this._closeUserDialog}
            updateTextField={this.updateTextField}
            getAdminContactErrorMessage={this.getAdminContactErrorMessage}
            contact={this.state.contact}
            translate={translate}
            organizationsForAdmin = {this.state.organizationsForAdmin}
            onOrganizationChange = {this.onOrganizationChange}
            isActionDiabled = {!this.state.selectedOrganization}
          />
        }
        {(isHubDevice && !hideUserOfflineDialog) && (
          <AddUserOffline
            hideDialog={hideUserOfflineDialog}
            dismissDialog={this._closeUserOfflineDialog}
            submitUser={this.addUserOffline.bind(this)}
            translate={translate}
          />
        )}
        <BulkUploadUsers
          ref={(element) => { this.BulkUploadUsers = element; }}
          onUploadDrop={this.onUploadDrop}
          showUploadPanel={this.state.showUploadPanel}
          BulkUploadUserType={translate('AllUsersWithoutSpace')}
          groupId={''}
          state={this}
          files={this.state.files}
          contact={this.state.contact}
          SaveUserData={this.bulkUploadClick}
          closeUploadPanel={this.closeUploadPanel}
          sampleCsvFilePath={this.state.sampleCsvFilePath}
          _ClearUploadError={this.props._ClearUploadError}
          csvUploadSuccess={this.state.csvUploadSuccess}
          csvUploadLoading={this.state.csvUploadLoading}
          translate={translate}
          OrganizationList={this.state.organizationsForAdmin}
          disableOrganization={!isMultiOrgDeployment?true:false}
          showOrgChangeWarning={true}
        />
      </div>
    )
  }
}

export default AllUsers;
