import React from 'react';
import DOMPurify from 'dompurify';
import { CommandBar } from 'office-ui-fabric-react/lib/CommandBar';
import { Modal } from 'office-ui-fabric-react/lib/Modal';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import {  Shimmer,
  ShimmerElementsGroup,
  Spinner,
  SpinnerSize,
  Dialog,
  DialogFooter,
  DialogType,
  ShimmerElementType as ElemType} from '@fluentui/react';
  import {
    ShimmerWrapper,
    SpinnerStyles,
    ProfilePrimaryButton
  } from "../users/Profile/ProfilePanel/styles";
import { PrimaryButton, DefaultButton, IconButton } from 'office-ui-fabric-react/lib/Button';
import { Callout } from 'office-ui-fabric-react/lib/Callout';
import ListView from './listViewComponent.jsx';
import { styles, imagefilePath, showLessMoreButtonStyles, showMoreMoreButton, publishButtonStyle, viewAsLearnerButtontStyles } from '../utilities/styles.jsx';
import ConfirmDialog from '../common/ConfirmDialog.jsx';
import Dropzone from 'react-dropzone';
import { UpdateCourseIcon,SummarizePost, loadJsonDoc, ShowCourseAnalytics, fetchChildCourses, getChildCourseStyles,ReviewAndCreate, publishCourse as publishMsLearnCourse, GetSummary } from '../utilities/courseHelper.jsx';
import Alert from 'react-s-alert';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import MeetingDispatch from '../meeting/teams/src/MeetingDispatch';
import {
  TeamsMaxParticipationLimit, MctCourseContentId, MsLearnContentId, DigitalContentContentId,
} from '../utilities/constants.jsx';
import { ViewCourseDetails } from './marketPlace';
import { getMslearnTooltip } from '../utilities/commonhelper';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const {
  CourseMap,
  SuperAdministrator,
  Lesson,
  Quiz,
  maxthumbnailsize,
  supportedThumbnails,
  IsContentSummarizationEnabled
} = window;

let selectedImage = '';
const divStyle = {
  background: styles.background,
}


class CourseEditor extends React.Component {
  constructor(props) {

    super(props);
    this.state = {
      editCourseInfo: false,
      editImageInfo: false,
      courseId: this.props.course.Id,
      lessonscount: 0,
      quizzescount: 0,
      IsPublished: false,
      disablepublishbutton: false,
      hideDialog: true,
      showPreview: false,
      userfiles: [],
      percentComplete: 0,
      isProcessing: false,
      showModalLoader:false,
      summarizeData: [],
      coursecontent: [],
      unmountlistview: false,
      childCourses: null,
      showModal: false,
      currentCourse: { ...props.course },
      hideMeetingDialog: true,
      enableMeetings: (window.enableMeetings.toLowerCase() === "true") ? true : false,
      hideSummarizeCourseButton: true,
      hideRegenerateSummaryButton: true,
      hideGetSummaryButton: true,
      disableSummarizeButton: false,
      hideSummaryButton: true,
    };
    //this.listview = React.createRef();
    this._onCourseShowMenuClicked = this._onCourseShowMenuClicked.bind(this);
    this._onCourseCalloutDismiss = this._onCourseCalloutDismiss.bind(this);
    this.ReplaceimageInfo = this.ReplaceimageInfo.bind(this);
    this.ReplaceimageInfoDismiss = this.ReplaceimageInfoDismiss.bind(this);
    this.AddNewLesson = this.AddNewLesson.bind(this);
    this.AddNewQuiz = this.AddNewQuiz.bind(this);
    this.AddNewExam = this.AddNewExam.bind(this);
    this.PublishCourse = this.PublishCourse.bind(this);
    this.dismissDialog = this.dismissDialog.bind(this);
    this.confirmDialog = this.confirmDialog.bind(this);
    this.createCourseUser = this.createCourseUser.bind(this);
    this.UpdatePage = this.UpdatePage.bind(this);
    this.UpdateContentSummarizationButton = this.UpdateContentSummarizationButton.bind(this)
  }

  _onCourseShowMenuClicked() {
    this.setState({
      editCourseInfo: !this.state.editCourseInfo
    });
  }

  _onCourseCalloutDismiss() {
    this.setState({
      editCourseInfo: false
    });
  }

  componentDidMount() {
    if (this.props.course.ImportContentType != 1) {
      this.props.getOrgLanguages(this.props.course.OrganizationId)
      this.UpdateComponentState(this);
    } else {
      this.updateMslearnCourse(this);
    }
  }

  componentDidUpdate(previousProps, previousState) {
    if (previousProps.course.Id != this.props.course.Id) {
      this.setState({ courseId: this.props.course.Id, childCourses: undefined, currentCourse: { ...this.props.course } },
        () => {
          if (this.props.course.ImportContentType != 1) {
            this.UpdateComponentState(this);
          } else {
            this.updateMslearnCourse(this);
          }
        });
        window.scrollTo(0, 0); // reset the scroll position.
    }
  }

