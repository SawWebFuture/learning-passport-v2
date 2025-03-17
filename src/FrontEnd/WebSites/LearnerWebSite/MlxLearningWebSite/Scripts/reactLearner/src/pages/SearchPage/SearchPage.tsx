import * as React from 'react';
import { RouteComponentProps } from 'react-router';
import { connect } from 'react-redux';
import { withTranslation, WithTranslation } from 'react-i18next';
import { IAppState } from '../../redux/models';
import { Dispatch } from 'redux';
import { GetSearchResultsRequest, SetCurrentPage } from '../../redux/search/actions';
import {
  PageContentDiv,
  ContentWrapperDiv,
  ContentHeading,
  ShimmerWrapper,
  ContentSubHeading,
  EmptyStateWrapper
} from '../../styles';
import { Shimmer, ShimmerElementsGroup, ShimmerElementType as ElemType } from 'office-ui-fabric-react/lib/Shimmer';
import { ISearchState } from '../../redux/search/model';
import { ICourse, ILesson, ICKBSearchResult } from '../../redux/course/models';
import { GetCourseModalRequest, CourseCompletionsStatusRequest } from '../../redux/course/actions';
import { SearchItemsWrapper } from './styles';
import ContentFooter from '../../components/ContentFooter';
import CourseCard from '../../components/CourseCard';
import LessonCard from '../../components/LessonCard';
import { AppConfig } from '../../config/appConfig';
import EmptyStateNotification from '../../components/EmptyStateNotification';
import OfflineStateNotification from '../../components/OfflineStateNotification';
import { setCourseContentReload } from '../../utils/CourseHelper';
import { ShowOrHideCommandBar } from '../../redux/ui/actions';

interface IProps extends RouteComponentProps<{ search: string }>, WithTranslation {
  dispatch: Dispatch;
  searchState: ISearchState;
  currentLanguage: string | undefined;
}

interface IState {
  isMobile: boolean;
}

const NoSearchResults = require('../../assets/no_search_results.svg');
const MslearnContentType = 1;

class SearchPage extends React.Component<IProps, IState> {

  public state: IState = {
    isMobile: window.innerWidth <= 480
  };

  constructor(props: IProps) {
    super(props);
    this._OnClickCourse = this._OnClickCourse.bind(this);
    this._OnClickLesson = this._OnClickLesson.bind(this);
    this._GetShimmerLayout = this._GetShimmerLayout.bind(this);
  }

  public componentDidMount(): void {
    const { t: translate } = this.props;
    const { search } = this.props.match.params;
    document.title = translate('SearchResults') as string;
    window.addEventListener("resize", this.handleResize);
    if (search) {
      this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Search' }));
      this.props.dispatch(GetSearchResultsRequest.create({ searchTerm: search }));
    }
  }

  public componentDidUpdate(prevProps: IProps): void {
    const { t: translate } = this.props;
    const newSearch = this.props.match.params.search;
    const oldSearch = prevProps.match.params.search;
    if (newSearch !== oldSearch || prevProps.currentLanguage !== this.props.currentLanguage) {
      document.title = translate('SearchResults') as string;
      this.props.dispatch(GetSearchResultsRequest.create({ searchTerm: newSearch }));
    }
  }

  handleResize = () => {
    this.setState({ isMobile: window.innerWidth <= 480 });
  }

  componentWillUnmount(): void {
    window.removeEventListener("resize", this.handleResize, false);
  }

