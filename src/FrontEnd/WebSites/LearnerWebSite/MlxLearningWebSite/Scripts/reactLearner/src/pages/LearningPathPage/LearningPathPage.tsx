import React from "react";
import { Translation } from "react-i18next";
import {
  PageContentDiv,
  ContentWrapperDiv,
  ShimmerWrapper,
  ShimmerWhite,
  EmptyStateWrapper,
} from "../../styles";
import {
  Shimmer,
  ShimmerElementsGroup,
  ShimmerElementType as ElemType,
} from "office-ui-fabric-react/lib/Shimmer";
import {
  ILearningPath,
  ILearningPathState,
  ILearningPathCategory,
  ILearningPathCourse,
} from "../../redux/learningpath/models";
import { IAppState } from "../../redux/models";
import { ResetActiveCourse } from "../../redux/lesson/actions";
import { withRouter, RouteComponentProps, NavLink } from "react-router-dom";
import { connect } from "react-redux";
import { Dispatch } from "redux";
import { TFunction } from "i18next";
import {
  GetLearningPathCoursesRequest,
  SetLearningPathLocation,
} from "../../redux/learningpath/actions";
import { AppConfig } from "../../config/appConfig";
import ContentFooter from "../../components/ContentFooter";
import {
  LearningPathPageContentDiv,
  LearningPathCertificateInfo,
  ImageDiv,
  DocumentDiv,
  CategoryLi,
  CategoryList,
  LearningPathPageCertificateDiv,
  LearningPathCertificateTitle,
  LockIconStyles,
  LearningPathDescriptionDiv,
  LearningPathInfoContainer,
  LearningPathContainer,
  LearningPathSectionTitle,
  LearningPathDescription,
  LearningPathStats,
  CategoryContainer,
  LearningPathProgressWrapper,
  LearingPathStatsWrapper,
  LearingPathProgressTextWrapper,
  BackLinkContainer,
  LearningPathCategorySectionTitle,
  ProgressBarLabel,
  CategoryLiHeading,
} from "./styles";
import { Icon } from "office-ui-fabric-react/lib/Icon";
import { ICourse } from "../../redux/course/models";
import {
  CourseCardsShimmerWrapper,
  CourseShimmerStyles,
} from "../../components/MyCoursesTab/styles";
import CourseCard from "../../components/CourseCard";
import {
  getRTL,
  IconButton,
  ProgressIndicator,
  ActionButton,
  TooltipHost,
  IRectangle,
} from "@fluentui/react";
import { DirectionalHint } from "office-ui-fabric-react/lib/Tooltip";
import { ProgressStyle } from "../../components/CourseCard/styles";
import EmptyStateNotification from "../../components/EmptyStateNotification";
import { ViewCertificateModal } from "../../components/ViewCertificate/ViewCertificate";
import OfflineStateNotification from "../../components/OfflineStateNotification";
import { CourseCompletionsStatusRequest } from "../../redux/course/actions";
import { toastHelper } from "../../utils/toastHelper";
import { INotificationType } from "../../components/AppNotification/AppNotification";
import { getErrorDisplayFlags } from "../../utils/OfflineErrorHelper";
import { setCourseContentReload } from "../../utils/CourseHelper";
import { GetAllSortedLearningPathCategories } from "../../utils/SortAllCoursesandCategories";
import {
  engTranslateOption,
  translateNameSpaces,
} from "../../utils/TranslationsHelper";
import {
  ShowOrHideCommandBar,
  ShowOrHideCoursePagePanel,
} from "../../redux/ui/actions";

const ROWS_PER_PAGE = 5;
const MAX_ROW_HEIGHT = 226;

interface IProps extends RouteComponentProps<{ learningPathId: string }> {
  dispatch: Dispatch;
  learningPath: ILearningPathState;
  currentLanguage: string | undefined;
  currentCourseId: number;
}

interface IState {
  isMobile: boolean;
  isNormalMobileView: boolean;
  filterId: number;
  isSmallMobile: boolean;
  learningPath: ILearningPath;
  categories: ILearningPathCategory[];
  courseCount: number;
  lessonCount: number;
  showCertificate: boolean;
  showStaleDataError: boolean;
  categoriesList: ILearningPathCategory[];
}

