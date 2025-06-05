import React from "react";
import DOMPurify from "dompurify";
import { RouteComponentProps } from "react-router";
import { TFunction } from "i18next";
import {
  Translation,
  WithTranslation,
  Trans as Translate,
} from "react-i18next";
import { IAppState } from "../../redux/models";
import { connect } from "react-redux";
import {
  BlurLayer,
  SelectedItemMarker,
  PanelLessonHeading,
  ScrollListLessonItemContent,
  ScrollListLessonItemContainer,
  CoursePlayerContent,
  LessonsPanel,
  CourseItemIcon,
  PanelHeader,
  CourseMobileViewIcon,
  DisplayOrder,
  PanelHeading,
  NavHeading,
  LessonScrollWrapper,
  StyledLink,
  CourseListItem,
  CourseLockedItemImage,
  CourseItemImage,
  CourseItemName,
  QuizTitleContainer,
  QuizLabel,
  CourseItemIndicator,
  LessonInfoContainer,
  CourseContentWrapper,
  CourseItemTypeHeader,
  CourseContent,
  CertErrorImage,
  ErrorHeading,
  ErrorSubHeading,
  ExamLockedCard,
  LessonLockedCard,
  LockedWrapper,
  LockedImage,
  LessonPanelHeader,
  ExamStartCard,
  EPUBContainerDiv,
  CertificateItem,
  FeedbackFormContainer,
  CourseInfoContainer,
  FeedbackButtonStyle,
  IconStyle,
  CertificateSummaryButtonContainer,
  CloseAndExitLink,
  closeButtonStyles,
  CourseDescription,
  ModalHeader,
  modalContainerStyles,
  ModalHeaderName,
  CourseMobileDownload,
  ModalBody,
  CourseDescriptionLink,
  LessonsPanelContainer,
  BackToWindowIcon,
  NavActionButtonStyles,
  CourseNavigationActions,
  ActionButtonText,
  CourseCommentButtonStyle,
  CompleteIconStyle,
  CourseItemsAndActionsMobileContainer,
  BackButtonWrapper,
  SummaryPDFViewer,
  CourseLessonItemIndicator,
  CourseLessonItemPercentage,
  ProgressStyle,
  backButtonStyle,
  CourseNameTitle,
  CourseMaterialContainer,
  FeedbackContainer
} from "./styles";
import {
  ICourseItem,
  CourseItemType,
  ILessonItem,
  LessonItemType,
  IQuizItem,
  QuizType,
  ICertificateItem,
  IQuizInfo,
  ILessonData,
  ScormLesson,
  SCO,
} from "../../redux/lesson/models";
import { Dispatch } from "redux";
import {
  GetCourseContentRequest,
  GetCourseContentClearError,
  GetCourseCertificateRequest,
} from "../../redux/lesson/actions";
import { ICourse } from "../../redux/course/models";
import { GetCourseModalClearError, GetCourseModalRequest, PostCourseModuleStatusRequest } from "../../redux/course/actions";
import { NavLink } from "react-router-dom";
import {
  IconButton,
  PrimaryButton,
  ButtonType,
} from "office-ui-fabric-react/lib/Button";
import { AppConfig, SessionStorageKeys } from "../../config/appConfig";
import { getQuizIcon } from "../../utils/getQuizIcon";
import { Icon } from "office-ui-fabric-react/lib/Icon";
import {
  Shimmer,
  ShimmerElementsGroup,
  ShimmerElementType,
} from "office-ui-fabric-react/lib/Shimmer";
import {
  ShimmerWrapper,
  EmptyCertContainer,
  EmptyStateWrapper,
} from "../../styles";
import Embed from "../../components/Embed/Embed";
import DocumentViewer from "../../components/DocumentViewer";
import CourseVideoPlayer from "../../components/CourseVideoPlayer";
import ForumChat from "../../components/ForumChat";
import { GetLessonForumsRequest } from "../../redux/forum/actions";
import QuizAlertDialog from "../../components/QuizAlertDialog";
import { IQuizState } from "../../redux/quiz/model";
import { PostQuizAnswersRequest } from "../../redux/quiz/actions";
import {
  TooltipHost,
  DirectionalHint,
} from "office-ui-fabric-react/lib/components/Tooltip";
import EmptyStateNotification from "../../components/EmptyStateNotification";
import { AjaxError } from "rxjs/ajax";
import { getRTL } from "office-ui-fabric-react/lib/Utilities";
import AsyncImport from "../../utils/AsyncImport";
import {
  GetNextLessonUrl,
  GetPreviousLessonUrl,
} from "../../utils/GetNextLessonUrl";
import StartAssessmentCardContent from "../../components/StartAssessmentCardContent";
import ExternalLinkCard from "../../components/ExternalLinkCard";
import { getTheme, registerIcons } from "office-ui-fabric-react/lib/Styling";
import { FeedbackIcon } from "../../assets/FeedbackIconSpec";
import {
  DefaultButton,
  IButtonProps,
  IRenderFunction,
  IStackTokens,
  Modal,
  Spinner,
  SpinnerSize,
  Stack,
  ProgressIndicator,
} from "@fluentui/react";
import { SetLearningPathLocation } from "../../redux/learningpath/actions";
import OfflineStateNotification from "../../components/OfflineStateNotification";
import { screenLayoutConstants } from "../../config/styled-components";
import { toastHelper } from "../../utils/toastHelper";
import { INotificationType } from "../../components/AppNotification/AppNotification";
import { getErrorDisplayFlags } from "../../utils/OfflineErrorHelper";
import ScrollListLessonItem from "../../components/ScrollListLessonItem";
import { HideAppNavbar, HideNoticeBoardPanel, HideNotificationPanel, ShowAppNavbar, ShowOrHideCommandBar, ShowOrHideCoursePagePanel } from "../../redux/ui/actions";
import ScormPlayer from "../../components/ScormPlayer";
import { ScormAdapter } from "../../externalContentAPI/scorm/scormAdapter";
import { isSCOComplete } from "../../externalContentAPI/scorm/scormHelper";
import EmbedHTML from "../../components/EmbedHtml/EmbedHTML";
import {
  engTranslateOption,
  translateNameSpaces,
} from "../../utils/TranslationsHelper";
import {
  getLessonDownloadCount,
} from "../../offline/lesson/OfflineLessonManager";
import SaveCourseConfirmationDialog from "../../components/SaveCourseDialog";
import { GetAppRuntimeContext } from "../../utils/AppRuntimeContextHelper";
import { AppRuntimeContext } from "../../redux/ui/models";
import { offlineDb } from "../../offline/OfflineDataStore";
import MinimizableWebChat from "../../components/MinimizableWebChat/MinimizableWebChat";
import { SetCurrentPage } from '../../redux/search/actions';
import { GetOfficeFilesCountInCourse, GetPWADownloadableLessonsCountInCourse, GetTWADownloadableLessonsCountInCourse } from "../../utils/ContentUtils";

const PDFViewer = AsyncImport(
  () => import("../../components/PDFViewer/PDFViewer")
);
const EPUBViewer = AsyncImport(
  () => import("../../components/EPUBViewer/EPUBViewer")
);

let previousScroll = 0;

interface IRouteParams {
  courseId: string;
  lessonId: string;
}

interface ScormLessonMetadataInfo {
  [key: number]: boolean;
}

interface IProps extends RouteComponentProps<IRouteParams> {
  dispatch: Dispatch;
  loading: boolean;
  offlineCourseState: {
    [key: string]: boolean;
  };
  cacheLoading: boolean;
  courseContent: {
    [key: string]: string[];
  };
  lessons: {
    [key: string]: ICourseItem;
  };
  courses: {
    [key: string]: ICourse;
  };
  quizState: IQuizState;
  error?: AjaxError;
  courseName: string;
  courseDescription: string;
  learningFlowType: boolean;
  feedbackFormUrl: string;
  currentLanguage: string | undefined;
  learningPathLocation: string;
  shouldReloadCourseContent: boolean;
  contentLanguage: string;
  courseImage: string;
  isCertificateEnabled: boolean;
  parentCourseId: number;
  showProfilePanel: boolean;
  showCourseRegistrationModal: boolean;
}
interface IState {
  isScrollUp?: boolean;
  isMobile: boolean;
  lessonsList: ICourseItem[];
  showForum: boolean;
  hideQuizDialog: boolean;
  lockedExamIds: string[];
  notCertifiedCourse: boolean;
  lastCompletedIndex: number;
  getCourseContentRequestCount: number;
  showStaleDataError: boolean;
  certificateCallCount: number;
  certItemId: string;
  showCertificateGenerationInfo: boolean;
  isCertificatePage: boolean;
  showCourseDescriptionModal: boolean;
  showLessons: boolean;
  currentSCO: SCO | null;
  navigationLessons: SCO[];
  scormLessonMetadataInfo: ScormLessonMetadataInfo;
  isScormLesson: boolean;
  downloadInProgress: boolean;
  showCourseDownloadModal: boolean;
  isCourseDownloaded: boolean;
  updateOfflineCourse: boolean;
  lessonIdMobile:number;
}

const { palette } = getTheme();
const CertificateImage = require("../../assets/certificateIcon.svg");
const CertIncompleteImage = require("../../assets/Certificate_locked_state.svg");
const ExamLockedIcon = require("../../assets/Exam-text-lock.svg");
const LessonLockedIcon = require("../../assets/Lesson-Locked.svg");
const FAIL_TO_LOAD_FILE = require("../../assets/fail_to_load_file.svg");
const NoCoursesImage = require("../../assets/no_courses.svg");

registerIcons({
  icons: {
    "feedback-svg": FeedbackIcon,
  },
});

const stackTokens: IStackTokens = {
  childrenGap: 4,
  maxWidth: 300,
};

