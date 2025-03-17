import React, { useState, useEffect } from 'react';
import { withLocalize } from 'react-localize-redux';
import SideNavbar from './../common/sideNavbarComponent.jsx';
import CourseEditor from './courseeditorComponent.jsx';
import { BrowserRouter as Router, Route } from "react-router-dom";
import { Dialog, DialogType, DialogFooter } from 'office-ui-fabric-react/lib/Dialog';
import { PrimaryButton, DefaultButton } from 'office-ui-fabric-react/lib/Button';
import { ChoiceGroup } from 'office-ui-fabric-react/lib/ChoiceGroup';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { Panel, PanelType } from 'office-ui-fabric-react/lib/Panel';
import { Label } from 'office-ui-fabric-react/lib/Label';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import { Dropdown, ResponsiveMode, Text, Link, IconButton } from '@fluentui/react';
import { DetailsList, DetailsListLayoutMode, SelectionMode } from 'office-ui-fabric-react/lib/DetailsList';
import FileUpload from '../utilities/fileUploadComponent.jsx';
import {
  AddCategory,
  GetL2sAndL3sForAdmin,
  UpdateCategory,
  RemoveCategory,
  ShowCategoryAnalytics,
  OnBulkContentUploadClicked,
  getCategoryLanguages,
  createUpdateObject,
  getLanguagesToAdd,
  fetchLanguagesEnabled,
} from "../utilities/categoryhelper.jsx";
import { AddCourse, UpdateCourse, RemoveCourse, ShowCourseAnalytics, fetchChildCourses, formatLanguageCode } from '../utilities/courseHelper.jsx';
import { fetchAllTemplates } from '../utilities/CertificateHelper';
import CalloutCommandBar from './calloutCommandBar.jsx';
import { getSearchBox, AddCourseUser, ManageCourse, RemoveCourseUser, RemoveCourseAdmin, AddCourseAdmin, DownloadCourseUsers, SaveCourseUser, GetCourseGroups } from '../utilities/managecoursehelper.jsx';
import { getAdminColumns, getUserColumns, getGroupColumns } from '../utilities/commonContentHelper.jsx';
import { GetCategoryAdmins, RemoveCategoryAdmin, AddCategoryAdmin } from '../utilities/managecategoryhelper.jsx';
import { Checkbox } from 'office-ui-fabric-react/lib/Checkbox';
import ConfirmDialog from './../common/ConfirmDialog.jsx';
import { validateIdpContact, _sortItems, adminContactErrorMessage, getUpdatedItemsAndColumnsAfterSort } from '../utilities/commonhelper.jsx';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react/lib/Spinner';
import ContentUsersPanel from './contentUsersPanel.jsx';
import Alert from 'react-s-alert';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { OverlayProgressBanner } from './OverlayProgressBanner.jsx';
import BulkUploadPanel from '../common/BulkUploadPanel.jsx';
import ErrorBoundary from '../utilities/ErrorBoundary.jsx';
import { fetchOrganizationsForAdmin } from '../utilities/OrganizationAdminHelper';
import streamSaver from 'StreamSaver';
import * as constants from './../utilities/constants.jsx';
import { IsWebUrlValid } from '../utilities/courseContentHelper.jsx'
import LanguageSelectDropdown from '../utilities/LanguageSelect';
import Marketplace from './marketPlace';
import AddOrImportCourses from './addOrImportCourses';
import { ImportCourseFromMarketPlace } from '../utilities/MarketplaceHelper';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';
import { fetchLanguageOptions, getLearningPathData, getLearningPathLanguages } from '../utilities/learningPathHelper';

//resource constants - start
const {
  maxthumbnailsize,
  supportedThumbnailsArray,
  supportedThumbnails,
  SuperAdministrator,
  Administrator,
  Instructor,
  CollegeMap,
  CourseMap,
  LanguagesSupported,
  isMultiOrgDeployment,
  isGlobalContentEnabled,
  isOfflineCloud 
} = window;
//resource constants - end
let _items = [];
let _useritems = [];
let selectedItem = '';
let selectedFlag = '';
let selectedCategoryId = '';
let selectedCourseId = '';
const PageLImit = 1000;
var interval = null;
const languageKeys = Object.keys(LanguagesSupported);
let caseModifiedLanguages = {};
languageKeys.forEach(obj => {
  caseModifiedLanguages[obj.toLowerCase()] = LanguagesSupported[obj];
});

const initialCourseFormValidation = {
  Name: true,
  ContentLanguage: true
};
class Courses extends React.Component {
  constructor(props) {
    super(props);
    this.timer = null;
    this.usersSearchTimer = null;
    this.editCategoryInitialOrganizationId = null;
    this.state = {
      certificateTemplates: [
        constants.AppConfig.systemDefaultTemplate
      ],
      organizationsForAdmin: [],
      usersCount: 0,
      adminCount: 0,
      categories: [],
      currentCategory: {},
      showEditPanel: false,
      courses: [],
      parentToChildMap: new Map(),
      childToParentMap: new Map(),
      categoryId: 0,
      hideDialog: true,
      errormessage: '',
      activecategory: {},
      activecourse: {},
      enrollmentType: 2,
      courseId: this.props.match.params.courseId,
      showAdminPanel: false,
      showUserPanel: false,
      items: _items,
      columns: [],
      userItems: _useritems,
      userColumns: [],
      isOpenAddAdmin: false,
      isOpenAddUser: false,
      Users: [],
      Admins: [],
      refreshContent: false,
      firstName: '',
      lastName: '',
      contact: '',
      activecategoryname: '',
      activecoursename: '',
      activecoursedescription: '',
      headertitle: '',
      activeFlag: '',
      idps: window.idpType,
      currentUserRole: '',
      confirmAdminDialog: true,
      confirmUserDialog: true,
      confirmCourseDialog: true,
      autoEnrolled: false,
      nextPageLink: null,
      currentPage: 0,
      bulkUploadActive: false,
      bulkUploadProgress: 0,
      bulkUploadLevel: '',
      courseFiles: [],
      lessonFiles: [],
      zipUploadError: undefined,
      zipUploadLoading: false,
      zipUploadSuccess: undefined,
      isEditCourse: false,
      isEditCategory: false,
      intervalcount: 0,
      disableCategoriesBtn: true,
      loading: true,
      existingCourseLanguages: [],
      courseLanguageOptions: [],
      currentCourse: null,
      formValidation: { ...initialCourseFormValidation },
      courseFormStatus: {},
      deleteParentCourseId: null,
      isSearchLoading: false,
      searchValue: '',
      isDownloadDisabled: false,
      courseGroups: [],
      groupColumns: [],
      showMarketPlace: false,
      categoryForImport: null,
      categorForMarketplace: null,
      showOrganizationChangeWarning: false,
      disableOfflineSync:false,
      isParentCourse:false,
      disableParentOfflineSync:false,
      orgSupportedLanguages: []
    }
    this.collapseClick = this.collapseClick.bind(this);
    this._showCategory = this._showCategory.bind(this);
    this._closeCategory = this._closeCategory.bind(this);
    this.CreateCategory = this.CreateCategory.bind(this);
    this.EditCategory = this.EditCategory.bind(this);
    this.DeleteCategory = this.DeleteCategory.bind(this);
    this._showCourse = this._showCourse.bind(this);
    this._closeCourse = this._closeCourse.bind(this);
    this.CreateCourse = this.CreateCourse.bind(this);
    this._onChange = this._onChange.bind(this);
    this.DeleteCourse = this.DeleteCourse.bind(this);
    this.EditCourse = this.EditCourse.bind(this);
    this.manageAdminPanel = this.manageAdminPanel.bind(this);
    this.manageAdminClosePanel = this.manageAdminClosePanel.bind(this);
    this.DeleteAdmin = this.DeleteAdmin.bind(this);
    this.DeleteUser = this.DeleteUser.bind(this);
    this._onColumnClick = this._onColumnClick.bind(this);
    this._onUserColumnClick = this._onUserColumnClick.bind(this);
    this.getUserData = this.getUserData.bind(this);
    this.getAdminData = this.getAdminData.bind(this);
    this.getCategoryAdminData = this.getCategoryAdminData.bind(this);
    this.getAdminContactErrorMessage = this.getAdminContactErrorMessage.bind(this);
    this.getFirstNameErrorMessage = this.getFirstNameErrorMessage.bind(this);
    this.getLastNameErrorMessage = this.getLastNameErrorMessage.bind(this);
    this.downloadUserData = this.downloadUserData.bind(this);
    this.importUserData = this.importUserData.bind(this);
    this._onChkCertChange = this._onChkCertChange.bind(this);
    this._onChkSeqLearnChange = this._onChkSeqLearnChange.bind(this);
    this.manageUserPanel = this.manageUserPanel.bind(this);
    this.CourseAnalytics = this.CourseAnalytics.bind(this);
    this.CategoryAnalytics = this.CategoryAnalytics.bind(this);
    this.handleBulkUpload = this.handleBulkUpload.bind(this);
    this._OnSelectFile = this._OnSelectFile.bind(this);
    this.BulkUploadCategories = this.BulkUploadCategories.bind(this);
    this.BulkUploadCourses = this.BulkUploadCourses.bind(this);
    this.BulkUploadCourseItems = this.BulkUploadCourseItems.bind(this);
    this.OnExportCoursesClicked = this.OnExportCoursesClicked.bind(this);
    this.OnExportCategoryClicked = this.OnExportCategoryClicked.bind(this);
    this.changeDisabledButton = this.changeDisabledButton.bind(this);
    this.OnCategoryTitle = this.OnCategoryTitle.bind(this);
    this.onRenderTooltipContent = this.onRenderTooltipContent.bind(this);
    this.onTemplateChange = this.onTemplateChange.bind(this);
    this.onCategoryOrganizationChange = this.onCategoryOrganizationChange.bind(this);
    this._onChkFeedbackFormChange = this._onChkFeedbackFormChange.bind(this);
    this.onFeedbackFormChange = this.onFeedbackFormChange.bind(this);
    this.onRenderDescription = this.onRenderDescription.bind(this);
    this.enableDownload = this.enableDownload.bind(this);
    this.getOrgSupportedLanguages = this.getOrgSupportedLanguages.bind(this);
    this._onGroupColumnClick = this._onGroupColumnClick.bind(this);
    this.courseNameInputRef = React.createRef();
  }

  updateExistingCourseLanguages = (childLanguages) => {
    const existingLanguages = childLanguages.map(item => item.ContentLanguage);
    this.setState({
      existingCourseLanguages: [...existingLanguages],
    });
  };

  addOrUploadCourse = (category) => {
    const { categoryForImport } = this.state;
    if(!categoryForImport || (category.Id != categoryForImport.Id)) {
      this.setState({ categoryForImport: { ...category } });
    }
  }

  showMarketPlaceDialog = (category) => {
    this.setState({
      showMarketPlace: true,
      categorForMarketplace: category ? {
        ...category,
        key: category.Id,
        text: getLearningPathData(category, this.props.selectedLanguage, 'Names'),
      } : null
    });
  }

  closeMarketPlace = () => {
    this.setState({
      showMarketPlace: false,
      categorForMarketplace: null
    });
  }

