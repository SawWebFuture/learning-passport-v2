import * as React from 'react';
import moment from 'moment';
import { Dispatch } from 'redux';
import { Shimmer, ShimmerElementType as ElemType } from 'office-ui-fabric-react/lib/Shimmer';
import { TFunction, WithTranslation } from 'react-i18next';
import { CourseShimmerStyles, CourseCardsShimmerWrapper, LearningPathCardsShimmerWrapper, LearnerDashboardMetrics, ProgressContent, LearnerData, MyProgressText, UserMetricTitle, UserMetricValue2, MobileProgressText, LearningPathCardsWrapper, LearningPathShimmerStyles, UserMetric1, UserMetric2, UserMetricValue1, CoursesCompletedValue, CoursesEnrolledValue, CategoryList, CategoryLi, CategoryLiHeading, FlexContainer } from './styles';
import { AjaxError } from 'rxjs/ajax';
import { ICourse } from '../../redux/course/models';
import { ContentHeaderDiv, ContentHeading, ContentHeader, CompleteCourseContentHeading, EmptyStateWrapper, ShimmerWrapper, DocumentDiv } from '../../styles';
import EmptyStateNotification from '../EmptyStateNotification';
import CourseCard from '../CourseCard';
import LearningPathCard from '../LearningPathCard';
import { ICategoryMap } from '../../redux/categories/models';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { GetAllSortedCategories } from '../../utils/SortAllCoursesandCategories';
import { AppConfig } from '../../config/appConfig';
import { ILearningPath } from '../../redux/learningpath/models';
import { ResetActiveCourse } from '../../redux/lesson/actions';
import { ShimmerElementsGroup, ActionButton } from '@fluentui/react';
import { toastHelper } from '../../utils/toastHelper';
import { INotificationType } from '../AppNotification/AppNotification';
import OfflineStateNotification from '../OfflineStateNotification';
import { getErrorDisplayFlags } from '../../utils/OfflineErrorHelper';
import { LearningPathPageCertificateDiv, ImageDiv, LearningPathCertificateInfo, LearningPathCertificateTitle } from '../../pages/LearningPathPage/styles';
import { engTranslateOption } from '../../utils/TranslationsHelper';

interface IProps {
  getMyCourses: () => void;
  OnClickCard: (item: ICourse) => void;
  shimmerLayout: JSX.Element;
  loading: boolean;
  cacheLoading: boolean;
  error?: AjaxError;
  requestCompleted: boolean;
  categoryMap: {
    [key: string]: ICategoryMap;
  };
  getAllCourse: () => void;
  allCourses: {
    [key: string]: ICourse;
  };
  learningPathFilterCourseIds: Set<number>;
  learningPaths: ILearningPath[];
  currentLanguage: string | undefined;
  translate: WithTranslation["t"];
  currentCourseId: number;
  certificatesCount: number;
  dispatch: Dispatch;
  showLearningPath: boolean;
  tab: string;
}

interface IState {
  filterId: Number;
  isMobile: boolean;
  isTab: boolean;
  categoryLabels: ICategoryMap[];
  listCourses: ICategoryMap[];
  completedContents: ICourse[];
  incompleteCourses: ICourse[];
  coursesCompletedToday: number;
  coursesCompleted: number;
  coursesEnrolled: number;
  learningPathCoursesEnrolled: number;
  incompleteLearningPaths: ILearningPath[];
  showStaleDataError: boolean;
}

const NoCoursesImage = require('../../assets/no_courses.svg');