const NoCoursesImage = require("../../assets/no_courses.svg");

class LearningPathPage extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia("screen and (max-width: 776px)");
  private _mqSmallMobile = window.matchMedia("screen and (max-width: 380px)");
  private _mqMobileNormalView = window.matchMedia(
    "screen and (max-width: 480px)"
  );
  public state: IState = {
    isMobile: this._mqMobile.matches,
    isSmallMobile: this._mqSmallMobile.matches,
    isNormalMobileView: this._mqMobileNormalView.matches,
    learningPath: {
      completionPercentage: 0,
      description: "",
      name: "",
      priority: "",
      id: -1,
      isOrderRestrictionEnabled: false,
      logo: "",
      courses: [],
      certificateStatus: 0,
      certificateUrl: undefined,
      ImportContentType: 3,
      ImportContentURL: "",
    },
    categories: [],
    categoriesList: [],
    courseCount: 0,
    lessonCount: 0,
    filterId: 0,
    showCertificate: false,
    showStaleDataError: true,
  };

  private _columnCount = 0;
  private _columnWidth = 0;
  private _rowHeight = 0;

  constructor(props: IProps) {
    super(props);
    this._GetLearningPathCourses = this._GetLearningPathCourses.bind(this);
    this._RenderContent = this._RenderContent.bind(this);
    this._GetCategoryFilters = this._GetCategoryFilters.bind(this);
    this._RenderListCourses = this._RenderListCourses.bind(this);
    this._HandleWindowResize = this._HandleWindowResize.bind(this);
    this._HandleMediaQuery = this._HandleMediaQuery.bind(this);
    this.categoryclick = this.categoryclick.bind(this);
    this._GetShimmerLayout = this._GetShimmerLayout.bind(this);
    this._toggleCategoryCollapse = this._toggleCategoryCollapse.bind(this);
    window.addEventListener("resize", this._HandleWindowResize);
    window.addEventListener("resize", this._HandleMediaQuery);
    this._HandleWindowResize();
  }

  public componentDidMount(): void {
    if (this.state.isNormalMobileView) {
      this.props.dispatch(ShowOrHideCoursePagePanel.create({ status: true }));
      this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
    }

    this._HandleMediaQuery();
    this._GetLearningPathCourses();
  }

  /**
   * Method to be called when you click a category
   *
   * @param {number} categoryId
   * @memberof LearningPathPage
   */
  public categoryclick(categoryId: number): void {
    this.setState({
      filterId: categoryId,
    });
  }

  private downloadCertificate = () => {
    window.open(this.state.learningPath.certificateUrl, "_blank");
  };

  private viewLearningPathCertificate = () => {
    this.setState({ showCertificate: true });
  };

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

  public componentDidUpdate(prevProps: IProps): void {
    if (prevProps.currentLanguage !== this.props.currentLanguage) {
      this._GetLearningPathCourses();
    }
    if (this.props.learningPath !== prevProps.learningPath) {
      let { learningPathData } = this.props.learningPath;
      document.title = learningPathData.name;
      let categories: ILearningPathCategory[] = [];
      let courseCount = 0;
      let lessonCount = 0;
      const isOrderRestricted = learningPathData.isOrderRestrictionEnabled;
      let foundIncompleteCourse = false;
      if (learningPathData.courses && learningPathData.courses.length > 0) {
        learningPathData.courses.forEach((course: ILearningPathCourse) => {
          let category: ILearningPathCategory = {
            categoryId: course.CategoryId,
            categoryName: course.CategoryName,
            courses: [],
            expanded: true,
          };

          let categoryIndex = categories.findIndex((item) => {
            return item.categoryId === course.CategoryId;
          });
          if (categoryIndex != -1) {
            category = categories[categoryIndex];
          } else {
            categories.push(category);
          }
          let courseLocked = false;
          if (isOrderRestricted) {
            if (foundIncompleteCourse) {
              courseLocked = true;
            } else if (course.CompletionPercentage < 100) {
              foundIncompleteCourse = true;
            }
          }

          category.courses.push({
            CompletionPercentage: course.CompletionPercentage,
            CourseDescription: "",
            CourseImage: course.CourseImage,
            CourseItemCount: -1,
            CourseName: course.CourseName,
            IsRegistered: true,
            LastLessonID: course.LastLessonID,
            LastLessonUrl: "",
            ProductId: course.ProductId,
            IsCertificateEnabled: false,
            CourseCompletionDate: "",
            Priority: course.Priority,
            Locked: courseLocked,
            ImportContentType: course.ImportContentType,
            ImportContentURL: course.ImportContentURL,
          });
          courseCount++;
          lessonCount += course.PublishedLessonCount;
        });
      }

      this.setState({
        learningPath: learningPathData,
        categories,
        filterId: 0,
        courseCount,
        lessonCount,
      });
    }

    if (!!this.props.currentCourseId && this.state.categories.length) {
      const courseLink = document?.getElementById(
        `course-${this.props.currentCourseId}`
      );
      courseLink?.focus();
      this.props.dispatch(ResetActiveCourse.create({}));
    }
  }

  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleWindowResize, false);
    window.removeEventListener("resize", this._HandleMediaQuery, false);
    this.props.dispatch(ShowOrHideCoursePagePanel.create({ status: false }));
  }

  public render(): JSX.Element {
    const { PrivacyLink } = AppConfig;
    const { isNormalMobileView } = this.state;
    const { learningPathCoursesRequest, learningPathCoursesCacheRequest } =
      this.props.learningPath;
    const { learningPath, showStaleDataError } = this.state;
    const { loading: cacheLoading } = learningPathCoursesCacheRequest;
    const { loading, error } = learningPathCoursesRequest;
    const isCoursesPresent = !!(
      learningPath.courses && learningPath.courses.length > 0
    );
    const { showOffline, showServerError, showStaleError } =
      getErrorDisplayFlags(error, showStaleDataError);
    const isDataLoaded = !loading || !cacheLoading;
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <React.Fragment>
            <LearningPathPageContentDiv>
              <BackLinkContainer
                topPosition={
                  AppConfig.hideTopNavBar && !GetUserInfo().isAdmin ? 0 : 56
                }
              >
                <NavLink
                  to={"/"}
                  style={{
                    color: "#000000",
                    lineHeight: "48px",
                    fontSize: "16px",
                    textDecoration: "none",
                  }}
                  data-automation-id = "lp-back-btn"
                >
                  <IconButton
                    styles={{
                      root: { margin: "8px 16px 8px 8%", fontSize: 20 },
                    }}
                    iconProps={{ iconName: getRTL() ? "Forward" : "Back" }}
                    ariaLabel={translate("BackCourse", engTranslateOption)}
                    tabIndex={-1}
                  />
                  {translate("BackCourse")}
                </NavLink>
              </BackLinkContainer>
              {isNormalMobileView &&
                isDataLoaded &&
                !showServerError &&
                this._renderLearingPathInfo()}
              {isDataLoaded && (
                <React.Fragment>
                  {!isCoursesPresent && showOffline && (
                    <OfflineStateNotification />
                  )}
                  {!isCoursesPresent && showServerError && (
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
                  {isCoursesPresent &&
                    showStaleError &&
                    this._ShowStaleDataError()}
                </React.Fragment>
              )}
              <PageContentDiv scroll={isNormalMobileView ? false : true}>
                <ContentWrapperDiv>
                  {this._RenderContent(!!isDataLoaded)}
                </ContentWrapperDiv>
                <ContentFooter
                  organisation={translate("Copyright_Message") as string}
                  privacyLink={PrivacyLink}
                  privacy={translate("Privacy") as string}
                  hideAll={AppConfig.hideDefaultFooterInLearner}
                  hideBranding={AppConfig.hideBrandingInLearner}
                />
              </PageContentDiv>
            </LearningPathPageContentDiv>
          </React.Fragment>
        )}
      </Translation>
    );
  }

  /**
   * Course Card click handler
   *
   * @private
   * @memberof LearningPathPage
   */
  private _OnClickCard = (item: ICourse) => {
    if (item.Locked !== true) {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
      setCourseContentReload(this.props.dispatch, true);
      this.props.dispatch(
        SetLearningPathLocation.create({
          learningPathLocation: this.props.location.pathname,
        })
      );
      if (item.ImportContentType === 1) {
        this.props.dispatch(
          CourseCompletionsStatusRequest.create({ courseId: item.ProductId })
        );
        window.open(item.ImportContentURL, "_blank");
      } else {
        window.location.assign(
          `#/course/${item.ProductId}/item/${item.LastLessonID}`
        );
      }
    }
  };

  /**
   * Category section Toggle handler
   *
   * @private
   * @memberof LearningPathPage
   */
  private _toggleCategoryCollapse = (item: ILearningPathCategory) => {
    let { categories } = this.state;
    categories.forEach((category: ILearningPathCategory) => {
      if (category.categoryId === item.categoryId) {
        category.expanded = !category.expanded;
      }
    });
    this.setState({
      categories,
    });
  };

  /**
   * Shimmer Layout for Card List
   *
   * @private
   * @returns {JSX.Element}
   * @memberof LearningPathPage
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
          shimmerElements={[{ type: ElemType.line, height: 100, width: "40%" }]}
        />
        <ShimmerWhite _height={36} />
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
   * Dispatches Action to Get the learning path's Course for User
   *
   * @private
   * @memberof LearningPathPage
   */
  private _GetLearningPathCourses(): void {
    const { learningPathId } = this.props.match.params;
    this.props.dispatch(
      GetLearningPathCoursesRequest.create({
        learningPathId: parseInt(learningPathId, 10),
      })
    );
  }

  /**
   * Media query change listener
   *
   * @private
   * @memberof QuizPage
   */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches,
      isSmallMobile: this._mqSmallMobile.matches,
      isNormalMobileView: this._mqMobileNormalView.matches,
    });
  }

  /**
   *
   *
   * @private
   * @param {string} tab
   * @returns {(JSX.Element | undefined)}
   * @memberof LearningPathPage
   */
  private _renderLearingPathInfo = () => {
    const { learningPath, courseCount, lessonCount, isNormalMobileView } =
      this.state;
    return (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <LearningPathInfoContainer data-automation-id="learningpath-info">
            <LearningPathSectionTitle>
              {learningPath.name}
            </LearningPathSectionTitle>
            <LearningPathDescriptionDiv>
              <LearningPathDescription>
                {learningPath.description
                  }
              </LearningPathDescription>
            </LearningPathDescriptionDiv>
            <LearningPathProgressWrapper>
              <ProgressIndicator
                styles={ProgressStyle}
                percentComplete={learningPath.completionPercentage / 100}
                ariaValueText={Math.round(
                  learningPath.completionPercentage
                ).toString()}
                label={
                  <ProgressBarLabel>
                    <LearingPathStatsWrapper>
                      {courseCount > 0 && (
                        <React.Fragment>
                          <LearningPathStats>
                            {courseCount} {translate("Courses")}{" "}
                          </LearningPathStats>
                          {lessonCount > 0 && (
                            <LearningPathStats>
                              {" "}
                              {!isNormalMobileView && "|"} {lessonCount}{" "}
                              {translate("Lessons")}{" "}
                            </LearningPathStats>
                          )}
                        </React.Fragment>
                      )}
                    </LearingPathStatsWrapper>
                    <LearingPathProgressTextWrapper>
                      {Math.round(learningPath.completionPercentage)}%{" "}
                      {!isNormalMobileView
                        ? translate("ModuleComplete")
                        : translate("completed")}
                    </LearingPathProgressTextWrapper>
                  </ProgressBarLabel>
                }
              />
            </LearningPathProgressWrapper>
          </LearningPathInfoContainer>
        )}
      </Translation>
    );
  };

  private _GetCategoryFilters(translate: TFunction): JSX.Element {
    const { categories, filterId } = this.state;
    return (
      <React.Fragment>
        <CategoryLiHeading
          role="button"
          aria-pressed={filterId === 0 ? true : false}
          tabIndex={0}
          active={filterId === 0}
          onClick={this.categoryclick.bind(this, 0)}
          onKeyPress={this.categoryclick.bind(this, 0)}
          data-automation-id="all-courses-btn"
        >
          {translate("AllCourses")}
        </CategoryLiHeading>
        {GetAllSortedLearningPathCategories(categories).map(
          (category: ILearningPathCategory, index: number) => {
            return (
              <TooltipHost
                key={index}
                content={category.categoryName}
                directionalHint={DirectionalHint.bottomLeftEdge}
                calloutProps={{ gapSpace: 0 }}
              >
                <CategoryLi
                  role="button"
                  tabIndex={0}
                  active={filterId === category.categoryId}
                  aria-pressed={filterId === category.categoryId}
                  key={index}
                  onClick={this.categoryclick.bind(this, category.categoryId)}
                  onKeyPress={this.categoryclick.bind(
                    this,
                    category.categoryId
                  )}
                  data-automation-id={`${category.categoryName}-btn`}
                >
                  {category.categoryName}
                </CategoryLi>
              </TooltipHost>
            );
          }
        )}
      </React.Fragment>
    );
  }

  private _RenderListCourses = (isDataLoaded: boolean) => {
    const { categories, filterId } = this.state;
    let currentCourse: ICourse[] = [];
    if (filterId === 0) {
      categories?.map((category: ILearningPathCategory) =>
        currentCourse.push(...category.courses)
      );
    } else {
      const findIndex = categories?.findIndex(
        (category: ILearningPathCategory) => category.categoryId === filterId
      );
      if (findIndex > -1) {
        currentCourse = categories[findIndex].courses;
      }
    }

    return (
      <Shimmer
        styles={CourseShimmerStyles}
        customElementsGroup={this._GetShimmerLayout()}
        width={"100%"}
        isDataLoaded={isDataLoaded}
      >
        {currentCourse.length > 0 &&
          currentCourse.map((course: ICourse) => (
            <CourseCardsShimmerWrapper key={course.ProductId}>
              <CourseCard
                key={course.ProductId}
                showProgress={true}
                course={course}
                onClick={this._OnClickCard}
                completed={course.CompletionPercentage === 100}
              />
            </CourseCardsShimmerWrapper>
          ))}
      </Shimmer>
    );
  };

  private _RenderContent(isDataLoaded: boolean): JSX.Element | undefined {
    const { categories, learningPath, isNormalMobileView } = this.state;
    const disableLearningPathCertificate =
      learningPath &&
      (!learningPath.certificateUrl ||
        learningPath.completionPercentage != 100);
    return (
      <React.Fragment>
        <Shimmer
          role="main"
          className="margin-bottom-mid"
          customElementsGroup={this._GetShimmerLayout()}
          width={"100%"}
          isDataLoaded={isDataLoaded}
        >
          {learningPath && learningPath.id != -1 && (
            <Translation ns={translateNameSpaces}>
              {(translate) => (
                <React.Fragment>
                  <LearningPathContainer>
                    {!isNormalMobileView && this._renderLearingPathInfo()}
                    {!!learningPath.certificateStatus && (
                      <LearningPathPageCertificateDiv>
                        <ImageDiv>
                          <DocumentDiv
                            completionPercentage={
                              learningPath.completionPercentage
                            }
                            certificateUrl={learningPath.certificateUrl}
                            src={AppConfig.CerificateIcon}
                            alt={translate("LearningPathCertificate")}
                          />
                          {disableLearningPathCertificate && (
                            <IconButton
                              iconProps={{ iconName: "LockSolid" }}
                              className="learning-path-mobile-lock"
                              styles={LockIconStyles}
                              ariaLabel={translate("Lock", engTranslateOption)}
                              tabIndex={-1}
                            />
                          )}
                        </ImageDiv>
                        <LearningPathCertificateInfo>
                          <LearningPathCertificateTitle>
                            {translate("LearningPathCertificate")}
                          </LearningPathCertificateTitle>
                          <TooltipHost
                            className="certificate-tooltip-lp"
                            content={
                              learningPath.certificateUrl &&
                              learningPath.completionPercentage === 100
                                ? ""
                                : (translate(
                                    "LearningPathCertificateTooltip"
                                  ) as string)
                            }
                            calloutProps={{ gapSpace: 0, calloutMaxWidth: 220 }}
                            styles={{
                              root: {
                                marginRight: 10,
                                selectors: {
                                  "@media screen and (max-width: 480px)": {
                                    width: "100%",
                                    display: "flex",
                                    marginRight: 0,
                                  },
                                },
                              },
                            }}
                          >
                            <ActionButton
                              iconProps={{ iconName: "RedEye" }}
                              disabled={disableLearningPathCertificate}
                              onClick={this.viewLearningPathCertificate}
                              className="learning-path-certificate-button"
                              ariaLabel={translate(
                                "ViewCertificate",
                                engTranslateOption
                              )}
                            >
                              {translate("ViewCertificate")}
                            </ActionButton>
                            <ActionButton
                              iconProps={{ iconName: "Download" }}
                              disabled={disableLearningPathCertificate}
                              className="learning-path-certificate-button"
                              onClick={this.downloadCertificate}
                              ariaLabel={translate(
                                "DownloadCert",
                                engTranslateOption
                              )}
                            >
                              {translate("Download")}
                            </ActionButton>
                          </TooltipHost>
                        </LearningPathCertificateInfo>
                      </LearningPathPageCertificateDiv>
                    )}
                  </LearningPathContainer>
                  {isNormalMobileView && (
                    <>
                      {" "}
                      <CategoryList data-automation-id="learining-path-nav">
                        {this._GetCategoryFilters(translate)}
                      </CategoryList>
                      {this._RenderListCourses(isDataLoaded)}
                    </>
                  )}
                  {categories.length > 0 &&
                    !isNormalMobileView &&
                    categories.map((category: ILearningPathCategory) => (
                      <CategoryContainer
                        key={"learningpath-category-" + category.categoryId}
                      >
                        <LearningPathCategorySectionTitle>
                          <Icon
                            ariaLabel={
                              category.expanded
                                ? translate("Collapsed", engTranslateOption)
                                : translate("Expanded", engTranslateOption)
                            }
                            iconName={
                              category.expanded ? "ChevronDown" : "ChevronUp"
                            }
                            className="ms-IconExample ms-fontSize-m collapse-icon"
                            onClick={() =>
                              this._toggleCategoryCollapse(category)
                            }
                          />
                          {category.categoryName}
                        </LearningPathCategorySectionTitle>
                        <Shimmer
                          styles={CourseShimmerStyles}
                          customElementsGroup={this._GetShimmerLayout()}
                          width={"100%"}
                          isDataLoaded={isDataLoaded}
                        >
                          {category.expanded &&
                            category.courses.length > 0 &&
                            category.courses.map((course: ICourse) => (
                              <CourseCardsShimmerWrapper key={course.ProductId}>
                                <CourseCard
                                  key={course.ProductId}
                                  showProgress={true}
                                  course={course}
                                  onClick={this._OnClickCard}
                                  completed={
                                    course.CompletionPercentage === 100
                                  }
                                />
                              </CourseCardsShimmerWrapper>
                            ))}
                        </Shimmer>
                      </CategoryContainer>
                    ))}
                  {this.state.showCertificate &&
                    learningPath.certificateUrl && (
                      <ViewCertificateModal
                        status={0} //Todo: Fetch the learner certificate status from backend.
                        isOpen={this.state.showCertificate}
                        closeModal={() =>
                          this.setState({ showCertificate: false })
                        }
                        certificateUrl={learningPath.certificateUrl}
                        title={translate("LearningPathCertificate") as string}
                      />
                    )}
                </React.Fragment>
              )}
            </Translation>
          )}
        </Shimmer>
      </React.Fragment>
    );
  }

  /**
   * Helper to determine Item count for List repeater
   *
   * @private
   * @memberof LearningPathPage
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
   * @memberof LearningPathPage
   */
  // @ts-ignore
  private _getPageHeight = () => {
    return this._rowHeight * ROWS_PER_PAGE;
  };

  /**
   *
   *
   * @private
   * @memberof LearningPathPage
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
  }
}

const mapStateToProps = (state: IAppState) => ({
  learningPath: state.learningPath,
  currentLanguage: state.user.currentLanguage,
  currentCourseId: state.lessons.currentCourseId,
});

export default withRouter(connect(mapStateToProps)(LearningPathPage));