  getAvailableLanguages = () => {
    const {activecourse, existingCourseLanguages, orgSupportedLanguages , currentCourse} = this.state;
    let courseLangList = [];
    let remainingTranslation = orgSupportedLanguages;
    const sourceList = [...existingCourseLanguages];
    sourceList.push((activecourse.Id === activecourse.ParentCourseId) ? activecourse.ContentLanguage : currentCourse.ContentLanguage);
    (sourceList).map((langKey)=>{
      const existedLangKey = formatLanguageCode(langKey);
      remainingTranslation = remainingTranslation?.replace?.(existedLangKey,'');
    })
    courseLangList = remainingTranslation ? (remainingTranslation.split(';').filter(item=> item)) : []
    return courseLangList;
  };

  fetchCourseLanguages = () => {
    const { isEditCourse, activecourse } = this.state;
    let languagesEnabled =  (isEditCourse) ?  [...this.getAvailableLanguages(), formatLanguageCode(activecourse?.ContentLanguage)] : this.getAvailableLanguages()
    return (languagesEnabled || []).map((item) => {
      const lowerCaseItem = item.toLowerCase();
      let isAvailable = false;
      if (isEditCourse || activecourse?.ParentCourseId != 0) {
        isAvailable =  (lowerCaseItem === activecourse?.ContentLanguage);
      }
      return {
        key: lowerCaseItem,
        text: caseModifiedLanguages[lowerCaseItem],
        disabled: !!isAvailable,
      };
    });
  };

  GetChildCourses = (courseId) => {
    var coursedata = fetchChildCourses(courseId);
    var coursecontent = coursedata.getJsonDOM();
    return coursecontent ? coursecontent : [];
  };

  componentDidUpdate(prevProps, prevState) {
    if ((prevState.Admins != null && this.state.Admins != null) && prevState.Admins.length != this.state.Admins.length || this.state.refreshContent == true) {
      _items = [];
      let name = '';
      let isDelete = '';
      for (let i = 0; i < this.state.Admins.length; i++) {
        if (this.checkAdmin(this.state.Admins[i])) {
          isDelete = true;
        } else {
          isDelete = false;
        }
        _items.push({
          key: this.state.Admins[i].Id,
          roleType: this.state.Admins[i].RoleType,
          roleName: this.state.Admins[i].RoleName,
          contact: this.state.Admins[i].AdminEmailId,
          date: moment.utc(this.state.Admins[i].AddedDate).local().format('MM/DD/YYYY'),
          isEnableDelete: isDelete
        });
      }
      _items = _sortItems(_items, 'name');

      this.setState({
        items: _items,
        refreshContent: false
      });
    }
    if ((prevState.Users != null && this.state.Users != null) && prevState.Users.length != this.state.Users.length || this.state.refreshContent == true) {
      _useritems = [];
      for (let i = 0; i < this.state.Users.length; i++) {
        let fName = this.state.Users[i].FirstName == null ? "" : this.state.Users[i].FirstName;
        let lName = this.state.Users[i].LastName == null ? "" : this.state.Users[i].LastName;
        let name = !(fName.trim() && lName.trim()) ? this.props.translate('NotAvailable') : fName + ' ' + lName;
        _useritems.push({
          key: this.state.Users[i].Id,
          name: name,
          contact: this.state.Users[i].EmailAddress,
          date: moment.utc(this.state.Users[i].CreatedDateTime).local().format('MM/DD/YYYY')
        });
      }
      this.setState({
        userItems: _useritems,
        refreshContent: false
      });
    }
  }

  updateSelectedCourse = (course) => {
    this.setState({
      currentCourse: course,
      courseId: course.Id,
      categoryForImport: null
    });
    this.props.history.push(`/course/${course.Id}`)
  }