  UpdateContentSummarizationButton(summaryProgress, self) {
    if (summaryProgress === "None") {
      self.setState({
        hideSummarizeCourseButton: false,
        hideRegenerateSummaryButton: true,
        hideGetSummaryButton: true,
        disableSummarizeButton: false
      })
    } else if (summaryProgress === "Failed") {
      self.setState({
        hideSummarizeCourseButton: true,
        hideRegenerateSummaryButton: false,
        hideGetSummaryButton: true,
        disableSummarizeButton: false
      })
    } else if (summaryProgress === "Generated") {
      self.setState({
        hideSummarizeCourseButton: true,
        hideRegenerateSummaryButton: true,
        hideGetSummaryButton: false,
        disableSummarizeButton: false
      })
    } else {
      self.setState({
        hideSummarizeCourseButton: false,
        hideRegenerateSummaryButton: true,
        hideGetSummaryButton: true,
        disableSummarizeButton: true
      })
    }
  }

  UpdatePage() {
    this.UpdateComponentState(this);
  }

  updateChildCourses = (createdId) => {
    const childCourseList = this.GetChildCourses(this.props.course.Id);
    const currentCourse = childCourseList.find((item) => item.Id === (createdId || this.state.currentCourse.Id)) || this.props.course;
    this.setState(prevState => ({
      ...prevState,
      childCourses: childCourseList,
      currentCourse: currentCourse,
      courseId: currentCourse.Id
    }));
    this.props.updateExistingCourseLanguages(childCourseList, this.props.course);
    createdId && this.UpdateComponentState(this, currentCourse);
  }

  handleDelete = (deleteId) => {
    const childCourseList = this.state.childCourses.filter((course) => course.Id != deleteId);
    const currentCourse = { ...this.props.course };
    this.setState(prevState => ({
      ...prevState,
      childCourses: childCourseList,
      currentCourse: currentCourse,
      courseId: currentCourse.Id
    }), () => {
      this.UpdateComponentState(this, currentCourse);
    });
    this.props.updateExistingCourseLanguages(childCourseList, this.props.course);
  }

  async UpdateComponentState(self, course) {
    let childCourseList = [];
    if (self.props.course.ImportContentType === MctCourseContentId) {
      childCourseList = self.state.childCourses ? self.state.childCourses : self.GetChildCourses(self.props.course.Id);
      self.props.updateExistingCourseLanguages(childCourseList, self.props.course);
    }
    const courseId = course ? course.Id : self.state.courseId;
    var coursecontent = self.GetCourseContent(courseId);

    var lessonscount = $.grep(coursecontent, function (courseitem) {
      return courseitem.ItemType == Lesson;
    }).length;

    var quizzescount = $.grep(coursecontent, function (courseitem) {
      return courseitem.ItemType == Quiz;
    }).length;

    var unpublishedLength = $.grep(coursecontent, function (courseitem) {
      return courseitem.IsPublished == false;
    }).length;

    var publishedLength = $.grep(coursecontent, function (courseitem) {
      return courseitem.IsPublished == true;
    }).length;
    const currentCourse = course || self.state.currentCourse;
    self.setState({
      coursecontent: coursecontent,
      lessonscount: lessonscount,
      quizzescount: quizzescount,
      IsPublished: (unpublishedLength == 0 ? true : false),
      disablepublishbutton: (unpublishedLength == 0 ? true : false),
      showPreview: (publishedLength > 0 ? true : false),
      childCourses: childCourseList,
      currentCourse: currentCourse,
      courseId,
      hideMeetingDialog: true,
      showModal: false,
    });
    let checkFlag = false
    $.each(coursecontent, function (i, item) {
      if (item.ItemType === "Lesson" && item.Data.SummaryGenerationStatus && item.Data.SummaryGenerationStatus === "None") {
        checkFlag = true
      }
    });
    if (currentCourse.SummaryGenerationStatus === "Generated" && checkFlag) {
      self.UpdateContentSummarizationButton("None", self)
    } else {
      self.UpdateContentSummarizationButton(currentCourse.SummaryGenerationStatus, self)
    }
    var showlessonaddcard = currentCourse.HasEditAccess && (coursecontent.length == 0 ? true : false);
    self.props.course.ImportContentType === MctCourseContentId && self.listview.InitializeState(showlessonaddcard, courseId);
    self.listview.UpdateVideoProgress(courseId);
  }

  updateMslearnCourse = (self, course) => {
    const courseId = course ? course.Id : self.state.courseId;
    const coursecontent = self.GetCourseContent(courseId);
    const IsPublished = coursecontent && coursecontent[0] && coursecontent[0].IsPublished;

    self.setState({
      coursecontent: coursecontent,
      IsPublished: IsPublished,
      disablepublishbutton: (IsPublished ? true : false),
      showPreview: (IsPublished ? true : false),
      currentCourse: course || self.state.currentCourse,
      courseId,
      hideMeetingDialog: true
    });
  }