class CoursePlayerPage extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia(
    `screen and (max-width: ${screenLayoutConstants.Max_Mobile_Width})`
  );
  private isLandscapeOrientation = window.matchMedia(
    `screen and (orientation: landscape)`
  );
  private _mqLowerEndMobile = window.matchMedia(
    `screen and (max-height: ${screenLayoutConstants.Max_LowerEnd_Mobile_Height})`
  );
  private overflowRef: React.RefObject<HTMLDivElement>;
  public constructor(props: IProps) {
    super(props);
    this._RenderCourseItem = this._RenderCourseItem.bind(this);
    this._OnClickForum = this._OnClickForum.bind(this);
    this._onClickComment = this._onClickComment.bind(this);
    this._SubmitQuiz = this._SubmitQuiz.bind(this);
    this._PostQuizData = this._PostQuizData.bind(this);
    this._GetNextLessonUrl = this._GetNextLessonUrl.bind(this);
    this._UpdateCourseModuleStatus = this._UpdateCourseModuleStatus.bind(this);
    this._UpdatedLessonList = this._UpdatedLessonList.bind(this);
    this._RenderExamLockedState = this._RenderExamLockedState.bind(this);
    this._HideQuizDialog = this._HideQuizDialog.bind(this);
    this._CheckUserAttemptsWithTotalAttemps =
      this._CheckUserAttemptsWithTotalAttemps.bind(this);
    this._HandleKeyboardNav = this._HandleKeyboardNav.bind(this);
    this._HandleKeyDown = this._HandleKeyDown.bind(this);
    this._OnClickFeedbackForm = this._OnClickFeedbackForm.bind(this);
    this._RenderPanelHeader = this._RenderPanelHeader.bind(this);
    this._RenderLessonScrollWrapper =
      this._RenderLessonScrollWrapper.bind(this);
    this._RenderCourseItemIndicator =
      this._RenderCourseItemIndicator.bind(this);
    this._RenderLessonPanelHeader = this._RenderLessonPanelHeader.bind(this);
    this._OnClickSaveForOffline = this._OnClickSaveForOffline.bind(this);
    this.dismissCourseModal = this.dismissCourseModal.bind(this);
    this.checkCourseDownloaded = this.checkCourseDownloaded.bind(this);
    this._updateCourseDowloadedStatus = this._updateCourseDowloadedStatus.bind(this);
    this._handleScroll = this._handleScroll.bind(this);
    this._isPermissionDeniedForCourse = this._isPermissionDeniedForCourse.bind(this);
    this.overflowRef = React.createRef();
    // Media query event listner
    window.addEventListener("resize", this._HandleMediaQuery.bind(this));
    this.state = {
      isMobile: this._mqMobile.matches,
      isScrollUp: false,
      lessonsList: [],
      showForum: false,
      hideQuizDialog: true,
      notCertifiedCourse: false,
      lastCompletedIndex: -1,
      getCourseContentRequestCount: 0,
      lockedExamIds: [],
      showStaleDataError: true,
      certificateCallCount: 0,
      certItemId: "",
      showCertificateGenerationInfo: false,
      isCertificatePage: false,
      showCourseDescriptionModal: false,
      showLessons: true,
      currentSCO: null,
      navigationLessons: [],
      scormLessonMetadataInfo: {},
      isScormLesson: false,
      downloadInProgress: false,
      showCourseDownloadModal: false,
      isCourseDownloaded: false,
      updateOfflineCourse: GetAppRuntimeContext() === AppRuntimeContext.PWA,
      lessonIdMobile:-1
    };
  }

  public isCertificateValid(): boolean {
    let certFlag = true;
    for (const val of this.state.lessonsList) {
      if (
        val.CompletionPercentage !== 100 &&
        val.ItemType !== CourseItemType.Certificate
      ) {
        certFlag = false;
        break;
      }
    }
    return certFlag;
  }

  public componentDidMount(): void {
    const { courseId, lessonId } = this.props.match.params;
    const courseContent = this.props.courseContent[courseId];
    if (this.state.isMobile) {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: true }));
    }
    if (courseContent && !this.props.shouldReloadCourseContent) {
      this._UpdatedLessonList();
      this.updateLastCompletedIndex();
    } else {
      this.props.dispatch(
        GetCourseContentRequest.create({
          courseId: parseInt(courseId, 10),
          isUserRegistered: !this.props.showProfilePanel,
        })
      );
    }

    if (lessonId === "null" && courseContent) {
      const firstLessonId = courseContent[0];
      this.props.history.replace(`/course/${courseId}/item/${firstLessonId}`);
    }
    if (courseContent && this.state.updateOfflineCourse) {
      this.verifyOfflineDb(courseId);
    }
  }

  /** Method will check if the course is available in offline db,
   * If not, will fetch data and update offline db
   */
  verifyOfflineDb = async (courseId: string) => {
    let courseData = await offlineDb.course
      .where("ProductId")
      .equals(parseInt(courseId, 10))
      .first();
    if (!courseData) {
      const {
        courseName,
        courseDescription,
        contentLanguage,
        courseImage,
        isCertificateEnabled,
        parentCourseId,
      } = this.props;
      const dataEntry = {
        CategoryId: 0,
        CategoryName: "",
        CompletionPercentage: 0,
        CourseDescription: courseDescription,
        CourseImage: courseImage,
        CourseItemCount: this.fetchActualLessonCount(),
        CourseName: courseName,
        FeedbackFormUrl: undefined,
        ImportContentType: 0,
        ImportContentURL: "",
        IsCertificateEnabled: isCertificateEnabled,
        IsRegistered: true,
        LastLessonID: 0,
        Priority: "Default",
        ProductId: parentCourseId,
        PublishedLessonCount: 0,
        LastLessonUrl: "",
        CourseCompletionDate: "",
        ContentLanguage: contentLanguage,
        ParentCourseId: parentCourseId,
      };
      await offlineDb.course.put({ ...dataEntry });
    }
    this.setState({ updateOfflineCourse: false });
  };

  fetchActualLessonCount = () => {
    const { parentCourseId, lessons } = this.props;
    const courseContent = this.props.courseContent[parentCourseId];
    const lessonIds = courseContent?.filter((id) => {
      const currentLesson = lessons[id];
      return currentLesson.ItemType != CourseItemType.Certificate;
    });
    return lessonIds?.length || 0;
  };

  public componentDidUpdate(prevProps: IProps, prevState: IState): void {
    const { courseId, lessonId } = this.props.match.params;
    const { certificateCallCount, certItemId } = this.state;
    const courseContent = this.props.courseContent[courseId];

    if (!this.props.showProfilePanel && this.props.showCourseRegistrationModal) {
      this.props.dispatch(
        GetCourseModalRequest.create({
          courseId: parseInt(courseId, 10),
          courseItemId: 0,
          checkRegistrationType: true,
        })
      );
    }

    if ((prevState.lessonsList.length !== this.state.lessonsList.length)) {
      this.checkCourseDownloaded(this.props.match.params.courseId);
    }
    if (
      this.state.downloadInProgress &&
      this.props.offlineCourseState !== prevProps.offlineCourseState &&
      !this.props.offlineCourseState[courseId]
    ) {
      // this.checkCourseDownloaded(courseId);
      this.setState({ downloadInProgress: false });
    }
    if (
      !this.state.downloadInProgress &&
      this.props.offlineCourseState &&
      this.props.offlineCourseState[courseId]
    ) {
      this.setState({
        downloadInProgress: true,
        showCourseDownloadModal: false,
      });
    }
    document.title = this.props.courseName;
    const setupCourseContent = () => {
      this.props.dispatch(GetCourseContentClearError.create({})); // TODO Needs to be handled better
      this.props.dispatch(GetCourseModalClearError.create({}));
      this.props.dispatch(
        GetCourseContentRequest.create({ courseId: parseInt(courseId, 10) })
      );
    };
    if (courseId !== prevProps.match.params.courseId) {
      setupCourseContent();
      this.setState({
        updateOfflineCourse: GetAppRuntimeContext() === AppRuntimeContext.PWA,
      });
      this.props.dispatch(
        SetLearningPathLocation.create({ learningPathLocation: "" })
      );
    } else if (this.props.currentLanguage !== prevProps.currentLanguage) {
      setupCourseContent();
    }
    if (courseContent && this.state.updateOfflineCourse) {
      this.verifyOfflineDb(courseId);
    }
    if (
      this.props.courseContent !== prevProps.courseContent ||
      this.props.lessons !== prevProps.lessons
    ) {
      courseContent && this._UpdatedLessonList();
      this.setState({ isScormLesson: false });
      this.initializeScormLesson(parseInt(lessonId, 10), false);
    }
    if (
      courseContent &&
      (lessonId === "null" || !courseContent.find((item) => item === lessonId))
    ) {
      const firstLessonId = courseContent[0];
      this.props.history.replace(`/course/${courseId}/item/${firstLessonId}`);
    }
    if (lessonId !== prevProps.match.params.lessonId) {
      let isLessonChange = !(prevProps.match.params.lessonId === "null");
      this.setState({ isScormLesson: false });
      this.initializeScormLesson(parseInt(lessonId, 10), isLessonChange);
    }
    this.updateLastCompletedIndex();
    /** To fetch async certificate */
    const certificateItem = this.props.lessons[certItemId] as ICertificateItem;
    if (
      certificateItem &&
      certificateCallCount != prevState.certificateCallCount
    ) {
      if (certificateItem.Data.URL === null) {
        if (certificateCallCount === 1) {
          this.fetchCertificate(courseId, this.state.certItemId);
        } else if (certificateCallCount === 2) {
          setTimeout(
            () => this.fetchCertificate(courseId, this.state.certItemId),
            2000
          );
        } else if (certificateCallCount < 8) {
          setTimeout(
            () => this.fetchCertificate(courseId, this.state.certItemId),
            5000
          );
        }
      } else {
        this.setState({ showCertificateGenerationInfo: false });
      }
    }
  }

  private getFirstUnAttemptedSCO = (lesson: ILessonItem, scoLessons: SCO[]) => {
    let unAttempted: SCO | undefined;
    const metadata = lesson.ParsedMetadata;
    for (const sco in metadata) {
      if (Object.prototype.hasOwnProperty.call(metadata, sco)) {
        if (metadata[sco].hasOwnProperty("cmi.core.lesson_status")) {
          const status = metadata[sco]["cmi.core.lesson_status"];
          if (!isSCOComplete(status)) {
            unAttempted = scoLessons.find((les) => les.Identifier === sco);
            break;
          }
        }
      }
    }
    return unAttempted || scoLessons[0];
  };

  private initializeScormLesson = (
    lessonId: number,
    isLessonChange: boolean
  ) => {
    const lesson = this.props.lessons[lessonId];
    if (
      lesson &&
      (lesson.Data as ILessonData).LessonType == LessonItemType.Scorm1_2
    ) {
      this.setState({ isScormLesson: true });
      let scoLessons = this._SetupSCONavigationList();
      if (scoLessons.length > 0) {
        const sco = this.getFirstUnAttemptedSCO(
          lesson as ILessonItem,
          scoLessons
        );
        if (!this.state.scormLessonMetadataInfo[lessonId] || isLessonChange) {
          this.setState({
            currentSCO: sco,
            navigationLessons: scoLessons,
            scormLessonMetadataInfo: {
              ...this.state.scormLessonMetadataInfo,
              [lessonId]: true,
            },
          });
          ScormAdapter.initializeScormLessonMetadata(
            scoLessons.map((scoLesson) => scoLesson.Identifier),
            lessonId,
            isLessonChange,
            sco.Identifier,
          );
          window.API = ScormAdapter.SCORMAPI;
        }
      }
    }
  };

  private getCurrentScoIndex = () => {
    return this.state.navigationLessons.findIndex(
      (scoLesson) => scoLesson.Identifier == this.state.currentSCO?.Identifier
    );
  };

  private updateLastCompletedIndex = () => {
    if (this.props.learningFlowType === true) {
      let updateIndex: number = this.state.lastCompletedIndex;
      const lessonsList = this.state.lessonsList;
      for (const val of lessonsList) {
        if (val.CompletionPercentage === 100) {
          const index: number = lessonsList.findIndex(
            (obj: ICourseItem) => obj === val
          );
          if (updateIndex < index) {
            updateIndex = index;
          }
        } else {
          break;
        }
      }
      if (updateIndex !== this.state.lastCompletedIndex) {
        this.setState({ lastCompletedIndex: updateIndex });
      }
    }
  };

  public componentWillUnmount(): void {
    this.props.dispatch(GetCourseModalClearError.create({}));
    this.props.dispatch(ShowOrHideCoursePagePanel.create({ status: false }));
    this.props.dispatch(
      SetLearningPathLocation.create({ learningPathLocation: "" })
    );
    this.props.dispatch(ShowAppNavbar.create({}));
    window.removeEventListener("resize", this._HandleMediaQuery, false);
  }

  private _ShowStaleDataError = () => {
    toastHelper(
      "RefreshPageAfterSometime",
      "PageRefreshFailed",
      INotificationType.error,
      "",
      "",
      "",
      { autoClose: false }
    );
    this.setState({ showStaleDataError: false });
  };

  public render(): JSX.Element {
    let lessonId = this.props.match.params.lessonId;
    const { error, loading, cacheLoading, courseDescription } = this.props;
    const { showStaleDataError } = this.state;
    const currentLesson = this.props.lessons[lessonId];
    if (currentLesson && currentLesson.ItemType === CourseItemType.Lesson) {
      lessonId = currentLesson.Data.Id.toString();
    }
    const { showOffline, showServerError, showStaleError } =
      getErrorDisplayFlags(error, showStaleDataError);
    const isDataLoaded = !loading || !cacheLoading || this._isPermissionDeniedForCourse(showServerError);
    return (
      <React.Fragment>
        {isDataLoaded && (
          <React.Fragment>
            <SaveCourseConfirmationDialog
              showDialog={this.state.showCourseDownloadModal}
              updateCourseDowloadedStatus={this._updateCourseDowloadedStatus}
              lessonsList={this.state.lessonsList}
              courseId={this.props.match.params.courseId}
              courseName={this.props.courseName}
              courseDescription={this.props.courseDescription}
              dismissDownloadModal={this.dismissCourseModal}
            />
            {!currentLesson && showOffline && <OfflineStateNotification />}
            {!currentLesson && showServerError && (
              <Translation>
                {(translate) => (
                  <EmptyStateWrapper position={"relative"}>
                    <EmptyStateNotification
                      image={NoCoursesImage}
                      headerId="NoCoursesHeader"
                      subHeaderId="CourseNotAvailable"
                      link={
                        <a href={"#/course/course-library"}>
                          <span> </span>
                          {translate("Library")}
                        </a>
                      }
                      name={translate("CourseNotAvailable") as string}
                    />
                  </EmptyStateWrapper>
                )}
              </Translation>
            )}
            {currentLesson && showStaleError && this._ShowStaleDataError()}
          </React.Fragment>
        )}
        <CoursePlayerContent role="main">
          {this._RenderLayout(isDataLoaded)}
          {this.state.isMobile ? 
          <ForumChat
            lessonId={this.state.lessonIdMobile?.toString()}
            showPanel={this.state.showForum}
            hidePanel={this._OnClickForum}
          />
          :
          <ForumChat
            lessonId={lessonId}
            showPanel={this.state.showForum}
            hidePanel={this._OnClickForum}
          />
          }
          <QuizAlertDialog
            hideDialog={this.state.hideQuizDialog}
            confirmDialog={this._PostQuizData}
            dismissDialog={this._HideQuizDialog}
            closeDialog={this._HideQuizDialog}
          />
        </CoursePlayerContent>
        {courseDescription && this._RenderCourseDescriptionModal()}
      </React.Fragment>
    );
  }

  fetchCertificate = (courseId: string, certItemId: string) => {
    this.setState({
      certificateCallCount: this.state.certificateCallCount + 1,
    });
    this.props.dispatch(
      GetCourseCertificateRequest.create({
        courseId: parseInt(courseId, 10),
        courseItemId: certItemId,
      })
    );
  };

  /**
   * CheckScroll Position
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _handleScroll = (el: any) => {
    el.stopPropagation();
    const { isMobile } = this.state;
    const wrappedElement = document.getElementById("course-items-list");
    const isBottom = (wrappedElement?.scrollTop || 0) > previousScroll;
    previousScroll = wrappedElement?.scrollTop || 0;
    if (!isBottom && !this.state.isScrollUp && isMobile) {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: true }));
      this.setState({ isScrollUp: true });
    } else if (!!isBottom && this.state.isScrollUp && isMobile) {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
      this.setState({ isScrollUp: false });
    }

  }

  /**
   * Updated Lesson list
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _UpdatedLessonList(): void {
    const { courseId } = this.props.match.params;
    let isExamLocked = false;
    let lockedExamIds: string[] = [];
    let allComplete = true;
    let add = true;
    let notCertifiedCourse = false;
    let certItem: ICertificateItem | undefined;
    let certItemId = "";
    const courseContent = this.props.courseContent[courseId];
    const lessonsList = courseContent.reduce(
      (acc: ICourseItem[], key: string) => {
        const { lessons } = this.props;
        const currentLesson = lessons[key];
        if (
          currentLesson.CompletionPercentage < 100 &&
          currentLesson.ItemType !== CourseItemType.Certificate
        ) {
          allComplete = false;
          if (
            currentLesson.ItemType === CourseItemType.Lesson ||
            (currentLesson.ItemType === CourseItemType.Quiz &&
              currentLesson.Data.QuizData.QuizType === QuizType.Practice)
          ) {
            isExamLocked = true;
          }
        }

        if (
          isExamLocked === true &&
          currentLesson.ItemType === CourseItemType.Quiz &&
          currentLesson.Data.QuizData.QuizType === QuizType.Exam
        ) {
          lockedExamIds.push(currentLesson.Data.QuizData.Id);
        }

        if (currentLesson.ItemType === CourseItemType.Certificate) {
          if (currentLesson.Data.Availability === "NotApplicable") {
            notCertifiedCourse = true;
          }
        }

        if (currentLesson.ItemType === CourseItemType.Certificate) {
          certItem = currentLesson;
          certItemId = key;
          if (currentLesson.Data.Availability === "NotApplicable") {
            add = false;
          }
        }
        add && acc.push(currentLesson);
        return acc;
      },
      []
    );

    if (
      allComplete &&
      certItem &&
      certItem.Data.Availability !== "NotApplicable" &&
      !certItem.Data.URL
    ) {
      this.setState((state, props) => {
        let currentRequestCount = state.getCourseContentRequestCount;
        if (currentRequestCount < 1) {
          this.setState({
            certItemId,
            certificateCallCount: 1,
            showCertificateGenerationInfo: true,
          });
        }
        return {
          getCourseContentRequestCount: state.getCourseContentRequestCount + 1,
        };
      });
    }
    this.setState({ lessonsList, lockedExamIds, notCertifiedCourse });
  }

  /**
   *
   * @param {React.KeyboardEvent<HTMLDivElement>} event
   * On pressing Tab (event.keyCode === 9), shift focus to the start assessment card
   */
  private _HandleKeyDown(event: React.KeyboardEvent<HTMLDivElement>): void {
    if (event.keyCode === 9) {
      const element = document.getElementById("question-card-container");
      element && element.focus();
    }
  }

  private _ComputeIsLocked(currentLesson: ICourseItem): boolean {
    let currLessonIndex = -1;
    if (currentLesson) {
      currLessonIndex = this.state.lessonsList.findIndex(
        (courseItem: ICourseItem) =>
          courseItem.CourseItemId === currentLesson.CourseItemId
      );
    }
    if (
      this.props.learningFlowType === true &&
      currLessonIndex > this.state.lastCompletedIndex + 1
    ) {
      if (
        currentLesson.ItemType === CourseItemType.Quiz ||
        currentLesson.ItemType === CourseItemType.Certificate
      ) {
        return false;
      } else if (
        currentLesson.ItemType === CourseItemType.Lesson &&
        currentLesson.Data.LessonType !== LessonItemType.Video &&
        currentLesson.Data.LessonType !== LessonItemType.Audio
      ) {
        return false;
      } else if (
        this.state.lastCompletedIndex === -1 &&
        currLessonIndex === 0
      ) {
        return false;
      } else {
        return true;
      }
    }
    return false;
  }

  handleBackClick = () => {
    this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Home' }));
  }

  private onWrapDefaultTextRenderer: IRenderFunction<IButtonProps> = (
    props?: IButtonProps,
    defaultRender?: IRenderFunction<IButtonProps>
  ) => {
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <Stack
            horizontal
            verticalAlign="center"
            horizontalAlign="center"
            tokens={stackTokens}
          >
            <Icon
              iconName="Feedback"
              title={translate("Feedback")}
              ariaLabel={translate("Feedback", engTranslateOption)}
              styles={IconStyle}
            />
            {defaultRender ? <span>{defaultRender(props)}</span> : null}
          </Stack>
        )}
      </Translation>
    );
  };

  private _GetPanelHeaderShimmer = () => (
    <ShimmerElementsGroup
      shimmerElements={[
        { type: ShimmerElementType.line, width: 40, height: 40 },
      ]}
    />
  );

  /**
   *
   *
   * @private
   * @returns {JSX.Element}
   * @memberof CoursePlayerPage
   */
  private _RenderPanelHeader(isDataLoaded: boolean): JSX.Element {
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => {
          return (
            <PanelHeader>
              <NavLink
                activeStyle={{ width: "2.125rem" }}
                to={this.getNavigatebackPath()}
                onClick={this.handleBackClick}
              >
                <IconButton
                  data-automation-id="back-to-my-course"
                  styles={{ root: { marginRight: 16, fontSize: 20 } }}
                  iconProps={{ iconName: getRTL() ? "Forward" : "Back" }}
                  ariaLabel={translate("Back", engTranslateOption)}
                  tabIndex={-1}
                />
              </NavLink>
              <Shimmer
                styles={{ root: { flex: 1 } }}
                customElementsGroup={this._GetPanelHeaderShimmer()}
                isDataLoaded={isDataLoaded}
              >
                <CourseInfoContainer>
                  <TooltipHost
                    hostClassName={"sangam-tootltip-base"}
                    content={DOMPurify.sanitize(this.props.courseName)}
                  >
                    <NavHeading data-automation-id="course-title">
                      {DOMPurify.sanitize(this.props.courseName)}
                    </NavHeading>
                  </TooltipHost>
                  <CourseDescription>
                    <div className="course-description" ref={this.overflowRef}>
                      {DOMPurify.sanitize(this.props.courseDescription)}
                    </div>
                    {isDataLoaded && this.checkOverflow(this.overflowRef) && (
                      <CourseDescriptionLink
                        onClick={this.showCourseDescriptionModal}
                      >
                        {translate("ReadMore") as string}
                      </CourseDescriptionLink>
                    )}
                  </CourseDescription>
                </CourseInfoContainer>
              </Shimmer>
              {this.state.isCourseDownloaded ? (
                GetAppRuntimeContext() === AppRuntimeContext.PWA ? <Icon iconName="DocumentApproval" /> : null
              ) : (
                GetAppRuntimeContext() === AppRuntimeContext.PWA && (
                  <IconButton
                    styles={{
                      root: {
                        display: "inline-block",
                        height: "20px",
                        fontSize: "17px",
                        padding: "0px 7px 0px 0px",
                      },
                    }}
                    ariaLabel="Save Course"
                    title="Save Course"
                    onRenderIcon={() =>
                      this.state.downloadInProgress ? (
                        <Spinner size={SpinnerSize.small} />
                      ) : (
                        <Icon iconName="DictionaryDownload" />
                      )
                    }
                    onClick={this._OnClickSaveForOffline}
                  />
                )
              )}
            </PanelHeader>
          );
        }}
      </Translation>
    );
  }

  // Update the status after download the all lessons
  private _updateCourseDowloadedStatus = () => {
    this.checkCourseDownloaded(this.props.match.params.courseId)
  }

  private checkCourseDownloaded = async (courseId: string) => {
    // check if application is PWA or TWA
    // compare count of downloadable lessons and downloaded lessons 
    const nativeLaunchMode = sessionStorage.getItem(SessionStorageKeys.NativeLaunchMode) === "true" ? true : false;
    const downloadedLessonsCount = (await getLessonDownloadCount(courseId)).length
    let disableCourseDownloadButton : boolean = true;

    if (nativeLaunchMode === true && GetAppRuntimeContext() === AppRuntimeContext.PWA) {
      // its TWA
      const twaDownloadableLessonsCountInCourse = GetTWADownloadableLessonsCountInCourse(this.state.lessonsList)

      const officeFilesCountInCourse = GetOfficeFilesCountInCourse(this.state.lessonsList)

      // CourseDownload button should be disabled if any course contains only office files
      if (officeFilesCountInCourse === twaDownloadableLessonsCountInCourse) {
        disableCourseDownloadButton = true;
      } else {
        disableCourseDownloadButton = downloadedLessonsCount === twaDownloadableLessonsCountInCourse
      }
    } else if (nativeLaunchMode === false && GetAppRuntimeContext() === AppRuntimeContext.PWA) {
      // Its PWA
      const pwaDownloadableLessonsCountInCourse = GetPWADownloadableLessonsCountInCourse(this.state.lessonsList)

      disableCourseDownloadButton = downloadedLessonsCount === pwaDownloadableLessonsCountInCourse
    }
    this.setState({
      isCourseDownloaded: disableCourseDownloadButton
    });
  };

  /**
   *
   *
   * @private
   * @returns {JSX.Element}
   * @memberof CoursePlayerPage
   */
  private _RenderLessonScrollWrapper(isDataLoaded: boolean): JSX.Element {
    const { lessonsList, isScormLesson } = this.state;
    return (
      <LessonScrollWrapper
        id="course-items-list"
        data-automation-id="course-items-list"
        isScormLesson={isScormLesson}
      >
        <Shimmer
          styles={{ root: { flex: 1 } }}
          customElementsGroup={this._GetShimmerLayout()}
          isDataLoaded={isDataLoaded}
        >
          <PanelLessonHeading>Lessons</PanelLessonHeading>
          {lessonsList.map(this._RenderCourseItem)}
        </Shimmer>
      </LessonScrollWrapper>
    );
  }

  /**
   *
   *
   * @private
   * @returns {JSX.Element}
   * @memberof CoursePlayerPage
   */
  private _RenderLessonPanelHeader(
    currentLesson: ICourseItem,
    translate: TFunction
  ): JSX.Element {
    const { showLessons, isMobile } = this.state;
    const { courseName } = this.props;
    return (
      <>
        <LessonPanelHeader
          id="lesson-wrapper"
          hide={this.isLandscapeOrientation.matches && !showLessons}
        >
          <LessonInfoContainer>
            <TooltipHost
              hostClassName={"sangam-tootltip-base"}
              content={isMobile ? courseName : this._GetLessonName(currentLesson, translate)}
            >
              <PanelHeading data-automation-id="course-item-title">
                {isMobile ? courseName : this._GetLessonName(currentLesson, translate)}
              </PanelHeading>
            </TooltipHost>
            <CourseItemTypeHeader data-automation-id="course-item-type">
              {this._GetItemTypeHeader(
                currentLesson,
                this.props.courseName,
                translate
              )}
              <DisplayOrder>
                {
                  currentLesson?.DisplayOrder
                }
              </DisplayOrder>
            </CourseItemTypeHeader>
          </LessonInfoContainer>
          {this._RenderContentAction(currentLesson)}
        </LessonPanelHeader>
      </>
    );
  }

  private _OnClickSaveForOffline = () => {
    this.setState({
      showCourseDownloadModal: true,
    });
  };

  private dismissCourseModal = () => {
    this.setState({
      showCourseDownloadModal: false,
    });
  };

  private _OnFullScreen = () => {
    this.setState({ showLessons: false });
    this.props.dispatch(HideAppNavbar.create({}));
  };

  private _OnFullScreenExit = () => {
    this.setState({ showLessons: true });
    this.props.dispatch(ShowAppNavbar.create({}));
  };

  private _IsNavigationSectionVisible = (currentLesson: ICourseItem) => {
    const { lessonsList } = this.state;
    if (lessonsList.length === 1) {
      return (
        currentLesson &&
        currentLesson.ItemType === CourseItemType.Lesson &&
        currentLesson.Data.LessonType === LessonItemType.Scorm1_2
      );
    } else {
      return lessonsList.length > 1;
    }
  };

  private _RenderCourseNavigationActions = () => {
    return (
      <CourseNavigationActions>
        <PrimaryButton
          data-automation-id="play-previous-button"
          name="Previous"
          onClick={this._OnPreviousClick}
          styles={NavActionButtonStyles}
          onRenderChildren={() => {
            return (
              <>
                <Icon
                  iconName={getRTL() ? "ChevronRightMed" : "ChevronLeftMed"}
                />
                <ActionButtonText>
                  <Translate i18nKey="Previous" />
                </ActionButtonText>
              </>
            );
          }}
          disabled={this._IsPreviousButtonDisabled()}
        />
        <PrimaryButton
          data-automation-id="play-next-button"
          name="Next"
          onClick={this._OnNextClick}
          styles={NavActionButtonStyles}
          onRenderChildren={() => {
            return (
              <>
                <ActionButtonText>
                  <Translate i18nKey="NextActionLabel" />
                </ActionButtonText>
                <Icon
                  iconName={getRTL() ? "ChevronLeftMed" : "ChevronRightMed"}
                />
              </>
            );
          }}
          disabled={this._IsNextButtonDisabled()}
        />
      </CourseNavigationActions>
    );
  };

  _onBackIconClick = () => {
    this.props.dispatch(HideNoticeBoardPanel.create({}));
    this.props.dispatch(HideNotificationPanel.create({}));
    this.props.dispatch(ShowOrHideCoursePagePanel.create({ status: false }));
    this.props.dispatch(ShowOrHideCommandBar.create({ status: true }));
    this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Home' }));
    // this.hideExistingPanels();

    if (this.props.location.pathname.includes('learningpath')) {
      window.location.href = '#/course/learning-paths';
    } else {
      window.location.href = '#/';
    }
    // this.props.history.push("/");
  }

  /**
   *
   *
   * @private
   * @returns {JSX.Element}
   * @memberof CoursePlayerPage
   */
  private _RenderLayout(isDataLoaded: boolean): JSX.Element {
    const { lessonId } = this.props.match.params;
    const { isMobile, showLessons } = this.state;
    const currentLesson = this.props.lessons[lessonId];
    const isLocked = this._ComputeIsLocked(currentLesson);
    const contentHeight = this._GetMobileContentHeight(currentLesson);
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <React.Fragment>
            {!isMobile && (
              <LessonsPanelContainer hide={!showLessons}>
                <LessonsPanel hide={!showLessons}>
                  {this._RenderPanelHeader(isDataLoaded)}
                  {this._RenderLessonScrollWrapper(isDataLoaded)}
                  {this.props.feedbackFormUrl && (
                    <FeedbackFormContainer>
                      <PrimaryButton
                        styles={FeedbackButtonStyle}
                        buttonType={ButtonType.command}
                        text={translate("ProvideCourseFeedback") as string}
                        name={translate("ProvideCourseFeedback") as string}
                        onClick={this._OnClickFeedbackForm}
                        ariaLabel={translate(
                          "ProvideCourseFeedback",
                          engTranslateOption
                        )}
                        data-automation-id="feedback-form"
                        onRenderText={this.onWrapDefaultTextRenderer}
                      />
                    </FeedbackFormContainer>
                  )}
                </LessonsPanel>
              </LessonsPanelContainer>
            )}
            <CourseContentWrapper
              id="course-wrapper"
              height={contentHeight}
              onKeyPress={this._HandleKeyDown}
              hide={!showLessons}
            >
              {isMobile && currentLesson &&
                <BackButtonWrapper> 
                  <div>
                    <IconButton
                      styles={backButtonStyle}
                      iconProps={{ iconName: "Back" }}
                      onClick={this._onBackIconClick}
                      ariaLabel="Go back to the courses"
                    />
                  </div>
                  <CourseNameTitle style={{ marginTop: "14px",maxWidth:"75%",minWidth:"75%" }}>
                    {currentLesson &&
                     this.props.courseName
                    }
                  </CourseNameTitle>
                  {this.props.feedbackFormUrl && (
                    <FeedbackContainer>
                      <IconButton
                        buttonType={ButtonType.primary}
                        iconProps={{
                          iconName: "Message",
                        }}
                        styles={{ icon: { color: palette.themePrimary } }}
                        onClick={this._OnClickFeedbackForm}
                        name={translate("ProvideCourseFeedback") as string}
                        ariaLabel={translate(
                          "ProvideCourseFeedback",
                          engTranslateOption
                        )}
                        data-automation-id="feedback-form"
                      />
                    </FeedbackContainer>
                  )}
                 </BackButtonWrapper>
              } 
              {currentLesson && (
                <>
                  {!isMobile &&
                    this._RenderLessonPanelHeader(currentLesson, translate)}
                  <CourseContent data-automation-id="course-content">
                    {!showLessons && (
                      <BackToWindowIcon
                        iconName="BackToWindow"
                        onClick={this._OnFullScreenExit}
                      />
                    )}
                    {this._RenderCourseContent(currentLesson)}
                    {isLocked ? <BlurLayer /> : null}
                    {isLocked
                      ? this._RenderLessonLockedState(
                        currentLesson as ILessonItem
                      )
                      : null}
                  </CourseContent>
                </>
              )}
              {!isMobile &&
                currentLesson &&
                this._IsNavigationSectionVisible(currentLesson) &&
                this._RenderCourseNavigationActions()}
            </CourseContentWrapper>
            {isMobile && (
              <>
                {currentLesson &&
                  currentLesson.ItemType == CourseItemType.Certificate &&
                  this.renderCertificateSummaryButtons(currentLesson)}
                <CourseItemsAndActionsMobileContainer>
                  {showLessons && this._RenderLessonScrollWrapper(isDataLoaded)}
                  {currentLesson &&
                    this._IsNavigationSectionVisible(currentLesson) &&
                    this._RenderCourseNavigationActions()}
                </CourseItemsAndActionsMobileContainer>
              </>
            )}
          </React.Fragment>
        )}
      </Translation>
    );
  }

  private _RenderCourseDescriptionModal = (): JSX.Element => {
    const { courseName, courseDescription } = this.props;
    return (
      <Modal
        isOpen={this.state.showCourseDescriptionModal}
        onDismiss={this.onCourseDescriptionModalDismiss}
        isBlocking={false}
        styles={modalContainerStyles}
      >
        <Translation ns={translateNameSpaces}>
          {(translate) => (
            <ModalHeader>
              <ModalHeaderName>{courseName}</ModalHeaderName>
              <IconButton
                styles={closeButtonStyles}
                iconProps={{ iconName: "ChromeClose" }}
                ariaLabel={translate("Close", engTranslateOption)}
                onClick={this.onCourseDescriptionModalDismiss}
              />
            </ModalHeader>
          )}
        </Translation>
        <ModalBody>{DOMPurify.sanitize(courseDescription)}</ModalBody>
      </Modal>
    );
  };

  /**
   *
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _OnClickFeedbackForm(): void {
    window.open(this.props.feedbackFormUrl);
  }

  /**
   *
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _OnClickForum(): void {
    const { lessonId } = this.props.match.params;
    const currentLesson: ILessonItem = this.props.lessons[
      lessonId
    ] as ILessonItem;
    this.props.dispatch(
      GetLessonForumsRequest.create({ lessonId: currentLesson.Data.Id })
    );
    this.setState({ showForum: !this.state.showForum });
  }
  private _onClickComment(materialId:any): void {
    const  lessonId  = materialId;
    const currentLesson: ILessonItem = this.props.lessons[
      lessonId
    ] as ILessonItem;
    this.setState({lessonIdMobile:currentLesson.Data.Id})
    this.props.dispatch(
      GetLessonForumsRequest.create({ lessonId: currentLesson.Data.Id })
    );
    this.setState({ showForum: !this.state.showForum });
  }

  private _getVhUnit(): number {
    return window.innerHeight * 0.01;
  }

  private _GetMobileContentHeight(lesson?: ICourseItem): string {
    if (lesson) {
      switch (lesson.ItemType) {
        case CourseItemType.Quiz:
          return `${this._getVhUnit() * 45}px`;
        case CourseItemType.Certificate:
          return `${this._getVhUnit() * 40}px`;
        case CourseItemType.Lesson:
          return this._GetHeightForFileType(lesson);
      }
    }
    return `${this._getVhUnit() * 35}px`;
  }

  /**
   *
   *
   * @private
   * @param {ILessonItem} lesson
   * @returns {string}
   * @memberof CoursePlayerPage
   */
  private _GetHeightForFileType(lesson: ILessonItem): string {
    const { showLessons } = this.state;
    // below code is for landscape mode, to use 50% part of screen.
    // if (this._mqMobile.matches && window.innerHeight <= window.innerWidth) {
    //   return "calc(50%)";
    // }
    if (this._mqLowerEndMobile.matches) {
      return `${this._getVhUnit() * 40}px`;
    }
    switch (lesson.Data.LessonType) {
      case LessonItemType.Doc:
      case LessonItemType.Docx:
      case LessonItemType.Pdf:
      case LessonItemType.Ppt:
      case LessonItemType.Pptx:
      case LessonItemType.Xls:
      case LessonItemType.Xlsx:
      case LessonItemType.Epub:
      case LessonItemType.HTML:
      case LessonItemType.Scorm1_2:
      case LessonItemType.Summary:
        return showLessons
          ? `${this._getVhUnit() * 50}px`
          : "calc(100% - 130px)";
      case LessonItemType.Video:
        return showLessons
        ? `${this._getVhUnit() * 60}px`
        : "calc(100% - 150px)";
      case LessonItemType.Audio:
        return showLessons
          ? `${this._getVhUnit() * 35}px`
          : "calc(100% - 60px)";
      case LessonItemType.ExternalLink:
        return showLessons
          ? `${this._getVhUnit() * 45}px`
          : "calc(100% - 120px)";
      default:
        return `${this._getVhUnit() * 35}px`;
    }
  }

  private checkOverflow = (ref: React.RefObject<HTMLDivElement>) => {
    var el = ref.current;
    if (!el) {
      return false;
    }
    return el.clientWidth < el.scrollWidth;
  };

  private onCourseDescriptionModalDismiss = () => {
    this.setState({ showCourseDescriptionModal: false });
  };

  private showCourseDescriptionModal = () => {
    this.setState({ showCourseDescriptionModal: true });
  };

  /**
   *
   *
   * @private
   * @param {ILessonItem} lesson
   * @returns {JSX.Element}
   * @memberof CoursePlayerPage
   */
  private _RenderLessonItem(lesson: ILessonItem): JSX.Element {
    const IsTeamsDeployment = AppConfig.IsTeamsDeployment === "true";
    const allowEmbedDomains = AppConfig.allowEmbedDomains.split(",");
    const isLocked = this._ComputeIsLocked(lesson);
    const isAutoPlay =
      this.state.lessonsList.findIndex(
        (courseItem: ICourseItem) =>
          courseItem.CourseItemId === lesson.CourseItemId
      ) === 0
        ? false
        : isLocked
          ? false
          : true;
    const { courseId } = this.props.match.params;
    if (!lesson.Data.Url) {
      return (
        <Translation>
          {(translate) => (
            <EmptyStateWrapper>
              <EmptyStateNotification
                image={FAIL_TO_LOAD_FILE}
                headerId={"UnexpectedErrorHeading"}
                subHeaderId={"UnexpectedErrorSubHeading"}
                name={translate("FailedToLoad") as string}
              />
            </EmptyStateWrapper>
          )}
        </Translation>
      );
    }
    switch (lesson.Data.LessonType) {
      case LessonItemType.ExternalLink:
        const {
          Data: { Url },
        } = lesson;
        return allowEmbedDomains.findIndex((link: string) =>
          Url.includes(link)
        ) >= 0 ? (
          <div id="content-embedded">
            <Embed
              updateCourseModule={this._UpdateCourseModuleStatus}
              lesson={lesson}
              src={DOMPurify.sanitize(lesson.Data.Url)}
            />
          </div>
        ) : (
          <ExternalLinkCard
            lesson={lesson}
            Url={DOMPurify.sanitize(Url)}
            IsTeamsDeployment={IsTeamsDeployment}
            updateCourseModule={this._UpdateCourseModuleStatus}
          />
        );
      case LessonItemType.HTML:
        return (
          <div id="content-embedded">
            <EmbedHTML
              updateCourseModule={this._UpdateCourseModuleStatus}
              lesson={lesson}
              src={DOMPurify.sanitize(lesson.Data.Url)}
              isLocked={isLocked}
            />
          </div>
        );
      case LessonItemType.Doc:
      case LessonItemType.Docx:
      case LessonItemType.Xls:
      case LessonItemType.Xlsx:
      case LessonItemType.Ppt:
      case LessonItemType.Pptx:
        return (
          <div id="content-document">
            <DocumentViewer
              updateCourseModule={this._UpdateCourseModuleStatus}
              lesson={lesson}
              isLocked={isLocked}
            />
          </div>
        );
      case LessonItemType.Pdf:
        return (
          <div id="content-pdf">
            <PDFViewer
              updateCourseModule={this._UpdateCourseModuleStatus}
              courseItem={lesson}
              scale={this.state.isMobile ? 0.5 : 1.2}
              file={DOMPurify.sanitize(lesson.Data.Url)}
              role={lesson.Data.LessonType}
            />
          </div>
        );
      case LessonItemType.Summary:
        return (
          <SummaryPDFViewer>
            <PDFViewer
              updateCourseModule={this._UpdateCourseModuleStatus}
              courseItem={lesson}
              scale={this.state.isMobile ? 0.5 : 1.2}
              file={DOMPurify.sanitize(lesson.Data.Url)}
              role={LessonItemType.Pdf}
            />
          </SummaryPDFViewer>
        );
      case LessonItemType.Epub:
        return (
          <EPUBContainerDiv id="content-epub">
            <EPUBViewer
              lesson={lesson}
              updateCourseModule={this._UpdateCourseModuleStatus}
              url={DOMPurify.sanitize(lesson.Data.Url)}
            />
          </EPUBContainerDiv>
        );
      case LessonItemType.Video:
      case LessonItemType.Audio:
        return (
          <CourseVideoPlayer
            courseId={+courseId}
            lesson={lesson}
            updateCourseStatus={this._UpdateCourseModuleStatus}
            autoPlay={isAutoPlay}
            isLocked={isLocked}
            isMobile={this.state.isMobile}
            currentLanguage={this.props.currentLanguage}
          />
        );
      case LessonItemType.Scorm1_2:
        return <ScormPlayer currentSCO={this.state.currentSCO} />;
      default:
        return <div />;
    }
  }

  /**
   *
   *
   * @private
   * @param {ICourseItem} lesson
   * @returns {(JSX.Element | undefined)}
   * @memberof CoursePlayerPage
   */
  private _RenderContentAction(lesson: ICourseItem): JSX.Element | undefined {
    const { isMobile, showLessons } = this.state;
    switch (lesson.ItemType) {
      case CourseItemType.Lesson:
        let data = lesson.Data as ILessonData;
        let canExpandToFullScreen = data.LessonType !== LessonItemType.Video;
        return (
          <>
            {AppConfig.OpenAIChatBotEnabled && <MinimizableWebChat />}
            {lesson.Data.LessonType === LessonItemType.Pdf &&
              AppConfig.enablePDFLessonDownload && (
                <Translation ns={translateNameSpaces}>
                  {(translate) => (
                    <TooltipHost
                      content={translate("DownloadPDF") as string}
                      directionalHint={DirectionalHint.leftCenter}
                      calloutProps={{ gapSpace: 0 }}
                    >
                      {!isMobile && (
                        <DefaultButton
                          text={translate("DownloadPDF") as string}
                          iconProps={{ iconName: "Download" }}
                          styles={{
                            icon: { color: palette.themePrimary },
                            root: {
                              borderColor: palette.themePrimary,
                              marginRight: 10,
                            },
                            label: { color: palette.themePrimary },
                          }}
                          name="DownloadPDF"
                          target="_blank"
                          download={true}
                          href={DOMPurify.sanitize(lesson.Data.DownloadUrl)}
                          ariaLabel={translate(
                            "DownloadPDF",
                            engTranslateOption
                          )}
                        />
                      )}
                      {/* {isMobile && (<>
                        <IconButton
                          target="_blank"
                          download={true}
                          iconProps={{ iconName: "Download" }}
                          href={DOMPurify.sanitize(lesson.Data.DownloadUrl)}
                          name="DownloadPDF"
                          ariaLabel={translate(
                            "DownloadPDF",
                            engTranslateOption
                          )}
                        />
                      </>
                      )} */}
                    </TooltipHost>
                  )}
                </Translation>
              )}
            {!AppConfig.isCommentDisabled && (
              <>
                {!isMobile && (
                  <Translation ns={translateNameSpaces}>
                    {(translate) => (
                      <DefaultButton
                        text={translate("Comment") as string}
                        iconProps={{ iconName: "Message" }}
                        styles={{
                          icon: { color: palette.themePrimary },
                          root: { borderColor: palette.themePrimary },
                          label: { color: palette.themePrimary },
                        }}
                        onClick={this._OnClickForum}
                        name="Add a Comment"
                        ariaLabel={translate("AddaComment", engTranslateOption)}
                      />
                    )}
                  </Translation>
                )}
                {isMobile && (
                  <Translation ns={translateNameSpaces}>
                    {(translate) => (<>
                      <IconButton
                        styles={CourseCommentButtonStyle(false, GetAppRuntimeContext() === AppRuntimeContext.PWA)}
                        buttonType={ButtonType.primary}
                        iconProps={{ iconName: "Message" }}
                        onClick={this._OnClickForum}
                        name="Add a Comment"
                        ariaLabel={translate("AddaComment", engTranslateOption)}
                      />
                      {
                        GetAppRuntimeContext() === AppRuntimeContext.PWA && (
                          <IconButton
                            styles={{
                              root: {
                                display: "inline-block",
                                height: "20px",
                                fontSize: "17px",
                                padding: "0px 7px 0px 0px",
                                margin: '0px 16px 0px 8px'
                              },
                            }}
                            ariaLabel="Save Course"
                            title="Save Course"
                            onRenderIcon={() =>
                              this.state.downloadInProgress ? (
                                <Spinner size={SpinnerSize.small} />
                              ) : (
                                !this.state.isCourseDownloaded ?
                                  <CourseItemIcon>
                                    <CourseMobileDownload
                                      src={DOMPurify.sanitize(AppConfig.shapeIcon)}
                                    />
                                  </CourseItemIcon>
                                  : <Icon iconName="DocumentApproval" />
                              )
                            }
                            onClick={this._OnClickSaveForOffline}
                          />
                        )
                      }
                    </>
                    )}
                  </Translation>
                )}
              </>
            )}
            {canExpandToFullScreen && showLessons && (
              <Translation ns={translateNameSpaces}>
                {(translate) => (
                  <TooltipHost
                    content={translate("EnterFullScreen") as string}
                    directionalHint={DirectionalHint.topLeftEdge}
                    calloutProps={{ gapSpace: 0 }}
                  >
                    {!isMobile && (
                      <DefaultButton
                        text={translate("FullScreen") as string}
                        iconProps={{ iconName: "FullScreen" }}
                        styles={{
                          icon: { color: palette.themePrimary },
                          root: {
                            borderColor: palette.themePrimary,
                            marginLeft: 10,
                          },
                          label: { color: palette.themePrimary },
                        }}
                        onClick={this._OnFullScreen}
                        name="Enter Full-Screen"
                        ariaLabel={translate(
                          "EnterFullScreen",
                          engTranslateOption
                        )}
                      />
                    )}
                    {isMobile && (
                      <IconButton
                        styles={CourseCommentButtonStyle(true)}
                        buttonType={ButtonType.primary}
                        iconProps={{ iconName: "FullScreen" }}
                        onClick={this._OnFullScreen}
                        name="Enter Full-Screen"
                        ariaLabel={translate(
                          "EnterFullScreen",
                          engTranslateOption
                        )}
                      />
                    )}
                  </TooltipHost>
                )}
              </Translation>
            )}
            {canExpandToFullScreen && !showLessons && (
              <Translation ns={translateNameSpaces}>
                {(translate) => (
                  <TooltipHost
                    content={translate("ExitFullScreen") as string}
                    directionalHint={DirectionalHint.topLeftEdge}
                    calloutProps={{ gapSpace: 0 }}
                  >
                    <IconButton
                      styles={{ root: { color: palette.themePrimary } }}
                      buttonType={ButtonType.primary}
                      iconProps={{ iconName: "BackToWindow" }}
                      onClick={this._OnFullScreenExit}
                      name="Exit Full-Screen"
                      ariaLabel={translate(
                        "ExitFullScreen",
                        engTranslateOption
                      )}
                    />
                  </TooltipHost>
                )}
              </Translation>
            )}
          </>
        );
      case CourseItemType.Certificate:
        return isMobile
          ? undefined
          : this.renderCertificateSummaryButtons(lesson);
      case CourseItemType.Quiz:
      default:
        return <div />;
    }
  }

  /**
   *
   *
   * @private
   * @param {number} userAttempts
   * @param {number} totalAllowAttempts
   * @returns {boolean}
   * @memberof CoursePlayerPage
   */
  private _CheckUserAttemptsWithTotalAttemps(quizData: IQuizInfo): boolean {
    if (quizData.NumOfUserAttempts >= quizData.NumOfAttempts) {
      return true;
    } else {
      return false;
    }
  }

  private _RenderLessonLockedState(lesson: ILessonItem): JSX.Element {
    return (
      <LockedWrapper>
        <LessonLockedCard id="lesson-locked-card">
          <ErrorHeading>
            <Translate i18nKey="LessonLocked" />
          </ErrorHeading>
          <ErrorSubHeading>
            <Translate i18nKey="CompletePreviousLessons" />
          </ErrorSubHeading>
          <LockedImage src={LessonLockedIcon} />
        </LessonLockedCard>
      </LockedWrapper>
    );
  }

  private _RenderQuizLockedState(lesson: IQuizItem): JSX.Element {
    return (
      <LockedWrapper>
        <LessonLockedCard>
          <ErrorHeading>
            <Translate i18nKey="QuizLocked" />
          </ErrorHeading>
          <ErrorSubHeading>
            <Translate i18nKey="CompletePreviousLessons" />
          </ErrorSubHeading>
          <LockedImage src={LessonLockedIcon} />
        </LessonLockedCard>
      </LockedWrapper>
    );
  }

  /**
   *
   *
   * @private
   * @param {ICourseItem} lesson
   * @returns {JSX.Element}
   * @memberof CoursePlayerPage
   */
  private _RenderCourseContent(lesson: ICourseItem): JSX.Element {
    const { courseId, lessonId } = this.props.match.params;
    const index: number = this.state.lessonsList.findIndex(
      (obj: ICourseItem) => obj === lesson
    );
    switch (lesson.ItemType) {
      case CourseItemType.Lesson:
        if (
          this.props.learningFlowType === true &&
          index > this.state.lastCompletedIndex + 1 &&
          !(this.state.lastCompletedIndex === -1 && index === 0)
        ) {
          if (
            lesson.Data.LessonType === LessonItemType.Video ||
            lesson.Data.LessonType === LessonItemType.Audio
          ) {
            return this._RenderLessonItem(lesson);
          } else {
            return this._RenderLessonLockedState(lesson);
          }
        } else {
          return this._RenderLessonItem(lesson);
        }
      case CourseItemType.Quiz:
        const { isMobile, lockedExamIds } = this.state;
        const { QuizData, Questions } = lesson.Data;
        const answersArray = Questions;

        if (lesson.Data.QuizData.QuizType === QuizType.Exam) {
          let maxAttemptReached = false;
          const isExamLocked =
            lockedExamIds.indexOf(lesson.Data.QuizData.Id) != -1;

          maxAttemptReached = this._CheckUserAttemptsWithTotalAttemps(QuizData);
          return isExamLocked || maxAttemptReached ? (
            this._RenderExamLockedState(maxAttemptReached, lesson)
          ) : isMobile ? (
            <StartAssessmentCardContent
              count={answersArray.length}
              quizData={lesson.Data}
              notCertifiedCourse={this.state.notCertifiedCourse}
              courseId={+courseId}
              lessonId={+lessonId}
            />
          ) : (
            <ExamStartCard id="start-test-card">
              <StartAssessmentCardContent
                count={answersArray.length}
                quizData={lesson.Data}
                notCertifiedCourse={this.state.notCertifiedCourse}
                courseId={+courseId}
                lessonId={+lessonId}
              />
            </ExamStartCard>
          );
        }
        if (
          this.props.learningFlowType === true &&
          index > this.state.lastCompletedIndex + 1 &&
          !(this.state.lastCompletedIndex === -1 && index === 0)
        ) {
          return this._RenderQuizLockedState(lesson);
        } else {
          return isMobile ? (
            <StartAssessmentCardContent
              count={answersArray.length}
              quizData={lesson.Data}
              notCertifiedCourse={this.state.notCertifiedCourse}
              courseId={+courseId}
              lessonId={+lessonId}
            />
          ) : (
            <ExamStartCard id="start-test-card">
              <StartAssessmentCardContent
                count={answersArray.length}
                quizData={lesson.Data}
                notCertifiedCourse={this.state.notCertifiedCourse}
                courseId={+courseId}
                lessonId={+lessonId}
              />
            </ExamStartCard>
          );
        }
      case CourseItemType.Certificate: {
        const certFlag: boolean = this.isCertificateValid();
        return this.state.isCertificatePage &&
          this.state.showCertificateGenerationInfo ? (
          <EmptyStateWrapper>
            <EmptyStateNotification
              image={CertIncompleteImage}
              headerId={"CertificateGenerationText"}
              subHeaderId={"CertificateGenerationSubText"}
              name="Your certificate is being generated"
            />
          </EmptyStateWrapper>
        ) : lesson.Data.URL && certFlag ? (
          <PDFViewer
            courseItem={lesson}
            file={lesson.Data.URL}
            scale={this.state.isMobile ? 0.4 : 1.2}
            role={lesson.ItemType}
            isCertificate={true}
          />
        ) : (
          this._RenderLockedCertificate()
        );
      }
      default:
        return <div />;
    }
  }

  private _GetLessonName(
    lesson: ICourseItem,
    translate: WithTranslation["t"]
  ): string {
    switch (lesson.ItemType) {
      case CourseItemType.Lesson:
        return lesson.Data.Title;
      case CourseItemType.Quiz:
        return lesson.Data.QuizData.Title;
      case CourseItemType.Certificate:
        return translate("Certificate") as string;
    }
  }

  private _GetItemTypeHeader(
    lesson: ICourseItem,
    courseName: string,
    translate: WithTranslation["t"]
  ): string {
    switch (lesson.ItemType) {
      case CourseItemType.Lesson:
        return translate("Lesson") as string;
      case CourseItemType.Quiz:
        return lesson.Data.QuizData.QuizType === "Exam"
          ? (translate("Exam") as string)
          : (translate("Quiz") as string);
      case CourseItemType.Certificate:
        return courseName;
    }
  }

  private _HandleKeyboardNav(
    event: React.KeyboardEvent<HTMLAnchorElement>
  ): void {
    switch (event.keyCode) {
      case 13 || 9:
        const contianer = document.getElementById("question-card-container");
        contianer && contianer.focus();
        const elements = document.querySelectorAll(
          "#course-item-list-practice-quiz,#course-item-list-lesson,#course-item-list-exam," +
          '#course-item-list-certificate,[href="#/"],#SearchBox1, [title="Notifications"],[title="Notice Board"], #Profile'
        );
        elements.forEach((ele: Element) => {
          ele.setAttribute("tabindex", "-1");
        });
        break;
    }
  }

  getDefaultImage = (event: any) => {
    event.preventDefault();
    event.target.src = AppConfig.externalLinkIcon;
  };

  private getLessonIcon(thumbnailUrl: string, lessonType: string): string {
    const { isMobile } = this.state;
    let iconUrl = AppConfig.defaultLessonIcon;
    if (thumbnailUrl) {
      iconUrl = isMobile ? AppConfig.vidoeIcon : thumbnailUrl;
    } else {
      switch (lessonType) {
        case LessonItemType.Audio:
          iconUrl = AppConfig.audioLessonIcon;
          break;
        case LessonItemType.ExternalLink:
          iconUrl = AppConfig.externalLinkIcon;
          break;
        case LessonItemType.Doc:
        case LessonItemType.Docx:
          iconUrl = isMobile ? AppConfig.wordMobileIcon : AppConfig.wordIcon;
          break;
        case LessonItemType.Xls:
        case LessonItemType.Xlsx:
          iconUrl = isMobile ? AppConfig.excelIcon : AppConfig.xlIcon;
          break;
        case LessonItemType.Pdf:
          iconUrl = isMobile ? AppConfig.adobeIcon : AppConfig.pdfIcon;
          break;
        case LessonItemType.Ppt:
        case LessonItemType.Pptx:
          iconUrl = isMobile ? AppConfig.powerPointIcon : AppConfig.pptIcon;
          break;
        case LessonItemType.Epub:
          iconUrl = AppConfig.epubIcon;
          break;
        case LessonItemType.HTML:
          iconUrl = AppConfig.htmlIcon;
          break;
        case LessonItemType.Scorm1_2:
          iconUrl = AppConfig.scormIcon;
          break;
        default:
          iconUrl = AppConfig.defaultLessonIcon;
      }
    }
    return iconUrl;
  }
  private _RenderCourseItem(
    courseItem: ICourseItem,
    index: number
  ): JSX.Element | undefined {
    const { courseId, lessonId } = this.props.match.params;
    const { courseName } = this.props;
    const isActive = parseInt(lessonId, 10) === courseItem.CourseItemId;
    const count = index + 1;
    const length = this.state.lessonsList.length;
    let isLockedItem =
      this.props.learningFlowType === true &&
        index > this.state.lastCompletedIndex + 1
        ? true
        : false;
    let lessonStatus = isLockedItem
      ? "locked"
      : courseItem.CompletionPercentage >= 100
        ? "completed"
        : "incomplete";
    switch (courseItem.ItemType) {
      case CourseItemType.Lesson:
        const iconUrl = this.getLessonIcon(
          courseItem.Data.ThumbnailUrl,
          courseItem.Data.LessonType
        );
        return (
          <ScrollListLessonItem
            key={index}
            checkCourseDownloaded={this.checkCourseDownloaded}
            index={index}
            courseId={courseId}
            courseName={courseName}
            lessonId={parseInt(lessonId, 10)}
            courseItem={courseItem}
            isLockedItem={isLockedItem}
            iconUrl={iconUrl}
            onRenderIndicator={this._RenderCourseItemIndicator}
            scormData={{
              currentSCO: this.state.currentSCO,
              onSCOClick: this._OnSCOClick,
            }}
            isCourseDownloaded={this.state.isCourseDownloaded}
            onClickComment={this._onClickComment}
            isMobile={this.state.isMobile}
          />
        );
      case CourseItemType.Quiz:
        const quizType = courseItem.Data.QuizData.QuizType;
        const QuizLabelString =
          quizType === "Exam" ? (
            <Translate i18nKey="Exam" />
          ) : (
            <Translate i18nKey="Quiz" />
          );
        const itemType = quizType === "Exam" ? "exam" : "practice quiz";
        const quizTitle = courseItem.Data.QuizData.Title;
        isLockedItem = this._IsQuizLocked(courseItem, isLockedItem);
        lessonStatus = isLockedItem ? "locked" : lessonStatus;
        return (
          <ScrollListLessonItemContainer isActive={isActive}>
            <Translation ns={translateNameSpaces} key={index}>
              {(translate) => (
                <ScrollListLessonItemContent>
                  <CourseMaterialContainer>
                    <StyledLink
                      onKeyDown={this._HandleKeyboardNav}
                      to={`/course/${courseId}/item/${courseItem.CourseItemId}`}
                      key={index}
                      role={"link"}
                      aria-label={translate("CourseListStatus", {
                        0: count,
                        1: length,
                        2: itemType,
                        3: DOMPurify.sanitize(quizTitle),
                        4: lessonStatus,
                        ...engTranslateOption,
                      })}
                      id={
                        quizType === "Exam"
                          ? "course-item-list-exam"
                          : "course-item-list-practice-quiz"
                      }
                      onClick={() => this.setState({ isCertificatePage: false })}
                    >
                      <SelectedItemMarker />
                      <CourseListItem
                        isLocked={isLockedItem}
                        key={index}
                        active={isActive}
                        tabIndex={-1}
                        aria-label={translate("CourseListStatus", {
                          0: count,
                          1: length,
                          2: itemType,
                          3: DOMPurify.sanitize(quizTitle),
                          4: lessonStatus,
                          ...engTranslateOption,
                        })}
                      >
                        <CourseItemIcon>
                          <CourseMobileViewIcon
                            src={getQuizIcon(quizType)}
                            aria-label={DOMPurify.sanitize(quizTitle)}
                            alt={quizTitle}
                          />
                        </CourseItemIcon>
                        {this._RenderQuizIcon(courseItem, count)}
                        {isLockedItem ? (
                          <CourseLockedItemImage
                            src={getQuizIcon(quizType)}
                            aria-label={DOMPurify.sanitize(quizTitle)}
                            alt={DOMPurify.sanitize(quizTitle)}
                          />
                        ) : (
                          <CourseItemImage
                            src={getQuizIcon(quizType)}
                            aria-label={DOMPurify.sanitize(quizTitle)}
                            alt={quizTitle}
                          />
                        )}
                        <QuizTitleContainer>
                          <CourseItemName
                            role="link"
                            aria-label={translate("Assessment", engTranslateOption)}
                          >
                            <TooltipHost
                              key={index}
                              content={DOMPurify.sanitize(quizTitle)}
                              directionalHint={DirectionalHint.bottomAutoEdge}
                              calloutProps={{ gapSpace: 0 }}
                            >
                              {DOMPurify.sanitize(quizTitle)}
                            </TooltipHost>
                          </CourseItemName>

                          <QuizLabel
                            isLocked={isLockedItem}
                            isExam={quizType === "Exam"}
                            id={quizType === "Exam" ? "exam-label" : "quiz-label"}
                          >
                            {QuizLabelString}
                          </QuizLabel>
                          <CourseLessonItemIndicator>
                            <ProgressIndicator
                            styles={ProgressStyle}
                            percentComplete={courseItem.CompletionPercentage / 100}
                            />
                            <CourseLessonItemPercentage>{courseItem.CompletionPercentage}%</CourseLessonItemPercentage>
                        </CourseLessonItemIndicator>
                        </QuizTitleContainer>
                      </CourseListItem>
                    </StyledLink>
                  </CourseMaterialContainer>
                </ScrollListLessonItemContent>
              )}
            </Translation>
          </ScrollListLessonItemContainer>
        );
      case CourseItemType.Certificate:
        let certificateShowFlag = this.isCertificateValid();
        const isUnlocked = certificateShowFlag ? "unlocked" : "locked";
        return courseItem.Data.Availability !== "NotApplicable" ? (
          <ScrollListLessonItemContainer isActive={isActive} data-automation-id="course-completion-certificate">
            <Translation ns={translateNameSpaces} key={index}>
              {(translate) => (
                <ScrollListLessonItemContent>
                  <CourseMaterialContainer>
                    <StyledLink
                      onKeyDown={this._HandleKeyboardNav}
                      to={`/course/${courseId}/item/cert_${courseId}`}
                      key={index}
                      role={"link"}
                      aria-label={translate("CourseListStatus", {
                        0: count,
                        1: length,
                        2: translate("Certificate"),
                        3: isUnlocked,
                        4: "",
                        ...engTranslateOption,
                      })}
                      id="course-item-list-certificate"
                      onClick={() => this.setState({ isCertificatePage: true })}
                    >
                      <SelectedItemMarker />
                      <CourseListItem
                        isLocked={!certificateShowFlag}
                        key={index}
                        active={lessonId.split("_")[1] === courseId}
                        tabIndex={-1}
                        aria-label={translate("CourseListStatus", {
                          0: count,
                          1: length,
                          2: translate("Certificate"),
                          3: isUnlocked,
                          4: "",
                          ...engTranslateOption,
                        })}
                      >
                        <CourseItemIcon>
                          <CourseMobileViewIcon
                            src={CertificateImage}
                            aria-label={translate("Certificate", engTranslateOption)}
                            alt={translate("Certificate") as string}
                          />
                        </CourseItemIcon>
                        {this._RenderCertificateIcon(courseItem)}
                        {certificateShowFlag ? (
                          <CourseItemImage
                            src={CertificateImage}
                            aria-label={translate("Certificate", engTranslateOption)}
                            alt={translate("Certificate") as string}
                          />
                        ) : (
                          <CourseLockedItemImage
                            src={CertificateImage}
                            aria-label={translate("Certificate", engTranslateOption)}
                            alt={translate("Certificate") as string}
                          />
                        )}
                        <CourseItemName>
                          <CertificateItem
                            role="link"
                            aria-label={translate("Certificate", engTranslateOption)}
                          >
                            <TooltipHost
                              key={index}
                              content={translate("Certificate") as string}
                              directionalHint={DirectionalHint.bottomAutoEdge}
                              calloutProps={{ gapSpace: 0 }}
                            >
                              {translate("Certificate") as string}
                            </TooltipHost>
                          </CertificateItem>
                        </CourseItemName>
                      </CourseListItem>
                    </StyledLink>
                  </CourseMaterialContainer>
                </ScrollListLessonItemContent>
              )}
            </Translation>
          </ScrollListLessonItemContainer>
        ) : undefined;
      default:
        return <div key={index} id="course-item-list" />;
    }
  }

  private _OnSCOClick = (scoLesson: SCO) => {
    this.setState({
      currentSCO: {
        Title: scoLesson.Title,
        Identifier: scoLesson.Identifier,
        Url: scoLesson.Url,
      },
    });
    ScormAdapter.setNextScoId(scoLesson.Identifier);
  };

  private _SetupSCONavigationList = () => {
    const { lessonId } = this.props.match.params;
    const lesson = this.props.lessons[lessonId];
    const data = lesson ? (lesson.Data as ILessonData) : null;
    let index = 0;
    if (data && data.HierarchialLessonItems) {
      let scoLessons: SCO[] = [];
      this._FlattenHierarchialLessonItems(
        data.HierarchialLessonItems,
        index,
        scoLessons
      );
      return scoLessons;
    }
    return [];
  };

  private _FlattenHierarchialLessonItems = (
    scormLessons: ScormLesson[],
    index: number,
    scoLessons: SCO[]
  ) => {
    scormLessons.forEach((scormLesson) => {
      if (scormLesson.Url != "") {
        // sco is a not module, use only sco's with url for navigation
        scoLessons.push({
          Title: scormLesson.Title,
          Identifier: scormLesson.Identifier,
          Url: scormLesson.Url,
        });
      } else {
        if (scormLesson.ChildItems.length > 0) {
          this._FlattenHierarchialLessonItems(
            scormLesson.ChildItems,
            index,
            scoLessons
          );
        }
      }
    });
  };

  private _IsQuizLocked = (courseItem: ICourseItem, isLocked: boolean) => {
    if (courseItem.ItemType === CourseItemType.Quiz) {
      //quiz/exam
      const examLockedFlag =
        this.state.lockedExamIds.indexOf(courseItem.Data.QuizData.Id) != -1;
      const maxAttemptReached = this._CheckUserAttemptsWithTotalAttemps(
        courseItem.Data.QuizData
      );
      isLocked =
        (examLockedFlag && courseItem.Data.QuizData.QuizType === "Exam") ||
          maxAttemptReached
          ? true
          : isLocked;
    }
    return isLocked;
  };

  private _OnPreviousClick = () => {
    const lessonId = this.props.match.params.lessonId;
    const currentLesson = this.props.lessons[lessonId];
    if (currentLesson) {
      if (currentLesson.ItemType === CourseItemType.Lesson) {
        if (currentLesson.Data.LessonType === LessonItemType.Scorm1_2) {
          if (this.getCurrentScoIndex() === 0) {
            //when first SCO
            this.props.history.push(this._GetPreviousLessonUrl());
          } else {
            //navigate within SCOs of a scorm lesson
            this._HandleScoNavigationClick(false);
          }
        } else {
          // for non scorm lesson
          this.props.history.push(this._GetPreviousLessonUrl());
        }
      } else {
        // when lesson is either exam, quiz, cert
        this.props.history.push(this._GetPreviousLessonUrl());
      }
    }
  };

  private _IsPreviousButtonDisabled = () => {
    const lessonId = this.props.match.params.lessonId;
    const currentLesson = this.props.lessons[lessonId];
    if (currentLesson) {
      let index = this.state.lessonsList.indexOf(currentLesson);
      if (currentLesson.ItemType === CourseItemType.Lesson) {
        if (currentLesson.Data.LessonType === LessonItemType.Scorm1_2) {
          // if first SCO of the first lesson - previous -> disabled
          // if first SCO of not first lesson - previous -> enabled
          return this.getCurrentScoIndex() === 0 && index === 0;
        } else {
          // when the current lesson is the first non scorm lesson - disabled
          return index === 0;
        }
      } else {
        // previous button is disabled if previous lesson is locked
        let isLocked = false;
        if (this.state.lessonsList[index - 1]) {
          let previousItem = this.state.lessonsList[index - 1];
          isLocked = this._ComputeIsLocked(previousItem);
          isLocked = this._IsQuizLocked(previousItem, isLocked);

          if (previousItem.ItemType === CourseItemType.Certificate) {
            isLocked = !this.isCertificateValid();
          }
        }
        return index === 0 || isLocked;
      }
    }
    return false;
  };

  private _OnNextClick = () => {
    let lessonId = this.props.match.params.lessonId;
    const currentLesson = this.props.lessons[lessonId];
    if (currentLesson) {
      if (currentLesson.ItemType === CourseItemType.Lesson) {
        if (currentLesson.Data.LessonType === LessonItemType.Scorm1_2) {
          if (
            this.getCurrentScoIndex() ===
            this.state.navigationLessons.length - 1
          ) {
            // when last SCO of scorm lesson, navigate to next lesson
            this.props.history.push(this._GetNextLessonUrl());
          } else {
            // navigate within scorm lesson
            this._HandleScoNavigationClick(true);
          }
        } else {
          this.props.history.push(this._GetNextLessonUrl());
        }
      } else {
        this.props.history.push(this._GetNextLessonUrl());
      }
    }
  };

  private _IsNextButtonDisabled = () => {
    let lessonId = this.props.match.params.lessonId;
    const currentLesson = this.props.lessons[lessonId];
    if (currentLesson) {
      let index = this.state.lessonsList.indexOf(currentLesson);
      if (
        currentLesson.ItemType === CourseItemType.Lesson &&
        currentLesson.Data.LessonType === LessonItemType.Scorm1_2
      ) {
        // if last SCO of the last lesson - next -> disabled
        // if last SCO of not first lesson - next -> enabled
        return (
          this.getCurrentScoIndex() ===
          this.state.navigationLessons.length - 1 &&
          index === this.state.lessonsList.length - 1
        );
      } else {
        // next button is disabled if next lesson is locked
        let isLocked = false;
        if (this.state.lessonsList[index + 1]) {
          let nextItem = this.state.lessonsList[index + 1];
          isLocked = this._ComputeIsLocked(nextItem);
          isLocked = this._IsQuizLocked(nextItem, isLocked);

          if (nextItem.ItemType === CourseItemType.Certificate) {
            //for cert
            isLocked = !this.isCertificateValid();
          }
        }
        return index === this.state.lessonsList.length - 1 || isLocked;
      }
    }
    return false;
  };

  private _HandleScoNavigationClick = (next: boolean) => {
    const index = this.getCurrentScoIndex();
    const scoLesson =
      this.state.navigationLessons[next ? index + 1 : index - 1];
    this.setState({ currentSCO: scoLesson });
    ScormAdapter.setNextScoId(scoLesson.Identifier);
  };

  private _RenderQuizIcon(courseItem: IQuizItem, count: number): JSX.Element {
    const lastCompletedIndex = this.state.lastCompletedIndex;
    const isComplete = courseItem.CompletionPercentage >= 100;
    const { QuizData } = courseItem.Data;
    const { isMobile } = this.state;
    if (courseItem.Data.QuizData.QuizType === QuizType.Exam) {
      const maxAttemptReached =
        this._CheckUserAttemptsWithTotalAttemps(QuizData);
      const isExamLocked =
        this.state.lockedExamIds.indexOf(courseItem.Data.QuizData.Id) != -1;

      const bgColor =
        courseItem.CompletionPercentage < 100
          ? isComplete && !maxAttemptReached
            ? palette.green
            : palette.neutralPrimaryAlt
          : isExamLocked
            ? palette.neutralPrimaryAlt
            : palette.green;
      const iconName = isExamLocked
        ? "LockSolid"
        : courseItem.CompletionPercentage < 100
          ? "Unlocksolid"
          : "Accept";
      return (
        <CourseItemIndicator
          bgColor={isMobile ? '#f0f0f0' : bgColor}
          id={"list-indicator-exam"}
          data-automation-id="list-indicator"
        >
          <Icon iconName={DOMPurify.sanitize(iconName)} />
        </CourseItemIndicator>
      );
    }
    if (this.props.learningFlowType === true) {
      if (isComplete && count <= lastCompletedIndex + 1) {
        return (
          <CourseItemIndicator
            bgColor={isMobile ? palette.themePrimary : palette.green}
            data-automation-id="list-indicator"
          >
            <Icon iconName="Accept" styles={CompleteIconStyle} />
          </CourseItemIndicator>
        );
      } else if (lastCompletedIndex === -1) {
        if (count === 1) {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              {count}
            </CourseItemIndicator>
          );
        } else {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              <Icon iconName="LockSolid" />
            </CourseItemIndicator>
          );
        }
      } else {
        if (count > lastCompletedIndex + 2) {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              <Icon iconName="LockSolid" />
            </CourseItemIndicator>
          );
        } else {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              {count <= 9 ? `0${count}` : count}
            </CourseItemIndicator>
          );
        }
      }
    } else {
      if (courseItem.CompletionPercentage >= 100) {
        return (
          <CourseItemIndicator
            bgColor={isMobile ? palette.themePrimary : palette.green}
            data-automation-id="list-indicator"
          >
            <Icon iconName="Accept" styles={CompleteIconStyle} />
          </CourseItemIndicator>
        );
      } else {
        return (
          <CourseItemIndicator
            bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
            data-automation-id="list-indicator"
          >
            {count <= 9 ? `0${count}` : count}
          </CourseItemIndicator>
        );
      }
    }
  }

  private _RenderExamLockedState(
    isMaxAttemptReached: boolean,
    quizItem: IQuizItem
  ): JSX.Element {
    const { lockedExamIds, notCertifiedCourse } = this.state;
    const isExamLocked = lockedExamIds.indexOf(quizItem.Data.QuizData.Id) != -1;
    const score = quizItem.Data.QuizData.Score;
    const passPercent = quizItem.Data.QuizData.PassingPercent;
    const passed = score >= passPercent;
    return (
      <LockedWrapper>
        <Translation ns={translateNameSpaces}>
          {(translate) => (
            <ExamLockedCard data-automation-id="exam-locked-card">
              <ErrorHeading>{translate("ExamLocked")}</ErrorHeading>
              {isExamLocked ? (
                <ErrorSubHeading>
                  {notCertifiedCourse
                    ? translate("ExamUnlock")
                    : translate("ExamLockDesc")}
                </ErrorSubHeading>
              ) : passed ? (
                <ErrorSubHeading>
                  <Translate i18nKey="ExamMaxAttemptReachedDesc" />
                  <br />
                  <Translate i18nKey="ExamLastScore" values={{ 0: score }} />
                </ErrorSubHeading>
              ) : (
                <ErrorSubHeading>
                  <Translate i18nKey="ExamMaxAttemptReachedDesc" />
                  <br />
                  <Translate
                    i18nKey="ExamLastScoreFail"
                    values={{ 0: score, 1: passPercent }}
                  />
                </ErrorSubHeading>
              )}
              <LockedImage
                src={ExamLockedIcon}
                aria-label={translate("ExamIsLocked", engTranslateOption)}
              />
            </ExamLockedCard>
          )}
        </Translation>
      </LockedWrapper>
    );
  }

  private _RenderCertificateIcon(courseItem: ICertificateItem): JSX.Element {
    const certFlag: boolean = this.isCertificateValid();
    const iconBgColor =
      courseItem.Data.URL && certFlag
        ? palette.green
        : palette.neutralPrimaryAlt;
    const { isMobile } = this.state;
    const iconMobileViewColors = courseItem.Data.URL && certFlag ? palette.themePrimary : '#f0f0f0';
    const iconName =
      courseItem.Data.URL && certFlag ? "UnlockSolid" : "LockSolid";
    return (
      <CourseItemIndicator
        bgColor={isMobile ? iconMobileViewColors : iconBgColor}
        data-automation-id="list-indicator"
      >
        <Icon iconName={DOMPurify.sanitize(iconName)} />
      </CourseItemIndicator>
    );
  }

  private _RenderCourseItemIndicator(
    completion: number,
    count: number
  ): JSX.Element {
    const lastCompletedIndex = this.state.lastCompletedIndex;
    const { isMobile } = this.state;
    if (this.props.learningFlowType === true) {
      if (completion >= 100 && count <= lastCompletedIndex + 1) {
        return (
          <CourseItemIndicator
            bgColor={isMobile ? palette.themePrimary : palette.green}
            data-automation-id="list-indicator"
          >
            <Icon styles={CompleteIconStyle} iconName="Accept" />
          </CourseItemIndicator>
        );
      } else if (lastCompletedIndex === -1) {
        if (count === 1) {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              {`0${count}`}
            </CourseItemIndicator>
          );
        } else {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              <Icon iconName="LockSolid" />
            </CourseItemIndicator>
          );
        }
      } else {
        if (count > lastCompletedIndex + 2) {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              <Icon iconName="LockSolid" />
            </CourseItemIndicator>
          );
        } else {
          return (
            <CourseItemIndicator
              bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
              data-automation-id="list-indicator"
            >
              {count <= 9 ? `0${count}` : count}
            </CourseItemIndicator>
          );
        }
      }
    } else {
      if (completion >= 100) {
        return (
          <CourseItemIndicator
            bgColor={isMobile ? palette.themePrimary : palette.green}
            data-automation-id="list-indicator"
          >
            <Icon iconName="Accept" styles={CompleteIconStyle} />
          </CourseItemIndicator>
        );
      } else {
        return (
          <CourseItemIndicator
            bgColor={isMobile ? '#f0f0f0' : palette.neutralPrimary}
            data-automation-id="list-indicator"
          >
            {count <= 9 ? `0${count}` : count}
          </CourseItemIndicator>
        );
      }
    }
  }

  private _RenderLockedCertificate = () => (
    <Translation ns={translateNameSpaces}>
      {(translate) => (
        <EmptyCertContainer tabIndex={0}>
          <ErrorHeading>{translate("IncompleteCertificateTitle")}</ErrorHeading>
          <ErrorSubHeading>
            {translate("IncompleteCertificateDesc")}
          </ErrorSubHeading>
          <CertErrorImage
            src={CertIncompleteImage}
            aria-label={translate(
              "IncompleteCertificateTitle",
              engTranslateOption
            )}
          />
        </EmptyCertContainer>
      )}
    </Translation>
  );

  /**
   * Renders Shimmer Loader
   *
   * @private
   * @returns {JSX.Element}
   * @memberof CoursePlayer
   */
  private _GetShimmerLayout(): JSX.Element {
    return (
      <ShimmerWrapper>
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ShimmerElementType.gap, height: 8, width: "100%" },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ShimmerElementType.gap, width: 16 },
            { type: ShimmerElementType.circle, height: 24 },
            { type: ShimmerElementType.gap, width: 16 },
            { type: ShimmerElementType.line, height: 51 },
            { type: ShimmerElementType.gap, width: 20 },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ShimmerElementType.gap, height: 16, width: "100%" },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ShimmerElementType.gap, width: 16 },
            { type: ShimmerElementType.circle, height: 24 },
            { type: ShimmerElementType.gap, width: 16 },
            { type: ShimmerElementType.line, height: 51 },
            { type: ShimmerElementType.gap, width: 20 },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ShimmerElementType.gap, height: 16, width: "100%" },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ShimmerElementType.gap, width: 16 },
            { type: ShimmerElementType.circle, height: 24 },
            { type: ShimmerElementType.gap, width: 16 },
            { type: ShimmerElementType.line, height: 51 },
            { type: ShimmerElementType.gap, width: 20 },
          ]}
        />
      </ShimmerWrapper>
    );
  }

  /**
   * Hides Quiz Dialog
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _HideQuizDialog(): void {
    this.setState({ hideQuizDialog: true });
  }

  /**
   * Handles Quiz Submit
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _SubmitQuiz(): void {
    const { lessonId } = this.props.match.params;
    const quiz = this.props.lessons[lessonId] as IQuizItem;
    const quizInfo = this.props.quizState.answers[quiz.Data.QuizData.Id];
    if (quizInfo) {
      if (quizInfo.isComplete) {
        this._PostQuizData();
      } else {
        this.setState({ hideQuizDialog: false });
      }
    }
  }

  /**
   * Dispatch Post Quiz Action
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _PostQuizData(): void {
    const { lessonId, courseId } = this.props.match.params;
    const quiz = this.props.lessons[lessonId] as IQuizItem;
    const quizInfo = this.props.quizState.answers[quiz.Data.QuizData.Id];
    this.setState({ hideQuizDialog: true });
    this.props.dispatch(
      PostQuizAnswersRequest.create({
        courseId: courseId,
        quiz: quiz,
        request: {
          quizId: parseInt(quiz.Data.QuizData.Id, 10),
          submittedAnswers: quizInfo.answers,
        },
      })
    );
  }

  /**
   * Media query change listner
   *
   * @private
   * @param {MediaQueryList} mq
   * @memberof CoursePlayerPage
   */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches,
    });
  }

  private _GetLessonUrl(isNext: boolean): string {
    const { courseId, lessonId } = this.props.match.params;
    const { lessons, courseContent } = this.props;
    const elements = document.querySelectorAll(
      "#course-item-list-practice-quiz,#course-item-list-lesson,#course-item-list-exam," +
      '#course-item-list-certificate,[href="#/"],#SearchBox1, [title="Notifications"],[title="Notice Board"], [aria-label="Profile"]'
    );
    elements.forEach((ele: Element) => {
      ele.setAttribute("tabindex", "0");
    });
    if (isNext) {
      return GetNextLessonUrl(
        courseId,
        lessonId,
        courseContent,
        lessons,
        false
      );
    }
    return GetPreviousLessonUrl(
      courseId,
      lessonId,
      courseContent,
      lessons,
      false
    );
  }

  private _GetNextLessonUrl(): string {
    return this._GetLessonUrl(true);
  }

  private _GetPreviousLessonUrl = () => {
    return this._GetLessonUrl(false);
  };

  /**
   * Updates the Course Module status
   *
   * @private
   * @param {ICourseItem} lesson
   * @memberof CoursePlayerPage
   */
  private _UpdateCourseModuleStatus(lesson: ILessonItem, status: string): void {
    this.props.dispatch(
      PostCourseModuleStatusRequest.create({
        request: {
          courseModuleStatus: [
            {
              id: lesson.Data.Id,
              status: status,
            },
          ],
        },
        lessonId: lesson.CourseItemId,
      })
    );
  }

  openNewBlankTab = (url: string = "") => {
    window.open(DOMPurify.sanitize(url), "_blank");
  };
  /**
   * Renders Certificate download and Close buttons
   *
   * @private
   * @param {ICourseItem} lesson
   * @memberof CoursePlayerPage
   */
  private renderCertificateSummaryButtons(lesson: ICourseItem) {
    let DownloadBtnFlag = !this.state.showCertificateGenerationInfo;
    for (const val of this.state.lessonsList) {
      if (
        val.CompletionPercentage !== 100 &&
        val.ItemType !== CourseItemType.Certificate
      ) {
        DownloadBtnFlag = false;
        break;
      }
    }
    const certificateItem = lesson as ICertificateItem;
    return certificateItem.Data.URL && DownloadBtnFlag ? (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <CertificateSummaryButtonContainer id="certificate-summary">
            <PrimaryButton
              text={translate("DownloadCert") as string}
              onClick={() =>
                this.openNewBlankTab(
                  DOMPurify.sanitize(certificateItem.Data.URL)
                )
              }
              name={translate("DownloadCert") as string}
              ariaLabel={translate("DownloadCert", engTranslateOption)}
            />
            <CloseAndExitLink
              data-automation-id="close-and-exit"
              to={"/course/my-courses"}
              aria-label={translate("CloseAndExit", engTranslateOption)}
            >
              {translate("CloseAndExit")}
            </CloseAndExitLink>
          </CertificateSummaryButtonContainer>
        )}
      </Translation>
    ) : undefined;
  }
  /**
   * Returns the path for navigate back button in course page.
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private getNavigatebackPath = (): string => {
    return this.props.learningPathLocation
      ? this.props.learningPathLocation
      : "/";
  };

  /**
   * Returns if permission is denied for course registration
   *
   * @private
   * @memberof CoursePlayerPage
   */
  private _isPermissionDeniedForCourse = (error: any): boolean => {
    if (error && error.message && error.message === "Invalid registration type") {
      return true;
    }

    return false;
  };
}