  async componentDidMount() {
    const currentCategory = this.props.match.params.categoryId || 0;
    GetL2sAndL3sForAdmin(this, 0, !!currentCategory);
    const organizationsForAdminResponse = await fetchOrganizationsForAdmin().then(res => res.map(d => ({ key: d.id, text: d.name })));
    const organizationsForAdmin = organizationsForAdminResponse || [];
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
  onRenderOfflineSyncTooltip(translate,isParentCourse,disableParentOfflineSync,disableChildOffilieSync) {
    return (
      <div className="custom-Tooltip">
        <Icon iconName="Info" className="Icon-Info" />
        <span>{isParentCourse && disableParentOfflineSync?
        (translate('OfflineCourseSyncDisableParentToolTip')): disableChildOffilieSync?
        (translate('OfflineCourseSyncDisableChildToolTip')):
        (translate('OfflineCourseSyncToolTip'))}</span>
      </div>
    );
  }

  collapseClick(selectedcategoryId) {
    this.setState({
      categoryId: this.state.categoryId == selectedcategoryId ? 0 : selectedcategoryId
    });
  }
  importUserData(files, childContext) {
    var that = this;
    var fileRef = files[0];
    var currentCourseId = this.state.courseId;
    SaveCourseUser(this.state.courseId, fileRef, function (res) {
      that.setState({
        Users: res.adminModel.Users,
        Admins: res.adminModel.Admins,
        currentUserRole: res.currentUserRole,
        refreshContent: true,
        courseId: currentCourseId,
        usersCount: res.adminModel.TotalUsers,
        adminCount: res.adminModel.TotalAdmins,
        nextPageLink: res.adminModel.NextPageLink
      });
    }, childContext, this.props.translate);
  }
  getUserData(uContact, childContext) {
    var that = this;
    var currentCourseId = this.state.courseId;
    if ($.trim(uContact).length == 0) {
      return false;
    }
    this.setState({

      contact: uContact
    })
    if (validateIdpContact(uContact, true, this.props.translate)) {
      if (childContext != null) {
        childContext.setState({
          isOpenfisrtCallout: false,
          isOpensecondCallout: false,
          isOpenthirdCallout: false,
          contact: ''
        });
      }
      AddCourseUser(this.state.courseId, uContact, function (res) {
        that.setState({
          Users: res.adminModel.Users,
          Admins: res.adminModel.Admins,
          currentUserRole: res.currentUserRole,
          refreshContent: true,
          courseId: currentCourseId,
          usersCount: res.adminModel.TotalUsers,
          adminCount: res.adminModel.TotalAdmins,
          nextPageLink: res.adminModel.NextPageLink
        });
      }, childContext, this.props.translate);
    }
  }
  getCategoryAdminData(uContact, childContext) {
    var that = this;
    var currentCourseId = this.state.courseId;
    if ($.trim(uContact).length == 0) {
      $("." + childContext.refs.txtContact.props.className).focus();
      return false;
    }
    this.setState({
      contact: uContact
    })

    if (this.state.activeFlag == 'course' && validateIdpContact(uContact, true, this.props.translate)) {
      if (childContext != null) {
        childContext.setState({
          isOpenfisrtCallout: false,
          isOpensecondCallout: false,
          contact: ''
        });
      }
      trackEvent({
        name: IEventNames.addCourseAdministratorClick,
        pageName: IEventPages.content,
        eventType: IEventTypes.click,
        metadata: { course_id: this.state.courseId }
      });
      AddCourseAdmin(this.state.courseId, uContact, function (res) {
        that.setState({
          Users: res.adminModel.Users,
          Admins: res.adminModel.Admins,
          currentUserRole: res.currentUserRole,
          refreshContent: true,
          courseId: currentCourseId,
          usersCount: res.adminModel.TotalUsers,
          adminCount: res.adminModel.TotalAdmins,
          nextPageLink: res.adminModel.NextPageLink
        });
      }, childContext, this.props.translate);
    }
    else if (this.state.activeFlag == 'category' && validateIdpContact(uContact, true, this.props.translate)) {
      if (childContext != null) {
        childContext.setState({
          isOpenfisrtCallout: false,
          contact: ''
        });
      }
      trackEvent({
        name: IEventNames.addCategoryAdministratorClick,
        pageName: IEventPages.content,
        eventType: IEventTypes.click,
        metadata: { category_id: this.state.categoryId }
      });
      AddCategoryAdmin(this.state.categoryId, uContact, this, childContext);

    }
  }
  getAdminData(uContact, childContext) {
    var that = this;
    this.setState({
      contact: uContact,
      isOpenAddAdmin: false
    })
    if (validateIdpContact(uContact, true, this.props.translate)) {
      if (childContext != null) {
        childContext.setState({
          isOpenfisrtCallout: false,
          contact: ''
        });
      }
      AddCourseAdmin(this.state.courseId, uContact, function (res) {
        that.setState({
          Users: res.adminModel.Users,
          Admins: res.adminModel.Admins,
          currentUserRole: res.currentUserRole,
          refreshContent: true,
          courseId: courseId,
          usersCount: res.adminModel.TotalUsers,
          adminCount: res.adminModel.TotalAdmins,
          nextPageLink: res.adminModel.NextPageLink
        });
      }, childContext, this.props.translate);
    }
  }
  dismissDialog() {
    this.setState({ confirmAdminDialog: true });
  }
  confirmDialog() {
    var that = this;
    var currentCourseId = this.state.courseId
    this.setState({ confirmAdminDialog: true });
    if (selectedFlag == 'course') {
      trackEvent({
        name: IEventNames.deleteCourseAdministratorClick,
        pageName: IEventPages.content,
        eventType: IEventTypes.click,
        metadata: { course_id: this.state.courseId }
      });
      RemoveCourseAdmin(this.state.courseId, 
        selectedItem.key, 
        this.props.translate, 
        function (res) {
          that.setState({
            Users: res.adminModel.Users,
            Admins: res.adminModel.Admins,
            currentUserRole: res.currentUserRole,
            refreshContent: true,
            courseId: currentCourseId,
            usersCount: res.adminModel.TotalUsers,
            adminCount: res.adminModel.TotalAdmins,
            nextPageLink: res.adminModel.NextPageLink
          });
        });
    } else if (selectedFlag == 'category') {
      trackEvent({
        name: IEventNames.deleteCategoryAdministratorClick,
        pageName: IEventPages.content,
        eventType: IEventTypes.click,
        metadata: { category_id: this.state.categoryId }
      });
      RemoveCategoryAdmin(this.state.categoryId, selectedItem.key, this);
    }
  }
  DeleteAdmin(item) {
    const { activeFlag } = this.state;
    if (activeFlag == 'course' || activeFlag == 'category') {
      selectedFlag = activeFlag;
      selectedItem = item;
      this.setState({
        confirmAdminDialog: false
      });
    }
  }
  dismissUserDialog() {
    this.setState({ confirmUserDialog: true });
  }
  confirmUserDialog() {
    var that = this;
    this.setState({ confirmUserDialog: true });
    var currentCourseUsers = this.state.Users;
    var currentusersCount = this.state.usersCount;
    trackEvent({
      name: IEventNames.deleteUserClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { userId: selectedItem.key }
    });
    RemoveCourseUser(this.state.courseId, selectedItem.key, this.props.translate, function (res) {
      let index = currentCourseUsers.findIndex((item) => item.Id === selectedItem.key);
      let newList = currentCourseUsers;
      newList.splice(index, 1);
      that.setState({
        Users: newList,
        refreshContent: true,
        usersCount: currentusersCount - 1
      })
    });
  }
  DeleteUser(item) {
    selectedItem = item;
    this.setState({
      confirmUserDialog: false
    });
  }
  _onColumnClick(ev, column) {
    const { columns, items } = this.state;
    let newItems = items.slice();
    const newColumns = columns.slice();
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
      columns: newColumns,
      items: newItems,
    });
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
    const { courseGroups, groupColumns } = this.state;
    const [newItems, newColumns] = getUpdatedItemsAndColumnsAfterSort(courseGroups, groupColumns, column);
    this.setState({
      courseGroups: newItems,
      groupColumns: newColumns,
    });
  }

  getOrgSupportedNames = (currentCategory, selectedLang) => {
    const { activecategory, orgSupportedLanguages } = this.state;
    const updatedNames = currentCategory.Names.filter((obj)=> {
      if(orgSupportedLanguages.includes(obj.LanguageCode)) {
        return obj
      }
    });
    const selectedLangNameInd = updatedNames.findIndex(nameObj => nameObj.LanguageCode === selectedLang);
    const updatedActiveCategory = {
      ...activecategory,
      language : selectedLang
    }
    if(selectedLangNameInd > -1 ){
      updatedActiveCategory['Name'] = currentCategory.Names[selectedLangNameInd].Value;
    }
    this.setState({
      activecategory : updatedActiveCategory
    })
    return updatedNames;
  };

  updateCurrentCategory = (selectedLang) => {
    const { currentCategory  } = this.state;
    const updatedCategory = { 
      ...currentCategory,
      DefaultLanguageCode : selectedLang,
      Names : this.getOrgSupportedNames(currentCategory, selectedLang)
    }
    this.setState({currentCategory : updatedCategory})
  };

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
  async _showCategory() {
    const { organizationsForAdmin } = this.state;
    await this.getOrgSupportedLanguages();
    const initialOrganizationId = organizationsForAdmin.length > 0 ? organizationsForAdmin[0].key : null
    this.setState({ hideDialog: false, activecategory: { OrganizationId: initialOrganizationId }, errormessage: '' });
  }
  _closeCategory() {
    if(this.state.isEditCategory){
      this.editCategoryInitialOrganizationId = null;
    }
    this.setState({ hideDialog: true, disableCategoriesBtn: true, isEditCategory: false });
  }
  CreateCategory() {
    this.setState({ disableCategoriesBtn: true });
    if (!this.state.isEditCategory) {
      AddCategory(this);
    } else {
      if(this.editCategoryInitialOrganizationId !== this.state.activecategory.OrganizationId){
        this.setState({showOrganizationChangeWarning: true});
      }
      else{
        UpdateCategory(this, this.state.activecategory);
      }
    }
  }
  updateCategoryHelper = async () => {
    await UpdateCategory(this, this.state.activecategory);
    this.setState({showOrganizationChangeWarning: false})
  }
  EditCategory(category) {
    const {
      DefaultLanguageCode, HasEditAccess, Logo, Id,
      OrganizationId, OrganizationName, Uuid
    } = category;

    const categoryData = {
      Uuid,
      language: DefaultLanguageCode,
      HasEditAccess,
      Id,
      Logo,
      Name: getLearningPathData(category, DefaultLanguageCode, "Names"),
      OrganizationId,
      OrganizationName,
    }
    this.editCategoryInitialOrganizationId = category.OrganizationId;
    this.getOrgSupportedLanguages(OrganizationId);
    this.setState({ currentCategory: { ...category }, activecategory: { ...categoryData }, isEditCategory: true, hideDialog: false, errormessage: '' });
  }
  onCancelOrganizationChange = () => {
    this.setState({showOrganizationChangeWarning: false});
  }

  CourseAnalytics(categoryId, courseId, courseName) {
    ShowCourseAnalytics(categoryId, courseId, courseName, this.props);
  }

  CategoryAnalytics(categoryId, categoryName) {
    ShowCategoryAnalytics(categoryId, categoryName, this.props);
  }

  BulkUploadCategories() {
    this.setState({
      bulkUploadLevel: 'categories'
    });
    this.handleBulkUpload();
  }

  BulkUploadCourses(categoryId) {
    trackEvent({
      name: IEventNames.bulkUploadCoursesClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { category_id: categoryId }
    });
    this.setState({
      activecategory: categoryId,
      bulkUploadLevel: 'courses',
      showBulkUploadCoursesPanel: true,
      zipUploadLoading: false,
      zipUploadSuccess: undefined,
      zipUploadError: undefined
    });
  }

  BulkUploadCourseItems(courseId) {
    this.setState({
      activecourse: courseId,
      bulkUploadLevel: 'courseitems',
      showBulkUploadLessonsPanel: true,
      zipUploadLoading: false,
      zipUploadSuccess: undefined,
      zipUploadError: undefined
    });
  }

  handleBulkUpload() {
    if (this.fileInputRef) {
      this.fileInputRef.click();
    }
  }

  OnExportCategoryClicked(categoryId) {
    var catCourses = this.state.courses.filter(function (x) {
      return x.ParentId === categoryId
    });
    trackEvent({
      name: IEventNames.categoryDownloadClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { category_id: categoryId }
    });
    this.OnExportCoursesClicked(catCourses.map(x => x.Id).join(','))
  }

  OnExportCoursesClicked(courseIds) {
    trackEvent({
      name: IEventNames.downloadCourseContentClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { course_ids: courseIds }
    });
    streamSaver.mitm = '/Content/StreamSaver/mitm.html'
    const fileStream = streamSaver.createWriteStream('courses-content.zip');
    const reqHeaders = new Headers();
    var body = new FormData();
    body.append('commaSeparatedIds', courseIds);
    reqHeaders.append(window.AntiforgeryHeaderName, window.Antiforgerytoken);
    fetch('/api/v1/export/courses', {
      method: 'POST',
      headers: reqHeaders,
      body: body
    }).then(response => {
      const readableStream = response.body;
      if (window.WritableStream && readableStream.pipeTo) {
        return readableStream.pipeTo(fileStream);
      }
      window.writer = fileStream.getWriter();
      const reader = response.body.getReader();
      const pump = () => reader.Reader()
        .then(response => response.Done
          ? writer.close()
          : writer.write(res.value).then(pump))
      pump();
    });
  }

  _OnSelectFile(event) {
    event.preventDefault();
    if (event.target.files && event.target.files.length) {
      OnBulkContentUploadClicked(event.target.files[0], this);
    }
  }

  async EditCourse(category, course) {
    let parentCourse = this.state.courses.filter(
      (item) => item.Id === course.ParentCourseId
    );
    if (course.ParentCourseId === course.Id) {
      if (parentCourse[0].OfflineSync) {
        let childCourses = this.GetChildCourses(course.Id);
        if (childCourses.length) {
          for (let i = 0; i < childCourses.length; i++) {
            if (childCourses[i].OfflineSync) {
              this.setState({
                disableOfflineSync: false,
                disableParentOfflineSync: true,
                isParentCourse: true,
              });
              break;
            } else {
              this.setState({
                disableOfflineSync: false,
                disableParentOfflineSync: false,
                isParentCourse: true,
              });
            }
          }
        } else {
          this.setState({
            disableOfflineSync: false,
            disableParentOfflineSync: false,
            isParentCourse: true,
          });
        }
      } else {
        this.setState({
          disableOfflineSync: false,
          disableParentOfflineSync: false,
          isParentCourse: true,
        });
      }
    } else {
      if (parentCourse[0].OfflineSync) {
        this.setState({
          disableOfflineSync: false,
          disableParentOfflineSync: false,
          isParentCourse: false,
        });
      } else {
        this.setState({
          disableOfflineSync: true,
          disableParentOfflineSync: false,
          isParentCourse: false,
        });
      }
    }
    course.IsFeedbackEnabled = course.FeedbackFormUrl ? true : false;
    const { currentCourse } = this.state;
    if (course.ParentCourseId === course.Id && course.Id != currentCourse.Id) {
      const childCourseList = this.GetChildCourses(course.Id);
      await this.getOrgSupportedLanguages(category.OrganizationId || course.OrganizationId);
      await this.updateExistingCourseLanguages(childCourseList);
    }
    this.setState({ isEditCourse: true, activecategory: category, activecourse: course, activecategoryname: category.Name, activecoursename: course.Name, hideCourseDialog: false, errormessage: '' });
  }
  dismissCategoryDialog() {
    this.setState({ confirmCategoryDialog: true });
  }
  confirmCategoryDialog() {
    this.setState({ confirmCategoryDialog: true });
    RemoveCategory(selectedCategoryId, this);
  }
  DeleteCategory(categoryId) {
    trackEvent({
      name: IEventNames.categoryDeleteClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { category_id: categoryId }
    });
    selectedCategoryId = categoryId;
    this.setState({ confirmCategoryDialog: false });
  }
  dismissCourseDialog() {
    this.setState({ confirmCourseDialog: true, deleteParentCourseId: null });
  }
  confirmCourseDialog() {
    const { deleteParentCourseId } = this.state;
    this.setState({ confirmCourseDialog: true, deleteParentCourseId: null });
    RemoveCourse(selectedCategoryId, selectedCourseId, this, deleteParentCourseId);
  }
  DeleteCourse(course) {
    trackEvent({
      name: IEventNames.courseDeleteClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { course_id: course.Id }
    });
    selectedCategoryId = course.ParentId;
    selectedCourseId = course.Id;
    this.setState({ confirmCourseDialog: false, deleteParentCourseId: course.ParentCourseId });
  }
  async _showCourse (e, category,parentCourse, course = { Name: "", ParentCourseId: 0 }) {
    if(parentCourse){
      if(parentCourse?.OfflineSync){
        this.setState({disableOfflineSync:false,isParentCourse:false})
      }
      else{
        this.setState({disableOfflineSync:true,isParentCourse:false})
      }
    }
    else{
      await this.getOrgSupportedLanguages(category.OrganizationId);
      this.setState({disableParentOfflineSync:false,isParentCourse:true,disableOfflineSync:false})
    }
    e.stopPropagation();
    this.setState({ activecategory: category, activecourse: { ...course }, hideCourseDialog: false, errormessage: '' });
  }
  _closeCourse(id) {
    const isNotAnImportedCourse = this.state.currentCourse.ImportContentType === constants.MctCourseContentId || this.state.currentCourse.ImportContentType === 0;
    (id && isNotAnImportedCourse) && this.CourseEditorRef.updateChildCourses(!this.state.isEditCourse && id);
    this.setState({ courseLanguageOptions: [], formValidation: { ...initialCourseFormValidation }, hideCourseDialog: true, courseFormStatus: {}, isEditCourse: false });
  }
  _onChange(e, option) {
    const { activecourse, isEditCourse, enrollmentType, courseFormStatus } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...this.state.courses, ...(isNotAnImportedCourse ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    this.setState({
      courseFormStatus: {
        ...courseFormStatus,
        EnrollmentType: isEditCourse && originalCourse.EnrollmentType != option.key
      },
      activecourse: {
        ...this.state.activecourse,
        EnrollmentType: option.key
      }
    });
  }
  CreateCourse() {
    let isFormValid = !!this.state.activecourse.ContentLanguage && !!this.state.activecourse.Name.trim();
    if (this.state.activecourse.IsFeedbackEnabled) {
      isFormValid = !!this.state.activecourse.FeedbackFormUrl?.match(/^(https:\/\/www\.|https:\/\/)[a-zA-Z0-9]+([\-\.]{1}[a-zA-Z0-9]+)*\.[a-zA-Z]{2,5}(:[0-9]{1,5})?(\/.*)?$/);
    }
    if (isFormValid) {
      this.setState({
        formValidation: { ...initialCourseFormValidation },
      });
      if (!this.state.isEditCourse) {
        trackEvent({
          name: IEventNames.addNewCourseClick,
          pageName: IEventPages.content,
          eventType: IEventTypes.click,
          metadata: { category_id: this.state.activecategory.Id }
        });
        AddCourse(this, this.state.activecategory.Id);
      } else {
        trackEvent({
          name: IEventNames.editCourseClick,
          pageName: IEventPages.content,
          eventType: IEventTypes.click,
          metadata: { course_id: this.state.activecourse.Id }
        });
        UpdateCourse(this, this.state.activecourse);
      }
    } else {
      this.setState(
        {
          formValidation: {
            Name: !!this.state.activecourse.Name.trim(),
            ContentLanguage: !!this.state.activecourse.ContentLanguage,
            FeedbackformUrl: !(this.state.activecourse.FeedbackformUrl?.match(/^(https:\/\/www\.|https:\/\/)[a-zA-Z0-9]+([\-\.]{1}[a-zA-Z0-9]+)*\.[a-zA-Z]{2,5}(:[0-9]{1,5})?(\/.*)?$/) === null)
          },
        },
        () => {
          if (!!!this.state.activecourse.Name.trim())
            this.courseNameInputRef.current.focus();
        }
      );
    }
  }

  checkAdmin(item) {
    if (this.state.currentUserRole == Instructor) {
      if (item.RoleName == SuperAdministrator || item.RoleName == Administrator) {
        return false;
      }
    }
    else if (this.state.currentUserRole == Administrator) {
      if (item.RoleName == SuperAdministrator) {
        return false;
      }
    }

    return true;
  }


  handleCourseTitleChange(event, value) {
    const { activecourse, isEditCourse, courseFormStatus, courses } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });

    this.setState({
      courseFormStatus: {
        ...courseFormStatus,
        Name: isEditCourse && originalCourse.Name != value
      },
      activecourse: {
        ...this.state.activecourse,
        Name: value
      },
      formValidation: {
        ...this.state.formValidation,
        Name: !!value.trim()
      }
    });
  }

  handleCourseDescriptionTitleChange(event, value) {
    const { activecourse, isEditCourse, courseFormStatus } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...this.state.courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    this.setState({
      courseFormStatus: {
        ...courseFormStatus,
        Description: isEditCourse && originalCourse.Description != value
      },
      activecourse: {
        ...this.state.activecourse,
        Description: value
      }
    });
  }


  manageAdminPanel(e, category, course, flag) {
    const { translate } = this.props;
    var that = this;
    this.setState({
      items: []
    });
    const columns = getAdminColumns(this, translate('Contact'), translate('Dateadded'), translate('RemoveAdmin'));
    if (flag == 'category') {
      this.setState({
        columns,
        activecategoryname: category.Name,
        headertitle: category.Name,
        activeFlag: 'category'
      });
      GetCategoryAdmins(this, category.Id);
    } else if (flag == 'course') {
      this.setState({
        columns,
        courseId: course.Id,
        activecoursename: course.Name,
        headertitle: course.Name,
        activeFlag: 'course'
      });
      ManageCourse(function (res) {
        that.setState({
          Users: res.adminModel.Users,
          Admins: res.adminModel.Admins,
          currentUserRole: res.currentUserRole,
          refreshContent: true,
          courseId: course.Id,
          usersCount: res.adminModel.TotalUsers,
          adminCount: res.adminModel.TotalAdmins,
          nextPageLink: res.adminModel.NextPageLink
        });
      }, course.Id, null, this.state.currentPage, PageLImit);
    }
    this.setState({ showAdminPanel: true });
  }

  manageAdminClosePanel() {
    this.setState({ showAdminPanel: false });
  }
    manageUserPanel(e, category, course, activeFlag, displayFlag = true) {
    const { translate } = this.props;
    var that = this;
    if (course.EnrollmentType == 1) {
      this.setState({ autoEnrolled: true });
    } else {
      this.setState({ autoEnrolled: false });
    }
    const userColumns = getUserColumns(this, course.EnrollmentType, translate('Contact'), translate('Dateadded'), translate('RemoveUser'), translate('Name'));
    this.setState({
      courseId: course.Id,
      headertitle: course.Name,
      activecoursename: course.Name,
      activeFlag: activeFlag,
      userColumns
    });
    ManageCourse(function (res) {
      that.setState({
        Users: res.adminModel.Users,
        Admins: res.adminModel.Admins,
        currentUserRole: res.currentUserRole,
        refreshContent: true,
        courseId: course.Id,
        usersCount: res.adminModel.TotalUsers,
        adminCount: res.adminModel.TotalAdmins,
        nextPageLink: res.adminModel.NextPageLink
      });
    }, course.Id, null, this.state.currentPage, PageLImit);

    GetCourseGroups(course.Id).then((res)=> {
      // flatten the incoming nested GroupInfo to requried props
      res = res.map(item => {
        return {
          ...item,
          GroupName: item.GroupInfo.GroupName,
          Rules: item.GroupInfo.Rules
        }
      })
      this.setState({ courseGroups: res, groupColumns: getGroupColumns(translate, true, this._onGroupColumnClick) });
    });

    if (displayFlag) {
        this.setState({ showUserPanel: true });
    }
  }
  manageUserClosePanel() {
    this.setState({ showUserPanel: false, nextPageLink: null, currentPage: 0, searchValue: '' });
  }

  getCategoryErrorMessage(value) {
    const { translate } = this.props;
    return $.trim(value).length > 0
      ? ''
      : <div aria-live="assertive">{translate("EnterCategoryName", { 0: translate("Category") })}</div>;
  }

  getCourseErrorMessage = () => {
    const { translate } = this.props;
    return this.state.formValidation.Name ? ''
      : <div aria-live="assertive">{translate("EnterCourseName", { 0: translate(CourseMap) })}</div>;
  }

  getFeedbackErrorMessage = () => {
    const { translate } = this.props;
    const { activecourse } = this.state;
    return (!(activecourse?.IsFeedbackEnabled && activecourse?.FeedbackFormUrl) || this.state.formValidation.FeedbackFormUrl) ?
      <div aria-live="assertive">{translate("RequiredField")}</div> : "";
  }

  enableDownload() {
    this.setState({ isDownloadDisabled: false });
  }

  downloadUserData() {
    trackEvent({
      name: IEventNames.downloadUserDataClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { course_id: this.state.courseId }
    });
    this.setState({ isDownloadDisabled: true });
    DownloadCourseUsers(this.state.courseId, this.enableDownload, this.enableDownload);
  }

  getAdminContactErrorMessage(value) {
    return adminContactErrorMessage(value, window.idpType, this.props.translate);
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

  _onChkCertChange(ev, isChecked) {
    const { activecourse, isEditCourse, courseFormStatus } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...this.state.courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    this.setState({
      courseFormStatus: {
        ...courseFormStatus,
        IsCertificate: isEditCourse && originalCourse.IsCertificate != isChecked
      },
      activecourse: {
        ...this.state.activecourse,
        IsCertificate: isChecked
      }
    });
  }

  _onChkSeqLearnChange(ev, isChecked) {
    const { activecourse, isEditCourse, courseFormStatus } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...this.state.courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    this.setState({
      courseFormStatus: {
        ...courseFormStatus,
        LearningFlowType: isEditCourse && originalCourse.LearningFlowType != isChecked
      },
      activecourse: {
        ...this.state.activecourse,
        LearningFlowType: isChecked
      }
    });
  }

  onTemplateChange(event, option) {
    const { activecourse, isEditCourse } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...this.state.courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    this.setState(prevState => {
      return {
        ...prevState,
        courseFormStatus: {
          ...prevState.courseFormStatus,
          CertificateTemplateId: isEditCourse && originalCourse.CertificateTemplateId != option.key
        },
        activecourse: {
          ...prevState.activecourse,
          CertificateTemplateId: option.key
        }
      }
    })
  }

  onOfflineSyncChange = (event,isChecked) => {
    const { activecourse, isEditCourse } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...this.state.courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    this.setState(prevState => {
      return{
        ...prevState,
        ...prevState,
        courseFormStatus: {
          ...prevState.courseFormStatus,
          isOfflineCloud: isEditCourse && originalCourse.OfflineSync != isChecked
        },
        activecourse:{
          ...prevState.activecourse,
          OfflineSync: isChecked
        }
      }
    })
  }

  onCategoryOrganizationChange(event, option) {
    this.getOrgSupportedLanguages(option.key)
    const isCategorybtnDisabled = this.state.isEditCategory ? {disableCategoriesBtn:false}: {} ;
    this.setState(prevState => {
      return {
        ...prevState,
        activecategory: {
          ...prevState.activecategory,
          OrganizationId: option.key,
        },
        ...isCategorybtnDisabled
      }
    })
  }
  _onSearch(val) {
    var that = this;
    trackEvent({
      name: IEventNames.userSearchChange,
      pageName: IEventPages.content,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      this.setState({ isSearchLoading: true });
      getSearchBox(val, this.state.courseId, this.props.translate, function (data) {
        that.setState({
          Users: data,
          refreshContent: true,
          isSearchLoading: false,
        })
      }, () => { this.setState({ isSearchLoading: false }) });
    } 
  }
  _onchangeSearch(val) {
    var that = this;
    var currentCourseID = this.state.courseId;
    this.setState({ searchValue: val });
    if (val == "" || val == undefined) {
      this.setState({ isSearchLoading: true });
      if (this.usersSearchTimer) {
        clearTimeout(this.usersSearchTimer);
      }
      this.usersSearchTimer = setTimeout(() => {
        ManageCourse(function (res) {
          that.setState({
            Users: res.adminModel.Users,
            Admins: res.adminModel.Admins,
            currentUserRole: res.currentUserRole,
            refreshContent: true,
            courseId: currentCourseID,
            usersCount: res.adminModel.TotalUsers,
            adminCount: res.adminModel.TotalAdmins,
            nextPageLink: res.adminModel.NextPageLink,
            isSearchLoading: false
          });
        }, currentCourseID, null, 0, PageLImit, () => { this.setState({ isSearchLoading: false }) });
      }, constants.TimeInterval_100ms);
    }
  }

  handleBulkUploadCoursesUpload = () => {
    this.handleBulkUploadCoursesPanelClose();
    this.setState({ zipUploadLoading: true });
    trackEvent({
      name: IEventNames.bulkUploadCoursesClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
    });
    OnBulkContentUploadClicked(this.state.courseFiles[0], this, (response) => {
      if (response.uploadFailed) {
        this.setState({
          zipUploadError: true,
          zipUploadLoading: undefined,
          courseFiles: []
        });
      } else if (response.uploadComplete) {
        this.setState({
          zipUploadSuccess: true,
          zipUploadLoading: undefined,
          courseFiles: []
        });
      }
    });
  }

  handleBulkUploadLessonsUpload = () => {
    this.handleBulkUploadLessonsPanelClose();
    trackEvent({
      name: IEventNames.bulkUploadLessonsClick,
      pageName: IEventPages.content,
      eventType: IEventTypes.click,
      metadata: { course_id: this.state.activecourse.Id }
    });
    this.setState({ zipUploadLoading: true });
    OnBulkContentUploadClicked(this.state.lessonFiles[0], this, (response) => {
      if (response.uploadFailed) {
        this.setState({
          zipUploadError: true,
          zipUploadLoading: undefined,
          lessonFiles: []
        });
      } else if (response.uploadComplete) {
        this.setState({
          zipUploadSuccess: true,
          zipUploadLoading: undefined,
          lessonFiles: [],
          refreshPage: true
        }, () => {
          if (this.timer) {
            clearTimeout(this.timer);
          }
          this.timer = setTimeout(() => {
            if (this.CourseEditorRef) {
              this.CourseEditorRef.UpdatePage();
            }
            setTimeout(() => {
              if (interval) {
                clearInterval(interval);
              }
              interval = setInterval(() => {
                this.setState({
                  intervalcount: this.state.intervalcount + 1
                })
                if (this.state.intervalcount < 3) {
                  this.CourseEditorRef.UpdatePage();
                } else {
                  clearInterval(interval);
                }
              }, 10000);
            }, 10000)
          }, 10000);

        });
      }
    });
  }

  onCoursesImport(courseFiles) {
    if (courseFiles.length != 0) {
      this.setState({ courseFiles, zipUploadError: undefined });
    } else {
      Alert.error(this.props.translate('BulkUploadFileType', { 0: "zip" }));
    }
  }

  onLessonsImport(lessonFiles) {
    if (lessonFiles.length != 0) {
      this.setState({ lessonFiles, zipUploadError: undefined });
    } else {
      Alert.error(this.props.translate('BulkUploadFileType', { 0: "zip" }));
    }
  }

  handleBulkUploadCoursesPanelClose = () => {
    this.setState({
      showBulkUploadCoursesPanel: false,
      courseFiles: [],
      zipUploadLoading: false,
      zipUploadSuccess: undefined,
      zipUploadError: undefined
    });
  }

  handleBulkUploadLessonsPanelClose = () => {
    this.setState({
      showBulkUploadLessonsPanel: false,
      courseFiles: [],
      zipUploadLoading: false,
      zipUploadSuccess: undefined,
      zipUploadError: undefined,
      lessonFiles: []
    });
  }

  _ClearUploadError() {
    this.setState({ zipUploadError: undefined });
  }

  OnCategoryTitle(e) {
    const { activecategory = {}, isEditCategory, disableCategoriesBtn } = this.state;
    const originalCategory = this.state.categories.find((category) => category.Id === activecategory.Id) || {};
    this.setState({
      disableCategoriesBtn: isEditCategory ? originalCategory.Name === e.target.value.trim() : e.target.value.trim() === '',
      activecategory: {
        ...this.state.activecategory,
        Name: e.target.value
      }
    })
  }

  changeDisabledButton(isCategory, valChange) {
    const { disableCategoriesBtn, courseFormStatus } = this.state;
    this.setState({
      disableCategoriesBtn: isCategory && valChange && disableCategoriesBtn,
      courseFormStatus: {
        ...courseFormStatus,
        Logo: !(!isCategory && valChange)
      },
    });
  }

  _onChkFeedbackFormChange(ev, isChecked) {
    const { activecourse, isEditCourse, courseFormStatus } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...this.state.courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    const value = isEditCourse && originalCourse.IsFeedbackEnabled != isChecked;
    this.setState({
      courseFormStatus: {
        ...courseFormStatus,
        IsFeedbackEnabled: isEditCourse && (isChecked ? false : value),
      },
      activecourse: {
        ...this.state.activecourse,
        IsFeedbackEnabled: isChecked,
      },
    });
  }

  onFeedbackFormChange(event, valueOfField) {
    var disableButton = false;
    var feedbackformUrl = this.state.activecourse.FeedbackFormUrl;
    if (valueOfField === "") disableButton = true;

    if (IsWebUrlValid(valueOfField, this.props.translate)) {
      feedbackformUrl = valueOfField;
    } else {
      disableButton = true;
    }

    this.setState((prevState) => {
      return {
        ...prevState,
        courseFormStatus: {
          ...prevState.courseFormStatus,
          FeedbackFormUrl: !disableButton,
          IsFeedbackEnabled: disableButton ? false : true
        },
        activecourse: {
          ...prevState.activecourse,
          FeedbackFormUrl: feedbackformUrl,
        },
        formValidation: {
          ...this.state.formValidation,
          FeedbackFormUrl: disableButton
        }
      };
    });
  }

  onRenderDescription(props) {
    return (
      <div>
        <Text variant="xSmall">{props.description}</Text>
        <Link target="_blank" href={constants.PrefillFeedbackFormLink}>
          <Text variant="xSmall">{this.props.translate('PrefillFeedbackFormLinkText')}</Text>
        </Link>
      </div>
    );
  }

  onLanguageChange = (option) => {
    const { courses, activecourse, courseFormStatus, isEditCourse } = this.state;
    const isNotAnImportedCourse = (activecourse.ImportContentType === constants.MctCourseContentId) || (activecourse.ImportContentType === 0);
    const originalCourse = [...courses, ...((this.CourseEditorRef && isNotAnImportedCourse) ? this.CourseEditorRef.state.childCourses : [])].find((course) => {
      if (course.Id === activecourse.Id) {
        return course;
      }
    });
    this.setState(prevState => {
      return {
        ...prevState,
        courseFormStatus: {
          ...courseFormStatus,
          ContentLanguage: isEditCourse && originalCourse.ContentLanguage != option.key
        },
        activecourse: {
          ...prevState.activecourse,
          ContentLanguage: option.key
        }
      }
    })
  }

  checkIsValid = () => {
    const { courseFormStatus } = this.state;
    return !(Object.keys(courseFormStatus).find(item => courseFormStatus[item] === true));
  }

  unMountImportCourses = () => {
    this.setState({ categoryForImport: null })
  }

  importCourseHandler = (course, category) => {
    trackEvent({
      name: IEventNames.marketplaceImportClick,
      pageName: IEventPages.marketplace,
      eventType: IEventTypes.click,
      metadata: { importing_course: course, category_id: category.key }
    });
    this.setState({ showMarketPlace: false });
    let dataObject;
    if (course.ContentProviderId === constants.MsLearnContentId) {
      dataObject = {
        ImportType: constants.MsLearnImportType,
        Content: JSON.stringify({MsLearnCourseURL: course.CourseURL, "CourseMetadata": {"CourseName": course.CourseName, "CourseDesc": course.CourseDescription, "ImgUrl": course.LogoURL, "ParentCourseId": "0", "ContentLanguage": "en-Us"}})
      };
    } else if (course.ContentProviderId === constants.DigitalContentContentId) {
      dataObject = {
        ImportType: constants.MsDigitalContentImportType,
        Content: JSON.stringify({ DitalContentZipURL: course.CourseURL })
      };
    }
    ImportCourseFromMarketPlace(category, dataObject, this);
  }

  getAccessCategories = () => this.state.categories.filter(item => !!item.HasEditAccess);

  getOrganizationName = () => {
    if (this.state.activecategory.OrganizationId === constants.DefaultOrganizationKey) {
      return (isMultiOrgDeployment && isGlobalContentEnabled) ? constants.AppConfig.commonOrganization.text : constants.AppConfig.defaultOrganization.text;
    }
    return this.state.activecategory.OrganizationName;
  }

  isOrgChangedInCategoryEdit = () => (
    this.state.isEditCategory && (this.editCategoryInitialOrganizationId !== this.state.activecategory.OrganizationId)
  );

  updateLanguage = (lang) => {
    if(this.isOrgChangedInCategoryEdit()) {
      this.updateCurrentCategory(lang)
    } else {
      this.setState({
        activecategory: {
          ...this.state.activecategory,
          language: lang
        }
      });
    }
  };
  
  handleEditCategory = () => {
    this.setState({
      showEditPanel: true
    });
  };

  hideEditCategoryPanel = () => {
    this.setState({
      showEditPanel: false
    });
  };

  handleLanguageUpdate = (data) => {
    const updatedCurrentCategory = {
      ...this.state.currentCategory,
      Names: data.Names
    }
    this.setState({
      disableCategoriesBtn : false,
      currentCategory : updatedCurrentCategory,
      showEditPanel : false
    });
  }

  renderEnrollmentOptions = (enrollmenttypes) => {
    return enrollmenttypes.map((enrolType) => {
      return({
          key : enrolType.key,
          text : enrolType.text,
          onRenderLabel : (props) => (
            <span data-automation-id={`enrol-type-${enrolType.key}`} id={props.labelId} 
              className="ms-ChoiceFieldLabel">{props.text}</span>
          )
      })
    })
  }

  render() {
    const enrollmenttypes = jQuery.parseJSON(window.EnrollmentTypes);
    const { translate } = this.props;
    const { 
      showEditPanel, currentCategory, loading, hideDialog, nextPageLink, usersCount, adminCount, items, columns, userItems, userColumns,
      isOpenAddAdmin, isOpenAddUser, showAdminPanel, showUserPanel, autoEnrolled, contentFiles, bulkUploadActive, bulkUploadProgress,
      showBulkUploadCoursesPanel, showBulkUploadLessonsPanel, showBulkUploadCategoryPanel, courseFiles, lessonFiles, disableCategoriesBtn, 
      disableCoursesBtn, isSearchLoading, searchValue, isDownloadDisabled, showMarketPlace, categoryForImport, categoryId, showOrganizationChangeWarning, orgSupportedLanguages 
    } = this.state;
    const overlayImgSrc = bulkUploadProgress < 1 ? "/Content/images/launcher.png" : "/Content/images/tick.png";
    const overlayImgCSS = bulkUploadProgress < 1 ? "bg-Overlap-Img img-Animation" : "bg-Overlap-Img";
    const uploadDivStyle = {
      display: bulkUploadActive ? 'block' : 'none',
    }
    return (
      <React.Fragment>
         <input
          id="inputbulkfileupload"
          style={{ display: 'none' }}
          ref={r => this.fileInputRef = r}
          type="file"
          accept="*"
          onChange={this._OnSelectFile}
        />
        <OverlayProgressBanner uploadDivStyle={uploadDivStyle} overlayImgCSS={overlayImgCSS} overlayImgSrc={overlayImgSrc} percentComplete={bulkUploadProgress} />
        {(SuperAdministrator == 'True' || Administrator == 'True' || Instructor == 'True') &&
          <Router>
            <div>
              <SideNavbar
                parentCollapse={this.collapseClick}
                parentToChildMap={this.state.parentToChildMap}
                childToParentMap={this.state.childToParentMap}
                parentlist={this.state.categories}
                childlist={this.state.courses}
                componentstate={this.state}
                childDialog={this._showCourse}
                EditParentDetails={this.EditCategory}
                DeleteParentDetails={this.DeleteCategory}
                childdropdown="course"
                EditChildDetails={this.EditCourse}
                DeleteChildDetails={this.DeleteCourse}
                AddNewParent={this._showCategory}
                lbladdnewparent={translate('NewCategory', { 0: translate(CollegeMap) })}
                lbladdnewIcon="FabricNewFolder"
                lbladdnewchild={translate('AddModule', { 0: translate(CourseMap) })}
                manageAdmin={this.manageAdminPanel}
                manageUser={this.manageUserPanel}
                ShowAnalytics={this.CourseAnalytics}
                ShowCategoryAnalytics={this.CategoryAnalytics}
                BulkUploadCourses={this.BulkUploadCourses}
                BulkUploadCourseItems={this.BulkUploadCourseItems}
                OnExportCoursesClicked={this.OnExportCoursesClicked}
                OnExportCategoryClicked={this.OnExportCategoryClicked}
                isLearningPath={false}
                activeTab="Administration"
                updateSelectedCourse={this.updateSelectedCourse}
                loading={loading}
                translate={translate}
                showMarketPlaceDialog={this.showMarketPlaceDialog}
                addOrUploadCourse={this.addOrUploadCourse}
                categoryForImport={categoryForImport}
                categoryId={categoryId}
                selectedLanguage={this.props.selectedLanguage}
              />
              <ErrorBoundary>
              <Route path="/category/import/:categoryId"
                    render={({ match }) => <AddOrImportCourses
                      showCourse={this._showCourse}
                      BulkUploadCourses={this.BulkUploadCourses}
                      category={categoryForImport}
                      showMarketPlaceDialog={this.showMarketPlaceDialog}
                      unMountImportCourses={this.unMountImportCourses}
                      translate={translate}
                  />}
                />
              </ErrorBoundary>
              {(this.state.courses.length > 0 || this.state.refreshPage) &&
                <ErrorBoundary>
                  <Route exact path="/Administration/home"
                    render={() => ((this.state.courses.length > 0 ?
                        <CourseEditor
                        ref={(r) => this.CourseEditorRef = r}
                          replaceCourse={this.EditCourse}
                          editCourse={this.CreateCourse}
                          CreateCourseIcon={this.CreateCourse}
                          DeleteChildDetails={this.DeleteCourse}
                          manageEUser={this.manageUserPanel}
                          manageAdmin={this.manageAdminPanel}
                          users={this.state.Users}
                          parentContext={this}
                          category={this.state.activecategory}
                          createCourse={this._showCourse}
                          BulkUploadCourseItems={this.BulkUploadCourseItems}
                          OnExportCoursesClicked={this.OnExportCoursesClicked}
                          languagesEnabled={this.state.orgSupportedLanguages}
                        updateExistingCourseLanguages={this.updateExistingCourseLanguages}
                          caseModifiedLanguages={caseModifiedLanguages}
                          course={this.state.courses[0]}
                          translate={translate}
                          getOrgLanguages = {this.getOrgSupportedLanguages}
                      /> : ''))}
                        />
                </ErrorBoundary>}
              {(this.state.courses.length > 0 || this.state.refreshPage) &&
                <ErrorBoundary>
                  <Route path="/course/:courseId"
                    render={({ match }) =>  (this.state.currentCourse ?
                        <CourseEditor
                          ref={(r) => this.CourseEditorRef = r}
                          replaceCourse={this.EditCourse}
                          CreateCourseIcon={this.CreateCourse}
                          editCourse={this.CreateCourse}
                          DeleteChildDetails={this.DeleteCourse}
                          manageEUser={this.manageUserPanel}
                          manageAdmin={this.manageAdminPanel}
                          users={this.state.Users}
                          parentContext={this}
                          category={this.state.activecategory}
                          createCourse={this._showCourse}
                          BulkUploadCourseItems={this.BulkUploadCourseItems}
                          OnExportCoursesClicked={this.OnExportCoursesClicked}
                          languagesEnabled={this.state.orgSupportedLanguages}
                          updateExistingCourseLanguages={this.updateExistingCourseLanguages}
                          caseModifiedLanguages={caseModifiedLanguages}
                          course={this.state.currentCourse}
                          translate={translate}
                          getOrgLanguages = {this.getOrgSupportedLanguages}
                      /> : '')}
                        />
                </ErrorBoundary>}
            </div>
          </Router>
        }
        {
          !hideDialog &&
          <Dialog
            id="category-dialog-editORnew"
            hidden={this.state.hideDialog}
            onDismiss={this._closeCategory}
            dialogContentProps={{
              type: DialogType.normal,
              title: (
                <CreateCategoryHeader
                  currentCategory={currentCategory}
                  updateLanguage={this.updateLanguage}
                  isEditCategory={this.state.isEditCategory}
                  translate={translate}
                  orgSupportedLanguages={orgSupportedLanguages}
                  editCategoryInitialOrgId={
                    this.editCategoryInitialOrganizationId
                  }
                  activeCategoryOrgId={
                    this.state.activecategory?.OrganizationId
                  }
                />
              ),
            }}
            modalProps={{ isBlocking: false, containerClassName: 'ms-dialogMainOverride' }}
            className="content-category-dialog"
          >
            <TextField required={true} value={this.state.activecategory.Name} onChange={this.OnCategoryTitle} ref="txtCategory" validateOnFocusOut={true} validateOnFocusIn={true} validateOnLoad={true} label={translate('CategoryName', { 0: translate(CollegeMap) })} onGetErrorMessage={this.getCategoryErrorMessage.bind(this)} data-automation-id="category-name" />
            {this.state.isEditCategory && <a className='category-add-or-edit-link' onClick={this.handleEditCategory}>{translate("ContentAddOrEditLanguages")}</a>}
            <TooltipHost
              hostClassName="FullWidth-Tooltip"
              tooltipProps={{ onRenderContent: () => this.onRenderTooltipContent(translate('CourseImageSize')) }}
              directionalHint={DirectionalHint.bottomLeftEdge = 4}
              closeDelay={5000}
              calloutProps={{ gapSpace: 0 }}
            >
              <FileUpload
                ref="imagefile"
                imageurlprop={this.state.activecategory.Logo}
                labelprop={translate('CategoryThumbnail', { 0: translate(CollegeMap) })}
                ariaLabelText="Category thumbnail. Recommended size: 320 x 180 px"
                maxSize={maxthumbnailsize * 1000}
                supportedfileslist={supportedThumbnailsArray}
                supportedfiles={supportedThumbnails}
                changeDisabledButton={this.changeDisabledButton.bind(this)}
                isCategory={true}
                isEdit={this.state.isEditCategory}
                data-automation-id="category-thumbnail"
                translate={translate}
              />
            </TooltipHost>
            {isMultiOrgDeployment &&
              <React.Fragment>
                <Label>{translate('Organization')}</Label>
                    <Dropdown
                      ariaLabel='Select organization'
                      disabled={this.state.organizationsForAdmin.length === 0}
                      placeholder={translate('SelectOrganization')}
                      options={this.state.organizationsForAdmin}
                      styles={{ root: { width: "100%" } }}
                      selectedKey={this.state.activecategory.OrganizationId}
                      onChange={this.onCategoryOrganizationChange}
                      data-automation-id="category-organization-dropdown"
                    />
                {isGlobalContentEnabled && <div className="custom-Tooltip common-content-info">
                  <Icon iconName="Info" className="Icon-Info" />
                  <Text>{translate("CommonContentSelectInfo")}</Text>
                </div>}
              </React.Fragment>
            }
            <DialogFooter className="btn-custom-bgcolor">
              <DefaultButton data-automation-id="edit-category-cancel-btn" className="category-cancel-btn" onClick={this._closeCategory} text={translate('CancelSmall')} />
              <PrimaryButton id="category-btn" disabled={disableCategoriesBtn} className="ms-button-yellow dialog-button-blue" onClick={this.CreateCategory} text={!this.state.isEditCategory ? translate('Create') : translate('Update')} data-automation-id="category-done-btn" />
            </DialogFooter>
            <div className="ms-loading coursespinner hide">
              <Spinner size={SpinnerSize.large} ariaLive='assertive' />
            </div>
          </Dialog>
        }
        {
          showOrganizationChangeWarning &&
          <ConfirmDialog
            primaryActionText={"proceed"}
            headerTitle={translate('OrganizationChangeText')}
            title={this.OrganizationChangePopUpText}
            confirmDialogProp={false}
            saveDialog={this.updateCategoryHelper}
            dismissDialog={this.onCancelOrganizationChange}
          />
        }
        { showEditPanel &&
          <CategoryEditPanel
            translate={translate}
            hideEditCategoryPanel={this.hideEditCategoryPanel}
            options={getLanguagesToAdd(currentCategory, orgSupportedLanguages)}
            getCategoryErrorMessage={this.getCategoryErrorMessage.bind(this)}
            editLanguages={getCategoryLanguages(currentCategory, orgSupportedLanguages)}
            currentCategory={currentCategory}
            handleLanguageUpdate={this.handleLanguageUpdate}
            onRenderTooltipContent = {this.onRenderTooltipContent}
          />
        }
        {
          !this.state.hideCourseDialog &&
          <Dialog
            maxWidth={450}
            minWidth={450}
            hidden={this.state.hideCourseDialog}
            onDismiss={() => this._closeCourse()}
            dialogContentProps={{ title: this.state.isEditCourse ? translate('EditCourseLabel') : (this.state.activecourse.ParentCourseId ===  0 ? translate('NewCourseLabel') : translate('AddCourseTranslation')), titleProps: { 'data-automation-id': 'course-dialog-heading' } }}
            modalProps={{ isBlocking: true, containerClassName: 'ms-override-dialog' }}
          >
            <TextField
              required
              validateOnFocusOut
              componentRef={this.courseNameInputRef}
              className="label-text-field"
              value={this.state.activecourse.Name}
              onChange={this.handleCourseTitleChange.bind(this)}
              label={translate('Sh_AddCourse_CourseName', { 0: translate(CourseMap) })}
              data-automation-id="course-name"
              styles={{ root: { paddingBottom: 10 } }}
              errorMessage={this.getCourseErrorMessage()}
            />
            <TextField
              className="label-text-field"
              multiline
              rows={2}
              resizable={false}
              ref="txtCourseDescription"
              value={this.state.activecourse.Description}
              label={translate('Sh_AddCourse_CourseDesc', { 0: translate(CourseMap) })}
              onChange={this.handleCourseDescriptionTitleChange.bind(this)}
              data-automation-id="course-description"
            />
            <TextField
              readOnly
              className="hide label-text-field"
              ref="courseregistrationflow"
              value={!this.state.isEditCourse ? 2 : this.state.activecourse.EnrollmentType}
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
                imageurlprop={this.state.activecourse.Logo}
                labelprop={translate('CourseThumbnail', { 0: translate(CourseMap) })}
                ariaLabelText="Course thumbnail. Recommended size: 320 x 180 px"
                maxSize={maxthumbnailsize * 1000}
                supportedfileslist={supportedThumbnailsArray}
                supportedfiles={supportedThumbnails}
                changeDisabledButton={this.changeDisabledButton.bind(this)}
                isCategory={false}
                isEdit={this.state.isEditCourse}
                data-automation-id="course-thumbnail-upload"
                translate={translate}
              />
            </TooltipHost>
            {(this.state.activecourse.ImportContentType != constants.MsLearnContentId) && <><Label htmlFor={translate('CourseSettings')} data-is-focusable={true}>{translate('CourseSettings')}</Label>
            { isOfflineCloud && 
                  <TooltipHost
                    hostClassName="FullWidth-Tooltip"
                    directionalHint={DirectionalHint.bottomLeftEdge = 10}
                    closeDelay={100}
                    calloutProps={{ gapSpace: 0 }}
                    tooltipProps={{
                      onRenderContent: () =>
                        this.onRenderOfflineSyncTooltip(
                          translate,
                          this.state.isParentCourse,
                          this.state.disableParentOfflineSync,
                          this.state.disableOfflineSync
                        ),
                    }}
                  >
                    <Checkbox
                      disabled={
                        this.state.isParentCourse
                          ? this.state.disableParentOfflineSync
                          : this.state.disableOfflineSync
                      }
                      styles={{ root: { margin: "0px 0 2px" } }}
                      label="Offline Sync"
                      aria-describedby="OfflineSynId"
                      checked={
                        this.state.activecourse.OfflineSync == 1 ? true : false
                      }
                      onChange={this.onOfflineSyncChange}
                      ariaLabel="Course settings. Learners can access this lesson offline"
                      inputProps={{
                        "data-automation-id": "course-offlineSync-checkbox",
                      }}
                    />
              </TooltipHost>}
            {(!this.state.activecourse.ParentCourseId || this.state.activecourse.ParentCourseId === this.state.activecourse.Id) &&
              <TooltipHost
                hostClassName="FullWidth-Tooltip"
                directionalHint={DirectionalHint.bottomLeftEdge = 10}
                closeDelay={100}
                calloutProps={{ gapSpace: 0 }}
                tooltipProps={{ onRenderContent: () => this.onRenderTooltipContent(translate('ForceOrderingToolTip', { 0: translate('Lessons') })) }}
              >
                <Checkbox
                  styles={{ root: { margin: "0px 0 2px" } }}
                  label={translate('EnableSeqLearning')}
                  aria-describedby='seqLearnID'
                  checked={this.state.activecourse.LearningFlowType == 1 ? true : false}
                  ref="chkSeqLearn"
                  onChange={this._onChkSeqLearnChange}
                  ariaLabel="Course settings. Restrict lesson ordering. Learners can only consume lessons in sequence. Skipping lessons will not be permitted"
                  inputProps={{ 'data-automation-id': "course-ordering" }}
                />
              </TooltipHost>
            }
            <TooltipHost
              hostClassName="FullWidth-Tooltip"
              directionalHint={DirectionalHint.bottomLeftEdge = 10}
              closeDelay={100}
              calloutProps={{ gapSpace: 0 }}
              tooltipProps={{ onRenderContent: () => this.onRenderTooltipContent(translate('CertificateToolTip')) }}
            >
             <Checkbox
                styles={{ root: { margin: "2px 0" } }}
                label={translate('EnableCertificate')}
                aria-describedby='certificateID'
                checked={this.state.activecourse.IsCertificate == 1 ? true : false}
                ref="chkCertificate"
                onChange={this._onChkCertChange}
                ariaLabel="Course settings. Enable certificate. Enables a certificate for learners on completion of this course"
                inputProps={{ 'data-automation-id': "course-certificate-checkbox" }}
              />
            </TooltipHost>
            {this.state.activecourse.IsCertificate &&
              <Dropdown
                disabled={this.state.certificateTemplates.length <= 1}
                options={this.state.certificateTemplates}
                styles={{ root: { width: "100%", marginBottom: 5 } }}
                ariaLabel= "select certificate template"
                selectedKey={this.state.activecourse.CertificateTemplateId}
                defaultSelectedKey={
                  this.state.activecourse.CertificateTemplateId ?
                    this.state.activecourse.CertificateTemplateId : 0
                    }
                    onChange={this.onTemplateChange}
                    data-automation-id="course-certificate-template"
                  />
            }
                {/* should hide for child courses */}
            {(!this.state.activecourse.ParentCourseId || this.state.activecourse.ParentCourseId ===  this.state.activecourse.Id) &&
              <React.Fragment>
                <TooltipHost
                  hostClassName="FullWidth-Tooltip"
                  directionalHint={DirectionalHint.bottomLeftEdge = 10}
                  closeDelay={100}
                  calloutProps={{ gapSpace: 0 }}
                  tooltipProps={{ onRenderContent: () => this.onRenderTooltipContent(translate('FeedbackToolTip')) }}
                >
                  <Checkbox
                    styles={{ root: { margin: "2px 0px 0px" } }}
                    label={translate('EnableFeedbackForm')}
                    aria-describedby='certificateID'
                    checked={this.state.activecourse.IsFeedbackEnabled ? true : false}
                    ref="chkFeedbackForm"
                    onChange={this._onChkFeedbackFormChange}
                    ariaLabel="Course settings. Enable feedback form. Enables a link for learners to provide feedback for this course."
                    inputProps={{ 'data-automation-id': "course-feedback-checkbox" }}
                  />
                </TooltipHost>
                {this.state.activecourse.IsFeedbackEnabled &&
                  <TextField
                    defaultValue={this.state.activecourse.FeedbackFormUrl}
                    placeholder={translate('FeedbackPlaceholder')}
                    onChange={this.onFeedbackFormChange}
                    description={translate('PrefillFeedbackForm')}
                    onRenderDescription={this.onRenderDescription}
                    data-automation-id="course-feedback-link"
                    errorMessage={this.getFeedbackErrorMessage()}
                  />
                }
                  </React.Fragment>
            }
                <TextField
                  readOnly
                  className="hide label-text-field"
                  ref="hdnIsCertificate"
                  value={!this.state.isEditCourse ? "false" : this.state.activecourse.IsCertificate == 1 ? "true" : "false"}
                />
                <TextField
                  readOnly
                  className="hide label-text-field"
                  ref="hdnLearningFlowType"
                   value={!this.state.isEditCourse ? "false" : this.state.activecourse.LearningFlowType == 1 ? "true" : "false"}
                />
            </>}
            <Label htmlFor='language-select-course-id' className='language-label' styles={{
                root: {
                '&.language-label': {
                  color: '#333',
                    fontSize: 14,
                    paddingTop: 13,
                }
              }
            }} data-is-focusable={true}>
              {translate('CourseLanguage')}
            </Label>
            <LanguageSelectDropdown
              onChange={this.onLanguageChange}
              currentLanguage={(this.state.activecourse.ContentLanguage || '').toLowerCase()}
              checkValidation={!this.state.formValidation.ContentLanguage}
              courseLanguageOptions={(this.state.activecourse.ParentCourseId === 0) ? 
                fetchLanguageOptions('', this.state.orgSupportedLanguages) : this.fetchCourseLanguages()}
              caseModifiedLanguages={caseModifiedLanguages}
              translate={translate}
              disabled={(this.state.activecourse.ImportContentType === constants.MsLearnContentId) || (this.state.activecourse.ImportContentType === constants.DigitalContentContentId)}
            />
            {/* should hide for child courses */}
            {
              (!this.state.activecourse.ParentCourseId || this.state.activecourse.ParentCourseId === this.state.activecourse.Id) &&
              <ChoiceGroup
                className="enrollment-choice-group"
                defaultSelectedKey={!this.state.isEditCourse ? this.state.enrollmentType : this.state.activecourse.EnrollmentType}
                selectedKey={this.state.activecourse.EnrollmentType}
                options={this.renderEnrollmentOptions(enrollmenttypes)}
                onChange={this._onChange}
                label={translate('LearnerEnrollment')}
                required
                data-automation-id="course-enrollment"
                styles={{
                  root: {
                    '.ms-ChoiceField': {
                      marginTop: 0
                    }
                  }
                }}
              />
            }
            <DialogFooter>
              <DefaultButton data-automation-id="course-dialog-cancel-btn" onClick={() => this._closeCourse()} text={translate('CancelSmall')} />
              <PrimaryButton
                data-automation-id="course-dialog-save-btn"
                disabled={this.state.isEditCourse && this.checkIsValid()}
                className="ms-button-yellow"
                onClick={this.CreateCourse}
                text={!this.state.isEditCourse ? translate('Create') : translate('Update')}
              />
            </DialogFooter>
          </Dialog>
        }

        <ConfirmDialog
          confirmDialogProp={this.state.confirmCourseDialog}
          title={this.state.deleteParentCourseId === this.state.courseId ? translate('DeleteParentCourse') : translate('DeleteChildCourse')}
          dismissDialog={this.dismissCourseDialog.bind(this)} deleteParentCourseId={this.state.deleteParentCourseId} saveDialog={this.confirmCourseDialog.bind(this)}
        />
        <ConfirmDialog confirmDialogProp={this.state.confirmCategoryDialog} title={translate('DeleteCategoryConfirmation', { 0: translate(CollegeMap) })} dismissDialog={this.dismissCategoryDialog.bind(this)} saveDialog={this.confirmCategoryDialog.bind(this)} />
        <ConfirmDialog confirmDialogProp={this.state.confirmUserDialog} title={translate('UserConformation')} dismissDialog={this.dismissUserDialog.bind(this)} saveDialog={this.confirmUserDialog.bind(this)} />
        <ConfirmDialog confirmDialogProp={this.state.confirmAdminDialog} title={translate('AdminConformation')} dismissDialog={this.dismissDialog.bind(this)} saveDialog={this.confirmDialog.bind(this)} />
        <Panel
          className="custom-panel"
          isFooterAtBottom={true}
          isLightDismiss={true}
          closeButtonAriaLabel="Close panel"
          onRenderHeader={this.panelHeader.bind(this, translate('ManageAdmin'), this.state.headertitle, "Badge")}
          onRenderFooterContent={this.panelFooter.bind(this, this.manageAdminClosePanel)}
          isOpen={showAdminPanel}
          onDismiss={this.manageAdminClosePanel}
          type={PanelType.medium}
        >
          <CalloutCommandBar firstTab={true} adminData={this.getCategoryAdminData} adminContactErrorMessage={this.getAdminContactErrorMessage} translate={translate} />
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
        {
          showUserPanel &&
          <ContentUsersPanel
            open={showUserPanel}
            onDismiss={this.manageUserClosePanel.bind(this)}
            onRenderHeader={this.panelHeader.bind(this, translate('ManageUser'), this.state.activecoursename, "Group")}
            onRenderFooterContent={this.panelFooter.bind(this, this.manageUserClosePanel.bind(this))}
            adminData={this.getAdminData}
            userData={this.getUserData}
            downloadUsers={this.downloadUserData}
            showDownload={userItems.length > 0 ? true : false}
            saveUserData={this.importUserData}
            isAutoEnrolled={autoEnrolled}
            showBulkUpload={true}
            adminContactErrorMessage={this.getAdminContactErrorMessage}
            FirstNameErrorMessage={this.getFirstNameErrorMessage}
            LastNameErrorMessage={this.getLastNameErrorMessage}
            items={userItems}
            columns={userColumns}
            name={translate('Users')}
            count={usersCount}
            noUserText={translate('NoCourseUsers')}
            scrollBottomCall={() => this.scrollAppendItems()}
            nextPageLink={nextPageLink}
            onSearch={this._onSearch.bind(this)}
            onchangeSearch={this._onchangeSearch.bind(this)}
            isSearchLoading={isSearchLoading}
            searchValue={searchValue}
            isDownloadDisabled={isDownloadDisabled}
            translate={translate}
            groupData={this.state.courseGroups}
            groupDataColumns={this.state.groupColumns}
            noGroupDataText={translate('CourseNotAssignedGroup')}
            currentCourse = {this.state.currentCourse}
          />
        }
        {
          showBulkUploadCoursesPanel &&
          <BulkUploadPanel
            sampleFilePath={constants.sampleCoursesFilePath}
            uploadFileType="ZIP"
            uploadType="courses"
            onUploadDrop={this.onCoursesImport.bind(this)}
            files={this.state.courseFiles}
            onUploadClick={this.handleBulkUploadCoursesUpload}
            onDismisClick={this.handleBulkUploadCoursesPanelClose}
            showUploadPanel={showBulkUploadCoursesPanel}
            courseId={this.state.activecategory}
            _ClearUploadError={this._ClearUploadError}
            isLoading={this.state.zipUploadLoading}
            uploadError={this.state.zipUploadError}
            uploadSuccess={this.state.zipUploadSuccess}
            state={this}
            contact={''}
            translate={translate}
          />
        }
        {
          showBulkUploadLessonsPanel &&
          <BulkUploadPanel
            sampleFilePath={constants.sampleLessonsFilePath}
            uploadFileType="ZIP"
            uploadType="lessons"
            onUploadDrop={this.onLessonsImport.bind(this)}
            files={this.state.lessonFiles}
            onUploadClick={this.handleBulkUploadLessonsUpload}
            onDismisClick={this.handleBulkUploadLessonsPanelClose}
            showUploadPanel={showBulkUploadLessonsPanel}
            courseId={this.state.activecourse}
            _ClearUploadError={this._ClearUploadError}
            isLoading={this.state.zipUploadLoading}
            uploadError={this.state.zipUploadError}
            uploadSuccess={this.state.zipUploadSuccess}
            state={this}
            contact={''}
            translate={translate}
          />
        }
        {showMarketPlace && <Marketplace
            showMarketPlace={showMarketPlace}
            closeMarketPlace={this.closeMarketPlace}
            translate={translate}
            importCourseHandler={this.importCourseHandler}
            categories={this.getAccessCategories()}
            category={this.state.categorForMarketplace}
            selectedLanguage={this.props.selectedLanguage}
        />}
      </React.Fragment >
    );
  }
  scrollAppendItems() {
    var that = this;
    var page = this.state.currentPage + 1;
    var currentUser = this.state.Users;
    var currentCourseID = this.state.courseId;
    ManageCourse(function (res) {
      that.setState({
        Users: currentUser.concat(res.adminModel.Users),
        Admins: res.adminModel.Admins,
        currentUserRole: res.currentUserRole,
        refreshContent: true,
        courseId: currentCourseID,
        usersCount: res.adminModel.TotalUsers,
        adminCount: res.adminModel.TotalAdmins,
        nextPageLink: res.adminModel.NextPageLink,
        currentPage: page,
      });
    }, currentCourseID, null, page, PageLImit);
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
        <PrimaryButton data-automation-id="add-admin-done-btn" className="ms-button-yellow" onClick={dismiss}>{this.props.translate('Done')}</PrimaryButton>
      </div>
    )
  }

  componentWillUnmount = () => {
    if (this.timer) {
      clearTimeout(this.timer);
    }
    if (interval) {
      clearInterval(interval);
    }
    if (this.usersSearchTimer) {
      clearTimeout(this.usersSearchTimer);
    }
  };
}

