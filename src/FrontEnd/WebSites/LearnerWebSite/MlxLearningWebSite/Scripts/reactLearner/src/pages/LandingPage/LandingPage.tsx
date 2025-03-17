import * as React  from 'react';
import { Dispatch } from 'redux';
import { connect } from 'react-redux';
import { decode } from 'html-entities';
import { Translation, Trans as Translate } from 'react-i18next';
import { IAppState } from '../../redux/models';
import { GetAllCoursesRequest, GetCourseModalRequest } from '../../redux/course/actions';
import {
  Banner,
  BannerGetStartedButton,
  BannerGetStarted,
  FlexColumn,
  BannerTitle,
 } from './styles';
import {
  PageContentDiv,
  ContentWrapperDiv,
  CourseGrid,
  CategoryTitle
 } from '../../styles';
import { ICourse } from '../../redux/course/models';
import CourseCard from '../../components/CourseCard';
import { AppConfig } from '../../config/appConfig';
import { signInUrl } from '../../utils/AuthIdentityNavigation';
import ContentFooter from '../../components/ContentFooter';
import {
  Shimmer
} from 'office-ui-fabric-react/lib/Shimmer';
import { ICategoryMap } from '../../redux/categories/models';
import DynamicFooter from '../../components/DynamicFooter';
import { IUser } from '../../redux/user/models';
import { GetAllSortedCategories, GetAllSortedCourses } from '../../utils/SortAllCoursesandCategories';

interface IProps {
  dispatch: Dispatch;
  categories:{
    [key: string]: ICategoryMap;
  };
  courses: {
    [key: string]: ICourse;
  };
  loading: boolean;
  user: IUser;
}
interface IState {
  categoriesList: ICategoryMap[];
}
const { deploymentName, bannerTitle, bannerImage, defaultBannerImageIcon } = AppConfig;

class LandingPage extends React.Component<IProps, IState> {
  public state: IState = {
    categoriesList: []
  };

  public componentDidMount(): void {
    this.props.dispatch(GetAllCoursesRequest.create({}));
  }

  public componentDidUpdate(prevProps: IProps): void {
    if (prevProps.categories !== this.props.categories) {
      const categoriesLst = GetAllSortedCategories(Object.keys(this.props.categories).map((key: string) => this.props.categories[key]));
      categoriesLst.map((category: ICategoryMap, index: number) => {
        GetAllSortedCourses(Object.keys(category.Courses).map((key: string) => this.props.courses[key]));
      });
      this.setState({
        categoriesList: categoriesLst
      });
    }
  }

  public render(): JSX.Element {
    const { PrivacyLink, footerText, footerTitle } = AppConfig;
    const bannerImg = bannerImage? bannerImage: defaultBannerImageIcon;
    return (
      <PageContentDiv scroll={true}>
        <div>
          <React.Fragment>
            <Banner image={bannerImg}>
              {bannerTitle ? (
                <BannerTitle>{decode(bannerTitle)}</BannerTitle>
              ) : (
                <BannerTitle>
                  <Translate i18nKey="WelcomeText" /> {deploymentName}
                </BannerTitle>
              )}
              <BannerGetStartedButton>
                <BannerGetStarted href={signInUrl()}>
                  <Translate i18nKey="Generic_Get_Started" />
                </BannerGetStarted>
              </BannerGetStartedButton>
            </Banner>
          </React.Fragment>
        </div>
        <ContentWrapperDiv>
          <Shimmer width={'100%'} isDataLoaded={!this.props.loading}>
            <FlexColumn>
              {this.state.categoriesList.map(
                (category: ICategoryMap, index: number) => {
                  return (
                    <CourseGrid key={index}>
                      <CategoryTitle key={index}>
                        {category.CategoryName}
                      </CategoryTitle>
                      {category.Courses.map(this._OnRenderCell)}
                    </CourseGrid>
                  );
                }
              )}
            </FlexColumn>
          </Shimmer>
        </ContentWrapperDiv>
        {(footerTitle || footerText) && (
          <DynamicFooter
            footerText={decode(footerText)}
            footerTitle={decode(footerTitle)}
          />
        )}
        <Translation>
          {(translate) => (
            <ContentFooter
              organisation={translate('Copyright_Message') as string}
              privacyLink={PrivacyLink}
              privacy={translate('Privacy') as string}
              hideAll={AppConfig.hideDefaultFooterInLearner}
              hideBranding={AppConfig.hideBrandingInLearner}
            />
          )}
        </Translation>
      </PageContentDiv>
    );
  }

    /**
   * Render Course Item in list
   *
   * @private
   * @memberof LandingPage
   */
  private _OnRenderCell = (key?: number): JSX.Element =>
    <CourseCard completed={false} showProgress={false} course={this.props.courses[key!]} onClick={this._OnClickCard} key={key} />;

  /**
   * Card click handler
   *
   * @private
   * @memberof LandingPage
   */
  private _OnClickCard = (item: ICourse) => {
    item.IsRegistered
      ? window.location.assign(`#/course/${item.ProductId}/item/${item.LastLessonID}`)
      : this.props.dispatch(GetCourseModalRequest.create({ courseId: item.ProductId,courseItemId:item.LastLessonID }));
  }
 }

const mapStateToProps = (state: IAppState) => ({
  categories: state.categories.allCategoryMap,
  loading: state.courses.allCourseRequest.loading,
  courses: state.courses.courses
});

export default connect(mapStateToProps)(LandingPage);