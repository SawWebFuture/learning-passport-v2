import * as React from 'react';
import DOMPurify from 'dompurify';
import { Dispatch } from 'redux';
import { WithTranslation } from 'react-i18next';
import { ICourse } from '../../redux/course/models';
import {
  CategoryList,
  CategoryLi,
  FlexColumn,
  CategoryLiHeading
} from './styles';
import { EmptyStateWrapper, CategoryTitle, CourseGrid, CardsShimmerWrapper } from '../../styles';
import CourseCard from '../CourseCard';
import { ICategoryMap } from '../../redux/categories/models';
import EmptyStateNotification from '../EmptyStateNotification';
import {
  GetAllSortedCategories,
  GetAllSortedCourses
} from '../../utils/SortAllCoursesandCategories';
import { TooltipHost, DirectionalHint } from 'office-ui-fabric-react/lib/Tooltip';
import { Shimmer } from 'office-ui-fabric-react/lib/Shimmer';
import { CourseCompletionsStatusRequest } from '../../redux/course/actions';
import { ResetActiveCourse } from '../../redux/lesson/actions';
import { ShowOrHideCommandBar } from '../../redux/ui/actions';
interface IProps {
  getAllCourse: () => void;
  registerCourse: (courseId: number,courseItemId: number) => void;
  allCourses: {
    [key: string]: ICourse;
  };
  categoryMap: {
    [key: string]: ICategoryMap;
  };
  loading: boolean;
  shimmerLayout: JSX.Element;
  learningPathFilterCourseIds: Set<number>;
  currentLanguage: string | undefined;
  dispatch: Dispatch;
  setCourseContentReload: () => void;
  translate: WithTranslation["t"];
  currentCourseId: number;
}

interface IState {
  filterId: number;
  isMobile: boolean;
  showModal: boolean;
  listCourses: ICategoryMap[];
  categoryLabels: ICategoryMap[];
  isUpdating: boolean;
}

const NoCoursesImage = require('../../assets/no_courses.svg');

class CourseLibrary extends React.Component<IProps, IState> {
  private _mqMobile = window.matchMedia('screen and (max-width: 767px)');

  public constructor(props: IProps) {
    super(props);
    this.state = {
      filterId: 0,
      showModal: false,
      listCourses: Object.keys(props.categoryMap).map(
        (key: string) => props.categoryMap[key]
      ),
      categoryLabels: [],
      isMobile: this._mqMobile.matches,
      isUpdating: false
    };

    this._OnRenderCell = this._OnRenderCell.bind(this);
    this.categoryclick = this.categoryclick.bind(this);
    this._GetCategoryFilters = this._GetCategoryFilters.bind(this);
    window.addEventListener('resize', this._HandleMediaQuery.bind(this));
  }

  public componentDidMount(): void {
    document.title = this.props.translate("Library") as string;
    const { allCourses, getAllCourse } = this.props;
    if (!allCourses.length) {
      getAllCourse();
    }
  }

  updateCourseList = (filterId = this.state.filterId) => {
    const learningPathFilterCourseIds = this.props.learningPathFilterCourseIds;
    let categoryLabels: ICategoryMap[] = [];
    let listCourses = GetAllSortedCategories(
      Object.keys(this.props.categoryMap).map(
        (key: string) => this.props.categoryMap[key]
      )
    );
    listCourses.map((category: ICategoryMap, index: number) => {
      category.Courses = category.Courses.filter((courseId: number) => !learningPathFilterCourseIds.has(courseId));
      GetAllSortedCourses(
        Object.keys(category.Courses).map(
          (key: string) => this.props.allCourses[key]
        )
      );
    });
    categoryLabels = [...listCourses];
    if (filterId) {
      listCourses = listCourses.filter(
        (category: ICategoryMap) => category.CategoryId === filterId
      );
    }
    this.setState((prevState) => ({
      ...prevState,
      listCourses,
      categoryLabels,
      isUpdating: false
    }))
  }