  fetchChildCourseItems = () => {
    const { caseModifiedLanguages } = this.props;
    const list = !!this.state.childCourses ? this.state.childCourses.map(course => {
      const currentCourse = this.state.currentCourse.Id === course.Id;
      return ({
        key: `${course.Id}-${course.ContentLanguage}`,
        id: `child-course-${course.Id}`,
        name: caseModifiedLanguages[course.ContentLanguage.toLowerCase()],
        className: `child-course-item ${currentCourse ? 'active' : ''}`,
        ParentCourseId: course.ParentCourseId,
        disabled: currentCourse,
        onClick: () => {
          this.UpdateComponentState(this, course)
        },
        buttonStyles: getChildCourseStyles('child-course-item'),
      })
    }) : [];

        const availableCourseTranslations = (this.props.languagesEnabled?.split?.(';') || []).filter((item) => {
            const lowerCaseItem = item.toLowerCase();
            const currentLang = lowerCaseItem === this.props.course.ContentLanguage.toLowerCase() || (this.state.childCourses && this.state.childCourses.find(enabledItem => lowerCaseItem === enabledItem.ContentLanguage.toLowerCase()));
            return !currentLang && item;
        });
        let disabledItemText = '';
        if (this.props.course.EnrollmentType === 1) {
            disabledItemText = this.props.translate('AutoEnrollNotSupportTranslations');
        } else {
            // disabledItemText = this.props.languagesEnabled.split(';').length < 2 ? this.props.translate('MinimumLanguageCount') : (!availableCourseTranslations.length ? this.props.translate('AllCourseTranslationsExist') : disabledItemText);
            disabledItemText =  (!availableCourseTranslations.length ? this.props.translate('AllCourseTranslationsExist') : disabledItemText);
        }

        return ([
            {
                key: `${this.props.course.Id}-${this.props.course.ContentLanguage}`,
                id: `parent-course-${this.props.course.Id}`,
                name: caseModifiedLanguages[this.props.course.ContentLanguage.toLowerCase()],
                className: `parent-course-item ${this.props.course.Id === this.state.currentCourse.Id ? 'active' : ''}`,
                ParentCourseId: -1,
                disabled: this.props.course.Id === this.state.currentCourse.Id,
                onClick: () => {
                    this.UpdateComponentState(this, this.props.course)
                },
                buttonStyles: getChildCourseStyles('parent-course-item')
            },
            ...list,
            {
                key: 'add-new-child-course',
                id: 'add-new-child-course',
                ariaLabel:'view more',
                name: !!disabledItemText ?
                    <TooltipHost
                        content={disabledItemText}
                        calloutProps={{ gapSpace: 0 }}
                    >
                        {this.props.translate('AddChildCourseLabel')}
                    </TooltipHost> : this.props.translate('AddChildCourseLabel'),
                /** Disable if single language is enabled on platform or enrollment type is Auto enroll learners */
                disabled: !!disabledItemText || !this.props.course.HasEditAccess,
                iconProps: {
                    iconName: 'Add',
                    className: 'child-course-add',
                    styles: {
                        root: {
                            color: '#FFF',
                        }
                    }
                },
                ParentCourseId: this.props.course.Id,
                className: 'add-new-child-course',
                onClick: (e) => this.props.createCourse(e, { Id: this.props.course.ParentId },this.props.course, {
                    ParentCourseId: this.props.course.Id,
                    Name: ""
                }),
                buttonStyles: {
                    root: {
                        '&.add-new-child-course': {
                            backgroundColor: '#310A57',
                            color: '#FFF',
                            borderRight: '1px solid #310A57',
                            boxShadow: '5px 0px 18px rgba(0, 0, 0, 0.25)',
                        },
                        '&.add-new-child-course.is-disabled': {
                            color: '#a6a6a6',
                            pointerEvents: 'auto'
                        },
                        '&.add-new-child-course.is-disabled .child-course-add': {
                          color: '#a6a6a6'
                        },
                        '&.add-new-child-course:hover .child-course-add': {
                            color: '#201f1e'
                        },
                        '&.add-new-child-course.is-disabled:hover .child-course-add': {
                            color: '#a6a6a6'
                        }
                    }
                }
            },
        ]);
    }

  GetCourseContent(courseId) {
    var coursedata = loadJsonDoc(courseId, this);
    var coursecontent = coursedata.getJsonDOM();
    if (coursecontent && coursecontent.length) {
      for (let i = 0; i < coursecontent.length; i++) {
        if (coursecontent[i].Data.hasOwnProperty("SummaryGenerationStatus")) {
          this.setState({ hideSummaryButton: false });
          break;
        } else {
          this.setState({ hideSummaryButton: true });
        }
      }
    }
    return coursecontent ? coursecontent : [];
  }

  GetChildCourses(courseId) {
    var coursedata = fetchChildCourses(courseId);
    var coursecontent = coursedata.getJsonDOM();
    return coursecontent ? coursecontent : [];
  }

  dismissDialog() {
    this.setState({ hideDialog: true });
  }

  confirmDialog() {
    this.setState({ hideDialog: true });
    this.props.course.ImportContentType === MsLearnContentId ? publishMsLearnCourse(this.state.courseId, this) : this.listview.UpdateCoursePublishStatus(this.state.courseId);
  }

