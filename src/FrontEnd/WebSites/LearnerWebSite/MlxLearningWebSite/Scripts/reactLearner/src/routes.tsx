import React, { Suspense, lazy } from 'react';
import { HashRouter, Switch } from 'react-router-dom';
import { connect } from 'react-redux';
import { Dispatch } from 'redux';
import { WithTranslation, withTranslation } from 'react-i18next';
import { CommandBar } from '@fluentui/react/lib/CommandBar';
import { IAppState } from './redux/models';
import PrivateRoute from './utils/PrivateRoute';
import AppNavbar from './components/AppNavbar';
import LanguageSelectorBar from './components/LanguageSelectorBar';
import { EmptyStateContainer, PageDiv, SpinnerStyles } from './styles';
import ProfilePanel from './components/ProfilePanel';
import AppMenuPanel from './components/AppMenuPanel';
import { IUIState, AppRuntimeContext } from './redux/ui/models';
import NotificationPanel from './components/NotificationPanel';
import CourseRegisterModal from './pages/CourseRegisterModal';
import BrowserCompatibilityModal from './pages/BrowserCompatibilityModal';
import { ToastContainer, Slide, toast } from 'react-toastify';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { AppConfig } from './config/appConfig';
import { setRTL, getRTL } from 'office-ui-fabric-react/lib/Utilities';
import { getTheme } from '@uifabric/styling/lib/styles/theme';
import { UpdateActiveLanguage, ResetUpdatePasswordStatus } from './redux/user/actions';
import { FilterLanguages, ILang } from './utils/FilterLanguages';
import { GetCookieLang } from './utils/LangCookieHelpers';
import { Spinner, SpinnerSize } from 'office-ui-fabric-react';
import ErrorBoundary from './utils/ErrorBoundary';
import { GetLocalStorageItem, SetLocalStorageItem, LocalStorageKeys } from './utils/localStorageHelper';
import { CheckNetworkConnectivityStatus } from './utils/AppUtils';
import { SetNetworkStatus, HideNotificationPanel, HideNoticeBoardPanel, ShowOrHideCoursePagePanel } from './redux/ui/actions';
import { toastHelper } from './utils/toastHelper';
import { INotificationType } from './components/AppNotification/AppNotification';
import ResetPasswordDialog from './components/ResetPasswordDialog';
import { NotificationContainer, NotificationContentWrapper, NotificationBody } from './components/AppNotification/styles';
import { IUserPasswordStatus } from './redux/user/models';
import TelemetryProvider from './utils/TelemetryProvider';
import { getAppInsights } from './utils/AppInsightHelper';
import { updateLanguage, englishLangCode } from './utils/TranslationsHelper';
import SelectLanguage from './components/SelectLanguage/';
import { CommandBarStyles } from './pages/MyCoursesPage/styles';
import { SetCurrentPage } from "./redux/search/actions";
import queryString from 'query-string';

interface IProps extends WithTranslation {
  isAuthenticated: boolean;
  dispatch: Dispatch;
  uiState: IUIState;
  currentLanguage?: string;
  passwordResetRequired: boolean;
  updateUserPasswordStatus?: IUserPasswordStatus;
  currentPageName?: string;
  searchText: string;
}

const MyCoursesPage = lazy(() => import('./pages/MyCoursesPage'));
const LearningPathPage = lazy(() => import('./pages/LearningPathPage'));
const MyCertificates = lazy(() => import('./pages/MyCertificates'));
const CoursePlayerPage = lazy(() => import(/* webpackPrefetch: true */'./pages/CoursePlayerPage'));
const SearchPage = lazy(() => import('./pages/SearchPage'));
const QuizPage = lazy(() => import('./pages/QuizPage'));
const ContentDownloadPage = lazy(() => import('./pages/ContentDownloadPage'));
const { fonts, palette } = getTheme();
import { GetAppRuntimeContext } from "./utils/AppRuntimeContextHelper";

const { Languages, hideTopNavBar, enableNavbarProfile, isHubDevice, hideCourseLibraryFlag, enableNavbarSearch} = AppConfig;
const isPWA = GetAppRuntimeContext() === AppRuntimeContext.PWA;

const NETWORK_POLL_INTERVAL = 5000;

class Routes extends React.Component<IProps> {
  private filteredLanguages = FilterLanguages(Languages);
  private _hideNavbar: boolean = false;

  /**
   * interval timeout object for running network connectivity check
   */
  private _networkConnectivityCheckInterval?: ReturnType<typeof setInterval>;

  public state = {
    translationLoading: true,
    isMobile: window.innerWidth <= 480
  };

  constructor(props: IProps) {
    super(props);
    this._SetLanguageFromCookie = this._SetLanguageFromCookie.bind(this);
    this._SetShowAppNavbarItemsFromUrl();
    let hideNavbarItem = GetLocalStorageItem(LocalStorageKeys.HideAppNavbarForLearner);
    this._hideNavbar = hideNavbarItem === undefined || hideNavbarItem === '' ? hideTopNavBar : hideNavbarItem === '0';
  }

