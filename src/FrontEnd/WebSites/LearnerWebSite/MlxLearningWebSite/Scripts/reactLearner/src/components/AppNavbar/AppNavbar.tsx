import * as React from 'react';
import { getRTL } from '@fluentui/react/lib/Utilities';
import { WithTranslation, withTranslation,Translation } from 'react-i18next';
import {
  NavWrapper,
  NavLogoPicture,
  NavLogoImg,
  GetSearchBarStyle,
  NavActionContainer,
  NavRow,
  GetMobileSearchStyles,
  MobileRow,
  NaviIconBubble,
  NavIconWrapper,
  fetchLanguageDropdownStyles,
  fetchCustomDropdownStyles,
  CustomNavBarIconStyles,
  GetProfileMenuIconButtonStyle,
  CancelLink,
  NavMenuIconWrapper,
  backIconStyles,
  NotificationContainer,
  NotificationCompleted,
  NotificationCompletedContainer
} from './styles';
import { IAppState } from '../../redux/models';
import { connect } from 'react-redux';
import { withRouter, RouteComponentProps } from 'react-router-dom';
import { AppConfig } from '../../config/appConfig';
import { Dispatch } from 'redux';
import ProfileNavItem from '../ProfileNavItem';
import DOMPurify from 'dompurify';
import NotificationIdsForStatusUpdate from '../../utils/NotificationIdsForStatusUpdate';
import SplitNotificationsByType from '../../utils/SplitNotificationsByType';
import { ShowAppMenuPanel, ShowNotificationPanel, ShowNoticeBoardPanel, HideNoticeBoardPanel, HideNotificationPanel, ShowOrHideCommandBar, ShowOrHideCoursePagePanel } from '../../redux/ui/actions';
import { PutUpdateNotificationRequest } from '../../redux/notification/actions';
import { INotificationState } from '../../redux/notification/model';
import { SearchBox } from 'office-ui-fabric-react/lib/SearchBox';
import { IconButton, BaseButton, Button } from 'office-ui-fabric-react/lib/Button';
import { IProfileState } from '../../redux/profile/models';
import { IAnnouncementState } from './../../redux/announcement/model';
import { toastHelper } from '../../utils/toastHelper';
import { INotificationType } from '../AppNotification/AppNotification';
import GetWebpUrlForImage from '../../utils/GetWebpUrlForImage';
import LanguageSelectDropdown from '../../utils/LanguageSelectDropdown';
import { Dropdown, Icon, IDropdownOption, ResponsiveMode, TooltipHost, DirectionalHint, ISearchBox } from '@fluentui/react';
import { NavigateToAdmin } from '../../utils/NavigationHelper';
import { signOutDefaultUrl } from '../../utils/AuthIdentityNavigation';
import { GetLocalStorageItem, LocalStorageKeys } from '../../utils/localStorageHelper';
import { isProfileIncomplete } from '../../utils/ProfileHelper';
import {
  trackEvent, 
  ITrackEventNames,
  IEventType
} from '../../utils/AppInsightHelper'
import { engTranslateOption, translateNameSpaces } from '../../utils/TranslationsHelper';
import { SetCurrentPage, SetSearchString } from "../../redux/search/actions";

const ReadNotificationIcon = require('../../assets/read_notify.svg');
const UnreadNotificationIcon=require('../../assets/unread_notify.svg');
const announcementIcon=require('../../assets/Anouncements.svg');


interface IProps extends WithTranslation, RouteComponentProps<{}> {
  profilePic: string;
  dispatch: Dispatch;
  searchText: string;
  notification: INotificationState;
  announcement: IAnnouncementState;
  isAuthenticated: boolean;
  profile: IProfileState;
  showNavbar: boolean;
  isAdmin: boolean;
  currentPageName?: string;
  showNoticeBoardPanel: boolean;
  showNotificationPanel: boolean;
  showCoursePanel: boolean;
  courseName?: string;
  learningPath?:string;
}

interface IState {
  searchString: string;
  shouldShowSearchBar: boolean;
  disable: boolean;
  isMobilePortrait: boolean;
  isMobileLandscape: boolean;
  hide: boolean;
  imageError: boolean;
  isMobile: boolean;
}