  PublishCourse() {
    this.setState({
      hideDialog: false
    });
  }

  AddNewLesson() {
    this.listview.AddNewLesson();
  }

  AddNewQuiz() {
    this.listview.AddNewQuiz();
  }
  AddNewExam() {
    this.listview.AddNewExam();
  }

  getPublishedStatus(published) {
    this.state.setState({
      IsPublished: published
    })
  }

  showPreview(showPreview) {
    this.state.setState({
      showPreview: showPreview
    })
  }

  getPublishedButtonStatus(disabled) {
    this.state.setState({
      disablepublishbutton: disabled
    })
  }

  msLearnPublishStatus = () => {
    this.setState({
      IsPublished: true,
      showPreview: true,
      disablepublishbutton: true
    });
  }

  ReplaceimageInfo() {
    this.props.course.HasEditAccess && this.setState({
      editImageInfo: !this.state.editImageInfo
    });
  }

  Preview() {
    let url = `/#/course/${this.state.courseId}/item/null`;
    window.open(url, '_blank');
  }

  analytics() {
    let parentContext = this.props.parentContext;
    ShowCourseAnalytics(this.props.course.ParentId, this.props.course.Id, this.props.course.Name, parentContext.props);
  }

  createCourseUser() {
    this.props.manageEUser(null, 'category', this.props.course, 'course');
  }

  onImport(userfiles) {
    const { translate } = this.props;
    if (userfiles[0] != null) {
      if (userfiles[0].size > maxthumbnailsize * 1000) {
        Alert.error(`${translate('ImageSizeError')} ${maxthumbnailsize} KB.`);
        selectedImage = "";
      } else {
        selectedImage = userfiles[0].preview;
      }
    }
    else {
      Alert.error(translate('ErrorUnsupportedThumbnailFileExtension'));
      selectedImage = "";
    }
    this.setState({ userfiles });
  }

  ReplaceimageInfoDismiss() {
    this.setState({
      editImageInfo: false,
      userfiles: []
    });
    selectedImage = '';
  }

  UpdateCourse() {
    if (this.state.userfiles[0] != null) {
      UpdateCourseIcon(this.state.currentCourse, this.state.userfiles, this.props.parentContext, this);
      selectedImage = '';
    } else {
      Alert.error(this.props.translate('FileSelectionMessage'));
    }
  }

  fetchItems = (showAllItems = true) => {
    const { translate, course } = this.props;
    const isParentCourse = this.state.currentCourse.ParentCourseId === this.state.currentCourse.Id;
    const autoEnrolled = this.props.course.EnrollmentType == 1;
    const isMslearnCourse = this.state.currentCourse.ImportContentType === MsLearnContentId;
    const hasAccess = course.HasEditAccess;
    const parentCourseItems = [
      {
        key: "viewAnalytics",
        iconProps: {
          iconName: "PieSingle",
          disabled: isMslearnCourse,
        },
        disabled: isMslearnCourse,
        name: translate('ViewAnalytics'),
        onClick: this.analytics.bind(this),
      },
      ...(hasAccess ? [{
        key: "manageUsers",
        iconProps: {
          iconName: "Group"
        },
        name: translate('ManageUsers'),
        onClick: this.createCourseUser.bind(this),
        title: autoEnrolled ? translate('ManageUsersNotSupported') : translate('ManageUsers'),
        disabled: autoEnrolled
      },
      {
        key: 'manage',
        iconProps: {
          iconName: 'Badge',
        },
        name: translate('ManageAdmin'),
        onClick: (e) => this.props.manageAdmin(e, this.props.category, this.props.course, 'course')
      }] : [])
    ];
    const invidualCourseItems = [
      ...(hasAccess ? [{
        key: 'editcourse',
        iconProps: {
          iconName: 'Edit',
        },
        name: translate('EditCourseDetails', { 0: translate(CourseMap) }),
        onClick: () => this.props.replaceCourse(this.state.currentCourse.ParentId, isParentCourse ? this.props.course : this.state.currentCourse)
      },
      ...(this.props.course.ImportContentType === MctCourseContentId ? [{
        key: 'bulk',
        iconProps: {
          iconName: 'CloudUpload'
        },
        name: translate('BulkUploadName', { 0: translate('Lessons') }),
        onClick: () => this.props.BulkUploadCourseItems(this.state.currentCourse.Id)
      }]: [])] : []),
      ...((this.props.course.ImportContentType === MctCourseContentId || this.props.course.ImportContentType === DigitalContentContentId) ? [{
        key: 'export',
        iconProps: {
          iconName: 'Download'
        },
        name: translate('DownloadCourseContent'),
        onClick: () => this.props.OnExportCoursesClicked(this.state.currentCourse.Id)
      }] : []),
      ...(hasAccess ? [{
        key: 'delete',
        iconProps: {
          iconName: 'Delete'
        },
        'data-automation-id': 'delete-course-link',
        name: this.state.currentCourse.ParentCourseId === this.state.currentCourse.Id ? translate('DeleteCourse', { 0: translate(CourseMap) }) : translate('DeleteChildCourseTranslation'),
        onClick: () => this.props.DeleteChildDetails(this.state.currentCourse)
      }] :[]),
    ];
    const allItems = [
      ...(this.state.showPreview ? [{
        key: 'viewAsLearner',
        iconProps: {
          iconName: "View"
        },
        name: translate('Preview'),
        onClick: this.props.course.ImportContentType === MsLearnContentId ? this.openBlankWindow : this.Preview.bind(this),

      }] : []),
      ...(isParentCourse ? [...parentCourseItems] : []),
      ...invidualCourseItems,
    ];
    const someItems = [
      ...(isParentCourse && hasAccess ? [{
        key: 'manage',
        iconProps: {
          iconName: 'Badge',
        },
        name: translate('ManageAdmin'),
        onClick: (e) => this.props.manageAdmin(e, this.props.category, this.props.course, 'course')
      }] : []),
      ...invidualCourseItems
    ];
    return showAllItems ? allItems : someItems;
  }