class MyCoursesTab extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia('screen and (max-width: 767px)');
  private _mqTab = window.matchMedia('screen and (max-width: 800px) and (min-width: 480px)');
  public static getDerivedStateFromProps(props: IProps, state: IState): IState {
    let coursesCompletedToday = 0;
    let coursesCompleted = 0;
    let coursesEnrolled = 0;
    let learningPathCoursesEnrolled = 0;
    const learningPathFilterCourseIds = props.learningPathFilterCourseIds;
    const allLearningPaths = props.learningPaths;
    let incompleteLearningPaths: ILearningPath[] = [];
    const currentDate = moment().utc().local().format("DD/MM/YYYY");
    let categoryLabels = [];
    let listCourses = GetAllSortedCategories(
      Object.keys(props.categoryMap).map(
        (key: string) => props.categoryMap[key]
      )
      );

    listCourses.forEach((category: ICategoryMap) => {
      category.Courses
        .forEach((courseId: number) => {
          coursesEnrolled++;
          if (learningPathFilterCourseIds.has(courseId)) {
            learningPathCoursesEnrolled++;
          }
          if (props.allCourses[courseId].CompletionPercentage == 100) {
            let courseCompletionDate = moment.utc(props.allCourses[courseId].CourseCompletionDate).local().format('DD/MM/YYYY');
            if (currentDate === courseCompletionDate) {
              coursesCompletedToday++;
            }
            coursesCompleted++;
          }
        });
    });

    const { incompleteCourses, completedContents } = state;
    incompleteCourses.length = 0;
    completedContents.length = 0;
    categoryLabels = listCourses;
    if (state.filterId) {
      listCourses = listCourses.filter(
        (category: ICategoryMap) => category.CategoryId === state.filterId
      );
    }

    allLearningPaths.forEach((learningPath: ILearningPath) => {
      if (learningPath.completionPercentage === 100) {
        completedContents.push({
          CompletionPercentage: learningPath.completionPercentage,
          CourseDescription: learningPath.description,
          CourseImage: learningPath.logo,
          CourseItemCount: -1,
          CourseName: learningPath.name,
          IsRegistered: true,
          LastLessonID: -1,
          LastLessonUrl: '',
          ProductId: learningPath.id,
          IsCertificateEnabled: false,
          CourseCompletionDate: '',
          Priority: learningPath.priority,
          EntityType: "Learning path",
          ImportContentType: learningPath.ImportContentType,
          ImportContentURL: learningPath.ImportContentURL,
        });
      }
      else {
        incompleteLearningPaths.push(learningPath);
      }
    });

    listCourses.forEach((category: ICategoryMap) => {
      category.Courses
        .filter((courseId: number) => !learningPathFilterCourseIds.has(courseId))
        .forEach((courseId: number) => {
          if (props.allCourses[courseId].CompletionPercentage == 100) {
            let contentEntity = props.allCourses[courseId];
            contentEntity.EntityType = "Course";
            completedContents.push(contentEntity);
          } else {
            incompleteCourses.push(props.allCourses[courseId]);
          }
        });
    });
    return {
      ...state,
      listCourses,
      categoryLabels,
      completedContents,
      incompleteCourses,
      coursesCompleted,
      coursesCompletedToday,
      coursesEnrolled,
      learningPathCoursesEnrolled,
      incompleteLearningPaths,
    };
  }

  public constructor(props: IProps) {
    super(props);
    this.state = {
      filterId: 0,
      listCourses: Object.keys(props.categoryMap).map(
        (key: string) => props.categoryMap[key]
      ),
      categoryLabels: [],
      completedContents: [],
      incompleteCourses: [],
      isMobile: this._mqMobile.matches,
      isTab: this._mqTab.matches,
      coursesCompletedToday: 0,
      coursesCompleted: 0,
      coursesEnrolled: 0,
      learningPathCoursesEnrolled: 0,
      incompleteLearningPaths: [],
      showStaleDataError: true
    };

    this._ShowCoursesCompletedToday = this._ShowCoursesCompletedToday.bind(this);
    this._OnRenderCell = this._OnRenderCell.bind(this);
    this.categoryclick = this.categoryclick.bind(this);
    this._GetCategoryFilters = this._GetCategoryFilters.bind(this);
    this.OnClickLearningPathCard = this.OnClickLearningPathCard.bind(this);
    this._GetLearningPathShimmerLayout = this._GetLearningPathShimmerLayout.bind(this);
    window.addEventListener("resize", this._HandleMediaQuery.bind(this));
  }

  public componentDidMount(): void {
    document.title = this.props.translate("MyCourses") as string;
    this.props.getMyCourses();
  }

  public componentDidUpdate(prevProps: IProps): void {
    if (prevProps.currentLanguage !== this.props.currentLanguage) {
      document.title = this.props.translate("MyCourses") as string;
      this.props.getMyCourses();
    }

    if (!!this.props.currentCourseId && (this.state.completedContents.length || this.state.incompleteCourses.length)) {
      const courseLink = document?.getElementById(`course-${this.props.currentCourseId}`);
      courseLink?.focus();
      this.props.dispatch(
        ResetActiveCourse.create({})
      );
    }
  }

  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleMediaQuery, false);
  }

  /**
   * Learning Path Card click handler
   *
   * @private
   * @memberof MyCoursesTab
   */
  private OnClickLearningPathCard = (item: ILearningPath) => {
    window.location.assign(`#/learningpath/${item.id}`);
  }


  /**
   * Shimmer Layout for Learning path Card List
   *
   * @private
   * @returns {JSX.Element}
   * @memberof MyCoursesTab
   */
  private _GetLearningPathShimmerLayout(): JSX.Element {
    const _columnCount = Math.round((window.innerWidth * 0.86) / 250);
    const width = 100 / _columnCount;
    const cardHeight = window.matchMedia('screen and (max-width: 479px)').matches ? AppConfig.shimmerMobileCardHeight : AppConfig.shimmerDesktopCardHeight;
    const ShimmerElements = [];
    for (let i = 0; i < _columnCount; i++) {
      ShimmerElements.push(
        { type: ElemType.line, width: `${width}%`, height: cardHeight },
        { type: ElemType.gap, width: '1%', height: cardHeight },
      );
    }
    return (
      <ShimmerWrapper>
        <ShimmerElementsGroup
          shimmerElements={ShimmerElements}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ElemType.gap, width: '100%', height: 16 },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={ShimmerElements}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ElemType.gap, width: '100%', height: 16 },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={ShimmerElements}
        />
        <ShimmerElementsGroup
          shimmerElements={[
            { type: ElemType.gap, width: '100%', height: 16 },
          ]}
        />
        <ShimmerElementsGroup
          shimmerElements={ShimmerElements}
        />
      </ShimmerWrapper>
    );
  }

  private _GetCategoryFilters(): JSX.Element {
    const { filterId, categoryLabels } = this.state;
    const { translate } = this.props;
    return (
      <React.Fragment>
        <CategoryLiHeading
          role="tab"
          tabIndex={0}
          active={filterId === 0}
          onClick={this.categoryclick.bind(this, 0)}
          onKeyPress={this.categoryclick.bind(this, 0)}
          data-automation-id="all-courses-btn"
        >
          {translate("AllCourses")}
        </CategoryLiHeading>
        {categoryLabels.map(
          (category: ICategoryMap, index: number) => {
            return (
              <TooltipHost
                key={index}
                content={category.CategoryName}
                directionalHint={DirectionalHint.bottomLeftEdge}
                calloutProps={{ gapSpace: 0 }}
              >
                <CategoryLi
                  role="tab"
                  tabIndex={0}
                  active={filterId === category.CategoryId}
                  key={index}
                  onClick={this.categoryclick.bind(
                    this,
                    category.CategoryId
                  )}
                  onKeyPress={this.categoryclick.bind(
                    this,
                    category.CategoryId
                  )}
                  data-automation-id={`${category.CategoryName}-btn`}
                >
                  {category.CategoryName}
                </CategoryLi>
              </TooltipHost>
            );
          }
        )}
      </React.Fragment>
    )
  }

  private _ShowStaleDataError = () => {
    toastHelper(
      'RefreshPageAfterSometime',
      'PageRefreshFailed',
      INotificationType.error,
      '',
      '',
      '',
      {autoClose: false}
    );
    this.setState({ showStaleDataError: false });
  }

  private handleMyCertificates = (isCertificateEnabled: boolean) => {
    isCertificateEnabled && window.location.assign(`#/mycertificates`);
  }

  getCompletedCoursesOrLearningPaths = (completedContents: ICourse[], translate: TFunction<"translation", undefined>) => {
    const filteredElements = this.state.isMobile ? completedContents.filter(course => this.props.showLearningPath ? course.EntityType === "Learning path" : course.EntityType != "Learning path") : [...completedContents];
    return filteredElements.length > 0 && (
      <React.Fragment>
        <ContentHeaderDiv>
          <CompleteCourseContentHeading>
            <ContentHeader isCourseTab= {this.props.tab === 'my-courses'} tabIndex={0}>
              {`${this.props.showLearningPath ? translate("CompletedLearningPaths") : translate("CompletedCourses")}`} {`(${filteredElements.length})`}
            </ContentHeader>
          </CompleteCourseContentHeading>
        </ContentHeaderDiv>
        {filteredElements.map(this._OnRenderCompletedCell)}
      </React.Fragment>
    )
  }

  public render(): JSX.Element {
    let { IsCertificatesEarnedMetricsEnabled, IsCourseCompletionsTodayMetricsEnabled } = AppConfig;
    const { loading, error, shimmerLayout, cacheLoading, translate, tab } = this.props;
    const { isMobile, isTab, listCourses, incompleteLearningPaths, completedContents, incompleteCourses, coursesCompleted, coursesEnrolled, learningPathCoursesEnrolled, coursesCompletedToday, showStaleDataError } = this.state;
    const { showOffline, showServerError, showStaleError } = getErrorDisplayFlags(error, showStaleDataError);
    const isDataLoaded = !loading || !cacheLoading;
    const displayCertificates = !!this.props.certificatesCount;
    return (
      <React.Fragment>
        <Shimmer
          className="margin-bottom-mid"
          customElementsGroup={shimmerLayout}
          width={'100%'}
          isDataLoaded={isDataLoaded}
        >
          {listCourses.length ? (
            <React.Fragment>
              {showStaleError && this._ShowStaleDataError()}
              {tab != "learning-paths" && <>
              {isTab &&
                <MobileProgressText data-automation-id="my-progress-mobile-blk">
                  {translate("MyProgress")}
                </MobileProgressText>
              }
              <LearnerDashboardMetrics>
                <ProgressContent data-automation-id="my-progress-block">
                  <MyProgressText role="presentation">{translate("MyProgress")}</MyProgressText>
                </ProgressContent>
                <LearnerData>
                  <UserMetric1 role="status" aria-label={translate('CourseCompleteStatus', { 0: coursesCompleted, 1: coursesEnrolled, ...engTranslateOption })}>
                    <UserMetricValue1>
                      <CoursesCompletedValue aria-hidden={true}>{coursesCompleted}</CoursesCompletedValue>
                      <CoursesEnrolledValue aria-hidden={true}>{coursesEnrolled}</CoursesEnrolledValue>
                    </UserMetricValue1>
                    <UserMetricTitle aria-hidden={true}> {translate("CoursesCompleted")} </UserMetricTitle>
                  </UserMetric1>
                  {IsCertificatesEarnedMetricsEnabled &&
                    <UserMetric2>
                      <UserMetricValue2>{this.props.certificatesCount}</UserMetricValue2>
                      <UserMetricTitle> {translate("CertificatesReceived")} </UserMetricTitle>
                    </UserMetric2>
                  }
                  {this._ShowCoursesCompletedToday(IsCourseCompletionsTodayMetricsEnabled, IsCertificatesEarnedMetricsEnabled) &&
                    <UserMetric2>
                      <UserMetricValue2>{coursesCompletedToday}</UserMetricValue2>
                      <TooltipHost
                        content={translate("CoursesCompletedToday") as string}
                        directionalHint={DirectionalHint.bottomCenter}
                        calloutProps={{ gapSpace: 0 }}
                        styles={FlexContainer}
                      >
                        <UserMetricTitle className="course-completed">{translate("CoursesCompletedToday")}</UserMetricTitle>
                      </TooltipHost>
                    </UserMetric2>
                  }
                </LearnerData>
              </LearnerDashboardMetrics>
              <TooltipHost
                content={`${displayCertificates ? '' : translate("NoCertificatesText")}`}
                calloutProps={{ gapSpace: 0, calloutMaxWidth: 220 }}
              >
                <LearningPathPageCertificateDiv className={`my-courses-tab-certificate ${displayCertificates ? '' : 'is-disabled'}`} onClick={() => this.handleMyCertificates(displayCertificates)}>
                  <ImageDiv>
                    <DocumentDiv alt={translate("CertificateLogo")} src={AppConfig.CerificateIcon} />
                  </ImageDiv>
                  <LearningPathCertificateInfo data-automation-id="my-certificate-block">
                    <LearningPathCertificateTitle>
                      {translate("MyCertificates")}
                    </LearningPathCertificateTitle>
                    <TooltipHost
                      className="certificate-tooltip-lp"
                      content={`${displayCertificates ? translate("ViewCertificates") : translate("NoCertificatesText")}`}
                      calloutProps={{ gapSpace: 0, calloutMaxWidth: 220 }}
                      styles={{
                        root: {
                          marginRight: 10,
                          selectors: {
                            '@media screen and (max-width: 480px)': {
                              width: '100%',
                              display: 'flex',
                              marginRight: 0,
                            }
                          }
                        }
                      }}
                    >
                      <ActionButton
                        iconProps={{ iconName: 'RedEye' }}
                        className={`learning-path-certificate-button ${displayCertificates ? '' : 'is-disabled'}`}
                      >
                        {translate("ViewCertificates")}
                      </ActionButton>
                    </TooltipHost>
                  </LearningPathCertificateInfo>
                </LearningPathPageCertificateDiv>
              </TooltipHost>
              </>}
              {(tab === "learning-paths" || !isMobile || isTab) && incompleteLearningPaths.length > 0 &&
                <React.Fragment>
                  <ContentHeaderDiv>
                    <ContentHeading>
                      <ContentHeader role="status" id="learning-paths-count">
                        {translate("LearningPaths")} {`(${incompleteLearningPaths.length})`}
                      </ContentHeader>
                    </ContentHeading>
                  </ContentHeaderDiv>
                  <LearningPathCardsWrapper aria-controls="learning-paths-count">
                    <Shimmer
                      styles={LearningPathShimmerStyles}
                      customElementsGroup={this._GetLearningPathShimmerLayout}
                      width={'100%'}
                      isDataLoaded={isDataLoaded}
                    >
                      {incompleteLearningPaths.map((learningPath: ILearningPath) =>
                        <LearningPathCardsShimmerWrapper key={'learningpath-card' + learningPath.id} id={'learningpath-card-tile ' + learningPath.id}>
                          <LearningPathCard key={learningPath.id} showProgress={true} learningPath={learningPath} onClick={this.OnClickLearningPathCard} completed={false} />
                        </LearningPathCardsShimmerWrapper>
                      )}
                    </Shimmer>
                  </LearningPathCardsWrapper>
                </React.Fragment>
              }
              {(coursesEnrolled - learningPathCoursesEnrolled) > 0 && tab != "learning-paths" &&
                <CategoryList data-automation-id="my-course-lib-nav" role='tablist'>
                  {this._GetCategoryFilters()}
                </CategoryList>
              }
            </React.Fragment>
          ) : (
            <React.Fragment>
              {isDataLoaded && (
                <React.Fragment>
                  {showOffline && <OfflineStateNotification />}
                  {showServerError && (
                    <EmptyStateWrapper position={'relative'}>
                      <EmptyStateNotification
                        image={NoCoursesImage}
                        headerId="NoCoursesHeader"
                        subHeaderId="LibrarySubHeader"
                        name={translate('LibrarySubHeader') as string}
                      />
                    </EmptyStateWrapper>
                  )}
                  {!showOffline && !showServerError && (
                    <EmptyStateWrapper position={'relative'}>
                      <EmptyStateNotification
                        image={NoCoursesImage}
                        headerId="NoCoursesText"
                        subHeaderId="NoCoursesSubText"
                        link={<span><a href="/#/course/course-library">{translate("Library")}</a></span>}
                        name="No courses available"
                      />
                    </EmptyStateWrapper>
                    )
                  }
                </React.Fragment>
              )}
            </React.Fragment>
          )}
        </Shimmer>
        <Shimmer
          styles={CourseShimmerStyles}
          customElementsGroup={shimmerLayout}
          width={'100%'}
          isDataLoaded={isDataLoaded}
          className="courses-shimmer"
        >
          <React.Fragment>
            {tab != "learning-paths" && incompleteCourses.map(this._OnRenderCell)}
            {this.getCompletedCoursesOrLearningPaths(completedContents, translate)}
          </React.Fragment>
        </Shimmer>
      </React.Fragment>
    );
  }

  /**
   * Method to be called when you click a category
   *
   * @param {number} categoryId
   * @memberof MyCoursesTab
   */
  public categoryclick(categoryId: number): void {
    this.setState({
      filterId: categoryId
    });
  }

  /**
   * Compute whether to show courses completed today, or not.
   *
   * @private
   * @returns {boolean}
   * @param {boolean} isCourseCompletionsTodayMetricsEnabled
   * @param {boolean} isCertificatesEarnedMetricsEnabled
   * @memberof MyCoursesTab
   */
  private _ShowCoursesCompletedToday(isCourseCompletionsTodayMetricsEnabled: boolean, isCertificatesEarnedMetricsEnabled: boolean): boolean {
    return (isCourseCompletionsTodayMetricsEnabled && !(this.state.isMobile && isCertificatesEarnedMetricsEnabled));
  }

  /**
   * Media query change listner
   *
   * @private
   * @memberof QuizPage
   */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches,
      isTab: this._mqTab.matches
    });
  }

  /**
   * Render Course Item in list
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _OnRenderCell = (item: ICourse): JSX.Element =>
    <CourseCardsShimmerWrapper key={item.ProductId} data-automation-id={'course-card-tile ' + item.ProductId}>
      <CourseCard key={item.ProductId} showProgress={true} course={item} onClick={this.props.OnClickCard} completed={false} />
    </CourseCardsShimmerWrapper>

  /**
   * Render Course Item in list
   *
   * @private
   * @memberof MyCoursesPage
   */
  private _OnRenderCompletedCell = (item: ICourse): JSX.Element =>
    <CourseCardsShimmerWrapper key={(item.EntityType ? item.EntityType : 'course') + '-' + item.ProductId} data-automation-id={"completed-course-title-"+item.ProductId}>
      <CourseCard key={(item.EntityType ? item.EntityType : 'course') + '-' + item.ProductId} showProgress={true} course={item} onClick={this.props.OnClickCard} completed={true} />
    </CourseCardsShimmerWrapper>

}

export default MyCoursesTab;