const {
  logo,
  defaultLogoIcon,
  deploymentName,
  isNotificationDisabled,
  LanguagesSupported,
  enableCustomNavbar,
  enableNavbarLogo,
  enableNavbarSearch,
  enableNavbarLanguageSelection,
  enableNavbarNoticeBoard,
  enableNavbarNotification,
  enableNavbarProfile,
  enableCustomNavbarProfile,
  IsTeamsDeployment,
  IsTeamsWindow
} = AppConfig;

class AppNavbar extends React.Component<IProps, IState> {

  public notificationIconRef = React.createRef<HTMLSpanElement>();

  private _mqMobile = window.matchMedia('screen and (max-width: 480px)');
  private _mqMobilePortrait = window.matchMedia('screen and (max-width: 776px) and (orientation: portrait)');
  private _mqMobileLandscape = window.matchMedia('screen and (max-device-width: 776px) and (orientation: landscape)');
  private _showSearchBox: boolean = true;
  private searchRef = React.createRef<ISearchBox>();

  constructor(props: IProps) {
    super(props);
    this.state = {
      searchString: props.searchText ? props.searchText : '',
      shouldShowSearchBar: window.location.hash.indexOf('#/search/') !== -1,
      disable: false,
      hide: this._mqMobileLandscape.matches && window.location.hash.indexOf('item') !== -1,
      isMobilePortrait: this._mqMobilePortrait.matches,
      isMobileLandscape: this._mqMobileLandscape.matches,
      isMobile: this._mqMobile.matches,
      imageError: false,
    };
    this._OnSubmitSearch = this._OnSubmitSearch.bind(this);
    this._goToHome = this._goToHome.bind(this);
    this._OnChangeSearchString = this._OnChangeSearchString.bind(this);
    this._OnClickMenu = this._OnClickMenu.bind(this);
    this._OnClickNotification = this._OnClickNotification.bind(this);
    this._OnClickNoticeBoard = this._OnClickNoticeBoard.bind(this);
    this._OnClickSearchNavBarIcon = this._OnClickSearchNavBarIcon.bind(this);
    this._RenderNumberOfNotifications = this._RenderNumberOfNotifications.bind(this);
    window.addEventListener("resize", this._HandleMediaQuery.bind(this));
    window.addEventListener("popstate", this._HandleLocationChange.bind(this));
    this._OnImageError = this._OnImageError.bind(this);
    let _showSearchBarValue = GetLocalStorageItem(LocalStorageKeys.ShowAppNavbarSearchKey);
    this._showSearchBox = _showSearchBarValue === undefined || _showSearchBarValue === '' ? enableNavbarSearch : _showSearchBarValue === '1';
  }

  public componentDidUpdate(prevProps: IProps): void {
    const { profile } = this.props;
    if (this.props.searchText !== prevProps.searchText) {
      const stringText = decodeURIComponent(this.props.searchText!);
      this.setState({
        searchString: stringText
      });
    }

    if (prevProps.profile.profileData !== profile.profileData && profile.profileData) {
      this.setState({
        disable: (profile && profile.profileData) ? isProfileIncomplete(profile.profileData) : false
      });
    }
  }

  public componentWillUnmount(): void {
    window.removeEventListener("resize", this._HandleMediaQuery, false);
    window.removeEventListener("popstate", this._HandleLocationChange, false);
  }

  private renderLogo = () => {
    const isDefaultLogo = !logo || (logo.indexOf('http') === -1 && logo.indexOf('://') === -1);
    const logoPicture = isDefaultLogo ?
      <NavLogoPicture isCustom={enableCustomNavbar}>
        <NavLogoImg
          data-automation-id="nav-logo-img"
          src={defaultLogoIcon}
          alt={deploymentName}
          aria-label={deploymentName}
          isCustom={enableCustomNavbar}
        />
      </NavLogoPicture> :
      <NavLogoPicture isCustom={enableCustomNavbar}>
        <NavLogoImg
          data-automation-id="nav-logo-img"
          src={GetWebpUrlForImage(logo)}
          onError={(event: React.ChangeEvent<HTMLImageElement>) => {
            event.preventDefault();
            event.target.src = event.target.src === GetWebpUrlForImage(logo) ? logo : ''
          }}
          alt={deploymentName}
          aria-label={deploymentName}
          isCustom={enableCustomNavbar}
        />
      </NavLogoPicture>;
    return (
      <a href={'#/'} aria-label={deploymentName} style={this.state.isMobile ? { flex: 1, marginLeft: '1rem' } : {}} onClick={this._goToHome}>{logoPicture}</a>
    );
  };

