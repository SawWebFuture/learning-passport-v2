import React from "react";
import { CommandBar } from "office-ui-fabric-react/lib/CommandBar";
import {
  Dialog,
  DialogType,
  DialogFooter,
} from "office-ui-fabric-react/lib/Dialog";
import AddRule from "./AddRule.jsx";
import { Spinner, SpinnerSize } from "@fluentui/react/lib/Spinner";
import {
  PrimaryButton,
  DefaultButton,
  IconButton,
  ActionButton,
} from "office-ui-fabric-react/lib/Button";
import { Icon } from "office-ui-fabric-react/lib/Icon";
import {
  Selection,
  CheckboxVisibility,
} from "office-ui-fabric-react/lib/DetailsList";
import { GroupedList } from "office-ui-fabric-react/lib/components/GroupedList/index";
import { Link } from "office-ui-fabric-react/lib/Link";
import {
  Pivot,
  PivotItem,
  PivotLinkSize,
} from "office-ui-fabric-react/lib/Pivot";
import { styles } from "./../utilities/styles.jsx";
import { Panel, PanelType } from "office-ui-fabric-react/lib/Panel";
import {
  getCourseFilteredAnalyticsForGroup,
  getSearchBox,
  PastNotifications,
  SendGroupNotification,
  downloadLearnerPerformaceDataInGroup,
  getLearnerPerformanceDataInGroup,
  deleteUserFromGroupAjax,
  getCategoryCourseListAjax,
  getCategoryRestrictedCourseListAjax,
  getCategoryCourseInGroupListAjax,
  getAdminsInGroupAjax,
  deleteAdminFromGroup,
  removeCoursesFromGroupAjax,
  updateCoursesinGroupAjax,
  updateRestrictedCoursesinGroupAjax,
  syncUsersForGroupAjax,
  getGroupsRulesAjax,
  getLearningPathCourseList,
  upsertLearningPathCourses,
  GetProfileFields,
} from "./../utilities/grouphelper.jsx";
import { Checkbox } from "office-ui-fabric-react/lib/Checkbox";
import { toastHelper, toastType } from "../utilities/toastHelper.jsx";
import ConfirmDialog from "./../common/ConfirmDialog.jsx";
import {
  _sortItems,
  getProfileViewEditIconProps,
  canEditProfile,
} from "../utilities/commonhelper.jsx";
import SendAnnouncement from "./../common/sendAnnouncement.jsx";
import { modalLearnerReportCard } from "./../utilities/allUsershelper.jsx";
import ModalComponent from "./../common/ModalComponent.jsx";
import DetailslistComponent from "./detailsComponent.jsx";
import {
  TooltipHost,
  DirectionalHint,
} from "office-ui-fabric-react/lib/Tooltip";
import * as constants from "./../utilities/constants.jsx";
import { SearchBox } from "office-ui-fabric-react/lib/SearchBox";
import Alert from "react-s-alert";
import { Dropdown } from "office-ui-fabric-react/lib/Dropdown";
import { cloneDeep } from "lodash";
import ProfilePanel from "./Profile/ProfilePanel/ProfilePanel.jsx";
import {
  ProfileConfig,
  TeamsMaxParticipationLimit,
} from "../utilities/constants.jsx";
import AddRuleDialog from "./addRuleDialog.jsx";
import MeetingDispatch from "../meeting/teams/src/MeetingDispatch";
import "../meeting/teams/src/Meeting.css";
import {
  NormalPeoplePicker,
  ValidationState,
  Stack,
  Text,
} from "@fluentui/react";
import {
  trackEvent,
  IEventNames,
  IEventPages,
  IEventTypes,
} from "../utilities/AppInsighthelper";

const {
  isRestrictedGroupCourseEnabled,
  CourseMap,
  CoursesMap,
  SuperAdministrator,
  IsProfileFieldsMaskEnabled,
  OrganizationAdministrator,
  GroupAdministrator
} = window;

const divStyle = {
  background: styles.background,
};
const isMsTeams = window.deploymentType === constants.MicrosoftTeams;
let _items = [];
let _selectedCourseItems = [];
let _courseItemsPriority = {};
let _deselectedCourseItems = [];
let _selectedRestrictedCourseItems = [];
let _deselectedRestrictedCourseItems = [];
let _adminItems = [];
let selectedItem = "";
let selectedAdminItem = "";
let _testTags = [];
let dialogMessage = "";
let selectedUsers = [];
let _learningPathDelta = {};
let _learningPathDataChanged = false;
const PageLImit = 1000;
let LearningPathDropdownStyle = {
  root: {
    selectors: {
      "@media screen and (max-width: 1097px)": {
        right: "115px",
        position: "relative",
      },
      "@media screen and (max-width: 975px)": {
        right: "220px",
      },
      "@media screen and (max-width: 768px)": {
        right: "310px",
      },
      "@media screen and (max-width: 640px)": {
        right: "420px",
        width: "100%",
      },
      "@media screen and (max-width: 480px)": {
        right: "490px",
      },
    },
    minWidth: "135px",
  },
};

let courseDropdownStyle = _.cloneDeep(LearningPathDropdownStyle);
courseDropdownStyle.root.margin = "5px 0px 15px 0px";

let CourseAssignTabStyles = {
  root: {
    borderBottom: "2px solid #E1E1E1",
    backgroundColor: "#FAFAFA",
    paddingLeft: "25px",
    position: "fixed",
    width: "100%",
    zIndex: "1000",
  },
  linkIsSelected: {
    selectors: {
      ":before": {
        backgroundColor: "#F7B63B",
      },
    },
  },
};
class UsersEditor extends React.Component {
  constructor(props) {
    super(props);

    let GroupAnalyticsColumns = this._getGroupAnalyticsColumns();

    let ColumnsCourseAnalytics = this._getColumnsCourseAnalytics();
    let EnrolledColumns = this._getEnrolledColumns();
    this.state = {
      currentPage: 0,
      disableSyncButton: false,
      selectedKey: "rectangleRed",
      Items: _items,
      groupId: this.props.groupId,
      GroupAnalyticsColumns,
      ColumnsCourseAnalytics,
      categoriesList: [],
      coursesList: [],
      panelcategoriesList: [],
      panelcoursesList: [],
      panelrestrictedcategoriesList: [],
      panelrestrictedcoursesList: [],
      AdminColumns: [],
      AdminItems: _adminItems,
      EnrolledColumns,
      EnrolledItems: [],
      sendersList: [],
      ReportCardData: {},
      refreshcontent: false,
      confirmGroupUserDialog: true,
      confirmGroupAdminDialog: true,
      showNotificationPanel: false,
      confirmCourseAssignDialog: true,
      confirmLearningPathAssignDialog: true,
      _isModal: false,
      ModalId: null,
      pastAnnouncements: {},
      confirmSendDialog: true,
      rulesPanel: false,
      rules: [],
      nextPageLink: null,
      selectionDetails: 0,
      confirmUserDialog: true,
      confirmUserDialogCommandBar: true,
      totalUsers: 0,
      announcementMessage: "",
      modalHeaderHeight: 0,
      courseList: [],
      averageGroupCompletionPercentage: 0,
      selectedCourseId: -1,
      searchValue: null,
      activeTab: "learningpaths",
      panelLearningPaths: [],
      selectedLearningPaths: [],
      deselectedLearningPaths: [],
      isCoursesCollapsed: false,
      isLearningPathsCollapsed: false,
      learningPathCourseIdMap: {},
      hideProfilePanel: true,
      selectionItems: [],
      showIconId: -1,
      showAddRule: false,
      updateRule: null,
      dropdownOptions: [],
      showRuleLoader: false,
      isLoading: false,
      isDownloadDisabled: false,
      confirmUpdateAssignContentDialog: true,
      hideMeetingDialog: true,
      itemsSelected: [],
      hideSelectedUsers: true,
      selectedGroup: true,
      enableMeetings:
        window.enableMeetings.toLowerCase() === "true" ? true : false,
    };

    this._selection = new Selection({
      onSelectionChanged: () => {
        this.setState({
          selectionItems: this._selection.getSelection(),
          selectionDetails: this._selection.getSelectedCount(),
        });
      },
    });
    this.props.editorstate(this, this.props.state);
    this._onColumnClick = this._onColumnClick.bind(this);
    this.DeleteUser = this.DeleteUser.bind(this);
    this._onRenderCell = this._onRenderCell.bind(this);
    this.openAddCoursePanel = this.openAddCoursePanel.bind(this);
    this.openAddRestrictedCoursePanel =
      this.openAddRestrictedCoursePanel.bind(this);
    this.closeAddCoursePanel = this.closeAddCoursePanel.bind(this);
    this.closeAddRestrictedCoursePanel =
      this.closeAddRestrictedCoursePanel.bind(this);
    this.Divchange = this.Divchange.bind(this);
    this.SaveContent = this.SaveContent.bind(this);
    this.cancelContentChange = this.cancelContentChange.bind(this);
    this.SaveRestrictedCourse = this.SaveRestrictedCourse.bind(this);
    this.syncUsersTeamsGroup = this.syncUsersTeamsGroup.bind(this);
    this.rulesPanel = this.rulesPanel.bind(this);
    this.isBottom = this.isBottom.bind(this);
    this.closeRulesPanel = this.closeRulesPanel.bind(this);
    this.getLearnerPerfData = this.getLearnerPerfData.bind(this);
    this._OnCourseAssignTabClick = this._OnCourseAssignTabClick.bind(this);
    this.calculateLearningPathDelta =
      this.calculateLearningPathDelta.bind(this);
    this._toggleCoursesCollapse = this._toggleCoursesCollapse.bind(this);
    this._toggleLearningPathCollapse =
      this._toggleLearningPathCollapse.bind(this);
    this.populateLearningPathCourses =
      this.populateLearningPathCourses.bind(this);
    this._showProfilePanel = this._showProfilePanel.bind(this);
    this._closeProfilePanel = this._closeProfilePanel.bind(this);
    this._updateItem = this._updateItem.bind(this);
    this.enableDownload = this.enableDownload.bind(this);
    this.showAddRuleDialog = this.showAddRuleDialog.bind(this);
    this.updateRules = this.updateRules.bind(this);
    this.saveUpdatedRules = this.saveUpdatedRules.bind(this);
    this.showUpdateAssignContentConfirmation =
      this.showUpdateAssignContentConfirmation.bind(this);
    this.createMeeting = this.createMeeting.bind(this);
    this.addSelection = this.addSelection.bind(this);
    this.getTextFromItem = this.getTextFromItem.bind(this);
    this.pickerOnChange = this.pickerOnChange.bind(this);
    this.addRule = this.addRule.bind(this);
    this.validateInput = this.validateInput.bind(this);
    this.cancelMeeting = this.cancelMeeting.bind(this);
    this.updatedDropdownOptions = this.updatedDropdownOptions.bind(this);
    this.hasAssociationValue = this.hasAssociationValue.bind(this);
    this.removeRule = this.removeRule.bind(this);
    this.hasDependentValue = this.hasDependentValue.bind(this);
    this.UpdateTags = this.UpdateTags.bind(this);
    this.updateOptions = this.updateOptions.bind(this);
  }
  _showModal(rowDataItem) {
    modalLearnerReportCard(rowDataItem, this).then((res) => {
      if (res === "success" && $(".ms-modalExample-header").length > 0) {
        this.setState({
          modalHeaderHeight: $(".ms-modalExample-header").outerHeight(),
        });
      }
    });
  }

  _closeModal() {
    this.setState({ _isModal: false });
  }

  dismissUsersDialog() {
    this.setState({ confirmUserDialog: true });
  }

  dismissUserDialogCommandBar() {
    this.setState({ confirmUserDialogCommandBar: true });
  }

  DeleteUser(item) {
    selectedItem = item;
    this.setState({
      confirmUserDialog: false,
    });
  }