const mapStateToProps = (state: IAppState) => {
  // Prefer lesson error if present, otherwise course error
  var errorMessage = state.lessons.error;
  if(!errorMessage && state.courses.error) {
    errorMessage = state.courses.error;
  }

  return {
    courseContent: state.lessons.courseContent,
    lessons: state.lessons.lessons,
    courses: state.courses.courses,
    offlineCourseState: state.courses.offlineDownloadingCourses,
    loading: state.lessons.loading,
    cacheLoading: state.lessons.cacheLoading,
    quizState: state.quiz,
    error: errorMessage,
    courseName: state.lessons.courseName,
    courseDescription: state.lessons.courseDescription,
    contentLanguage: state.lessons.contentLanguage,
    courseImage: state.lessons.courseImage,
    isCertificateEnabled: state.lessons.isCertificateEnabled,
    parentCourseId: state.lessons.parentCourseId,
    learningFlowType: state.lessons.learningFlowType,
    feedbackFormUrl: state.lessons.feedbackFormUrl,
    currentLanguage: state.user.currentLanguage,
    learningPathLocation: state.learningPath.learningPathLocation,
    shouldReloadCourseContent: state.lessons.shouldReloadCourseContent,
    showProfilePanel: state.ui.showProfilePanel,
    showCourseRegistrationModal: state.courses.showCourseRegistrationModal,
  };
};

const ConnectedComponent = connect(mapStateToProps)(CoursePlayerPage);
export default ConnectedComponent;