  private renderSearchBox = (translate: WithTranslation["t"], isAuthenticated: boolean, disable : boolean) => {
    return (
      isAuthenticated && !disable && (
        <SearchBox
          styles={GetSearchBarStyle(enableCustomNavbar)}
          value={this.handleURI(this.state.searchString)}
          onSearch={this._OnSubmitSearch}
          onChange={this._OnChangeSearchString}
          placeholder={translate('SearchPlaceholder') as string}
          ariaLabel={translate('SearchPlaceholder', engTranslateOption)}
          data-automation-id="course-search"
        />
      )
    );
  }

  private renderMobileMenuIcon = (translate: WithTranslation["t"]) => {
    return (
      <NavMenuIconWrapper>
        <IconButton
          primary={false}
          onClick={this._OnClickMenu}
          iconProps={{ iconName: 'CollapseMenu' }}
          styles={GetProfileMenuIconButtonStyle(enableCustomNavbar)}
          ariaLabel='profile menu'
          role="button"
        />
      </NavMenuIconWrapper>
    );
  };

  private renderLanguageSelection = () => {
    const styles = enableCustomNavbar ? fetchCustomDropdownStyles : fetchLanguageDropdownStyles;
    const iconProps = enableCustomNavbar ? { iconName: 'CaretDownSolid8', styles: CustomNavBarIconStyles } : undefined;
    return (
      LanguagesSupported.split(';').length > 1 && (
        <React.Fragment>
          <NavIconWrapper>
            <LanguageSelectDropdown
              dropdownStyles={styles(getRTL())}
              className={enableCustomNavbar ? 'custom-select' : 'language-select'}
              customIconProps={iconProps}
            />
          </NavIconWrapper>
        </React.Fragment>
      )
    );
  };
  private showLanguage =()=>{
    if(this.state.isMobile ){
      if(enableNavbarProfile || enableCustomNavbarProfile){
        return false
      }
      else{
        return true
      }
    }
    return true
  }
  private renderCustomProfile = (translate: WithTranslation["t"]) => {
    const iconProps = { iconName: 'CaretDownSolid8', styles: CustomNavBarIconStyles };
    const { ContactValueMap, idpType } = AppConfig;
    const translationsKeyObject = {
      'Email Address': 'EmailLabel',
      'Phone Number': 'PhoneNumberLabel',
      'Contact': "ContactLabel"
    }
    let options = [
      { key: 'emailInfo', text: `${translate(translationsKeyObject[ContactValueMap[idpType]], { 0: GetUserInfo().SignInEmailAddress }) as string}` },
    ];
    if (this.props.isAdmin) {
      options = [...options, { key: 'viewAdmin', text: translate('Generic_View_Admin') as string }];
    }
    if (!(IsTeamsDeployment && IsTeamsWindow)) {
      options = [...options, { key: 'signOut', text: translate('Generic_Sign_Out') as string }];
    }
    const onChange = (item: IDropdownOption | undefined) => {
      if (item) {
        switch (item.key) {
          case 'signOut':
            window.location.assign(signOutDefaultUrl());
            break;
          case 'viewAdmin':
            NavigateToAdmin();
            break;
          default:
            break;
        }
      }
    }
    
    return (
      <Dropdown
        calloutProps={{ className: `custom-select-list`, directionalHintFixed: true }}
        className='custom-select'
        placeHolder={translate('Profile') as string}
        options={options}
        responsiveMode={ResponsiveMode.large}
        onChange={(event, item) => { onChange(item) }}
        styles={fetchCustomDropdownStyles(getRTL(), 'auto')}
        ariaLabel={translate('Profile', engTranslateOption)}
        onRenderCaretDown={() => <Icon {...iconProps} />}
        selectedKey={translate('Profile') as string}
      />
    );
  };

  private renderNotices(translate: WithTranslation["t"]) {
    return (
      <NotificationContainer
              onClick={this._OnClickNoticeBoard}
            >
              <Translation>
                {(translate) => (
                  <NotificationCompletedContainer>
                    <NotificationCompleted enableCustomNavbar ={enableCustomNavbar}  src={announcementIcon}  alt={translate('Completed')} data-automation-id="announcement-icon" />
                  </NotificationCompletedContainer>
                )}
              </Translation>
            </NotificationContainer>
    );
  };