  confirmUserDialog() {
    this.setState({ confirmUserDialog: true });
    var _items = this.state.Items;
    trackEvent({
      name: IEventNames.deleteUserClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.groupId.GroupId },
    });
    deleteUserFromGroupAjax(
      selectedItem.Id,
      this.state.groupId.GroupId,
      this,
      (newItems, newData) => {
        this.setState({
          Items: newItems,
          totalUsers: newData.TotalUsers,
          searchValue: null,
        });
      }
    );
  }

  confirmUserDialogCommandBar() {
    trackEvent({
      name: IEventNames.deleteUserCommandbarClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.groupId.GroupId },
    });
    this.setState({ confirmUserDialogCommandBar: true });
    deleteUserFromGroupAjax(
      selectedUsers,
      this.state.groupId.GroupId,
      this,
      (newItems, newData) => {
        this.setState({
          Items: newItems,
          totalUsers: newData.TotalUsers,
          searchValue: null,
        });
      }
    );
  }

  SendNotificationClick() {
    SendGroupNotification(
      this,
      this.state.sendersList,
      this.state.groupId.GroupId,
      this.state.announcementMessage
    );
  }

  ShowMoreNotificationsClick(pagingurl) {
    PastNotifications(this, this.state.groupId.GroupId, pagingurl);
  }
  Divchange() {
    alert("change");
  }

  componentDidMount() {
    this.getLearnerPerfData(this.state.currentPage);
    document.addEventListener("scroll", this.trackScroll.bind(this));
    getCategoryCourseInGroupListAjax(this.state.groupId.GroupId, this, () => {
      getCategoryCourseListAjax(this.props.groupId.GroupId, this);
      getLearningPathCourseList(this.props.groupId.GroupId, this);
    });
  }

  getLearnerPerfData(page) {
    getLearnerPerformanceDataInGroup(
      this.props.groupId.GroupId,
      page,
      PageLImit,
      this.props.translate,
      (items, data) => {
        this.setState({
          Items: items == null || items.length == 0 ? [] : items,
          itemsSelected:
            items == null ||
            items.length == 0 ||
            items.length >= TeamsMaxParticipationLimit
              ? []
              : items,
          selectedGroup:
            items == null ||
            items.length == 0 ||
            items.length >= TeamsMaxParticipationLimit
              ? false
              : true,
          nextPageLink: data.NextPageLink,
          currentPage: this.state.currentPage + 1,
          refreshContent: true,
          totalUsers: data.TotalUsers,
        });
      }
    );
  }

  componentDidUpdate(previousProps, previousState) {
    if (previousProps.groupId.GroupId !== this.props.groupId.GroupId) {
      this.setState({
        disableSyncButton: false,
        groupId: this.props.groupId,
        nextPageLink: null,
        currentPage: 0,
        hideMeetingDialog: true,
        hideSelectedUsers: true,
      });
      getLearnerPerformanceDataInGroup(
        this.props.groupId.GroupId,
        0,
        PageLImit,
        this.props.translate,
        (items, data) => {
          this.setState({
            Items: !items?.length ? [] : items,
            itemsSelected:
              !items?.length ||
              items.length >= TeamsMaxParticipationLimit
                ? []
                : items,
            selectedGroup:
              !items?.length ||
              items.length >= TeamsMaxParticipationLimit
                ? false
                : true,
            nextPageLink: data.NextPageLink,
            currentPage: this.state.currentPage + 1,
            refreshContent: true,
            totalUsers: data.TotalUsers,
          });
        }
      );
      getCategoryCourseInGroupListAjax(this.props.groupId.GroupId, this, () => {
        getCategoryCourseListAjax(this.props.groupId.GroupId, this);
        getLearningPathCourseList(this.props.groupId.GroupId, this);
      });
      if (
        SuperAdministrator === "True" &&
        isRestrictedGroupCourseEnabled === "True"
      ) {
        getCategoryRestrictedCourseListAjax(this.props.groupId.GroupId, this);
      }
      if (window.groupsSyncPoll) {
        clearTimeout(window.groupsSyncPoll);
      }
      _courseItemsPriority = {};
    } else if (this.state.refreshcontent == true) {
      var that = this;
      getLearnerPerformanceDataInGroup(
        this.props.groupId.GroupId,
        this.state.currentPage,
        PageLImit,
        this.props.translate,
        (items, data) => {
          that.setState({
            Items: !items?.length ? [] : items,
            nextPageLink: data.NextPageLink,
            currentPage: this.state.currentPage + 1,
            refreshContent: true,
            totalUsers: data.TotalUsers,
          });
        }
      );
      getCategoryCourseInGroupListAjax(this.props.groupId.GroupId, this, () =>
        getCategoryCourseListAjax(this.props.groupId.GroupId, this)
      );
      if (
        SuperAdministrator === "True" &&
        isRestrictedGroupCourseEnabled === "True"
      ) {
        getCategoryRestrictedCourseListAjax(this.props.groupId.GroupId, this);
      }
      this.setState({ refreshcontent: false });
    } else if (previousProps.activeLanguage !== this.props.activeLanguage) {
      this.setState({
        courseList: this.state.courseList.map((item) =>
          item.key === -1
            ? { ...item, text: this.props.translate("AllCourses") }
            : item
        ),
      });
    }
  }

  static getDerivedStateFromProps(props, state) {
    if (props.groupId.GroupId != state.groupId.GroupId) {
      state.searchValue = null;
      state.selectedCourseId = -1;
    }
    return state;
  }

  enableDownload() {
    this.setState({ isDownloadDisabled: false });
  }

  downloadUsers() {
    this.setState({ isDownloadDisabled: true });
    downloadLearnerPerformaceDataInGroup(
      this.state.groupId.GroupId,
      this.state.selectedCourseId,
      this.enableDownload,
      this.enableDownload
    );
  }

  _onColumnClick(ev, column) {
    const { Items, GroupAnalyticsColumns } = this.state;
    let newItems = Items.slice();
    const newColumns = GroupAnalyticsColumns.slice();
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
    newItems = _sortItems(
      newItems,
      currColumn.fieldName,
      currColumn.isSortedDescending
    );
    this.setState({
      GroupAnalyticsColumns: newColumns,
      Items: newItems,
    });
  }

  dismissGroupUserDialog() {
    this.setState({ confirmGroupUserDialog: true });
  }

  dismissCourseAssignDialog() {
    this.setState({ confirmCourseAssignDialog: true });
  }

  dismissLearningPathAssignDialog() {
    this.setState({ confirmLearningPathAssignDialog: true });
  }

  confirmGroupUserDialog() {
    this.setState({ confirmGroupUserDialog: true });
    deleteUserFromGroupAjax(
      selectedItem.Id,
      this.state.groupId.GroupId,
      this,
      () => {}
    );
  }

  confirmCourseAssignDialog() {
    upsertLearningPathCourses(
      this,
      this.state.groupId.GroupId,
      _learningPathDelta,
      false
    );
    this.setState({ confirmCourseAssignDialog: true, activeTab: "courses" });
  }

  confirmLearningPathAssignDialog() {
    updateCoursesinGroupAjax(
      this.state.groupId.GroupId,
      this,
      _selectedCourseItems,
      _courseItemsPriority,
      _deselectedCourseItems,
      false
    );
    this.setState({
      confirmLearningPathAssignDialog: true,
      activeTab: "learningpaths",
    });
  }
  Deleteuser(item) {
    selectedItem = item;
    this.setState({ confirmGroupUserDialog: false });
  }
  DeleteUsersCommandBar(items) {
    selectedUsers = items.map((item) => item.Id);
    this.setState({ confirmUserDialogCommandBar: false });
  }
  dismissGroupAdminDialog() {
    this.setState({ confirmGroupAdminDialog: true });
  }
  confirmGroupAdminDialog() {
    this.setState({ confirmGroupAdminDialog: true });
    deleteAdminFromGroup(
      selectedAdminItem.Id,
      this.state.groupId.GroupId,
      this
    );
  }
  DeleteAdminFromGroup(item) {
    selectedAdminItem = item;
    this.setState({ confirmGroupAdminDialog: false });
  }
  openAddCoursePanel() {
    _selectedCourseItems = [];
    _deselectedCourseItems = [];
    _courseItemsPriority = {};
    this.setState({
      showAddCoursePanel: true,
      selectedLearningPaths: [],
      deselectedLearningPaths: [],
    });
    _learningPathDelta = {};
    _learningPathDataChanged = false;
    getCategoryCourseListAjax(this.props.groupId.GroupId, this);
    getLearningPathCourseList(this.props.groupId.GroupId, this);
  }
  openAddRestrictedCoursePanel() {
    const { GroupId } = this.props.groupId;
    _selectedRestrictedCourseItems = [];
    _deselectedRestrictedCourseItems = [];
    this.setState({ showRestricteCoursePanel: true });
    getCategoryRestrictedCourseListAjax(GroupId, this);
  }
  closeAddCoursePanel() {
    this.setState({
      showAddCoursePanel: false,
      confirmUpdateAssignContentDialog: true,
    });
  }
  closeAddRestrictedCoursePanel() {
    this.setState({ showRestricteCoursePanel: false });
  }
  syncUsersTeamsGroup() {
    const { GroupId } = this.props.groupId;
    this.setState({ disableSyncButton: true });
    syncUsersForGroupAjax(GroupId, this);
  }

  manageNoticationPanel() {
    trackEvent({
      name: IEventNames.sendNotificationsUserClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { group_id: this.state.groupId.GroupId },
    });
    PastNotifications(this, this.state.groupId.GroupId, "");
    this.setState({ showNotificationPanel: true });
    if (this._selection.getSelectedCount() > 0) {
      _testTags = this._selection
        .getSelection()
        .map((item) => ({
          key: item.Id,
          name: item.Name,
          groupannouncement: false,
        }));
    } else {
      _testTags = [this.props.groupId.GroupName].map((item) => ({
        key: item,
        name: item,
        groupannouncement: true,
      }));
    }
  }

  manageNotificationClose() {
    this.setState({ showNotificationPanel: false, pastAnnouncements: {} });
  }
  dismissAnnounceDialog() {
    this.setState({ confirmSendDialog: true });
  }
  confirmAnnouceDialog(items) {
    const { translate } = this.props;
    var message = $("#txtnotification").val();
    if (items.length == 0 || $("#txtnotification").val() == "") {
      $("#lblerrortext").text(translate("SendAnnouncementValidationMessage"));
      return;
    } else {
      this.setState({ confirmSendDialog: false, sendersList: items });
      dialogMessage =
        items.length > 0 && items[0].groupannouncement == true
          ? `${translate("ConfirmDialogMsg")} ${items[0].name} ${translate(
              "NotificationGroup"
            )}.`
          : `${translate("ConfirmDialogMsg")}${items.length} ${
              items.length > 1 ? translate("Users") : translate("User")
            }.`;
      $("#lblerrortext").text("");
      this.setState({ announcementMessage: message });
    }
  }
  rulesPanel() {
    this.setState({ rulesPanel: true, showRuleLoader: true });
    getGroupsRulesAjax(
      this.state.groupId.GroupId,
      this.props.translate,
      (data) => {
        this.setState(
          {
            rules: data.Query,
            showRuleLoader: false,
          },
          () => this.showAddRuleDialog(true)
        );
      },
      (error) => {
        Alert.error(this.props.translate("GroupRuleFetchError"));
      }
    );
  }
  closeRulesPanel() {
    this.setState({ rulesPanel: false });
  }
  componentWillUnmount() {
    document.removeEventListener("scroll", this.trackScroll.bind(this));
  }
  isBottom(el) {
    return el.getBoundingClientRect().bottom <= window.innerHeight;
  }

  trackScroll(event) {
    if (this.scrollContainer) {
      if (this.isBottom(this.scrollContainer)) {
        if (
          this.state.nextPageLink !== null &&
          this.state.nextPageLink !== undefined
        ) {
          this.getMoreUser();
        }
      }
    }
  }
  getMoreUser() {
    var pagevalue = 0;
    if (this.state.Items.length != 0) {
      pagevalue = this.state.Items.length;
    }
    var page = this.state.currentPage + 1;
    var currentUser = this.state.Items;
    var that = this;
    if (this.state.selectedCourseId == -1) {
      getLearnerPerformanceDataInGroup(
        this.state.groupId.GroupId,
        this.state.currentPage,
        PageLImit,
        this.props.translate,
        function (items, data) {
          that.setState({
            Items:
              items !== null && items.UserList !== null
                ? currentUser.concat(items)
                : items,
            currentPage: page,
            nextPageLink: data.NextPageLink,
            refreshContent: true,
            totalUsers: data.TotalUsers,
          });
        }
      );
    } else {
      getCourseFilteredAnalyticsForGroup(
        this.state.selectedCourseId,
        this.state.groupId.GroupId,
        this.state.currentPage,
        PageLImit,
        this.props.translate,
        function (items, data) {
          that.setState({
            Items:
              items !== null && items.UserList !== null
                ? currentUser.concat(items)
                : items,
            currentPage: page,
            averageGroupCompletionPercentage:
              data.AverageGroupCompletionPercentage,
            nextPageLink: data.NextPageLink,
            refreshContent: true,
            totalUsers: data.TotalUsers,
          });
        }
      );
    }
  }
  getMenuItems = () => {
    const {
      groupId,
      showRulesDialog,
      openUploadPanel,
      openNewUserDialog,
      translate,
    } = this.props;
    const { isDownloadDisabled } = this.state;

    let farItems = [];

    if (!window.isNotificationDisabled) {
      farItems.push({
        key: "sendNoticifaction",
        ariaLabel:'send Notification',
        iconOnly: false,
        tooltipHostProps: {
          content: translate("Sendannouncement"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        "data-automation-id": "send-announcement-button",
        id: "send-announcement-button",
        name: translate("Sendannouncement"),
        iconProps: {
          iconName: "Chat",
        },
        onClick: () => this.manageNoticationPanel(),
      });
    }

    let createMeetingButton = this.state.enableMeetings
      ? [
          {
            key: "CreateMeeting",
            iconOnly: false,
            tooltipHostProps: {
              content: translate("CreateMeetingPrompt"),
              calloutProps: {
                gapSpace: 0,
              },
            },
            title:
              this.state.itemsSelected.length >= TeamsMaxParticipationLimit ||
              this.state.Items.length <= 0
                ? translate("MaxParticipationPrompt", {
                    0: translate("GroupsText").toLowerCase(),
                    1: TeamsMaxParticipationLimit.toString(),
                  })
                : "",
            name: translate("CreateMeetingPrompt"),
            iconProps: {
              iconName: "TeamsLogo",
            },
            onClick: () => this.createMeeting(),
          },
        ]
      : [];

    let addtoMeetingListButton =
      this.state.enableMeetings && !this.state.hideSelectedUsers
        ? [
            {
              key: "AddtoMeetingList",
              iconOnly: false,
              tooltipHostProps: {
                content: translate("AddToMeetingList"),
                calloutProps: {
                  gapSpace: 0,
                },
              },
              name: translate("AddToMeetingList"),
              iconProps: {
                iconName: "Add",
              },
              onClick: () => this.addSelection(),
            },
          ]
        : [];

    if (this.state.selectionDetails === 0) {
      const subMenuItems = [
        {
          key: "bulkUpload",
          name: translate("BulkUploadUsers"),
          iconProps: {
            iconName: "CloudUpload",
          },
          onClick: (e) => openUploadPanel(groupId),
        },
        {
          key: "singleUser",
          name: translate("AddSingleUser"),
          iconProps: {
            iconName: "Add",
          },
          'data-automation-id' : 'group-add-single-user-btn',
          onClick: (e) =>
            openNewUserDialog(
              groupId,
              constants.addSigleUserClickFromSelectedGroup
            ),
        },
      ];
      if (
        (SuperAdministrator === "True" ||
          OrganizationAdministrator === "True" ||
          GroupAdministrator === "True") &&
        !groupId.Rules
      ) {
        subMenuItems.push({
          key: "addRule",
          name: translate("AddRule"),
          onRender: () => (
            <ActionButton
              role="button"
              ariaLabel={translate("AddRule")}
              className="ms-command-callout"
              key="addRule"
              disabled={false}
              iconProps={{ iconName: "LightningBolt" }}
              text={translate("AddRule")}
              onClick={(e) =>
                showRulesDialog(groupId.GroupId, groupId.OrganizationId)
              }
            />
          ),
        });
      }

      const addUser = {
        key: "addUserMenuItems",
        name: translate("AddUser"),
        iconProps: { iconName: "Group" },
        subMenuProps: {
          className: "ms-sidebar-callout",
          items: subMenuItems,
        },
        'data-automation-id' : 'group-add-user-btn'
      };
      farItems.push({
        key: "DowloadList",
        iconOnly: false,
        tooltipHostProps: {
          content: translate("DownloadLearnerPerfGrid"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        'data-automation-id' : 'group-user-download-btn',
        name: translate("DownloadLearnerPerfGrid"),
        iconProps: {
          iconName: "Download",
        },
        onClick: () => this.downloadUsers(),
        disabled: isDownloadDisabled,
      });

      if (!isMsTeams && !groupId.Rules) {
        farItems.unshift(addUser);
      }
      if (groupId.Rules) {
        farItems.push({
          key: "rulesApplied",
          name: translate("EditRules"),
          iconOnly: false,
          tooltipHostProps: {
            content: translate("EditRules"),
            calloutProps: {
              gapSpace: 0,
            },
          },
          iconProps: {
            iconName: "LightningBolt",
          },
          onClick: () => this.rulesPanel(),
        });
      }
      if (
        this.state.enableMeetings &&
        this.state.itemsSelected.length < TeamsMaxParticipationLimit
      ) {
        farItems.push(createMeetingButton[0]);
      }
    } else {
      if (!isMsTeams) {
        farItems.push({
          key: "removeuser",
          name: translate("RemoveFromGroup"),
          iconProps: {
            iconName: "Leave",
          },
          "data-automation-id": "remove-from-group-icon",
          className: "red",
          onClick: this.DeleteUsersCommandBar.bind(
            this,
            this._selection.getSelection()
          ),
        });
      }

      farItems.unshift(...addtoMeetingListButton);

      if (
        this.state.enableMeetings &&
        this.state.itemsSelected.length > 0 &&
        this.state.itemsSelected.length < TeamsMaxParticipationLimit
      ) {
        farItems.push(createMeetingButton[0]);
      }
    }
    return farItems;
  };
  getMenuItemsZoom = () => {
    const {
      groupId,
      showRulesDialog,
      openUploadPanel,
      openNewUserDialog,
      translate,
    } = this.props;
    let farItemsZoom = [];

    if (!window.isNotificationDisabled) {
      farItemsZoom.push({
        key: "sendNoticifaction",
        ariaLabel:'send Notification',
        iconOnly: true,
        tooltipHostProps: {
          content: translate("Sendannouncement"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        "data-automation-id": "send-announcement-button",
        id: "send-announcement-button",
        name: translate("Sendannouncement"),
        iconProps: {
          iconName: "Chat",
        },
        onClick: () => this.manageNoticationPanel(),
      });
    }

    if (this.state.selectionDetails === 0) {
      const subMenuItems = [
        {
          key: "bulkUpload",
          name: translate("BulkUploadUsers"),
          iconProps: {
            iconName: "CloudUpload",
          },
          onClick: (e) => openUploadPanel(groupId),
        },
        {
          key: "singleUser",
          name: translate("AddSingleUser"),
          iconProps: {
            iconName: "Add",
          },
          onClick: (e) =>
            openNewUserDialog(
              groupId,
              constants.addSigleUserClickFromSelectedGroup
            ),
        },
      ];

      if (
        (SuperAdministrator === "True" ||
          OrganizationAdministrator === "True" ||
          GroupAdministrator === "True") &&
        !groupId.Rules
      ) {
        subMenuItems.push({
          key: "addRule",
          name: translate("AddRule"),
          onRender: () => (
            <ActionButton
              role="button"
              ariaLabel={translate("AddRule")}
              className="ms-command-callout"
              key="addRule"
              disabled={false}
              iconProps={{ iconName: "LightningBolt" }}
              text={translate("AddRule")}
              onClick={(e) =>
                showRulesDialog(groupId.GroupId, groupId.OrganizationId)
              }
            />
          ),
        });
      }

      const addUserZoom = {
        key: "addUserMenuItems",
        ariaLabel:'Add User',
        name: translate("AddUser"),
        iconOnly: true,
        iconProps: { iconName: "Group" },
        tooltipHostProps: {
          content: translate("AddUser"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        subMenuProps: {
          className: "ms-sidebar-callout",
          items: subMenuItems,
        },
      };
      farItemsZoom.push({
        key: "DowloadList",
        ariaLabel:'Download List',
        iconOnly: true,
        tooltipHostProps: {
          content: translate("DownloadLearnerPerfGrid"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        name: translate("DownloadLearnerPerfGrid"),
        iconProps: {
          iconName: "Download",
        },
        onClick: () => this.downloadUsers(),
      });

      if (!isMsTeams && !groupId.Rules) {
        farItemsZoom.unshift(addUserZoom);
      }
      if (groupId.Rules) {
        farItemsZoom.push({
          key: "rulesApplied",
          name: translate("EditRules"),
          iconOnly: true,
          tooltipHostProps: {
            content: translate("EditRules"),
            calloutProps: {
              gapSpace: 0,
            },
          },
          iconProps: {
            iconName: "LightningBolt",
          },
          onClick: () => this.rulesPanel(),
        });
      }
    } else {
      if (!isMsTeams) {
        farItemsZoom.push({
          key: "removeuser",
          iconOnly: true,
          tooltipHostProps: {
            content: translate("RemoveFromGroup"),
            calloutProps: {
              gapSpace: 0,
            },
          },
          "data-automation-id": "remove-from-group-btn",
          name: translate("RemoveFromGroup"),
          iconProps: {
            iconName: "Leave",
          },
          onClick: this.DeleteUsersCommandBar.bind(
            this,
            this._selection.getSelection()
          ),
        });
      }
    }
    return farItemsZoom;
  };
  getMenuItems400Zoom = () => {
    const {
      groupId,
      showRulesDialog,
      openUploadPanel,
      openNewUserDialog,
      translate,
    } = this.props;
    const subMenuItems = [
      {
        key: "bulkUpload",
        name: translate("BulkUploadUsers"),
        iconProps: {
          iconName: "CloudUpload",
        },
        onClick: (e) => openUploadPanel(groupId),
      },
      {
        key: "singleUser",
        name: translate("AddSingleUser"),
        iconProps: {
          iconName: "Add",
        },
        onClick: (e) =>
          openNewUserDialog(
            groupId,
            constants.addSigleUserClickFromSelectedGroup
          ),
      },
    ];

    if (
      (SuperAdministrator === "True" ||
        OrganizationAdministrator === "True" ||
        GroupAdministrator === "True") &&
      !groupId.Rules
    ) {
      subMenuItems.push({
        key: "addRule",
        name: translate("AddRule"),
        onRender: () => (
          <ActionButton
            role="button"
            ariaLabel={translate("AddRule")}
            className="ms-command-callout"
            key="addRule"
            disabled={false}
            iconProps={{ iconName: "LightningBolt" }}
            text={translate("AddRule")}
            onClick={(e) =>
              showRulesDialog(groupId.GroupId, groupId.OrganizationId)
            }
          />
        ),
      });
    }

    const addUserZoom = {
      key: "addUserMenuitems",
      name: translate("AddUser"),
      ariaLabel:'Add User',
      iconOnly: true,
      iconProps: { iconName: "Group" },
      tooltipHostProps: {
        content: translate("AddUser"),
        calloutProps: {
          gapSpace: 0,
        },
      },
      subMenuProps: {
        className: "ms-sidebar-callout",
        items: subMenuItems,
      },
    };
    let extraSubMenuProps = [
      {
        key: "DowloadList",
        ariaLabel:'Download List',
        iconOnly: true,
        tooltipHostProps: {
          content: translate("DownloadLearnerPerfGrid"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        name: translate("DownloadLearnerPerfGrid"),
        iconProps: {
          iconName: "Download",
        },
        onClick: () => this.downloadUsers(),
      },
    ];
    if (!window.isNotificationDisabled) {
      extraSubMenuProps.push({
        key: "sendNoticifaction",
        ariaLabel:'send Notification',
        iconOnly: true,
        tooltipHostProps: {
          content: translate("Sendannouncement"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        "data-automation-id": "send-announcement-btn",
        id : "send-announcement-btn",
        name: translate("Sendannouncement"),
        iconProps: {
          iconName: "Chat",
        },
        onClick: () => this.manageNoticationPanel(),
      });
    }
    if (groupId.Rules) {
      extraSubMenuProps.push({
        key: "rulesApplied",
        name: translate("EditRules"),
        iconOnly: true,
        tooltipHostProps: {
          content: translate("EditRules"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        iconProps: {
          iconName: "LightningBolt",
        },
        onClick: () => this.rulesPanel(),
      });
    }

    let farItemsZoom = [
      {
        key: "more",
        name: translate("More"),
        iconOnly: true,
        iconProps: {
          iconName: "More",
        },
        tooltipsHostProps: {
          content: translate("More"),
          calloutProps: {
            gapSpace: 0,
          },
        },
        subMenuProps: {
          className: "ms-sidebar-callout",
          items: extraSubMenuProps,
        },
      },
    ];

    if (!isMsTeams && !groupId.Rules) {
      farItemsZoom.unshift(addUserZoom);
    }

    return farItemsZoom;
  };

  _OnCourseAssignTabClick(item, event) {
    let { activeTab } = this.state;
    if (item && item.props) {
      if (activeTab != item.props.itemKey) {
        if (item.props.itemKey === "learningpaths") {
          if (
            _selectedCourseItems.length === 0 &&
            _deselectedCourseItems.length === 0
          ) {
            this.setState({
              activeTab: "learningpaths",
              selectedLearningPaths: [],
              deselectedLearningPaths: [],
            });
            _learningPathDelta = {};
            _learningPathDataChanged = false;
            getLearningPathCourseList(this.props.groupId.GroupId, this);
          } else {
            this.setState({ confirmLearningPathAssignDialog: false });
          }
        } else if (item.props.itemKey === "courses") {
          this.calculateLearningPathDelta();
          if (!_learningPathDataChanged) {
            _selectedCourseItems = [];
            _deselectedCourseItems = [];
            getCategoryCourseInGroupListAjax(
              this.props.groupId.GroupId,
              this,
              () => {}
            );
            this.populateLearningPathCourses();
            this.setState({ activeTab: "courses" });
          } else {
            this.setState({ confirmCourseAssignDialog: false });
          }
        }
      }
    }
  }

  populateLearningPathCourses() {
    let { panelLearningPaths } = this.state;
    let learningPathCourseIdMap = {};
    panelLearningPaths
      .filter((lp) => lp.isSelected)
      .forEach((lp) => {
        lp.panelCourseList.forEach((course) => {
          learningPathCourseIdMap[course.CourseIdKey] = true;
        });
      });
    this.setState({ learningPathCourseIdMap });
  }

  LearningPathSelectionChange = (ev, isChecked) => {
    let { selectedLearningPaths, deselectedLearningPaths, panelLearningPaths } =
      this.state;
    let key = ev.currentTarget.name;
    if (isChecked) {
      selectedLearningPaths.push({ key: key });
      if (deselectedLearningPaths.length > 0) {
        let deselectIndex = deselectedLearningPaths.findIndex((item) => {
          return item.key == key;
        });
        if (deselectIndex != -1) {
          deselectedLearningPaths.splice(deselectIndex, 1);
        }
      }
    } else {
      if (selectedLearningPaths.length > 0) {
        let index = selectedLearningPaths.findIndex((item) => {
          return item.key == key;
        });
        if (index != -1) {
          selectedLearningPaths.splice(index, 1);
        }
      }
      deselectedLearningPaths.push({ key: key });
    }
    let lpIndex = parseInt(key.substring(key.lastIndexOf("_") + 1));
    panelLearningPaths[lpIndex].isSelected = isChecked;
    this.setState({ panelLearningPaths: panelLearningPaths });
  };

  calculateLearningPathDelta() {
    let { panelLearningPaths, publishedLearningPaths, panelcoursesList } =
      this.state;
    let learningPathDataChanged = false;
    let learningPathDelta = {
      AddedLearningPathIds: [],
      RemovedLearningPathIds: [],
      RemovedCourseIds: [],
      AddedCoursePriorities: [],
      UpdatedCoursePriorities: [],
    };
    for (let lpi in panelLearningPaths) {
      if (
        panelLearningPaths[lpi].isSelected &&
        !publishedLearningPaths[lpi].isSelected
      ) {
        learningPathDelta.AddedLearningPathIds.push(panelLearningPaths[lpi].id);
        panelLearningPaths[lpi].panelCourseList.forEach((panelCourse) => {
          learningPathDelta.AddedCoursePriorities.push({
            CourseId: panelCourse.CourseIdKey,
            Priority: panelCourse.CoursePriority
              ? panelCourse.CoursePriority
              : "Default",
          });
        });
        learningPathDataChanged = true;
      } else if (
        !panelLearningPaths[lpi].isSelected &&
        publishedLearningPaths[lpi].isSelected
      ) {
        learningPathDelta.RemovedLearningPathIds.push(
          panelLearningPaths[lpi].id
        );
        panelLearningPaths[lpi].panelCourseList.forEach((panelCourse) => {
          learningPathDelta.RemovedCourseIds.push(panelCourse.CourseIdKey);
        });
        learningPathDataChanged = true;
      } else if (
        panelLearningPaths[lpi].isSelected &&
        publishedLearningPaths[lpi].isSelected
      ) {
        for (let pci in panelLearningPaths[lpi].panelCourseList) {
          if (
            panelLearningPaths[lpi].panelCourseList[pci].CoursePriority !=
            publishedLearningPaths[lpi].panelCourseList[pci].CoursePriority
          ) {
            let courseId =
              panelLearningPaths[lpi].panelCourseList[pci].CourseIdKey;
            learningPathDelta.UpdatedCoursePriorities.push({
              CourseId: courseId,
              Priority:
                panelLearningPaths[lpi].panelCourseList[pci].CoursePriority,
            });
            learningPathDataChanged = true;
          }
        }
      }
    }
    _learningPathDelta = learningPathDelta;
    _learningPathDataChanged = learningPathDataChanged;
  }

  ToggleLearningPathCollapse = (item) => {
    let { panelLearningPaths } = this.state;
    let learningPathIndex = panelLearningPaths.findIndex((lp) => {
      return item.id === lp.id;
    });
    panelLearningPaths[learningPathIndex].isCollapsed = item.isCollapsed
      ? false
      : true;
    this.setState({ panelLearningPaths: panelLearningPaths });
  };

  _onLearningPathSectionRenderCell(nestingDepth, item, itemIndex) {
    const uniqueId = item.id + "-" + item.ParentId;
    return (
      <div data-selection-index={uniqueId} key={uniqueId}>
        <span
          className="learningpath-group-item ms-GroupedList-item ms-fontColor-neutralPrimary ms-font-m"
          key={uniqueId}
        >
          <div className="learningpath-assigned-course-text">
            <TooltipHost
              content={item.CourseName}
              calloutProps={{ gapSpace: 0 }}
            >
              {item.CourseName}
            </TooltipHost>
          </div>
          <span
            className="pull-right"
            key={item.CourseIdKey + "-" + item.CoursePriority}
          >
            {item.CoursePriority
              ? item.CoursePriority
              : this.props.translate("Default")}
          </span>
        </span>
      </div>
    );
  }

  _onLearningPathSectionRenderHeader(props) {
    const toggleCollapse = () => {
      props.onToggleCollapse(props.group);
    };
    return props.group.count !== 0 ? (
      <div data-selection-index={props.group.key} key={props.group.key}>
        <Link
          role="button"
          onClick={toggleCollapse}
          aria-label={props.group.name}
          aria-pressed={props.group.isCollapsed ? false : true}
          data-automation-id={`${props.group.name}-item`}
        >
          <span className="p60">{props.group.name}</span>
        </Link>
      </div>
    ) : undefined;
  }

  _onLearningPathCoursePanelRenderCell(nestingDepth, item, itemIndex) {
    const { translate } = this.props;
    const prioritySelectionChange = (ev, item) => {
      // Set priority of all matching courses across all learning paths
      let courseId = item.key.substring(0, item.key.lastIndexOf("-"));
      let { panelLearningPaths } = this.state;
      _courseItemsPriority[courseId] = item.text;

      for (let learningPathIndex in panelLearningPaths) {
        for (let courseIndex in panelLearningPaths[learningPathIndex]
          .panelCourseList) {
          // strict check can't be done here as this is comparison of sring and integer
          if (
            panelLearningPaths[learningPathIndex].panelCourseList[courseIndex]
              .CourseIdKey == courseId
          ) {
            panelLearningPaths[learningPathIndex].panelCourseList[
              courseIndex
            ].CoursePriority = item.text;
          }
        }
      }
      this.setState({ panelLearningPaths });
    };
    const uniqueId = item.CourseIdKey + "-" + item.ParentId;
    let optionList = [
      { key: item.CourseIdKey + "-Default", text: translate("Default") },
      { key: item.CourseIdKey + "-Optional", text: translate("Optional") },
      {
        key: item.CourseIdKey + "-Recommended",
        text: translate("Recommended"),
      },
      { key: item.CourseIdKey + "-Required", text: translate("Required") },
    ];
    return (
      <div data-selection-index={uniqueId} key={uniqueId}>
        <span
          className="ms-GroupedList-item ms-fontColor-neutralPrimary ms-font-m"
          key={uniqueId}
        >
          <div className="learningpath-assign-course-text">
            <TooltipHost
              content={item.CourseName}
              calloutProps={{ gapSpace: 0 }}
            >
              {item.CourseName}
            </TooltipHost>
          </div>
          {window.enablePriorityForCourse && (
            <Dropdown
              options={optionList}
              defaultSelectedKey={
                item.CoursePriority
                  ? item.CourseIdKey + "-" + item.CoursePriority
                  : optionList[0].key
              }
              ariaLabel="Course priority dropdown"
              className="pull-right"
              onChange={prioritySelectionChange}
              styles={LearningPathDropdownStyle}
            />
          )}
        </span>
      </div>
    );
  }

  _onLearningPathPanelRenderHeader(props) {
    const toggleCollapse = () => {
      props.onToggleCollapse(props.group);
    };
    return props.group.count !== 0 ? (
      <div data-selection-index={props.group.key} key={props.group.key}>
        <Link
          role="button"
          onClick={toggleCollapse}
          aria-label={props.group.name}
          aria-pressed={props.group.isCollapsed ? false : true}
        >
          <div className="learningpath-assign-category-text">
            <TooltipHost
              content={props.group.name}
              calloutProps={{ gapSpace: 0 }}
            >
              {props.group.name}
            </TooltipHost>
          </div>
        </Link>
      </div>
    ) : undefined;
  }

  _toggleCoursesCollapse() {
    let { isCoursesCollapsed } = this.state;
    this.setState({ isCoursesCollapsed: isCoursesCollapsed ? false : true });
  }

  _toggleLearningPathCollapse() {
    let { isLearningPathsCollapsed } = this.state;
    this.setState({
      isLearningPathsCollapsed: isLearningPathsCollapsed ? false : true,
    });
  }

  _showProfilePanel(userId) {
    this.setState({
      showIconId: userId,
      hideProfilePanel: false,
    });
    if (canEditProfile) {
      trackEvent({
        name: IEventNames.editUserClick,
        pageName: IEventPages.allUsers,
        eventType: IEventPages.click,
        metadata: { group_id: this.state.groupId.GroupId },
      });
    }
  }

  _closeProfilePanel() {
    this.setState({
      hideProfilePanel: true,
      showIconId: -1,
    });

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

  _getGroupAnalyticsColumns() {
    const { translate } = this.props;
    let GroupAnalyticsColumns = [
      {
        key: "column1",
        name: translate("FileTypeImage"),
        headerClassName: "DetailsListExample-header--FileIcon",
        className: "DetailsListExample-cell--FileIcon",
        iconClassName: "DetailsListExample-Header-FileTypeIcon",
        iconName: "Accept",
        isIconOnly: true,
        fieldName: "ProfilePicUrl",
        minWidth: 32,
        maxWidth: 32,
        onRender: (item) => {
          return (
            <img
              src={
                item.ProfilePicUrl == null ||
                item.ProfilePicUrl == translate("NotAvailable") ||
                item.ProfilePicUrl === "Not Available"
                  ? "/Content/images/blank_profile.png"
                  : item.ProfilePicUrl
              }
              className="ms-grid-img"
              alt={item.Name.trim() ? item.Name : translate("NotAvailable")}
            />
          );
        },
      },
      {
        key: "Name",
        name: translate("Name"),
        fieldName: "Name",
        minWidth: 120,
        maxWidth: 260,
        isResizable: true,
        isSorted: true,
        isSortedDescending: false,
        data: "string",
        onColumnClick: this._onColumnClick,
        onRender: (item) => {
          return (
            <div
              data-selection-invoke={true}
              onClick={this._showModal.bind(this, item)}
              className="col-text-purple"
            >
              {!item.Name.trim() ? translate("NotAvailable") : item.Name}
            </div>
          );
        },
      },
      {
        key: "Contact",
        name: translate("Contact"),
        fieldName: "ContactInfo",
        minWidth: 120,
        maxWidth: 280,
        isResizable: true,
        isSorted: true,
        isSortedDescending: false,
        data: "string",
        onColumnClick: this._onColumnClick,
      },
      {
        key: "CourseCompletionPercentage",
        name: translate("CourseCompletion", { 0: translate(CourseMap) }),
        fieldName: "CourseCompletionPercentage",
        minWidth: 120,
        maxWidth: 280,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate("AvgPercentageScore", {
          0: translate(CourseMap),
          1: translate(CoursesMap),
          2: translate(CoursesMap),
        }),
        onRender: (item) => {
          return (
            <div
              aria-label={translate("CourseCompletion", {
                0: translate(CourseMap),
              })}
            >{`${item.CourseCompletionPercentage}% (${item.CoursesCompleted}/${item.CoursesEnrolled})`}</div>
          );
        },
      },
      {
        key: "AverageQuizScore",
        name: translate("QuizScore"),
        fieldName: "AverageQuizScore",
        minWidth: 80,
        maxWidth: 280,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate("AvgScoreAcross"),
      },
      {
        key: "CoursesEnrolled",
        name: translate("CoursesEnrolled"),
        fieldName: "CoursesEnrolled",
        minWidth: 80,
        maxWidth: 280,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate("TotalNoOfCourses", { 0: translate(CoursesMap) }),
      },
      {
        key: "CertificatesReceived",
        name: translate("CertificatesReceived"),
        fieldName: "CertificatesReceived",
        minWidth: 180,
        maxWidth: 280,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate("NoOfCertificates"),
        onRender: (item) => {
          let iconProps = getProfileViewEditIconProps();
          return !isMsTeams ? (
            <div>
              <span className="group-user-cell-custom">
                {" "}
                {item.CertificatesReceived}{" "}
              </span>
              <span className="ms-textAlignCenter ms-hover-icon margin-left100">
                <IconButton
                  styles={{ icon: { color: "black" } }}
                  role="button"
                  iconProps={{ iconName: iconProps.icon }}
                  title={translate(`${iconProps.title}`)}
                  ariaLabel={iconProps.ariaLabel}
                  onClick={() => this._showProfilePanel(item.Id)}
                />
              </span>{" "}
            </div>
          ) : (
            <div className="group-user-cell-custom">
              {" "}
              {item.CertificatesReceived}{" "}
            </div>
          );
        },
      },
    ];

    return GroupAnalyticsColumns;
  }

  _getColumnsCourseAnalytics() {
    const { translate } = this.props;
    const columnsCourseAnalytics = [
      {
        key: "column1",
        name: translate("FileTypeImage"),
        headerClassName: "DetailsListExample-header--FileIcon",
        className: "DetailsListExample-cell--FileIcon",
        iconClassName: "DetailsListExample-Header-FileTypeIcon",
        iconName: "Accept",
        isIconOnly: true,
        fieldName: "ProfilePicUrl",
        minWidth: 32,
        maxWidth: 32,
        onRender: (item) => {
          return (
            <img
              src={
                item.ProfilePicUrl == null ||
                item.ProfilePicUrl == translate("NotAvailable") ||
                item.ProfilePicUrl === "Not Available"
                  ? "/Content/images/blank_profile.png"
                  : item.ProfilePicUrl
              }
              className="ms-grid-img"
              alt={item.Name.trim() ? item.Name : translate("NotAvailable")}
            />
          );
        },
      },
      {
        key: "Name",
        name: translate("Name"),
        fieldName: "Name",
        minWidth: 200,
        maxWidth: 250,
        isResizable: true,
        isSorted: true,
        isSortedDescending: false,
        data: "string",
        onColumnClick: this._onColumnClick,
        onRender: (item) => {
          return (
            <div
              data-selection-invoke={true}
              onClick={this._showModal.bind(this, item)}
              className="col-text-purple"
            >
              {!item.Name.trim() ? translate("NotAvailable") : item.Name}
            </div>
          );
        },
      },
      {
        key: "Contact",
        name: translate("Contact"),
        fieldName: "ContactInfo",
        minWidth: 200,
        maxWidth: 300,
        isResizable: true,
        isSorted: true,
        isSortedDescending: false,
        data: "string",
        onColumnClick: this._onColumnClick,
      },
      {
        key: "CourseCompletionPercentage",
        name: translate("CourseCompletion", { 0: translate(CourseMap) }),
        fieldName: "CourseCompletionPercentage",
        minWidth: 130,
        maxWidth: 150,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate("AvgPercentageScore", {
          0: translate(CourseMap),
          1: translate(CoursesMap),
          2: translate(CoursesMap),
        }),
        onRender: (item) => {
          return (
            <div
              aria-label={translate("CourseCompletion", {
                0: translate(CourseMap),
              })}
            >{`${item.CourseCompletionPercentage}% (${item.CourseModuleCompleted}/${item.TotalCourseItem})`}</div>
          );
        },
      },
      {
        key: "AverageQuizScore",
        name: translate("QuizScore"),
        fieldName: "AverageQuizScore",
        minWidth: 70,
        maxWidth: 100,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate("AvgScoreAcross"),
      },
      {
        key: "CourseEndDate",
        name: translate("CourseEndDate"),
        fieldName: "CourseEndDate",
        minWidth: 180,
        maxWidth: 200,
        isResizable: true,
        data: "number",
        onColumnClick: this._onColumnClick,
        ariaLabel: translate("CourseEndDateAcross"),
      },
    ];
    return columnsCourseAnalytics;
  }

  _getEnrolledColumns() {
    const { translate } = this.props;
    const enrolledColumns = [
      {
        key: "CourseStateForTheLearner",
        name: translate("IsBlocked"),
        headerClassName: "DetailsListExample-header--FileIcon",
        className: "DetailsListExample-cell--FileIcon",
        iconClassName: "DetailsListExample-Header-FileTypeIcon",
        iconName: "Accept",
        isIconOnly: true,
        fieldName: translate("IsBlocked"),
        minWidth: 32,
        maxWidth: 32,
        onRender: (item) => {
          return (
            item.IsBlocked && (
              <TooltipHost
                content={translate("ToolTipForBlockedCourses_UserAnalytics")}
                calloutProps={{ gapSpace: 0, calloutWidth: 200 }}
              >
                <Icon
                  tabIndex="0"
                  role="presentation"
                  ariaDescription={item.ModuleName + "is locked."}
                  ariaLabel={item.ModuleName}
                  iconName={"LockSolid"}
                  className="ms-IconExample ms-fontSize-m"
                />
              </TooltipHost>
            )
          );
        },
      },
      {
        key: "ModuleName",
        name: translate("CourseNameStatic"),
        fieldName: "ModuleName",
        minWidth: 150,
        maxWidth: 220,
        isResizable: true,
        isSorted: true,
        isSortedDescending: false,
        data: "string",
        onColumnClick: this._onEnrolledColumnClick,
        ariaLabel: "Operations for name",
      },
      {
        key: "ModuleCompletionPercentage",
        name: translate("CourseProgress", { 0: translate(CourseMap) }),
        fieldName: "ModuleCompletionPercentage",
        minWidth: 150,
        maxWidth: 220,
        isResizable: true,
        data: "number",
        onColumnClick: this._onEnrolledColumnClick,
        ariaLabel: "Operations for value",
      },
      {
        key: "NumberOfQuizzesTaken",
        name: translate("QuizzesCompleted"),
        fieldName: "NumberOfQuizzesTaken",
        minWidth: 150,
        maxWidth: 220,
        isResizable: true,
        data: "number",
        onColumnClick: this._onEnrolledColumnClick,
        ariaLabel: "Operations for value",
      },
      {
        key: "AverageQuizScorePercentage",
        name: translate("AverageQuizScorePercentage"),
        fieldName: "AverageQuizScorePercentage",
        minWidth: 150,
        maxWidth: 220,
        isResizable: true,
        data: "number",
        onColumnClick: this._onEnrolledColumnClick,
        ariaLabel: "Operations for value",
      },
      {
        key: "EnrolledOn",
        name: translate("EnrolledOn"),
        fieldName: "EnrolledOn",
        minWidth: 150,
        maxWidth: 220,
        isResizable: true,
        data: "number",
        onColumnClick: this._onEnrolledColumnClick,
        ariaLabel: "Operations for value",
      },
      {
        key: "CompletedOn",
        name: translate("CompletedOn"),
        fieldName: "CompletedOn",
        minWidth: 150,
        maxWidth: 220,
        isResizable: true,
        data: "number",
        onColumnClick: this._onEnrolledColumnClick,
        ariaLabel: "Operations for value",
      },
      {
        key: "CoursePriority",
        name: translate("Priority"),
        fieldName: "CoursePriority",
        minWidth: 150,
        maxWidth: 220,
        isResizable: true,
        data: "string",
        onColumnClick: this._onEnrolledColumnClick,
        ariaLabel: "Operations for Priority",
      },
    ];
    return enrolledColumns;
  }

  showAddRuleDialog(rule) {
    if (rule) {
      const {
        translate,
        groupId: { OrganizationId },
      } = this.props;
      GetProfileFields(OrganizationId, translate, (data) => {
        const { rules } = this.state;
        const curr = data.filter((d) => d.MappingId > 0);
        const dropdownOptions = curr.map((c) => {
          let disabled = false;
          if (
            rules.some((rule) => c.MappingId === parseInt(rule.FieldKey)) ||
            !this.hasAssociationValue(c, rules)
          ) {
            disabled = true;
          }
          return {
            ...c,
            key: c.MappingId,
            text: c.Name,
            disabled,
            possibleValues: c.PossibleValues,
            type: c.Type,
          };
        });
        this.setState({
          dropdownOptions,
        });
      });
    } else {
      this.setState({
        showAddRule: !this.state.showAddRule,
        updateRule: null,
        dropdownOptions: [],
      });
    }
  }

  updateRules(updateRule) {
    const { rules } = this.state;
    const ruleIndex = rules.findIndex((x) => x.FieldKey == updateRule.FieldKey);
    rules.splice(ruleIndex, 1, updateRule);
    trackEvent({
      name: IEventNames.updateUserRulesClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { rule: updateRule },
    });
    this.setState({ rules, updateRule, showAddRule: false });
  }

  saveUpdatedRules() {
    const jsonData = {
      RulesObject: { query: [...this.state.rules], queryOp: "and" },
      Scenario: constants.RulesScenarios.edit,
    };
    this.props.saveNewRules(this.props.groupId.GroupId, jsonData);
    this.setState({ rulesPanel: false });
  }

  createMeeting() {
    if (
      !this.state.hideSelectedUsers &&
      this.state.itemsSelected.length !== 0
    ) {
      this.setState({
        hideMeetingDialog: false,
      });
    } else {
      this.setState({
        hideSelectedUsers: false,
      });
    }
  }

  addSelection() {
    this.setState({
      itemsSelected: [
        ...new Set([...this.state.itemsSelected, ...this.state.selectionItems]),
      ],
    });
  }

  cancelMeeting() {
    var items = this.state.Items;
    this.setState({
      itemsSelected:
        items == null ||
        items.length == 0 ||
        items.length >= TeamsMaxParticipationLimit
          ? []
          : items,
      selectedGroup:
        items == null ||
        items.length == 0 ||
        items.length >= TeamsMaxParticipationLimit
          ? false
          : true,
      hideSelectedUsers: true,
    });
  }

  getTextFromItem(persona) {
    return persona.text;
  }

  hasAssociationValue(option, rulesObj) {
    return option?.TopLevelMappingId
      ? rulesObj.some(
          (i) =>
            i.FieldKey == option.TopLevelMappingId && i.Expr.Operands.length > 0
        )
      : true;
  }

  updatedDropdownOptions(ruleObj) {
    let { dropdownOptions } = this.state;
    dropdownOptions?.forEach((item) => {
      if (
        ruleObj.some((rule) => item.key == rule.FieldKey) ||
        !this.hasAssociationValue(item, ruleObj)
      ) {
        item.disabled = true;
      } else {
        item.disabled = false;
      }
    });
    return dropdownOptions;
  }

  addRule() {
    const { rules } = this.state;
    if (rules.some((i) => i.Expr.Operands.length === 0 || !i.FieldKey)) {
      toastHelper(this.props.translate("FillAllFields"));
      return false;
    }
    const dropdownOptions = this.updatedDropdownOptions(rules);
    rules.push({
      Field: "",
      FieldKey: 0,
      Expr: { Operator: "or", Operands: [] },
    });
    this.setState({ rules, dropdownOptions });
  }

  hasDependentValue = (obj) => {
    const { dropdownOptions, rules } = this.state;
    const dependentField = obj.fieldKey
      ? dropdownOptions.find(
          (i) => i?.TopLevelMappingId && i.TopLevelMappingId === obj?.fieldKey
        )?.MappingId
      : null;
    return dependentField
      ? rules.some((i) => i.fieldKey === dependentField)
      : false;
  };

  removeRule(idx, obj) {
    const { rules } = this.state;
    if (this.hasDependentValue(obj)) {
      toastHelper(this.props.translate("AssociateFieldErrorText"));
      return false;
    }
    rules.splice(idx - 1, 1);
    trackEvent({
      name: IEventNames.removeUserRuleClick,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.click,
      metadata: { id: idx },
    });
    const dropdownOptions = this.updatedDropdownOptions(rules);
    this.setState({ dropdownOptions, rules });
  }

  UpdateTags(item, id) {
    let { rules } = this.state;
    const ruleObj = [];
    rules.map((rule, i) =>
      i === id - 1
        ? ruleObj.push({
            ...rule,
            Expr: { ...rule.Expr, Operands: item.map((tag) => tag.name) },
          })
        : ruleObj.push({ ...rule })
    );
    this.setState({ rules: ruleObj });
  }

  updateOptions(option, id) {
    let { rules } = this.state;
    const ruleObj = [];
    rules.map((item, i) =>
      i === id - 1
        ? ruleObj.push({
            ...item,
            Field: option.text,
            FieldKey: option.key,
            Expr: { Operator: "or", Operands: [] },
          })
        : ruleObj.push({ ...item })
    );
    const dropdownOptions = this.updatedDropdownOptions(ruleObj);
    this.setState({
      rules: ruleObj,
      dropdownOptions,
    });
  }

  pickerOnChange(selectedValues) {
    if (!this.state.selectedGroup && selectedValues) {
      var searchTerm = selectedValues.filter((item) => {
        return item.ValidationState ? true : false;
      });
      var keys = selectedValues.map((value) => {
        return value.key;
      });
      var newItems = [];

      if (keys) {
        newItems = this.state.itemsSelected.filter((item) => {
          return keys.indexOf(item.Id) >= 0;
        });
      }

      this.setState({ itemsSelected: newItems });
    } else {
      this.setState({ itemsSelected: [], selectedGroup: false });
    }
  }

  validateInput(input) {
    if (input.indexOf("@") !== -1) {
      return ValidationState.valid;
    } else if (input.length > 1) {
      return ValidationState.warning;
    } else {
      return ValidationState.invalid;
    }
  }

  render() {
    const { translate } = this.props;
    const farItems = this.getMenuItems();
    const farItemsZoom = this.getMenuItemsZoom();
    const farItems400Zoom = this.getMenuItems400Zoom();
    let itemsSelected;
    if (this.state.selectedGroup) {
      itemsSelected = [
        {
          key: this.props.groupId.GroupName,
          text:
            translate("MeetingPageAllUsers") +
            " " +
            this.props.groupId.GroupName,
        },
      ];
    } else {
      itemsSelected = this.state.itemsSelected.map((item) => {
        return { key: item.Id, text: item.Name, imageUrl: item.ProfilePicUrl };
      });
    }
    const itemsCourses = [
      {
        key: "assigncourses",
        name: translate("AssignContent"),
        iconProps: {
          iconName: "Dictionary",
        },
        onClick: () => this.openAddCoursePanel(),
        "data-automation-id": "assign-content-menu",
      },
    ];
    if (
      SuperAdministrator === "True" &&
      isRestrictedGroupCourseEnabled === "True"
    ) {
      itemsCourses.push({
        key: "assignrestrictedcourses",
        name: translate("EnableCourses"),
        iconProps: {
          iconName: "Dictionary",
        },
        onClick: () => this.openAddRestrictedCoursePanel(),
        "data-automation-id": "assign-restricted-courses-menu",
        id : "assign-restricted-courses-menu"
      });
    }
    const {
      isCoursesCollapsed,
      isLearningPathsCollapsed,
      activeTab,
      panelLearningPaths,
      Items,
      totalUsers,
      AdminItems,
      AdminColumns,
      showAddCoursePanel,
      showRestricteCoursePanel,
      categoriesList,
      coursesList,
      showNotificationPanel,
      pastAnnouncements,
      _isModal,
      EnrolledItems,
      EnrolledColumns,
      ReportCardData,
      ModalId,
      modalHeaderHeight,
      selectedCourseId,
      averageGroupCompletionPercentage,
      courseList,
      disableSyncButton,
      ColumnsCourseAnalytics,
      panelcoursesList,
      panelcategoriesList,
    } = this.state;
    let GroupAnalyticsColumns = this._getGroupAnalyticsColumns();
    let selectedLearningPaths = panelLearningPaths.filter(
      (learningPath) => learningPath.isSelected === true
    );
    // const rulesLength=this.state.rules?.length;
    // const disableAddRule= rulesLength > 0 && this.state.rules[rulesLength-1].fieldKey
    return (
      <div className="main-wrapper main-wrapper-230 ms-bgColor-neutralLighter">
        <div className="main-top-head-sticky main-top-head-sticky-small">
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-clearfix flex-box">
              <div className="media-main">
                <div
                  className="media-head-right"
                  ref={(menuButton) => (this._menuButtonElement = menuButton)}
                >
                  <h4 className="ms-fontSize-l ms-fontWeight-semibold text-trucate">
                    {this.props.groupId.GroupName}
                  </h4>
                </div>
                <div className="courseGroupAvgText">
                  {selectedCourseId != -1 && (
                    <div>{`${translate(
                      "AvgCourseCompletionPercent"
                    )}: ${averageGroupCompletionPercentage}`}</div>
                  )}
                </div>
              </div>
              {this._RenderHeaderActions(this.props.groupId.GroupType)}
            </div>
          </div>
        </div>
        <div className="stickyTabs">
          <Pivot>
            <PivotItem
              headerText="Users"
              itemCount={totalUsers}
              headerButtonProps={{ "data-automation-id": "users-tab" }}
            >
              <div className="sticky-commandbar">
                <div className="flex-box-user">
                  <div className="groupAnalyticsCommandBar">
                    <CommandBar
                      isSearchBoxVisible={false}
                      farItems={farItems}
                    />
                  </div>
                  <div className="groupAnalyticsCommandBar-zoom">
                    <CommandBar
                      isSearchBoxVisible={false}
                      farItems={farItemsZoom}
                    />
                  </div>
                  <div className="groupAnalyticsCommandBar-400-zoom">
                    <CommandBar
                      isSearchBoxVisible={false}
                      items={farItems400Zoom}
                    />
                  </div>
                  {courseList.length > 1 && (
                    <div className="courses-dropdown">
                      <Dropdown
                        ariaLabel="courses dropdown"
                        defaultSelectedKey={
                          courseList.length > 0 && courseList[0].key
                        }
                        options={courseList}
                        onChange={this._onSelectCourse}
                        styles={courseDropdownStyle}
                      />
                    </div>
                  )}
                </div>
              </div>
              <div
                className="main-body-content pad-ver-10"
                ref={(r) => (this.scrollContainer = r)}
              >
                <div className="searchBox pad-hor-10">
                  {this.state.enableMeetings && !this.state.hideSelectedUsers && (
                    <div>
                      <Stack horizontal>
                        <Stack.Item align="stretch" grow>
                          <Text block align="left" variant="medium">
                            {translate("AllUserPageSelectUser")}
                          </Text>
                        </Stack.Item>
                        <Stack.Item>
                          <IconButton
                            role="button"
                            iconProps={{ iconName: "Cancel" }}
                            title={translate("CancelSmall")}
                            ariaLabel="Cancel"
                            onClick={this.cancelMeeting}
                          ></IconButton>
                        </Stack.Item>
                      </Stack>
                      <NormalPeoplePicker
                        getTextFromItem={this.getTextFromItem}
                        key="normal"
                        onValidateInput={this.validateInput}
                        inputProps={{
                          placeholder:
                            this.state.itemsSelected.length !== 0
                              ? ""
                              : translate("AllUserPageNoUser"),
                          "aria-label": "Meeting list",
                        }}
                        resolveDelay={300}
                        selectedItems={itemsSelected}
                        onChange={this.pickerOnChange}
                        className="picker ms-PeoplePicker"
                        selectionAriaLabel="Selected contacts"
                        removeButtonAriaLabel="Remove"
                      />
                    </div>
                  )}
                </div>
                {!IsProfileFieldsMaskEnabled && (
                  <div className="searchBox pad-hor-10">
                    <SearchBox
                      placeholder={translate("SearchBoxPlaceholder")}
                      value={this.state.searchValue}
                      onSearch={(newValue) => this._onSearch(newValue)}
                      onChange={(ev, newValue) =>
                        this._onchangeSearch(newValue)
                      }
                      ariaLabel="users search"
                      data-automation-id="users-search-input"
                    />
                  </div>
                )}
                {this.state.isLoading ? (
                  <Spinner
                    label={translate("Loading")}
                    size={SpinnerSize.large}
                  />
                ) : (
                  <DetailslistComponent
                    syncingGroupsForAdmin={disableSyncButton}
                    groupType={this.props.groupId.GroupType}
                    syncUsers={this.syncUsersTeamsGroup}
                    rowItems={Items}
                    columns={
                      selectedCourseId == -1
                        ? GroupAnalyticsColumns
                        : ColumnsCourseAnalytics
                    }
                    selection={this._selection}
                    Key={this.props.groupId.GroupId}
                    ariaLabelForSelectionColumn="Toggle selection"
                    ariaLabelForSelectAllCheckbox="Toggle selection for all items"
                    checkButtonAriaLabel="Row checkbox"
                    ariaLabelForGrid="GroupUsers-Grid"
                    checkboxVisibility={
                      isMsTeams
                        ? CheckboxVisibility.hidden
                        : CheckboxVisibility.always
                    }
                    downloadUsers={this.downloadUsers.bind(this)}
                    translate={translate}
                  />
                )}
              </div>
            </PivotItem>
            <PivotItem
              headerText={
                coursesList.length > 0
                  ? translate("GroupContent") + ` (` + coursesList.length + `)`
                  : translate("GroupContent")
              }
              headerButtonProps={{ "data-automation-id": "content-tab" }}
            >
              <div className="head-commandbar sticky-commandbar">
                <CommandBar isSearchBoxVisible={false} items={itemsCourses} />
              </div>
              <div className="main-body-content pad-ver-10">
                <div className="ms-custom-grouplist" role="presentation">
                  <div className="group-content-title">
                    <Icon
                      aria-label={translate("ToggleCollapse")}
                      iconName={
                        isLearningPathsCollapsed ? "ChevronUp" : "ChevronDown"
                      }
                      className="ms-IconExample ms-fontSize-m pr10"
                      onClick={() => this._toggleLearningPathCollapse()}
                    />
                    <span className="group-learningpath-section-name">
                      {translate("LearningPathSectionText")}{" "}
                    </span>
                  </div>
                  {!isLearningPathsCollapsed &&
                    selectedLearningPaths.length > 0 &&
                    selectedLearningPaths.map((learningPath, index) => {
                      return (
                        <div key={"LearningPath_" + index}>
                          <span className="ms-GroupedLPList-item ms-fontColor-neutralPrimary ms-font-m bg-white">
                            <span
                              tabIndex={0}
                              role="button"
                              onClick={() =>
                                this.ToggleLearningPathCollapse(learningPath)
                              }
                              aria-label={learningPath.name}
                              aria-pressed={
                                learningPath.isCollapsed ? false : true
                              }
                            >
                              <Icon
                                aria-label={translate("ToggleCollapse")}
                                iconName={
                                  learningPath.isCollapsed
                                    ? "ChevronUp"
                                    : "ChevronDown"
                                }
                                className="ms-IconExample ms-fontSize-m lp-pos-level0"
                              />
                              <span className="group-learningpath-section-name">
                                {learningPath.name}{" "}
                              </span>
                            </span>
                          </span>
                          {learningPath.isCollapsed === false && (
                            <GroupedList
                              items={learningPath.panelCourseList}
                              onRenderCell={this._onLearningPathSectionRenderCell.bind(
                                this
                              )}
                              groupProps={{
                                onRenderHeader:
                                  this._onLearningPathSectionRenderHeader.bind(
                                    this
                                  ), 
                              }}
                              obj={this.state}
                              groups={learningPath.panelCategoryList}
                            />
                          )}
                        </div>
                      );
                    })}
                  {!isLearningPathsCollapsed &&
                    selectedLearningPaths.length == 0 && (
                      <div>
                        <span className="ms-GroupedLPList-item ms-fontColor-neutralPrimary ms-font-m bg-white">
                          <span className="group-learningpath-section-name">
                            {translate("NoLearningPathAssignedToGroup")}
                          </span>
                        </span>
                      </div>
                    )}
                  <div className="group-content-title">
                    <Icon
                      aria-label={translate("ToggleCollapse")}
                      iconName={
                        isCoursesCollapsed ? "ChevronUp" : "ChevronDown"
                      }
                      className="ms-IconExample ms-fontSize-m pr10"
                      onClick={() => this._toggleCoursesCollapse()}
                    />
                    <span className="group-learningpath-section-name">
                      {translate("CourseSectionText")}
                    </span>
                  </div>
                  {!isCoursesCollapsed && (
                    <GroupedList
                      items={coursesList}
                      onRenderCell={this._onRenderCell}
                      groupProps={{
                        onRenderHeader: this._onRenderHeader.bind(this),
                      }}
                      groups={categoriesList}
                      role="presentation"
                    />
                  )}
                  {!isCoursesCollapsed && coursesList.length == 0 && (
                    <div>
                      <span className="ms-GroupedLPList-item ms-fontColor-neutralPrimary ms-font-m bg-white">
                        <span className="group-learningpath-section-name">
                          {translate("NoCourseAssignedToGroup")}
                        </span>
                      </span>
                    </div>
                  )}
                </div>
              </div>
            </PivotItem>
          </Pivot>
        </div>
        {!this.state.hideProfilePanel && (
          <ProfilePanel
            selectedItem={this.state.selectionItems.filter(
              (item) => item.Id === this.state.showIconId
            )}
            closeProfilePanel={this._closeProfilePanel}
            updateItem={this._updateItem}
            translate={translate}
            isEditable={canEditProfile}
          />
        )}
        {this.state.selectedGroup &&
          !this.state.hideMeetingDialog &&
          !(
            this.state.itemsSelected.length >= TeamsMaxParticipationLimit ||
            this.state.itemsSelected.length <= 0
          ) && (
            <MeetingDispatch
              parentContext={this.props.parentContext}
              groupName={this.props.groupId.GroupName}
              items={Items}
            />
          )}
        {!this.state.selectedGroup &&
          !this.state.hideMeetingDialog &&
          !(
            this.state.itemsSelected.length >= TeamsMaxParticipationLimit ||
            this.state.itemsSelected.length <= 0
          ) && (
            <MeetingDispatch
              parentContext={this.props.parentContext}
              users={this.state.itemsSelected}
            />
          )}
        <ConfirmDialog
          confirmDialogProp={this.state.confirmGroupAdminDialog}
          title={translate("DeleteGroupAdminConfirmation")}
          dismissDialog={this.dismissGroupAdminDialog.bind(this)}
          saveDialog={this.confirmGroupAdminDialog.bind(this)}
        />
        <ConfirmDialog
          confirmDialogProp={this.state.confirmGroupUserDialog}
          title={translate("DeleteUserFromGroupConfirmation")}
          dismissDialog={this.dismissGroupUserDialog.bind(this)}
          saveDialog={this.confirmGroupUserDialog.bind(this)}
        />
        <ConfirmDialog
          confirmDialogProp={this.state.confirmUserDialogCommandBar}
          title={translate("RemoveFromGroupQuestion")}
          dismissDialog={this.dismissUserDialogCommandBar.bind(this)}
          saveDialog={this.confirmUserDialogCommandBar.bind(this)}
        />
        <ConfirmDialog
          confirmDialogProp={this.state.confirmCourseAssignDialog}
          title={translate("UnsavedChangesLearningPathAssignment")}
          dismissDialog={this.dismissCourseAssignDialog.bind(this)}
          saveDialog={this.confirmCourseAssignDialog.bind(this)}
          primaryActionText={translate("SaveSmall")}
        />
        <ConfirmDialog
          confirmDialogProp={this.state.confirmLearningPathAssignDialog}
          title={translate("UnsavedChangesCoursesAssignment")}
          dismissDialog={this.dismissLearningPathAssignDialog.bind(this)}
          saveDialog={this.confirmLearningPathAssignDialog.bind(this)}
          primaryActionText={translate("SaveSmall")}
        />
        <ConfirmDialog
          confirmDialogProp={this.state.confirmUpdateAssignContentDialog}
          title={
            activeTab === "courses"
              ? translate("CourseAssignmentConfirmationMessage")
              : translate("LearningPathAssignmentConfirmationMessage")
          }
          dismissDialog={this.hideUpdateAssignContentConfirmation.bind(this)}
          saveDialog={this.SaveContent}
        />
        {showAddCoursePanel === true && (
          <Panel
            className="custom-panel"
            closeButtonAriaLabel="Close panel"
            isFooterAtBottom={true}
            isLightDismiss={true}
            onRenderHeader={this.panelHeader.bind(
              this,
              "AddSmall",
              "SelectContentToAssignGroup",
              "Dictionary"
            )}
            onRenderFooterContent={this.panelFooter.bind(
              this,
              this.closeAddCoursePanel
            )}
            isOpen={showAddCoursePanel}
            onDismiss={this.closeAddCoursePanel}
            onOuterClick={() => {}}
            type={PanelType.medium}
          >
            <Pivot
              headersOnly={true}
              linkSize={PivotLinkSize.large}
              selectedKey={activeTab}
              onLinkClick={this._OnCourseAssignTabClick}
              id="contentTabs"
              styles={CourseAssignTabStyles}
            >
              {panelLearningPaths.length > 0 && (
                <PivotItem
                  headerText={translate("LearningPathSectionText")}
                  itemKey="learningpaths"
                  ariaLabel="Learning Path"
                  headerButtonProps={{
                    "data-automation-id": "content-learning-paths-tab",
                  }}
                />
              )}
              <PivotItem
                headerText={translate("CourseSectionText")}
                itemKey="courses"
                ariaLabel="Courses"
                headerButtonProps={{
                  "data-automation-id": "content-courses-tab",
                }}
              />
            </Pivot>
            <div className="panel-content-assign ms-custom-grouplist">
              {activeTab === "courses" && (
                <GroupedList
                  items={panelcoursesList}
                  onRenderCell={this._onPanelRenderCell.bind(this)}
                  groupProps={{
                    onRenderHeader: this._onPanelRenderHeader.bind(this),
                  }}
                  obj={this.state}
                  groups={panelcategoriesList}
                  role="presentation"
                />
              )}
              {activeTab === "learningpaths" &&
                panelLearningPaths.map((learningPath, index) => {
                  return (
                    <div key={"GroupLearningPath_" + index}>
                      <span
                        className="ms-GroupedLPList-item ms-fontColor-neutralPrimary ms-font-m"
                        key={"GroupLearningPath_" + index}
                      >
                        <Checkbox
                          name={"GroupLearningPath_" + index}
                          ariaLabel={learningPath.name}
                          className="ms-custom-checkbox"
                          onChange={this.LearningPathSelectionChange.bind(this)}
                          key={"GroupLearningPath_" + index}
                          defaultChecked={learningPath.isSelected}
                        />
                        <span
                          role="button"
                          tabIndex={0}
                          onClick={() =>
                            this.ToggleLearningPathCollapse(learningPath)
                          }
                          aria-label={learningPath.name}
                          aria-pressed={learningPath.isCollapsed ? false : true}
                        >
                          <Icon
                            aria-label={translate("ToggleCollapse")}
                            iconName={
                              learningPath.isCollapsed
                                ? "ChevronUp"
                                : "ChevronDown"
                            }
                            className="ms-IconExample ms-fontSize-m group-custom-collapse"
                          />
                          <div className="group-learningpath-name">
                            <TooltipHost
                              content={learningPath.name}
                              calloutProps={{ gapSpace: 0 }}
                            >
                              {learningPath.name}
                            </TooltipHost>
                          </div>
                        </span>
                      </span>
                      {learningPath.isCollapsed === false && (
                        <GroupedList
                          items={learningPath.panelCourseList}
                          onRenderCell={this._onLearningPathCoursePanelRenderCell.bind(
                            this
                          )}
                          groupProps={{
                            onRenderHeader:
                              this._onLearningPathPanelRenderHeader.bind(this),
                          }}
                          obj={this.state}
                          groups={learningPath.panelCategoryList}
                          role="presentation"
                        />
                      )}
                    </div>
                  );
                })}
            </div>
          </Panel>
        )}
        {showRestricteCoursePanel == true && (
          <Panel
            className="custom-panel"
            closeButtonAriaLabel="Close panel"
            isFooterAtBottom={true}
            isLightDismiss={true}
            onRenderHeader={this.panelHeader.bind(
              this,
              "Allow",
              "SelectCoursesRelaventForGroup",
              "Dictionary"
            )}
            onRenderFooterContent={this.panelRestrictedCourseFooter.bind(
              this,
              this.closeAddRestrictedCoursePanel
            )}
            isOpen={showRestricteCoursePanel}
            onDismiss={this.closeAddRestrictedCoursePanel}
            type={PanelType.medium}
          >
            <div className="panel-content-mainbody ms-custom-grouplist">
              <GroupedList
                items={this.state.panelrestrictedcoursesList}
                onRenderCell={this._onPanelRenderRestrictedCell.bind(this)}
                groupProps={{
                  onRenderHeader: this._onPanelRenderHeader.bind(this),
                }}
                obj={this.state}
                groups={this.state.panelrestrictedcategoriesList}
                role="presentation"
              />
            </div>
          </Panel>
        )}
        {this.state.rulesPanel && (
          <>
            <Dialog
              hidden={!this.state.rulesPanel}
              onDismiss={this.closeRulesPanel}
              dialogContentProps={{
                type: DialogType.normal,
                title: translate("AutomaticEnrollments"),
              }}
              modalProps={{
                isBlocking: false,
                containerClassName: "ms-dialogMain600",
              }}
            >
				 { this.state.showRuleLoader ? 
				 <div className="ms-loading">
                  <Spinner />
                </div> :
				<>
				{
                this.state.rules.map((rule, index) => (
                  <AddRule
                    key={index}
                    ruleIdx={index + 1}
                    removeRule={this.removeRule}
                    rule={{
                      field: rule.Field,
                      fieldKey: rule.FieldKey,
                      expr: {
                        operator: rule.Expr.Operator,
                        operands: rule.Expr.Operands,
                      },
                    }}
                    rules={this.state.rules.map((i) => ({
                      field: i.Field,
                      fieldKey: i.FieldKey,
                      expr: {
                        operator: i.Expr.Operator,
                        operands: i.Expr.Operands,
                      },
                    }))}
                    options={this.state.dropdownOptions}
                    UpdateTags={this.UpdateTags}
                    updateOptions={this.updateOptions}
                  />
                )
				) }
              <div className="ms-btnAddRule">
                <DefaultButton
                  role="button"
                  ariaLabel="Add Rule"
                  text={`+ ${translate("AddRule")}`}
                  onClick={this.addRule}
                  disabled={
                    this.state.rules.length >= this.state.dropdownOptions.length
                  }
                  data-automation-id="add-rule-btn"
                />
              </div>
			  </>
			  }	
              <DialogFooter className="btn-custom-bgcolor">
                <DefaultButton
                  role="button"
				  disabled={this.state.showRuleLoader}
                  ariaLabel="Cancel"
                  onClick={this.closeRulesPanel}
                  text={translate("CancelSmall")}
                  data-automation-id="cancel-rules-btn"
                />
                <PrimaryButton
				  disabled={this.state.showRuleLoader}
                  role="button"
                  ariaLabel="Done"
                  className="ms-button-yellow"
                  text={translate("CEDone")}
                  onClick={this.saveUpdatedRules}
                  data-automation-id="submit-rules-btn"
                />
              </DialogFooter>
            </Dialog>
          </>
        )}
        <ConfirmDialog
          confirmDialogProp={this.state.confirmUserDialog}
          title={translate("RemoveFromGroupQuestion")}
          dismissDialog={this.dismissUsersDialog.bind(this)}
          saveDialog={this.confirmUserDialog.bind(this)}
        />
        {_isModal && (
          <ModalComponent
            enrolledItems={EnrolledItems}
            enrolledColumns={EnrolledColumns}
            reportCardData={ReportCardData}
            isModal={_isModal}
            id={ModalId}
            dismissModal={this._closeModal.bind(this)}
            modalHeaderHeight={modalHeaderHeight}
            translate={translate}
          />
        )}

        <ConfirmDialog
          confirmDialogProp={this.state.confirmSendDialog}
          title={dialogMessage}
          dismissDialog={this.dismissAnnounceDialog.bind(this)}
          saveDialog={this.SendNotificationClick.bind(this)}
        />
        <SendAnnouncement
          isOpen={showNotificationPanel}
          onDismiss={this.manageNotificationClose.bind(this)}
          panelHeader={this.panelHeader.bind(
            this,
            "Sendannouncement",
            "AnnouceDescription",
            ""
          )}
          pickerItems={_testTags}
          pastAnnouncements={pastAnnouncements}
          ShowMoreClick={this.ShowMoreNotificationsClick.bind(this)}
          SendClick={this.confirmAnnouceDialog.bind(this)}
          translate={translate}
        />
      </div>
    );
  }

  _onRenderCell(nestingDepth, item, itemIndex) {
    return (
      <div
        className="ms-GroupedList-item ms-fontColor-neutralPrimary ms-font-m course-pos-level1"
        data-selection-index={item.CourseIdKey}
        role="group"
      >
        <span key={item.CourseIdKey}>{item.CourseName}</span>
        <span
          className="pull-right"
          key={item.CourseIdKey + "-" + item.CoursePriority}
        >
          {item.CoursePriority}
        </span>
      </div>
    );
  }

  _onSelectCourse = (e, item) => {
    this.state.selectedCourseId = item.key;
    this.state.searchValue = null;
    let that = this;
    if (item.key == -1) {
      getLearnerPerformanceDataInGroup(
        this.state.groupId.GroupId,
        0,
        PageLImit,
        this.props.translate,
        function (items, data) {
          that.setState({
            Items: items,
            nextPageLink: data.NextPageLink,
            refreshContent: true,
            totalUsers: data.TotalUsers,
          });
        }
      );
    } else {
      getCourseFilteredAnalyticsForGroup(
        this.state.selectedCourseId,
        this.state.groupId.GroupId,
        0,
        PageLImit,
        this.props.translate,
        function (items, data) {
          that.setState({
            Items: items,
            averageGroupCompletionPercentage:
              data.AverageGroupCompletionPercentage,
            nextPageLink: data.NextPageLink,
            refreshContent: true,
            totalUsers: data.TotalUsers,
          });
        }
      );
    }
  };

  _onSearch(val) {
    var that = this;
    this.setState({ searchValue: val });
    trackEvent({
      name: IEventNames.userSearchChange,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.search,
      metadata: { searchValue: val },
    });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      this.setState({ isLoading: true });
      getSearchBox(
        this.state.selectedCourseId,
        val,
        this.state.groupId.GroupId,
        0,
        PageLImit,
        this.props.translate,
        function (data) {
          that.setState({
            Items: data,
            nextPageLink: data.NextPageLink,
            refreshContent: true,
            totalUsers: data.TotalUsers,
            searchValue: val,
            isLoading: false,
          });
        },
        () => {
          this.setState({ isLoading: false });
        }
      );
    } else {
      Alert.error(this.props.translate("EnterThreeCharacters"));
    }
  }

  _onchangeSearch(val) {
    var that = this;
    this.setState({ searchValue: val });
    if (val == "" || val == undefined) {
      this.setState({ isLoading: true });
      if (this.state.selectedCourseId == -1) {
        getLearnerPerformanceDataInGroup(
          this.state.groupId.GroupId,
          0,
          PageLImit,
          this.props.translate,
          function (items, data) {
            that.setState({
              Items: items,
              nextPageLink: data.NextPageLink,
              refreshContent: true,
              totalUsers: data.TotalUsers,
              searchValue: val,
              isLoading: false,
            });
          },
          () => {
            that.setState({ isLoading: false });
          }
        );
      } else {
        getCourseFilteredAnalyticsForGroup(
          this.state.selectedCourseId,
          this.state.groupId.GroupId,
          0,
          PageLImit,
          this.props.translate,
          function (items, data) {
            that.setState({
              Items: items,
              averageGroupCompletionPercentage:
                data.AverageGroupCompletionPercentage,
              nextPageLink: data.NextPageLink,
              refreshContent: true,
              totalUsers: data.TotalUsers,
              searchValue: val,
              isLoading: false,
            });
          },
          () => {
            that.setState({ isLoading: false });
          }
        );
      }
    }
  }

  _onRenderHeader(props) {
    const toggleCollapse = () => {
      props.onToggleCollapse(props.group);
    };

    return (
      <Link
        role="button"
        onClick={toggleCollapse}
        aria-label={props.group.name}
        aria-pressed={props.group.isCollapsed ? false : true}
      >
        <Icon
          aria-label={this.props.translate("ToggleCollapse")}
          iconName={props.group.isCollapsed ? "ChevronUp" : "ChevronDown"}
          className="ms-IconExample ms-fontSize-m course-pos-level0"
        />
        {props.group.name}
      </Link>
    );
  }
  panelHeader(title, itemName, iconName) {
    const { translate } = this.props;
    return (
      <div className="panel-header ms-fontColor-white">
        <Icon
          iconName={iconName}
          className="ms-fontSize-su pull-left"
          aria-label={translate("PanelHeader")}
        />
        <h2 className="ms-fontSize-xl ms-fontWeight-semilight">
          {translate(title)}
        </h2>
        <h3 className="ms-fontSize-l ms-fontWeight-semibold">
          {translate(itemName)}
        </h3>
      </div>
    );
  }
  showUpdateAssignContentConfirmation() {
    this.setState({ confirmUpdateAssignContentDialog: false });
  }
  hideUpdateAssignContentConfirmation() {
    this.setState({ confirmUpdateAssignContentDialog: true });
  }
  panelFooter(dismiss) {
    const { translate } = this.props;
    return (
      <div className="ms-textAlignRight btn-custom-bgcolor">
        <DefaultButton
          role="button"
          onClick={this.cancelContentChange}
          ariaLabel={translate("CancelSmall")}
          data-automation-id="content-cancel-btn"
        >
          {translate("CancelSmall")}
        </DefaultButton>
        <PrimaryButton
          role="button"
          className="ms-button-yellow"
          onClick={this.showUpdateAssignContentConfirmation}
          ariaLabel={translate("CEDone")}
          data-automation-id="content-save-btn"
        >
          {translate("CEDone")}
        </PrimaryButton>
      </div>
    );
  }
  panelRestrictedCourseFooter(dismiss) {
    const { translate } = this.props;
    return (
      <div className="ms-textAlignRight btn-custom-bgcolor">
        <DefaultButton
          role="button"
          onClick={dismiss}
          ariaLabel={translate("CancelSmall")}
        >
          {translate("CancelSmall")}
        </DefaultButton>
        <PrimaryButton
          role="button"
          className="ms-button-yellow"
          data-automation-id = "relevant-course-done-btn"
          onClick={this.SaveRestrictedCourse}
          ariaLabel={translate("CEDone")}
        >
          {translate("CEDone")}
        </PrimaryButton>
      </div>
    );
  }
  rulePanelFooter(dismiss) {
    const { translate } = this.props;
    return (
      <div className="ms-textAlignRight btn-custom-bgcolor">
        <PrimaryButton
          role="button"
          className="ms-button-yellow"
          onClick={dismiss}
          ariaLabel={translate("CEDone")}
        >
          {translate("CEDone")}
        </PrimaryButton>
      </div>
    );
  }
  SaveContent() {
    if (this.state.activeTab === "courses") {
      updateCoursesinGroupAjax(
        this.state.groupId.GroupId,
        this,
        _selectedCourseItems,
        _courseItemsPriority,
        _deselectedCourseItems,
        true
      );
    } else {
      this.calculateLearningPathDelta();
      upsertLearningPathCourses(
        this,
        this.state.groupId.GroupId,
        _learningPathDelta,
        true
      );
    }
  }
  cancelContentChange() {
    getLearningPathCourseList(this.props.groupId.GroupId, this);
    this.closeAddCoursePanel();
  }

  SaveRestrictedCourse() {
    updateRestrictedCoursesinGroupAjax(
      this.state.groupId.GroupId,
      this,
      _selectedRestrictedCourseItems,
      _deselectedRestrictedCourseItems
    );
  }
  _onPanelRenderCell(nestingDepth, item, itemIndex) {
    const { translate } = this.props;
    let { learningPathCourseIdMap, panelcoursesList } = this.state;
    let panelCourseIndex = panelcoursesList.findIndex((courseItem) => {
      return item.CourseIdKey === courseItem.CourseIdKey;
    });
    const Divchange = (ev, isChecked) => {
      if (isChecked) {
        _selectedCourseItems.push({
          key: ev.currentTarget.name,
        });
        if (_deselectedCourseItems.length > 0) {
          var deindex = _deselectedCourseItems.findIndex((item) => {
            return item.key === ev.currentTarget.name;
          });
          if (deindex != -1) {
            _deselectedCourseItems.splice(deindex, 1);
          }
        }
      } else if (!isChecked) {
        if (_selectedCourseItems.length > 0) {
          var index = _selectedCourseItems.findIndex((item) => {
            return item.key === ev.currentTarget.name;
          });
          if (index != -1) {
            _selectedCourseItems.splice(index, 1);
          }
        }
        _deselectedCourseItems.push({
          key: ev.currentTarget.name,
        });
      }
    };

    const prioritySelectionChange = (ev, item) => {
      let courseId = item.key.substring(0, item.key.lastIndexOf("-"));
      _courseItemsPriority[courseId] = item.text;
      let i;
      let courseList = this.state.panelcoursesList;
      for (i in courseList) {
        if (courseList[i].CourseIdKey == courseId) {
          courseList[i].CoursePriority = item.text;
          this.setState({ panelcoursesList: courseList });
          break;
        }
      }

      if (this.state.panelcoursesList[i].IsSelected) {
        _selectedCourseItems.push({
          key: courseId,
        });
      }
    };

    const uniqueId = item.CourseIdKey + "-" + item.ParentId;
    let optionList = [
      { key: item.CourseIdKey + "-Default", text: translate("Default") },
      { key: item.CourseIdKey + "-Optional", text: translate("Optional") },
      {
        key: item.CourseIdKey + "-Recommended",
        text: translate("Recommended"),
      },
      { key: item.CourseIdKey + "-Required", text: translate("Required") },
    ];
    return (
      <div data-selection-index={uniqueId} key={uniqueId}>
        <span
          className="ms-GroupedList-item ms-fontColor-neutralPrimary ms-font-m"
          key={uniqueId}
        >
          <Checkbox
            name={item.CourseIdKey}
            ariaLabel={item.CourseName}
            className="ms-custom-checkbox"
            onChange={Divchange}
            key={uniqueId}
            defaultChecked={item.IsSelected}
            disabled={learningPathCourseIdMap[item.CourseIdKey] === true}
          />
          <div className="group-assign-course-wrapper">
            <div className="group-assign-course-text">
              <TooltipHost
                content={item.CourseName}
                directionalHint={DirectionalHint.bottomLeftEdge}
                calloutProps={{ gapSpace: 0 }}
              >
                {item.CourseName}
              </TooltipHost>
            </div>
            {learningPathCourseIdMap[item.CourseIdKey] && (
              <span className="course-block-info">
                <TooltipHost
                  content={translate(
                    "ErrorCourseAlreadyAssignedThroughLearningPath"
                  )}
                  calloutProps={{ gapSpace: 0 }}
                >
                  <Icon
                    ariaLabel="Info"
                    iconName="Info"
                    className="ms-IconExample ms-fontSize-m"
                  />
                </TooltipHost>
              </span>
            )}
          </div>
          {window.enablePriorityForCourse && (
            <Dropdown
              options={optionList}
              defaultSelectedKey={
                item.CoursePriority
                  ? item.CourseIdKey + "-" + item.CoursePriority
                  : optionList[0].key
              }
              ariaLabel="Course priority dropdown"
              className="pull-right"
              onChange={prioritySelectionChange}
              styles={courseDropdownStyle}
            />
          )}
        </span>
      </div>
    );
  }
  _onPanelRenderRestrictedCell(nestingDepth, item, itemIndex) {
    const Divchange = (ev, isChecked) => {
      if (isChecked) {
        _selectedRestrictedCourseItems.push({
          key: ev.currentTarget.name,
        });
        if (_deselectedRestrictedCourseItems.length > 0) {
          var deindex = _deselectedRestrictedCourseItems.findIndex((item) => {
            return item.key === ev.currentTarget.name;
          });
          if (deindex != -1) {
            _deselectedRestrictedCourseItems.splice(deindex, 1);
          }
        }
      } else if (!isChecked) {
        if (_selectedRestrictedCourseItems.length > 0) {
          var index = _selectedRestrictedCourseItems.findIndex((item) => {
            return item.key === ev.currentTarget.name;
          });
          if (index != -1) {
            _selectedRestrictedCourseItems.splice(index, 1);
          }
        }
        _deselectedRestrictedCourseItems.push({
          key: ev.currentTarget.name,
        });
      }
    };
    const uniqueId = item.CourseIdKey + "-" + item.ParentId;
    return (
      <div data-selection-index={uniqueId} key={uniqueId}>
        <span
          className="ms-GroupedList-item ms-fontColor-neutralPrimary ms-font-m"
          key={uniqueId}
        >
          <Checkbox
            name={item.CourseIdKey}
            ariaLabel={item.CourseName}
            className="ms-custom-checkbox"
            onChange={Divchange}
            key={uniqueId}
            inputProps={{
              "data-automation-id": `relevant-course-checkbox-${uniqueId}`,
            }}
            defaultChecked={item.IsSelected}
          />
          <div className="group-assign-course-text">
            <TooltipHost
              content={item.CourseName}
              calloutProps={{ gapSpace: 0 }}
            >
              {item.CourseName}
            </TooltipHost>
          </div>
        </span>
      </div>
    );
  }

  _onPanelRenderHeader(props) {
    const { translate } = this.props;
    const toggleCollapse = () => {
      props.onToggleCollapse(props.group);
    };
    return props.group.count !== 0 ? (
      <div data-selection-index={props.group.key} key={props.group.key}>
        <Link
          role="button"
          onClick={toggleCollapse}
          aria-label={props.group.name}
          aria-pressed={props.group.isCollapsed ? false : true}
        >
          <Icon
            aria-label={translate("ToggleCollapse")}
            iconName={props.group.isCollapsed ? "ChevronUp" : "ChevronDown"}
            className="ms-IconExample ms-fontSize-m"
          />
          <div className="learningpath-category-title">
            <TooltipHost
              content={props.group.name}
              calloutProps={{ gapSpace: 0 }}
            >
              {props.group.name}
            </TooltipHost>
          </div>
        </Link>
      </div>
    ) : undefined;
  }
  _RenderHeaderActions(groupType) {
    const { translate } = this.props;
    return isMsTeams ? (
      <div className="user-button-group">
        <TooltipHost
          content={translate("SyncUsers")}
          calloutProps={{ gapSpace: 0 }}
        >
          <div>
            {this.state.disableSyncButton ? (
              <Spinner size={SpinnerSize.large} />
            ) : (
              <IconButton
                role="button"
                disabled={this.state.disableSyncButton}
                className="icon-rounded"
                iconProps={{ iconName: "users-sync" }}
                ariaLabel={translate("SyncUsers")}
                onClick={this.syncUsersTeamsGroup}
                data-automation-id="users-sync-btn"
              />
            )}
          </div>
        </TooltipHost>
      </div>
    ) : (
      <div className="user-button-group">
        <TooltipHost content={translate("More")} calloutProps={{ gapSpace: 0 }}>
          <IconButton
            className="icon-more icon-rounded"
            iconProps={{ iconName: "More" }}
            ariaLabel={translate("More")}
            menuProps={{
              shouldFocusOnMount: true,
              className: "ms-sidebar-callout",
              items: [
                {
                  key: "manage",
                  iconProps: {
                    iconName: "Badge",
                  },
                  ariaLabel: translate("ManageAdmin"),
                  name: translate("ManageAdmin"),
                  onClick: (e) =>
                    this.props.manageAdmin(null, this.props.groupId),
                  "data-automation-id": "manage-admin-menu",
                },
                {
                  key: "editgroup",
                  iconProps: {
                    iconName: "Edit",
                  },
                  ariaLabel: translate("EditGroupDetails"),
                  name: translate("EditGroupDetails"),
                  onClick: () => this.props.editGroup(this.props.groupId),
                  "data-automation-id": "edit-group-menu",
                },
                {
                  key: "delete",
                  iconProps: {
                    iconName: "Delete",
                  },
                  ariaLabel: translate("DeleteGroup"),
                  name: translate("DeleteGroup"),
                  onClick: () => this.props.deleteGroup(this.props.groupId),
                  "data-automation-id": "delete-group-menu",
                },
              ],
            }}
          />
        </TooltipHost>
      </div>
    );
  }
}

export default UsersEditor;