    createMeeting() {
      trackEvent({
        name: IEventNames.createMeetingClick,
        pageName: IEventPages.content,
        eventType: IEventTypes.click,
      });
        this.props.manageEUser(null, 'category', this.props.course, 'course', false)
        if (this.props.users) {
            this.setState({
                hideMeetingDialog: false,
            });
        }
    }
  
  openBlankWindow = (e, url = this.state.currentCourse.ImportContentURL) => {
    e.preventDefault();
    window.open(url, '_blank');
  }

  onClickSummarize = async (forceGenerate = false) => {
    let { Name } = this.state.currentCourse.ParentCourseId === this.state.currentCourse.Id ? this.props.course : this.state.currentCourse;
    const { coursecontent, courseId } = this.state;
    if (coursecontent?.length > 0) {
      trackEvent({
        name: IEventNames.summarizeContentClick,
        pageName: IEventPages.content,
        eventType: IEventTypes.click,
      })
      await SummarizePost(courseId, Name, forceGenerate, this)
    }
  }

  onClickGetSummary = () => {
    const { courseId } = this.state;
    GetSummary(courseId, this)
  }

  onDismissModal=()=>{
    this.setState({
      showModal: false
  });
  }

  updateTextAreaValue = (value, index) => {
    const summarizeData = [...this.state.summarizeData];
    summarizeData[index].ModifiedSummary = value;
    this.setState({ summarizeData });
  }

  onClickReview = () => {
    let { Name } = this.state.currentCourse.ParentCourseId === this.state.currentCourse.Id ? this.props.course : this.state.currentCourse;
    const CourseId = this.state.currentCourse.ParentCourseId === this.state.currentCourse.Id ? this.props.course.Id : this.state.currentCourse.Id;
    const { summarizeData } = this.state;
    const payLoad = {
      userSummaries: summarizeData?.map(val => {
        return {
          LessonId: val.LessonId,
          LessonName: val.LessonName,
          ModifiedSummary: val.ModifiedSummary
        }
      }),
      courseName: Name
    }
    ReviewAndCreate(payLoad, this, CourseId, this.listview)
  }