  private renderNotifications(translate: WithTranslation["t"]) {
    const unreadNotifications = this.props.notification.totalUnreadNotifications ? this.props.notification.totalUnreadNotifications : 0;
    return (
      <TooltipHost
        content={`${translate('Notifications') as string} ${unreadNotifications ? unreadNotifications : ''}`}
        directionalHint={DirectionalHint.bottomLeftEdge}
        calloutProps={{ gapSpace: 0 }}
      >
          <NotificationContainer
              onClick={this._OnClickNotification}
            >
              <Translation>
                {(translate) => (
                  <NotificationCompletedContainer>
                    <NotificationCompleted  enableCustomNavbar ={enableCustomNavbar} src={unreadNotifications ?  UnreadNotificationIcon : ReadNotificationIcon} alt={translate('Completed')}  data-automation-id="notification-img"/>
                  </NotificationCompletedContainer>
                )}
              </Translation>
            </NotificationContainer>
      </TooltipHost>
    );
  };

  private renderProfile() {
    return (
      <ProfileNavItem
        onClick={this._OnClickMenu}
        image={this.props.profilePic ? DOMPurify.sanitize(this.props.profilePic) : require('../../assets/default_profile.svg')}
        isCustomNavbar={enableCustomNavbar}
      />
    );
  };

  handleURI = (urlString: string) => {
    try {
      const url = decodeURI(urlString);
      return url;
    } catch (e) {
      const searthStr = urlString.slice(0, urlString.length-1);
      return searthStr;
    }
  };

  private renderMobileSearchBar = (translate: WithTranslation["t"]) => {
    return (
      this.props.currentPageName === "Search" && <MobileRow>
        <SearchBox
          style={{fontSize:"16px"}}
          componentRef={this.searchRef}
          styles={GetMobileSearchStyles(enableCustomNavbar)}
          value={this.handleURI(this.state.searchString)}
          onSearch={this._OnSubmitSearch}
          onChange={this.OnChangeSearchStringMobile}
          onClear={this.OnSearchClear}
          placeholder={translate("SearchPlaceholder") as string}
          data-automation-id="course-search-mobile"
        />
        {/* Removed as per ux sync up */}
        {/* <CancelLink role="link" tabIndex={0} onClick={this.handleSearchCancel}>Cancel</CancelLink> */}
      </MobileRow>
    );
  };

  onBackIconClick = () => {
    this.props.dispatch(HideNoticeBoardPanel.create({}));
    this.props.dispatch(HideNotificationPanel.create({}));
    this.props.dispatch(ShowOrHideCoursePagePanel.create({status: false}));
    this.props.dispatch(ShowOrHideCommandBar.create({ status: true }));
    this.props.dispatch(SetCurrentPage.create({ currentPageName: 'Home' }));
    // this.hideExistingPanels();
   
    if(this.props.location.pathname.includes('learningpath')){
      window.location.href ='#/course/learning-paths';
    }else{
      window.location.href = '#/';
    }
    // this.props.history.push("/");
  }

  private renderBackIcon = (translate: WithTranslation["t"]) => {
    const { showCoursePanel,showNoticeBoardPanel,courseName,learningPath,location } = this.props;
    let barTitle;
    if(showCoursePanel){
      barTitle=location.pathname.includes('learningpath')? learningPath : courseName;
    }else if(showNoticeBoardPanel){
      barTitle='NoticeBoard';
    }else{
      barTitle="Notifications";
    }
    return (
      <MobileRow>
          <IconButton
            onClick={this.onBackIconClick}
            styles={backIconStyles(enableCustomNavbar)}
            iconProps={{ iconName: getRTL() ? 'Forward' : 'Back' }}
            ariaLabel={translate("BackCourse", engTranslateOption)}
            tabIndex={-1}
          />
        <div style={{ flex:1, color: enableCustomNavbar ? "#000" : '#FFF', lineHeight: '48px', fontSize: '16px', textDecoration: 'none' }}>{barTitle && translate(barTitle)}</div>
      </MobileRow>
    );
  }

  handleSearchCancel = () => {
    this.props.dispatch(SetCurrentPage.create({ currentPageName: "Home" }));
    this.props.dispatch(SetSearchString.create({ searchString: '' }));
    this.props.history.push("/");
  };

  OnSearchClear = () => {
    this.props.searchText && this.props.dispatch(SetSearchString.create({ searchString: '' }));
  };