  public render(): JSX.Element {
    const { courses, lessons, loading, error } = this.props.searchState;
    const { PrivacyLink } = AppConfig;
    const { t: translate } = this.props;
    const showEmptyState = (courses && courses.Results.length === 0 && lessons && lessons.Results.length === 0);
    return error && !error.response ?
      <OfflineStateNotification /> :
      (
        <PageContentDiv scroll={true} >
          <ContentWrapperDiv role='main'>
            <ContentHeading id="search-content-header" aria-live="polite">
              {translate('SearchResults') as string + ' for "' + unescape(this.props.match.params.search) + '" are: '}
            </ContentHeading>
            <Shimmer
              isDataLoaded={!loading}
              customElementsGroup={this._GetShimmerLayout()}
            >
              {courses ? (
                <React.Fragment>
                  {courses.Results.length !== 0
                    ? <ContentSubHeading id="search-content-course-heading" role="heading" aria-live="polite">
                      {courses.Results.length > 1
                        ? `${translate('Courses') as string} (${courses.Results.length} ${translate('Results') as string})`
                        : `${translate('Course') as string} (${courses.Results.length} ${translate('Result') as string})`
                      }
                    </ContentSubHeading>
                    : undefined
                  }
                  <SearchItemsWrapper>
                    {courses.Results.map((course: ICKBSearchResult, index: number) => (
                      <CourseCard
                        showProgress={false}
                        course={this._CKBSearchResultToCourse(course)}
                        onClick={this._OnClickCourse}
                        completed={false}
                        key={index}
                      />
                    ))}
                  </SearchItemsWrapper>
                </React.Fragment>
              ) : undefined
              }
              {lessons ? (
                <React.Fragment>
                  {lessons.Results.length !== 0
                    ? (<ContentSubHeading id="search-content-lesson-heading" role="status" aria-live="polite">
                      {lessons.Results.length > 1
                        ? `${translate('Lessons') as string} (${lessons.Results.length} ${translate('Results') as string})`
                        : `${translate('Lesson') as string} (${lessons.Results.length} ${translate('Result') as string})`
                      }
                    </ContentSubHeading>)
                    : undefined}
                  <SearchItemsWrapper>
                    {lessons.Results.map((lesson: ICKBSearchResult, index: number) => (
                      <LessonCard
                        lesson={this._CKBSearchResultToLesson(lesson)}
                        onClick={this._OnClickLesson}
                        key={index}
                      />
                    ))}
                  </SearchItemsWrapper>
                </React.Fragment>
              ) : undefined}
              {showEmptyState ? (
                <EmptyStateWrapper position={'relative'}>
                  <EmptyStateNotification
                    image={NoSearchResults}
                    headerId={'NoSearchResultsStr'}
                    subHeaderId={'NoSearchResultsSub'}
                    name="No search results"
                  />
                </EmptyStateWrapper>
              ) : undefined}
            </Shimmer>
          </ContentWrapperDiv>
          <ContentFooter
            organisation={translate('Copyright_Message') as string}
            privacyLink={PrivacyLink}
            privacy={translate('Privacy') as string}
            hideAll={AppConfig.hideDefaultFooterInLearner}
            hideBranding={AppConfig.hideBrandingInLearner}
          />
        </PageContentDiv>
      );
  }

  /**
   * Click Course Handler
   *
   * @private
   * @param {ICourse} item
   * @memberof SearchPage
   */
  private _OnClickCourse(item: ICourse): void {
    if (item.IsRegistered) {
      this.state.isMobile && this.props.dispatch(ShowOrHideCommandBar.create({ status: false }));
      if (item.ImportContentType === MslearnContentType) {
        this.props.dispatch(CourseCompletionsStatusRequest.create({ courseId: item.ProductId }));
        window.open(item.ImportContentURL, '_blank');
      } else {
        setCourseContentReload(this.props.dispatch, true);
        window.location.assign(`#/course/${item.ProductId}/item/null`);
      }
    }
    else {
      this.props.dispatch(GetCourseModalRequest.create({ courseId: item.ProductId,courseItemId:item.LastLessonID}));
    }
  }

  /**
   * Click Lesson Handler
   *
   * @private
   * @param {ILesson} item
   * @memberof SearchPage
   */
  private _OnClickLesson(item: ILesson): void {
    item.IsRegistered
      ? window.location.assign(`#/course/${item.CourseId}/item/${item.CourseItemId!}`)
      : this.props.dispatch(GetCourseModalRequest.create({ courseId: item.CourseId,courseItemId :item.CourseItemId!}));
  }

  /**
   * Shimmer Layout for Search Page
   *
   * @private
   * @returns {JSX.Element}
   * @memberof SearchPage
   */
  private _GetShimmerLayout(): JSX.Element {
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

  private _CKBSearchResultToCourse(searchResult: ICKBSearchResult): ICourse {
    return {
      CompletionPercentage: 0,
      CourseDescription: searchResult.CourseDescription,
      CourseImage: searchResult.CourseThumbnailUrl,
      CourseItemCount: 0,
      CourseName: searchResult.CourseName,
      ProductId: Number(searchResult.CourseId),
      IsRegistered: searchResult.IsRegistered,
      LastLessonID: -1,
      LastLessonUrl: '',
      IsCertificateEnabled: false,
      CourseCompletionDate: '',
      Priority: 'Default',
      ImportContentType: searchResult.ImportContentType,
      ImportContentURL: searchResult.ImportContentURL
    };
  }

  private _CKBSearchResultToLesson(searchResult: ICKBSearchResult): ILesson {
    return {
      CourseId: Number(searchResult.CourseId),
      Description: searchResult.CourseDescription,
      Id: searchResult.LessonId,
      CourseItemId: Number(searchResult.CourseItemId),
      IsRegistered: searchResult.IsRegistered,
      ThumbnailUrl: searchResult.LessonThumbnailUrl,
      Title: searchResult.Title,
      Url: ''
    };
  }
}

const mapStateToProps = (state: IAppState) => ({
  searchState: state.search,
  currentLanguage: state.user.currentLanguage
});

export default withTranslation()(connect(mapStateToProps)(SearchPage));