  render() {
    const { editCourseInfo, editImageInfo, IsPublished, lessonscount, quizzescount, disablepublishbutton, courseId, showPreview, coursecontent, unmountlistview, showModal,summarizeData,showModalLoader } = this.state;
    const { translate, manageEUser, replaceCourse, editCourse, course, category, CreateCourseIcon, showPreviewbutton, parentContext, manageAdmin, DeleteChildDetails } = this.props;
    let { Name, Logo } = this.state.currentCourse.ParentCourseId === this.state.currentCourse.Id ? this.props.course : this.state.currentCourse;
    Name = DOMPurify.sanitize(Name);
    Logo = DOMPurify.sanitize(Logo);
    const imageName = Logo != '' ? Logo : "/Content/images/media_fallback_icon_350px.png";
    const ExamButton = <span className="customTooltip" onClick={this.AddNewExam}>
        <Icon iconName="CompanyDirectory" className="ms-IconExample" />
        {translate('AddExam')}
      </span>

    const itemsNonFocusable = [
      {
        key: 'newLesson',
        id: 'newLessonButton',
        name: translate('NewLesson'),
        iconProps: {
          iconName: 'PageAdd'
        },
        'data-automation-id': "course-new-lesson-btn",
        onClick: this.AddNewLesson
      },
      {
        key: 'newAssessment',
        name: translate('NewAssessment'),
        ariaLabel: translate('NewAssessment'),
        'data-automation-id': "course-new-assesment-btn",
        iconProps: {
          iconName: 'PageListSolid'
        },
        subMenuProps: {
          role:'menu',
          items: [
            {
              key: 'addPracticeQuiz',
              name: translate('AddPracticeQuiz'),
              ariaLabel: translate('AddPracticeQuiz'),
              iconProps: {
                iconName: 'PageListSolid'
              },
              ariaLabel: 'PracticeTest',
              role: 'button',
              onRender: (item) => {
                return (<span role="menuitem" tabIndex={0}  data-is-focusable={true} key={item.name} className="customTooltip" onClick={this.AddNewQuiz}><Icon iconName={item.iconProps.iconName} className="ms-IconExample" /> {item.name}</span>)
              }
            },
            {
              key: 'addExam',
              name: translate('AddExam'),
              ariaLabel: translate('AddExam'),
              iconProps: {
                iconName: 'CompanyDirectory'
              },
              ariaLabel: 'Exam',
              role: 'button',
              onRender: (item) => {
                return (
                  <div role="menuitem" tabIndex={0} data-is-focusable={true} key={item.name} className="tooltipbox">
                    {ExamButton}
                  </div>
                )
              }
            }
          ]
        }
      },
    ];

    const farItem = [
      {
        key: "summarization",
        id: "summarization",
        name: translate("SummarizeCourse"),
        iconProps: {
          iconName: "EntitlementRedemption",
        },
        "data-automation-id": "summarization-new-lesson-btn",
        style: {
          display: this.state.hideSummarizeCourseButton
            ? "none"
            : this.state.hideSummaryButton
            ? "none"
            : IsContentSummarizationEnabled
            ? "block"
            : "none",
        },
        disabled: this.state.disableSummarizeButton,
        onClick: () => this.onClickSummarize(false),
      },
      {
        key: "get-summary",
        id: "get-summary",
        name: translate("GetSummary"),
        iconProps: {
          iconName: "EntitlementRedemption",
        },
        "data-automation-id": "get-summary-btn",
        style: {
          display: this.state.hideGetSummaryButton
            ? "none"
            : this.state.hideSummaryButton
            ? "none"
            : IsContentSummarizationEnabled
            ? "block"
            : "none",
        },
        onClick: () => this.onClickGetSummary(),
      },
      {
        key: "regenerate-summary",
        id: "regenerate-summary",
        name: translate("RegenerateSummary"),
        iconProps: {
          iconName: "EntitlementRedemption",
        },
        "data-automation-id": "regenerate-summary-btn",
        style: {
          display: this.state.hideRegenerateSummaryButton
            ? "none"
            : this.state.hideSummaryButton
            ? "none"
            : IsContentSummarizationEnabled
            ? "block"
            : "none",
        },
        onClick: () => this.onClickSummarize(true),
      },
    ]; 

    return (
      <div className={`main-wrapper content-wrapper ms-bgColor-neutralLighter ${course.ImportContentType != MctCourseContentId ? 'marketplace-content-wrapper' : course.HasEditAccess === false ? 'common-content-wrapper' : ''} `}>
        <div className="main-top-head-sticky">
          {course.ImportContentType === MctCourseContentId && <CommandBar
            className="language-list-command-bar"
            styles={{
              root: {
                backgroundColor: '#310A57',
                paddingLeft: 0,
                height: 37,
              }
            }}
            overflowButtonProps={{
              className: 'overflow-button',
              menuProps: {
                className: 'over-flow-callout',
                items: [],
              },
              styles: {
                root: {
                  backgroundColor: '#40116D'
                }
              }
            }}
            items={this.fetchChildCourseItems()}
          />}
          <div className="head-title-top ms-fontColor-white" style={divStyle}>
            <div className="ms-clearfix flex-box">
              <div className="media-main">
                <div className="media-img ms-hiddenMdDown" ref={(imageButton) => this.couresImageInfo = imageButton} >
                  <img className={`${!course.HasEditAccess && 'disable-img-access'}`} onClick={this.ReplaceimageInfo} src={imageName} alt={translate('ReplaceCourseIcon')} />
                </div>
                <div className="media-head-right" ref={(menuButton) => this._menuButtonElement = menuButton}>
                  <h4 className="ms-fontSize-l ms-fontWeight-semibold text-trucate" title={Name}>{Name}
                    {/* <IconButton className="ms-fontColor-white ms-hiddenMdDown" iconProps={{ iconName: 'Edit'}} title={translate('EditCourseInfo', { 0: translate(CourseMap) })} ariaLabel='Edit Course Info' onClick={ this._onCourseShowMenuClicked} /> */}
                  </h4>
                  <small className="ms-fontSize-mi ms-fontWeight-semilight">
                    {lessonscount > 0 && quizzescount > 0 &&
                      <span>{lessonscount} {lessonscount > 1 ? translate('Lessons') : translate('Lesson')} | {quizzescount} {quizzescount > 1 ? translate('Quizzes') : translate('Quiz')}</span>
                    }
                    {lessonscount > 0 && quizzescount == 0 &&
                      <span>{lessonscount} {lessonscount > 1 ? translate('Lessons') : translate('Lesson')}</span>
                    }
                    {lessonscount == 0 && quizzescount > 0 &&
                      <span>{quizzescount} {quizzescount > 1 ? translate('Quizzes') : translate('Quiz')}</span>
                    }
                  </small>
                </div>
              </div>
              <div className="course-button-group">
                <div className="course-button-sub-group">
                    {this.state.enableMeetings &&
                        <TooltipHost
                            content={

                                (this.state.hideMeetingDialog ||
                                    !(
                                        this.props.users.length >= TeamsMaxParticipationLimit ||
                                        this.props.users.length <= 0
                                    ))
                                    ? translate('CreateMeetingPrompt')
                                    : translate('MaxParticipationPrompt', { 0: translate("CourseSectionText").toLowerCase() , 1: TeamsMaxParticipationLimit.toString() })
                            }
                            calloutProps={{ gapSpace: 0 }}
                        >
                            <IconButton
                                role="button"
                                className="icon-rounded"
                                iconProps={{ iconName: "TeamsLogo" }}
                                ariaLabel="Create a meeting"
                                onClick={this.createMeeting.bind(this)}
                            />
                        </TooltipHost>
                    }
                  {showPreview &&
                    <TooltipHost content={translate('Preview')} calloutProps={{ gapSpace: 0 }}>
                      <IconButton role="button" className="icon-rounded" iconProps={{ iconName: 'View' }} ariaLabel={translate('Preview')} onClick={this.props.course.ImportContentType === MsLearnContentId ? this.openBlankWindow : this.Preview.bind(this)} data-automation-id="preview-btn" />
                    </TooltipHost>
                  }
                  {this.state.currentCourse.ParentCourseId === this.state.currentCourse.Id && (
                    <React.Fragment>
                      <TooltipHost content={this.state.currentCourse.ImportContentType === MsLearnContentId ? getMslearnTooltip(translate) : translate('ViewAnalytics')} calloutProps={{ gapSpace: 0 }}>
                        <IconButton role="button" disabled={this.state.currentCourse.ImportContentType === MsLearnContentId} className="icon-rounded" iconProps={{ iconName: 'PieSingle' }} ariaLabel={translate('ViewAnalytics')} onClick={this.analytics.bind(this)} data-automation-id="analytics-btn" />
                      </TooltipHost>
                      {course.HasEditAccess && <TooltipHost content={this.state.currentCourse.EnrollmentType == 1 ? translate('ManageUsersNotSupported') : translate('ManageUsers')} calloutProps={{ gapSpace: 0 }}>
                        <IconButton role="button" className="icon-rounded" iconProps={{ iconName: 'Group' }} ariaLabel="Manage Users" onClick={this.createCourseUser} data-automation-id="user-list-btn" disabled={this.state.currentCourse.EnrollmentType == 1} />
                      </TooltipHost>}
                    </React.Fragment>
                  )}
                </div>
                <TooltipHost content={translate('More')} calloutProps={{ gapSpace: 0 }}>
                  <IconButton
                    id="show-less-moreButton"
                    role="button"
                    className="icon-more icon-rounded"
                    styles={showLessMoreButtonStyles}
                    iconProps={{ iconName: 'More' }}
                    ariaLabel={translate('More')}
                    data-automation-id = "couse-more-btn"
                    menuProps={{
                      shouldFocusOnMount: true,
                      className: "ms-sidebar-callout",
                      items: this.fetchItems(false)
                    }}
                  />
                  <IconButton
                    id="show-more-moreButton"
                    role="button"
                    className="icon-more icon-rounded"
                    styles={showMoreMoreButton}
                    iconProps={{ iconName: 'More' }}
                    ariaLabel={translate('More')}
                    menuProps={{
                      shouldFocusOnMount: true,
                      className: "ms-sidebar-callout",
                      items: this.fetchItems()
                    }}
                  />
                </TooltipHost>
                {(lessonscount > 0 || quizzescount > 0) &&
                  <TooltipHost content={translate('Publish')} calloutProps={{ gapSpace: 0 }}>
                    <PrimaryButton
                      role="button"
                      ariaLabel={translate('Publish')}
                      iconProps={{ iconName: 'Upload' }}
                      disabled={disablepublishbutton || !course.HasEditAccess}
                      className="ms-button-yellow"
                      text={IsPublished ? translate('Published') : translate('Publish')}
                      styles={publishButtonStyle}
                      onClick={((e) => this.PublishCourse(e))}
                      data-automation-id="publish-course-btn"
                    />
                  </TooltipHost>
                }
              </div>
            </div>
          </div>
          {course.ImportContentType === MctCourseContentId && course.HasEditAccess && <div className="ms-container">
            <CommandBar className="commandbarMenu" farItems={farItem} isSearchBoxVisible={false} items={itemsNonFocusable} />
            <Modal
              titleAriaId={'summarization'}
              isOpen={showModal}
              onDismiss={() => this.setState({ showModal: false, showModal: [] })}
              containerClassName="ms-modalExample-container"
            >
              <div className="ms-modalExample-header">
                <span className="ms-modalheading">{translate('SummaryOf', { 0: Name })}</span>
                <IconButton
                  iconProps={{ iconName: 'Cancel' }}
                  title={translate('CancelSmall')}
                  ariaLabel="Cancel"
                  className="ms-dialog-cancel"
                  onClick={this.onDismissModal}
                />
              </div>
              <div className="ms-modalExample-body" data-is-scrollable="true" style={{ height: "calc(80vh - " + 100 + "px)", marginTop: 100 + "px" }}>
                {showModalLoader && <Spinner size={SpinnerSize.large} styles={SpinnerStyles} />}
                {
                  summarizeData?.map((value, index) => <>
                    <h3>{translate('SummaryOf', { 0: value.LessonName })}</h3>
                    <TextField multiline rows={6} onChange={(e) => this.updateTextAreaValue(e.target.value, index)} defaultValue={value.ModifiedSummary} />
                  </>)
                }
              </div>

              <div className='ms-modalExample-footer' style={{ heigh: 50, padding: 8, textAlign: 'right', background: '#ffffff' }}>
                <PrimaryButton onClick={this.onClickReview}>{translate('ReviewPlusCreate')}</PrimaryButton>
              </div>
            </Modal>
          </div>}
        </div>
        <div className="main-body-content">
          {course.ImportContentType === MsLearnContentId ? <div className="view-imported-course"><ViewCourseDetails
            translate={translate}
            currentCourse={{
                LogoURL: course.Logo,
                CourseName: course.Name,
                CourseDescription: course.Description
              }}
            />
            <span className="view-as-learner-info">{translate("ViewLearnerInfo")}</span>
            <DefaultButton
              role="button"
              ariaLabel="View as learner"
              ariaDescription="View as learner"
              onClick={this.openBlankWindow}
              text={translate("Generic_View_Learner")}
              styles={viewAsLearnerButtontStyles}
              data-automation-id="View-as-learner-btn"
            />
            </div> : <div className="ms-container">
            {!unmountlistview &&
              <ListView
                courseId={courseId}
                ref={el => this.listview = el}
                state={this}
                IsPublished={this.getPublishedStatus}
                disablepublishbutton={this.getPublishedButtonStatus}
                showPreviewbutton={this.showPreview}
                coursecontent={coursecontent}
                UpdateComponentState={this.UpdateComponentState}
                translate={translate}
                course={this.props.course}
              />
            }
          </div>}
        </div>
        {!this.state.hideMeetingDialog && !(this.props.users.length >= TeamsMaxParticipationLimit || this.props.users.length <= 0) &&
            <MeetingDispatch
                parentContext={this.props.parentContext}
                groupName={this.props.course.Name}
                items={this.props.users}
            />
        }
        <ConfirmDialog confirmDialogProp={this.state.hideDialog} title={translate('Home_CEditor_ByPublishing', { 0: translate(CourseMap), 1: translate(CourseMap) })} dismissDialog={this.dismissDialog} saveDialog={this.confirmDialog} />

        {editCourseInfo && (
          <Callout className='ms-custom-callout' role={'alertdialog'} isBeakVisible={false} gapSpace={20} target={this._menuButtonElement} onDismiss={this._onCourseCalloutDismiss} setInitialFocus={true} >
            <div className='ms-CalloutExample-header'>
              <h4 className='ms-custom-Callout-title ms-font-xl'>
                {translate('Edit')}
              </h4>
            </div>
            <div className='ms-custom-Callout-inner'>
              <TextField label={translate('CourseNameLabel')} required={true} ariaLabel={translate('CourseNameStatic')} />
              <TextField label={translate('CourseDescriptionLabel')} multiline rows={4} ariaLabel={translate('CourseDescription')} />
              <div className="ms-textAlignRight btm-button">
                <DefaultButton role="button" ariaLabel={translate('CancelSmall')} text={translate('CancelSmall')} onClick={this._onCourseShowMenuClicked} />
                <PrimaryButton role="button" ariaLabel={translate('SaveSmall')} onClick={this.CreateCourse} className="ms-button-yellow" text={translate('SaveSmall')} />
              </div>
            </div>
          </Callout>
        )}
        {editImageInfo && (
          <Callout className='ms-custom-callout' role={'alertdialog'} isBeakVisible={false} gapSpace={20} target={this.couresImageInfo} onDismiss={this.ReplaceimageInfoDismiss} setInitialFocus={true} >
            <div className='ms-CalloutExample-header'>
              <h4 className='ms-custom-Callout-title ms-font-xl'>
                {translate('EditCourseIcon', { 0: translate(CourseMap) })}
              </h4>
            </div>
            <div className='ms-custom-Callout-inner'>
              <img src={selectedImage == '' ? imageName : selectedImage} alt={translate('CourseImage')} style={imagefilePath} />
              <Dropzone onDrop={this.onImport.bind(this)} accept={supportedThumbnails} className="upload-icon">
                <span aria-describedby="uploadbtn" className="btn-custom-default ms-bgColor-neutralLighter ms-fontColor-neutralPrimary">{translate('ReplaceString')}</span>
              </Dropzone>
              <div className="ms-textAlignRight btm-button">
                <DefaultButton role="button" ariaLabel={translate('CancelSmall')} text={translate('CancelSmall')} onClick={this.ReplaceimageInfoDismiss} />
                <PrimaryButton role="button" ariaLabel={translate('SaveSmall')} onClick={this.UpdateCourse.bind(this)} className="ms-button-yellow" text={translate('SaveSmall')} />
              </div>
            </div>
          </Callout>
        )}
      </div>
    );
  }
}

export default CourseEditor;