const CreateCategoryHeader = ({
  translate,
  isEditCategory,
  updateLanguage,
  currentCategory,
  editCategoryInitialOrgId,
  activeCategoryOrgId,
  orgSupportedLanguages
}) => {
  const [language, setLanguage] = useState(null);

  const isEditNotChanged = () => {
    const isOrgNotChanged = (editCategoryInitialOrgId === activeCategoryOrgId);
    return (isEditCategory && isOrgNotChanged && (orgSupportedLanguages.includes(currentCategory.DefaultLanguageCode)))
  };

  const orgDefaultLang =  isEditNotChanged() ? currentCategory.DefaultLanguageCode : orgSupportedLanguages?.split?.(';')?.[0];

  const updateSelectedLaguage = (lang) => {
    setLanguage(lang);
    updateLanguage(lang);
  };

  useEffect(() => {
    updateSelectedLaguage(constants.appLanguages[orgDefaultLang]?.code);
  }, [orgSupportedLanguages]);
  const onRenderTooltipLanguageContent = (text) => {
    return <Text>{text}</Text>;
  };
  const onLanguageSelect = (e, option) => {
    updateSelectedLaguage(option.key);
  };

  return (
    <div className="create-category-header">
      <div className="category-header">
        <Text style={{fontWeight:"bold",flex:"1"}}>
          {isEditCategory
            ? translate("EditCategory", { 0: translate(CollegeMap) })
            : translate("NewCategory", { 0: translate(CollegeMap) })}
        </Text>
        <Dropdown
          disabled={isEditNotChanged()}
          selectedKey={language}
          onChange={onLanguageSelect}
          ariaLabel="select category language"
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
      </div>
      {isEditCategory &&
      getLearningPathLanguages(currentCategory, "Names").length <= 4 ? (
        <Text className="edit-learning-path-infomation">
          {translate("CurrentlyLocalizedLanguage")}
          <Text className="default-lang-class">{` ${
            LanguagesSupported[currentCategory.DefaultLanguageCode]
          }  (default)`}</Text>
          <Text>
            {getLearningPathLanguages(currentCategory, "Names").length >= 1
              ? ", "
              : ""}
          </Text>
          <Text>
            {getLearningPathLanguages(currentCategory, "Names")?.toString()}
          </Text>
        </Text>
      ) : (
        <>
          <Text className="edit-learning-path-infomation">
            {translate("CurrentlyLocalizedLanguage")}
            <Text className="default-lang-class">{` ${
              LanguagesSupported[orgDefaultLang]
            }  (default)`}</Text>
          </Text>
        </>
      )}
    </div>
  );
};