  public componentDidMount(): void {
    window.addEventListener("resize", this.handleResize);
    this._SetLanguageFromCookie();
    if (isPWA) {
      this._networkConnectivityCheckInterval = setInterval(async () => {
        const newNetworkStatus = await CheckNetworkConnectivityStatus();
        if (newNetworkStatus !== this.props.uiState.networkStatus) {
          this.props.dispatch(SetNetworkStatus.create({ status: newNetworkStatus }));
        }
      }, NETWORK_POLL_INTERVAL);
    }
  }

  hideExistingPanels = () => {
    const { showNotificationPanel } = this.props.uiState;
    if (showNotificationPanel) {
      this.props.dispatch(HideNoticeBoardPanel.create({}));
      this.props.dispatch(HideNotificationPanel.create({}));
    }
  }

  handleResize = () => {
    this.setState({ isMobile: window.innerWidth <= 480 });
    if (window.innerWidth > 480) {
      this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Home' }));
    } else {
      this.props.searchText && this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Search' }));
    }
  }


  getCommandBarOptions = () => ([
    {
      key: 'learnerHomeButton',
      id: 'learner-home-button',
      name: 'Home',
      iconProps: { iconName: 'HomeSolid', },
      'data-automation-id': "learner-home-button",
      onClick: () => {
        this.props.dispatch(ShowOrHideCoursePagePanel.create({ status: false }));
        this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Home' }));
        this.hideExistingPanels();
        window.location.href = '#/';
      }
    },
    ...( enableNavbarSearch ? [{
      key: 'learnerSearchButton',
      id: 'learner-Search-button',
      name: 'Search',
      iconProps: {
        iconName: 'Search'
      },
      'data-automation-id': "learner-Search-button",
      onClick: () => {
        this.props.dispatch(ShowOrHideCoursePagePanel.create({ status: false }));
        this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Search' }));
        this.hideExistingPanels();
      }
    }] : []),
    ...( !hideCourseLibraryFlag ? [{
      key: 'learnerLibraryButton',
      id: 'learner-course-library-button',
      name: 'Library',
      iconProps: {
        iconName: 'Library'
      },
      'data-automation-id': "learner-course-library-button",
      onClick: () => {
        this.props.dispatch(ShowOrHideCoursePagePanel.create({ status: false }));
        this.hideExistingPanels();
        this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Library' }));
        window.location.href = '#/course/course-library';
      }
    }] : [])
  ]);

  public componentWillUnmount(): void {
    if (isPWA) {
      if (this._networkConnectivityCheckInterval) {
        clearInterval(this._networkConnectivityCheckInterval);
      }
    }
    window.removeEventListener("resize", this.handleResize, false);
  }

  public render(): JSX.Element {
    const { showMenuPanel, showProfilePanel, showNotificationPanel, showResetPasswordDialog, showSelectLanguageDialog, showCoursePagePanel, showMobileCommandBar } = this.props.uiState;
    const { currentLanguage, isAuthenticated, passwordResetRequired, updateUserPasswordStatus, currentPageName, searchText } = this.props;

    return (!this.state.translationLoading && !!currentLanguage) ? (
      <>
      <PageDiv className="PageDiv">
        <HashRouter>
          <TelemetryProvider after={() => { getAppInsights() }}>
            <PageDiv disableScroll = {showNotificationPanel} className="PageDiv flow-scroll">
                {!isAuthenticated && <LanguageSelectorBar />}
                <ErrorBoundary>
                  {!this._hideNavbar && <AppNavbar />}
                </ErrorBoundary>
                <ErrorBoundary>
                  <Suspense fallback={<EmptyStateContainer><Spinner size={SpinnerSize.large} /></EmptyStateContainer>}>
                    <Switch>
                      {currentPageName != 'Search' && <PrivateRoute exact path={'/'} component={MyCoursesPage} />}
                      {currentPageName != 'Search' && <PrivateRoute exact path={'/course/:tab'} component={MyCoursesPage} />}
                      <PrivateRoute exact path={'/learningpath/:learningPathId'} component={LearningPathPage} />
                      <PrivateRoute exact path={'/mycertificates'} component={MyCertificates} />
                      <PrivateRoute exact path={'/search/:search'} component={SearchPage} />
                      <PrivateRoute exact path={'/course/:courseId/item/:lessonId'} component={CoursePlayerPage} />
                      <PrivateRoute exact path={'/quiz/c/:courseId/l/:lessonId/q/:quizId'} component={QuizPage} />
                      <PrivateRoute exact path={'/downloads'} component={ContentDownloadPage} />
                    </Switch>
                  </Suspense>
                </ErrorBoundary>
              <ErrorBoundary>
                {showMobileCommandBar &&
                  <CommandBar
                    styles={CommandBarStyles(currentPageName, showCoursePagePanel)}
                    items={this.getCommandBarOptions()}
                  />
                }
              </ErrorBoundary>
            </PageDiv>
          </TelemetryProvider>
        </HashRouter>
        {isAuthenticated && !this._hideNavbar && enableNavbarProfile && <ProfilePanel showPanel={showProfilePanel} />}
        {isAuthenticated && !this._hideNavbar && showSelectLanguageDialog && <SelectLanguage showPanel={showSelectLanguageDialog} />}
        {isAuthenticated && <AppMenuPanel showPanel={showMenuPanel} />}
        {isAuthenticated && showNotificationPanel && <NotificationPanel showPanel={showNotificationPanel} />}
        {isHubDevice && (passwordResetRequired || showResetPasswordDialog) && <ResetPasswordDialog isBlocked={passwordResetRequired} />}
        {isHubDevice && updateUserPasswordStatus && this._ShowUpdatePasswordError()}
        <ErrorBoundary>
          <CourseRegisterModal />
        </ErrorBoundary>
        <BrowserCompatibilityModal />
        <ToastContainer
          position={getRTL() ? 'top-left' : 'top-right'}
          transition={Slide}
          hideProgressBar={true}
          rtl={getRTL() ? true : false}
          closeButton={
            <IconButton
              styles={{
                icon: {
                  fontSize: fonts.tiny.fontSize,
                  fontWeight: fonts.tiny.fontWeight,
                  color: palette.neutralSecondary
                }
              }}
              iconProps={{ iconName: 'ChromeClose' }}
            />
          }
        />
      </PageDiv>
      </>
    ) : <Spinner size={SpinnerSize.large} styles={SpinnerStyles} />
  }