  public render(): JSX.Element | null {
    const { hide, disable, isMobile } = this.state;
    const { showNavbar, isAuthenticated, t: translate, currentPageName,showCoursePanel, showNotificationPanel,showNoticeBoardPanel,location} = this.props;
    if (hide || !showNavbar) {
      return null;
    } else {
      return (
        <NavWrapper showBorderBox={showNotificationPanel || showNoticeBoardPanel || showCoursePanel } showOpticity={location.pathname.includes('learningpath')}  expanded={false} disable={enableCustomNavbar ? false : disable} isCustom={enableCustomNavbar}>
          {((showNotificationPanel || showCoursePanel) && isMobile) ? this.renderBackIcon(translate) :
          (<>
          <NavRow currentPageName={currentPageName} shouldJustifyEnd={enableCustomNavbar && !enableNavbarLogo}>
            {(enableNavbarProfile || enableCustomNavbarProfile) &&  this.renderMobileMenuIcon(translate)}
            {enableNavbarLogo && this.renderLogo()}
            {this._showSearchBox && this.renderSearchBox(translate, isAuthenticated, disable)}
            {isAuthenticated && !disable &&
              <NavActionContainer>
                {enableNavbarLanguageSelection  && this.showLanguage() &&  this.renderLanguageSelection()}
                {enableNavbarNotification && !isNotificationDisabled && this.renderNotifications(translate)}
                {enableNavbarNoticeBoard && !isNotificationDisabled && this.renderNotices(translate)}
                {enableNavbarProfile && this.renderProfile()}
                {enableCustomNavbarProfile && this.renderCustomProfile(translate)}
              </NavActionContainer>}
          </NavRow>
          {this.renderMobileSearchBar(translate)}
          </>)}
        </NavWrapper>
      );
    }
  }

  private _OnImageError(event: React.SyntheticEvent<HTMLElement>): void {
    if (event) {
      this.setState({ imageError: true });
    }
  }

  /**
   *
   *
   * @private
   * @param {number} numberOfNotifications
   * @returns {(JSX.Element | undefined)}
   * @memberof AppNavbar
   */
  private _RenderNumberOfNotifications(numberOfNotifications: number): JSX.Element | undefined {
    return numberOfNotifications > 0 ?
      <NaviIconBubble>
        {numberOfNotifications > 99 ? '99+' : numberOfNotifications}
      </NaviIconBubble> :
      undefined;
  }

  /**
   *
   *
   * @private
   * @param {(React.MouseEvent<HTMLDivElement | HTMLButtonElement>)} event
   * @memberof AppNavbar
   */
  private _OnClickMenu(event: React.MouseEvent<HTMLAnchorElement | HTMLDivElement | HTMLButtonElement | HTMLSpanElement | BaseButton | Button> |
    React.KeyboardEvent<HTMLDivElement | HTMLButtonElement | HTMLAnchorElement >): void {
    event.preventDefault();
    this.props.dispatch(ShowAppMenuPanel.create({}));
  }

  /**
   * Search string on enter functionality
   *
   * @private
   * @param {string} value
   * @memberof AppNavbar
   */
  private _OnSubmitSearch(value: string): void {
    const maxSearchLength = 200;
    if (value.trim()) {
      if (value.length < maxSearchLength) {
        trackEvent(ITrackEventNames.learnerCourseSearch, {
          type: IEventType.search,
        });
        this.setState({});
        this.props.history.push(`/search/${encodeURIComponent(value)}`);
      } else {
        toastHelper(
          'CourseSearchError',
          'SearchFailed',
          INotificationType.error
        );
      }
    }
  }

  /**
   * search string on change functionality
   *
   * @private
   * @param {React.ChangeEvent<HTMLInputElement>} event
   * @param {string} newValue
   * @memberof AppNavbar
   */
  private _OnChangeSearchString(event?: React.ChangeEvent<HTMLInputElement>, newValue?: string): void {
    this.setState({
      searchString: newValue!,
    });
    if (newValue!.trim() === '') {
      const userInfo = GetUserInfo();
      if (userInfo.isAdmin) {
        window.location.assign('/');
      } else {
        window.location.assign('/');
      }
    }
  }

  OnChangeSearchStringMobile = (event?: React.ChangeEvent<HTMLInputElement>, newValue?: string): void => {
    this.setState({
      searchString: newValue!,
    });
    if (newValue!.trim() === '') {
    this.props.dispatch(SetCurrentPage.create({ currentPageName: "Home" }));
    this.props.dispatch(SetSearchString.create({ searchString: '' }));
    this.props.history.push("/");
    }
  }

