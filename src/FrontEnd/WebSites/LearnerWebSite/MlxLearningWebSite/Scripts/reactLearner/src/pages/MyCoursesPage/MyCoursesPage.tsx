import * as React from "react";
import { TFunction, Translation, WithTranslation } from "react-i18next";
import {
  PageContentDiv,
  ContentWrapperDiv,
  ShimmerWrapper,
  ShimmerWhite,
} from "../../styles";
import {
  ShimmerElementsGroup,
  ShimmerElementType as ElemType,
} from "office-ui-fabric-react/lib/Shimmer";
import { ICourse, ICourseState } from "../../redux/course/models";
import { IAppState } from "../../redux/models";
import { withRouter, RouteComponentProps } from "react-router-dom";
import { connect } from "react-redux";
import { Dispatch } from "redux";
import { IUser } from "../../redux/user/models";
import {
  GetMyCoursesRequest,
  GetAllCoursesRequest,
  GetCourseModalRequest,
  CourseCompletionsStatusRequest,
} from "../../redux/course/actions";
import { AppConfig } from "../../config/appConfig";
import CourseLibrary from "../../components/CourseLibrary";
import ContentFooter from "../../components/ContentFooter";
import { CoursePivotStyles, MyPageContentDiv } from "./styles";
import { ICategoryState } from "../../redux/categories/models";
import { GetAllSortedCourses } from "../../utils/SortAllCoursesandCategories";
import MyCoursesTab from "../../components/MyCoursesTab";
import {
  Pivot,
  PivotLinkSize,
  PivotItem,
} from "office-ui-fabric-react/lib/Pivot";
import { ILearningPath } from "../../redux/learningpath/models";
import { setCourseContentReload } from "../../utils/CourseHelper";
import { offlineDb } from "../../offline/OfflineDataStore";
import { GetAppRuntimeContext } from "../../utils/AppRuntimeContextHelper";
import { AppRuntimeContext } from "../../redux/ui/models";
import {
  INotificationState,
  NotificationType,
} from "../../redux/notification/model";
import DeleteNotificationModal from "../../components/DeleteNotificationModal/DeleteNotificationModal";
import ActiveDeletedItemsNotification from "../../components/ActiveDeletedItemsNotification";
import {
  GetLocalStorageItem,
  LocalStorageKeys,
  SetLocalStorageItem,
} from "../../utils/localStorageHelper";
import { IRectangle } from "@fluentui/react";
import { checkUserNotified, updateNotifiedUsers } from "../../offline/lesson/OfflineLessonManager";
import { ShowOrHideCommandBar } from '../../redux/ui/actions';

const ROWS_PER_PAGE = 5;
const MAX_ROW_HEIGHT = 180;

interface IProps extends RouteComponentProps<{ tab: string }> {
  dispatch: Dispatch;
  user: IUser;
  categories: ICategoryState;
  courses: ICourseState;
  notification: INotificationState;
  currentLanguage: string | undefined;
  currentCourseId: number;
  certificatesCount: number;
}

interface IState {
  completed: ICourse[];
  incomplete: ICourse[];
  isMobile: boolean;
  isMobilePortrait: boolean;
  learningPaths: ILearningPath[];
  showDeletedContentNotification: boolean;
  showActiveContentNotification: boolean;
}