  private _ShowUpdatePasswordError = () => {
    const { updateUserPasswordStatus, dispatch } = this.props;
    if (updateUserPasswordStatus !== undefined) {
      if (updateUserPasswordStatus?.success) {
        toastHelper('', 'Update_Success', INotificationType.generic);
      } else if (updateUserPasswordStatus?.error) {
        toast(
          <NotificationContainer type={INotificationType.error}>
            <NotificationContentWrapper>
              <NotificationBody>
                {updateUserPasswordStatus.error}
              </NotificationBody>
            </NotificationContentWrapper>
          </NotificationContainer>
        );
      } else {
        toastHelper('', 'Update_Failed', INotificationType.error);
      }
      dispatch(ResetUpdatePasswordStatus.create({}));
    }
  }

  /**
   * Retrieve and set language from cookie / url
   * otherwise set default language
   */
  public _SetLanguageFromCookie() {
    const defaultLanguage = this.filteredLanguages.length > 0 ? this.filteredLanguages[0].code : englishLangCode;
    let currentLang = GetCookieLang();
    let languageInUrl = GetLanguageFromUrl();
    if (!currentLang) {
      currentLang = AppConfig.LanguagesSupported ? AppConfig.LanguagesSupported.split(";")[0] : defaultLanguage;
    }

    // Overwrite current language with the language in Url if its non empty
    if (languageInUrl && languageInUrl !== "") {
      currentLang = languageInUrl;
    }

    const selectedLang = this.filteredLanguages.find((lang: ILang) => {
      return currentLang === lang.code;
    });

    this.props.dispatch(UpdateActiveLanguage.create({
      languageCode: Languages[currentLang] ? Languages[currentLang].code : defaultLanguage,
    }));

    if (selectedLang) {
      setRTL(selectedLang!.enableRTL);
      updateLanguage(selectedLang.code);
    } else {
      updateLanguage(defaultLanguage);
    }
    this.setState({ translationLoading: false });
  }

  private _SetShowAppNavbarItemsFromUrl() {
    let show: string;
    const str = window.location.href.substring(window.location.href.indexOf('?'));
    const parsedParams = queryString.parse(str);
    const hideAppNavbar = parsedParams["navbar"];
    const showSearchBar = parsedParams["searchbar"];
    if (hideAppNavbar !== undefined) {
      show = hideAppNavbar === null ? '' : hideAppNavbar.toLowerCase();
      SetLocalStorageItem(LocalStorageKeys.HideAppNavbarForLearner, show);
    }
    if (showSearchBar !== undefined) {
      show = showSearchBar === null ? '' : showSearchBar.toLowerCase();
      SetLocalStorageItem(LocalStorageKeys.ShowAppNavbarSearchKey, show);
    }
  }

}

/*
Parses the language code from the Url and returns it if it exists, returns empty string otherwise.
*/
export function GetLanguageFromUrl(): string {
  let lang = "";
  let str = window.location.href.substring(window.location.href.indexOf('?'));
  let parsedParams = queryString.parse(str);
  if (parsedParams["language"]) {
    lang = parsedParams["language"];
  }
  return lang;
};

const mapStateToProps = (state: IAppState) => ({
  isAuthenticated: state.user.userDetails.isAuthenticated,
  uiState: state.ui,
  currentLanguage: state.user.currentLanguage,
  passwordResetRequired: state.user.userDetails.PasswordResetRequired,
  updateUserPasswordStatus: state.user.updateUserPasswordStatus,
  currentPageName: state.search.currentPageName,
  searchText: state.search.searchString || "",
});

export default withTranslation()(connect(mapStateToProps)(Routes));