const CategoryEditPanel = ({
  hideEditCategoryPanel,
  translate,
  options = [],
  editLanguages = [],
  currentCategory,
  handleLanguageUpdate,
  onRenderTooltipContent
}) => {
  const [categoryData, setCategoryData] = useState([{LanguageCode: '', Value: ''}]);
  const [categoryEditData, setCategoryEditData] = useState([...editLanguages]);
  const [isAddAnotherLangDisabled , setIsAddAnotherLangDisbled] = React.useState(false);

  React.useEffect(()=>{
    if (options.length === categoryEditData.length) {
      setCategoryData([])
    }
  },[]);

  React.useEffect(()=> {
    if (categoryData.length === (options.length - categoryEditData.length)) {
      setIsAddAnotherLangDisbled(true);
    } else{
      setIsAddAnotherLangDisbled(false);
    }
  },[categoryData,categoryEditData])

  const panelFooter = () => {
    const isDisabled = !validateForm();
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
            <PrimaryButton disabled={isDisabled} className={`btn-parent-color ${isDisabled && 'disabled-lp-add-btn'}`} onClick={handleUpdate}>{translate('Done')}</PrimaryButton>
          </TooltipHost>
        </div>
    )
  };

  const handleUpdate = () => {
    const categoryNames = [{ LanguageCode: currentCategory.DefaultLanguageCode, Value: getLearningPathData(currentCategory, currentCategory.DefaultLanguageCode, "Names")}, ...categoryEditData, ...categoryData];
    const data = createUpdateObject(categoryNames, currentCategory);
    handleLanguageUpdate(data);
  }

  const renderHeader = (props, defaultRenderer) => {
    return (
      <div className='category-edit-panel-header'>
        {defaultRenderer(props)}
        <div className='category-edit-header'>
          <Text>{translate("EditFieldsDescription")}</Text>
        </div>
      </div>
    )
  };

  const OnCategoryTitle = (value, index, isEdit = false) => {
    isEdit ? updateCategoryEditData(value, index) : updateCategoryData(value, index);
  };

  const updateCategoryData = (value, index, keyName = "Value") => {
    const newArr = categoryData.map((obj, arrIndex) => {
      if (arrIndex === index) {
        return {...obj, [keyName]: value};
      }
    
      return obj;
    });
    setCategoryData([ ...newArr ]);
  };

  const onLanguageSelect = (opt, index, isEdit = false) => {
    isEdit ? updateCategoryEditData(opt.key, index, 'LanguageCode') : updateCategoryData(opt.key, index, 'LanguageCode');
  };

  const updateCategoryEditData = (value, index, keyName = "Value") => {
    const newArr = categoryEditData.map((obj, arrIndex) => {
      if (arrIndex === index) {
        return {...obj, [keyName]: value};
      }
    
      return obj;
    });
    setCategoryEditData([ ...newArr ]);
  };

  const modifyLanguageOptions = (lang) => {
    return options.filter(value => (lang === value.key) || ![ ...categoryEditData, ...categoryData ].some(obj => obj.LanguageCode === value.key));
  };

  const handleAddTitle = () => {
    setCategoryData([ ...categoryData, { LanguageCode: '', Value: ''}])
  };

  const handleDelete = (index, isEdit = false) => {
    if (isEdit) {
      const data = categoryEditData.filter((obj, currentIndex) => index != currentIndex);
      setCategoryEditData([ ...data ]);
    } else {
      const data = categoryData.filter((obj, currentIndex) => index != currentIndex);
      setCategoryData([ ...data ]);
    }
  };

  const displayEditLanguageOption = (code) => {
    return options.filter(value => value.key === code);
  };

  const validateForm = () => {
    let isValid = false;
    categoryEditData.map(obj => {
      const prevValue = (editLanguages.find(lang => lang.LanguageCode === obj.LanguageCode) || {}).Value;
      if (obj.Value && obj.Value != prevValue) {
        isValid = true;
      }
    });
    if (categoryEditData.length != editLanguages.length) {
      isValid = true;
    }
    const validCategoryData = categoryData.filter(obj => !!obj.Value && !! obj.LanguageCode);
    isValid = (categoryData.length > 0 && categoryData.length === validCategoryData.length) || isValid;
    return isValid;
  };
  
  return (
    <Panel
      className="category-edit-panel"
      isFooterAtBottom={true}
      isLightDismiss={true}
      closeButtonAriaLabel="Close panel"
      headerText={translate("EditFieldsLabel")}
      onRenderHeader={renderHeader}
      onRenderFooterContent={panelFooter}
      isOpen={true}
      onDismiss={hideEditCategoryPanel}
      type={PanelType.medium}
    >
      <div className='category-edit-panel-body'>
        {categoryEditData.map((obj, index) => (
          <div className='category-edit-item-container'>
            <Text className='category-edit-item-label'>{`${translate("Language")} ${index + 2} `}<a onClick={() => handleDelete(index, true)}>{translate("DeleteLabel")}</a></Text>
            <div key={index} className='category-edit-item'>
              <TextField required={true} value={obj.Value} onChange={(e) => OnCategoryTitle(e.target.value, index, true)} validateOnFocusOut={true} validateOnFocusIn={true} validateOnLoad={false} data-automation-id="category-name-edit" ariaLabel='Enter language' />
              <Dropdown
                selectedKey={obj.LanguageCode}
                onChange={(e, option) => onLanguageSelect(option, index, true)}
                placeholder={translate("DefaultDropdownOption")}
                options={displayEditLanguageOption(obj.LanguageCode)}
                responsiveMode={ResponsiveMode.large}
                disabled={obj.isEdit}
                ariaLabel='Select language'
                styles={{
                  root: {
                    paddingLeft: 10,
                    marginRight: 20,
                    width: '106px',
                  }
                }}
              />
            </div>
          </div>
        ))}
        {categoryData.map((obj, index) => (
          <div className='category-edit-item-container'>
            <Text className='category-edit-item-label'>{`Language ${index + categoryEditData.length + 2} `}<a onClick={() => handleDelete(index)}>{translate("DeleteLabel")}</a></Text>
            <div key={index} className='category-edit-item'>
              <TextField ariaLabel="enter name" required={true} value={obj.Value} onChange={(e) => OnCategoryTitle(e.target.value, index)} validateOnFocusOut={true} validateOnFocusIn={true} validateOnLoad={false} data-automation-id="category-name-edit" />
              <Dropdown
                ariaLabel="select language"
                selectedKey={obj.LanguageCode}
                onChange={(e, option) => onLanguageSelect(option, index)}
                placeholder={translate("DefaultDropdownOption")}
                options={modifyLanguageOptions(obj.LanguageCode)}
                responsiveMode={ResponsiveMode.large}
                disabled={obj.isEdit}
                styles={{
                  root: {
                    paddingLeft: 10,
                    marginRight: 20,
                    width: '106px',
                  }
                }}
              />
            </div>
          </div>
        ))}
        <div className='add-name-container'>
          <a onClick={handleAddTitle} disabled={isAddAnotherLangDisabled}>
            <IconButton
              styles={{ root: { paddingLeft: 0 } }}
              iconProps={{ iconName: 'Add' }}
              ariaLabel={'Add'}
            />
            <Text>{translate("AddInAnotherLanguage")}</Text>
          </a>
        </div>
      </div>
    </Panel>
  );
};

export default withLocalize(Courses);