class MyCoursesPage extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia("screen and (max-width: 480px)");
  private _mqMobilePortrait = window.matchMedia(
    "screen and (max-width: 776px) and (orientation: portrait)"
  );
  public state: IState = {
    completed: [],
    incomplete: [],
    isMobile: this._mqMobile.matches,
    isMobilePortrait: this._mqMobilePortrait.matches,
    learningPaths: [],
    showDeletedContentNotification: false,
    showActiveContentNotification: false,
  };

  private _columnCount = 0;
  private _columnWidth = 0;
  private _rowHeight = 0;

  constructor(props: IProps) {
    super(props);
    this._GetAllCourses = this._GetAllCourses.bind(this);
    this._RenderTabContent = this._RenderTabContent.bind(this);
    this._RegisterCourse = this._RegisterCourse.bind(this);
    this._HandleWindowResize = this._HandleWindowResize.bind(this);
    this._GetMyCourses = this._GetMyCourses.bind(this);
    window.addEventListener("resize", this._HandleWindowResize);
    this._HandleTopbarSpacing = this._HandleTopbarSpacing.bind(this);
  }

  componentDidMount(): void {
    this.state.isMobile && this.props.dispatch(ShowOrHideCommandBar.create({ status: true }));
  }

  public async componentDidUpdate(prevProps: IProps): Promise<void> {
    if (
      this.props.categories !== prevProps.categories &&
      this.props.categories.myCategoryMap !== prevProps.categories.myCategoryMap
    ) {
      const myCategories: string[] = Object.keys(
        this.props.categories.myCategoryMap
      );
      const state: IState = myCategories.reduce(
        (acc: IState, key: string) => {
          this.props.categories.myCategoryMap[key].Courses.map(
            (courseKey: number) => {
              const course = this.props.courses.courses[courseKey];
              if (course.CompletionPercentage >= 100) {
                acc.completed.push(course);
              } else {
                acc.incomplete.push(course);
              }
            }
          );
          return acc;
        },
        {
          completed: [],
          incomplete: [],
          isMobile: this._mqMobile.matches,
          isMobilePortrait: this._mqMobilePortrait.matches,
          learningPaths: [],
          showDeletedContentNotification: false,
          showActiveContentNotification: false,
        }
      );
      this.setState({
        incomplete: GetAllSortedCourses([...state.incomplete]),
        completed: GetAllSortedCourses([...state.completed]),
        isMobile: this._mqMobile.matches,
        isMobilePortrait: this._mqMobilePortrait.matches,
        learningPaths: this.props.categories.learningPaths,
        showDeletedContentNotification:
          await this.showDeletedContentNotifications(),
      });

      this._HandleTopbarSpacing();
    }
  }

  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleWindowResize, false);
  }

  getHeaderPivotElement = (activeTab: string | null | undefined, hideCourseLibraryFlag: any, translate: (arg0: string) => string) => (
    <Pivot
      headersOnly={true}
      styles={CoursePivotStyles(this.state.isMobile)}
      linkSize={PivotLinkSize.large}
      selectedKey={activeTab}
      onLinkClick={this._OnTabClick}
      id="courseTabs"
    >
      <PivotItem
        headerText={translate("MyCourses") as string}
        itemKey="my-courses"
        headerButtonProps={{ "data-automation-id": "my-courses-tab" }}
      />
      {this.state.isMobile ? (<PivotItem
        headerText={translate("LearningPaths") as string}
        itemKey="learning-paths"
        headerButtonProps={{ "data-automation-id": "learning-paths-tab" }}
      />) : (!hideCourseLibraryFlag && (
        <PivotItem
          headerText={translate("Library") as string}
          itemKey="course-library"
          headerButtonProps={{ "data-automation-id": "library-tab" }}
        />
      ))}
    </Pivot>
  );

  public render(): JSX.Element {
    const { PrivacyLink, hideCourseLibraryFlag } = AppConfig;
    const activeTab = this.props.match.params.tab
      ? this.props.match.params.tab
      : "my-courses";
    const { isMobile } = this.state;
    const isPWA = GetAppRuntimeContext() === AppRuntimeContext.PWA;
    const showNotification =
      isPWA &&
      GetLocalStorageItem(LocalStorageKeys.ShowDeleteNotification) !==
        "false" &&
      this.state.showDeletedContentNotification;

    return (
      <Translation>
        {(translate) => (
          <MyPageContentDiv id="categoryContainer">
            {isPWA && showNotification && (
              <DeleteNotificationModal
                closeModal={this.closeModal}
                reviewContent={this._OnReviewButtonClick}
                remindLater={this._OnRemindLater}
              />
            )}
            {(this.state.isMobile && activeTab === 'course-library') ? null : this.getHeaderPivotElement(activeTab, hideCourseLibraryFlag, translate)}
            <PageContentDiv scroll={isMobile ? false : true}>
              <ContentWrapperDiv role="main">
                {isPWA && this.state.showActiveContentNotification && (
                  <ActiveDeletedItemsNotification
                    reviewContent={this._OnReviewButtonClick}
                    dismissModal={this._OnDismissButtonClick}
                  />
                )}
                {this._RenderTabContent(activeTab, translate)}
              </ContentWrapperDiv>
              {!isMobile && <ContentFooter
                organisation={translate("Copyright_Message") as string}
                privacyLink={PrivacyLink}
                privacy={translate("Privacy") as string}
                hideAll={AppConfig.hideDefaultFooterInLearner}
                hideBranding={AppConfig.hideBrandingInLearner}
              />}
            </PageContentDiv>
          </MyPageContentDiv>
        )}
      </Translation>
    );
  }

  /**
   * Handles the tab click on pivot items
   *
   * @private
   * @param {PivotItem} item
   * @memberof MyCoursesPage
   */
  private _OnTabClick = (
    item?: PivotItem,
    ev?: React.MouseEvent<HTMLElement>
  ): void => {
    if (item && item.props.itemKey) {
      const userInfo = this.props.user;
      if (userInfo.isAdmin) {
        this.props.history.push(`/course/${item.props.itemKey}`);
      } else {
        this.props.history.push(`/course/${item.props.itemKey}`);
      }
    }
  };

  /**
   * Card click handler
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _OnClickCard = (item: ICourse) => {
    if (item.EntityType === "Learning path") {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
      this.props.history.push(`/learningpath/${item.ProductId}`);
    } else if (item.IsRegistered) {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
      if (item.ImportContentType === 1) {
        this.props.dispatch(
          CourseCompletionsStatusRequest.create({ courseId: item.ProductId })
        );
        window.open(item.ImportContentURL, "_blank");
      } else {
        setCourseContentReload(this.props.dispatch, true);
        this.props.history.push(`/course/${item.ProductId}/item/null`);
      }
    } else {
      this.props.dispatch(
        GetCourseModalRequest.create({ courseId: item.ProductId,courseItemId:item.LastLessonID })
      );
    }
  };

  /**
   * Shimmer Layout for Card List
   *
   * @private
   * @returns {JSX.Element}
   * @memberof MyCoursesPage
   */
  private _GetShimmerLayout(): JSX.Element {
    const _columnCount = Math.round((window.innerWidth * 0.86) / 250);
    const width = 100 / _columnCount;
    const cardHeight = window.matchMedia("screen and (max-width: 479px)")
      .matches
      ? AppConfig.shimmerMobileCardHeight
      : AppConfig.shimmerDesktopCardHeight;
    const ShimmerElements = [];
    for (let i = 0; i < _columnCount; i++) {
      ShimmerElements.push(
        { type: ElemType.line, width: `${width}%`, height: cardHeight },
        { type: ElemType.gap, width: "1%", height: cardHeight }
      );
    }
    return (
      <ShimmerWrapper>
        <ShimmerElementsGroup
          shimmerElements={[{ type: ElemType.line, height: 36, width: "40%" }]}
        />
        <ShimmerWhite _height={24} />
        <ShimmerElementsGroup shimmerElements={ShimmerElements} />
        <ShimmerElementsGroup
          shimmerElements={[{ type: ElemType.gap, width: "100%", height: 16 }]}
        />
        <ShimmerElementsGroup shimmerElements={ShimmerElements} />
        <ShimmerElementsGroup
          shimmerElements={[{ type: ElemType.gap, width: "100%", height: 16 }]}
        />
        <ShimmerElementsGroup shimmerElements={ShimmerElements} />
        <ShimmerElementsGroup
          shimmerElements={[{ type: ElemType.gap, width: "100%", height: 16 }]}
        />
        <ShimmerElementsGroup shimmerElements={ShimmerElements} />
      </ShimmerWrapper>
    );
  }

  /**
   * Dispatches Action to Get All Courses for User
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _GetAllCourses(): void {
    this.props.dispatch(GetAllCoursesRequest.create({}));
  }

  /**
   * Dispatches Action to Get My Course for User
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _GetMyCourses(): void {
    this.props.dispatch(GetMyCoursesRequest.create({}));
  }

  /**
   * Dispatches Action to Set Course content reload flag
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _SetCourseContentReload = (): void => {
    setCourseContentReload(this.props.dispatch, true);
  };

  /**
   *
   *
   * @private
   * @param {string} tab
   * @returns {(JSX.Element | undefined)}
   * @memberof MyCoursesPage
   */
  private _RenderTabContent(
    tab: string,
    translate: WithTranslation["t"]
  ): JSX.Element | undefined {
    const { courses, categories } = this.props;
    switch (tab) {
      case "my-courses":
      case 'learning-paths':
        const requestCompleted = courses.myCoursesRequest.completed;
        return (
          <MyCoursesTab
            getMyCourses={this._GetMyCourses}
            requestCompleted={requestCompleted}
            OnClickCard={this._OnClickCard}
            categoryMap={categories.myCategoryMap}
            getAllCourse={this._GetAllCourses}
            error={courses.myCoursesRequest.error}
            loading={courses.myCoursesRequest.loading}
            shimmerLayout={this._GetShimmerLayout()}
            allCourses={courses.courses}
            learningPathFilterCourseIds={categories.learningPathFilterCourseIds}
            learningPaths={categories.learningPaths}
            currentLanguage={this.props.currentLanguage}
            cacheLoading={this.props.courses.myCoursesCacheRequest.loading}
            translate={translate}
            currentCourseId={this.props.currentCourseId}
            certificatesCount={this.props.certificatesCount}
            dispatch={this.props.dispatch}
            showLearningPath={this.state.isMobile && tab === "learning-paths"}
            tab={this.state.isMobile ? tab : 'my-courses'}
          />
        );
      case "course-library":
        return (
          <CourseLibrary
            registerCourse={this._RegisterCourse}
            allCourses={courses.allCourses}
            categoryMap={categories.allCategoryMap}
            getAllCourse={this._GetAllCourses}
            loading={courses.allCourseRequest.loading}
            shimmerLayout={this._GetShimmerLayout()}
            learningPathFilterCourseIds={categories.learningPathFilterCourseIds}
            currentLanguage={this.props.currentLanguage}
            dispatch={this.props.dispatch}
            setCourseContentReload={this._SetCourseContentReload}
            translate={translate}
            currentCourseId={this.props.currentCourseId}
          />
        );
      default:
        return undefined;
    }
  }

  private closeModal = () => {
    this.setState({
      showDeletedContentNotification: false,
    });
    SetLocalStorageItem(LocalStorageKeys.ShowDeleteNotification, "false");
  };

  private _OnReviewButtonClick = async () => {
      const currentUser = this.props.user.Id;
      updateNotifiedUsers(currentUser);
      this.setState({
        showDeletedContentNotification: false,
      });
      this.props.history.push("/downloads");
  };

  private _OnDismissButtonClick = () => {
    this.setState({
      showDeletedContentNotification: false,
      showActiveContentNotification: false,
    });
    this.deleteNotification();
  };

  private _OnRemindLater = () => {
    this.setState({
      showDeletedContentNotification: false,
      showActiveContentNotification: true,
    });
    SetLocalStorageItem(LocalStorageKeys.ShowDeleteNotification, "false");
  };

  private showDeletedContentNotifications = async (): Promise<boolean> => {
    const currentUser = this.props.user.Id;
    const showNotification = checkUserNotified(currentUser);
    return showNotification;
  };

  private deleteNotification = () => {
    const userInfo = this.props.user.Id;
    let notificationId = 0;
    const createdDate = new Date();

    const notifiedUsers = offlineDb.contentDeleteHistory.filter((item) => {
      return !item.notifiedUsers?.includes(userInfo);
    });

    notifiedUsers.each((item) => {
      this.props.notification.notifications.unshift({
        Action: "DeletedLesson",
        ActionLink: "#/downloads",
        CreateDateTime:
          createdDate.toLocaleDateString() +
          " " +
          createdDate.toLocaleTimeString(),
        CreatedBy: this.props.user.Id,
        DetailsJSON: {
          CourseId: parseInt(item.courseId, 10),
          LessonId: item.courseItemId,
          CourseName: item.courseName,
          LessonName: item.lessonName,
          adminDetails: {
            adminFirstName: "",
            adminLastName: "",
            adminPicture: "",
          },
        },
        Entity: "DownloadedLesson",
        Message: "",
        NotificationId: notificationId++,
        OrganizationId: 1,
        Status: "Read",
        Type: NotificationType.Notification,
        UserId: this.props.user.Id,
      });
    });
    this.props.notification.totalUnreadNotifications++;
  };

  /**
   * Helper to determine Item count for List repeater
   *
   * @private
   * @memberof MyCoursesPage
   */
  // @ts-ignore
  private _getItemCountForPage = (
    itemIndex?: number,
    surfaceRect?: IRectangle
  ): number => {
    if (itemIndex === 0) {
      this._columnCount = Math.ceil(surfaceRect!.width / MAX_ROW_HEIGHT);
      this._columnWidth = Math.floor(surfaceRect!.width / this._columnCount);
      this._rowHeight = this._columnWidth;
    }

    return this._columnCount * ROWS_PER_PAGE;
  };

  /**
   *
   *
   * @private
   * @memberof MyCoursesPage
   */
  // @ts-ignore
  private _getPageHeight = () => {
    return this._rowHeight * ROWS_PER_PAGE;
  };

  /**
   * Registers a course
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _RegisterCourse(courseId: number,courseItemId:number): void {
    this.props.dispatch(GetCourseModalRequest.create({ courseId: courseId,courseItemId:courseItemId }));
  }

  /**
   *
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _HandleWindowResize(): void {
    const width = window.innerWidth;

    if (width > 1366) {
      this._columnCount = 5;
    } else if (width > 1024) {
      this._columnCount = 4;
    } else if (width > 480) {
      this._columnCount = 2;
    } else {
      this._columnCount = 1;
    }

    this.setState({
      isMobile: this._mqMobile.matches,
      isMobilePortrait: this._mqMobilePortrait.matches,
    });

    this._HandleTopbarSpacing();
  }

  /**
   * Handle Top bar spacing
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _HandleTopbarSpacing(): void {
    const hide = AppConfig.hideTopNavBar && !GetUserInfo().isAdmin;
    const courseTabsEle: HTMLElement | null =
      document.getElementById("courseTabs");
    const categorysListEle: HTMLElement | null =
      document.getElementById("categoryContainer");
    if (hide) {
      courseTabsEle && courseTabsEle.setAttribute("style", "top:0px;");
      categorysListEle &&
        categorysListEle.setAttribute("style", "margin-top:0px;");
    }
  }
}

const mapStateToProps = (state: IAppState) => ({
  user: state.user.userDetails,
  courses: state.courses,
  categories: state.categories,
  currentLanguage: state.user.currentLanguage,
  notification: state.notification,
  currentCourseId: state.lessons.currentCourseId,
  certificatesCount: state.categories.certificatesCount
});

export default withRouter(connect(mapStateToProps)(MyCoursesPage));