  /**
   * Event Handler for Notification button click
   *
   * @private
   * @param {React.MouseEvent<HTMLButtonElement>} event
   * @memberof AppNavbar
   */
  private _OnClickNotification(event: React.MouseEvent<HTMLDivElement>): void {
    trackEvent(ITrackEventNames.learnerNotificationClick, {
      type: IEventType.click,
    });
    this.props.dispatch(ShowNotificationPanel.create({}));
    if (this.props.notification.notifications && this.props.notification.notifications.length > 0) {
      const array = NotificationIdsForStatusUpdate(this.props.notification.notifications, 'ALL');
      if (array.length > 0) {
        this.props.dispatch(PutUpdateNotificationRequest.create({ notificationArray: array }));
      }
    }
  }

  /**
   * Event Handler for Notice Board button click
   *
   * @private
   * @param {React.MouseEvent<HTMLButtonElement>} event
   * @memberof AppNavbar
   */
  private _OnClickNoticeBoard(event: React.MouseEvent<HTMLDivElement>): void {
    trackEvent(ITrackEventNames.learnerAnnouncementClick, {
      type: IEventType.click,
    });
    this.props.dispatch(ShowNoticeBoardPanel.create({}));
    if (this.props.notification.notifications && this.props.notification.notifications.length > 0) {
      const arrayAnnouncement = SplitNotificationsByType(this.props.notification.notifications);
      if (arrayAnnouncement && arrayAnnouncement.announcements.length > 0) {
        const array = NotificationIdsForStatusUpdate(arrayAnnouncement.announcements, 'ALL');
        if (array.length > 0) {
          this.props.dispatch(PutUpdateNotificationRequest.create({ notificationArray: array }));
        }
      }
    }
  }

  /**
 * Event Handler for Search button click in NavBar
 *
 * @private
 * @param {React.MouseEvent<HTMLButtonElement>} event
 * @memberof AppNavbar
 */
  private _OnClickSearchNavBarIcon(event: React.MouseEvent<HTMLButtonElement>): void {
    this.setState({
      shouldShowSearchBar: !this.state.shouldShowSearchBar,
    });
    setTimeout(() => {
      this.searchRef.current && this.searchRef.current.focus();
    }, 0);
  }

  /**
   * Search string on enter functionality
   *
   * @private
   * @memberof AppNavbar
   */
  private _goToHome(): void {
    this.setState({
      searchString: ''
    });
    window.location.href = `#/`;
  }

  /**
   * Media query change listner
   *
   * @private
   * @param {MediaQueryList} mq
   * @memberof AppNavbar
   */
  private _HandleMediaQuery(): void {
    // below code used for landscape view, in case if we want to hide appbar/navbar
    // const hide = this._mqMobileLandscape.matches && window.location.hash.indexOf('item') !== -1;
    this.setState({
      isMobilePortrait: this._mqMobilePortrait.matches,
      isMobileLandscape: this._mqMobileLandscape.matches,
      // hide: hide,
      isMobile: this._mqMobile.matches
    });
  }

  /**
   * Location change listener
   *
   * @private
   * @memberof AppNavbar
   */
  private _HandleLocationChange(): void {
    this.setState({
      shouldShowSearchBar: window.location.hash.indexOf('#/search/') !== -1,
      searchString: (window.location.hash.indexOf('#/search/') !== -1) ? window.location.hash.substring(window.location.hash.indexOf('#/search/') + 9) : '',
    });
  }
}

const mapStateToProps = (state: IAppState) => ({
  profilePic: state.user.userDetails.ProfilePicUrl,
  profile: state.profile,
  searchText: state.search.searchString || "",
  notification: state.notification,
  announcement: state.announcement,
  isAuthenticated: state.user.userDetails.isAuthenticated,
  showNavbar: state.ui.showAppNavbar,
  isAdmin: state.user.userDetails.isAdmin,
  currentPageName: state.search.currentPageName,
  showNotificationPanel: state.ui.showNotificationPanel,
  showNoticeBoardPanel: state.ui.showNoticeBoardPanel,
  showCoursePanel: state.ui.showCoursePagePanel,
  courseName: state.lessons.courseName,
  learningPath: state.learningPath.learningPathData.name,
});

export default withRouter(withTranslation(translateNameSpaces)(connect(mapStateToProps)(AppNavbar)));