  public componentDidUpdate(prevProps: IProps): void {
    if (prevProps.currentLanguage !== this.props.currentLanguage) {
      document.title = this.props.translate("Library") as string;
      this.props.getAllCourse();
    }
    if (prevProps.categoryMap !== this.props.categoryMap) {
      this.setState({
        listCourses: [],
        categoryLabels: [],
        isUpdating: true
      }, () => this.updateCourseList());
    }
    if (!!this.props.currentCourseId && (this.state.listCourses.length)) {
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
  private _GetCategoryFilters(): JSX.Element {
    const { filterId, categoryLabels } = this.state;
    const { translate } = this.props;
    return (
      <React.Fragment>
        <CategoryLiHeading
          tabIndex={0}
          active={filterId === 0}
          onClick={this.categoryclick.bind(this, 0)}
          onKeyPress={this.categoryclick.bind(this, 0)}
          data-automation-id="all-courses-btn"
          role='button'
        >
          {translate("AllCourses")}
        </CategoryLiHeading>
        {
          categoryLabels.map(
            (category: ICategoryMap, index: number) => {
              return (
                <TooltipHost
                  key={index}
                  content={category.CategoryName}
                  directionalHint={DirectionalHint.bottomLeftEdge}
                  calloutProps={{ gapSpace: 0 }}
                >
                  <CategoryLi
                    role="button"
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
          )
        }
      </React.Fragment>
    )
  }
  public categoryclick(categoryId: number): void {
    this.setState({
      filterId: categoryId
    });
    this.updateCourseList(categoryId);
  }

  fetchCategoryCourses = (courses: ICategoryMap[]) => (courses.map((category: ICategoryMap, index: number) => {
    return (
      <CourseGrid key={`course-grid-${category.CategoryId}`} id={`category-tile${category.CategoryId}`}>
        <CategoryTitle key={`category-${category.CategoryName}-${index}`}>
          {DOMPurify.sanitize(category.CategoryName)}
        </CategoryTitle>
        {category.Courses.map(this._OnRenderCell)}
      </CourseGrid>
    );
  }))

  public render(): JSX.Element {
    const { isMobile, listCourses, isUpdating } = this.state;
    const { shimmerLayout, translate } = this.props;
    return (
      <Shimmer
        customElementsGroup={shimmerLayout}
        width={'100%'}
        isDataLoaded={!this.props.loading}
      >
        {(listCourses.length || isUpdating) ? (
          <React.Fragment>
            <CategoryList id="course-lib-nav" >
              {this._GetCategoryFilters()}

            </CategoryList>
            <FlexColumn id="categories-wrapper">
              {this.fetchCategoryCourses(listCourses)}
            </FlexColumn>
          </React.Fragment>
        ) : (
          <EmptyStateWrapper position={'relative'}>
            <EmptyStateNotification
              image={NoCoursesImage}
              headerId="NoCoursesHeader"
              subHeaderId="LibrarySubHeader"
              name={translate('LibrarySubHeader') as string}
            />
          </EmptyStateWrapper>
        )}
      </Shimmer>
    );
  }

  /**
  * Media query change listner
  *
  * @private
  * @memberof QuizPage
  */
  private _HandleMediaQuery(): void {
    this.setState({
      isMobile: this._mqMobile.matches
    });
  }
  private _OnRenderCell = (key?: number): JSX.Element => (
    <CardsShimmerWrapper key={`course-card-tile-${key}`} data-automation-id={`course-card-tile-${key}`}>
      <CourseCard
        key={`course-card-${key}`}
        course={this.props.allCourses[key!]}
        onClick={this._OnClickCard}
        showProgress={false}
        completed={false}
      />
    </CardsShimmerWrapper>
  );
  private _OnClickCard = (item: ICourse) => {
    if (item.IsRegistered) {
      this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
      if (item.ImportContentType === 1) {
        this.props.dispatch(CourseCompletionsStatusRequest.create({ courseId: item.ProductId }));
        window.open(item.ImportContentURL, '_blank');
      } else {
        this.props.setCourseContentReload();
        window.location.assign(
          `#/course/${item.ProductId}/item/${item.LastLessonID}`
        );
      }
    }
    else {
        this.props.registerCourse(item.ProductId,item.LastLessonID);
    }
  };
}

export default CourseLibrary;
