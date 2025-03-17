import { IUIState, NetworkConnectivityStatus } from './models';
import { AppActions } from '../models';
import { ActionTypes } from '../actionTypes';

const initial: IUIState = {
  showMenuPanel: false,
  showProfilePanel: false,
  showCoursePagePanel: false,
  showNotificationPanel: false,
  showNoticeBoardPanel: false,
  showAppNavbar: true,
  networkStatus: NetworkConnectivityStatus.Online,
  showResetPasswordDialog: false,
  showSelectLanguageDialog: false,
  isProfileEditable: false,
  showMobileCommandBar: true,
};

const uiReducer = (state: IUIState = initial, action: AppActions): IUIState => {
  switch(action.type) {
    case ActionTypes['@ui/SHOW_PROFILE_PANEL']:
      return {
        ...state,
        showProfilePanel: true,
        showMenuPanel: false,
        showNoticeBoardPanel: false,
        showNotificationPanel: false,
        showCoursePagePanel: false,
        showResetPasswordDialog: false,
        showSelectLanguageDialog: false,
        isProfileEditable: false,
      };
    case ActionTypes['@ui/HIDE_PROFILE_PANEL']:
      return {
        ...state,
        isProfileEditable:false,
        showProfilePanel: false,
      };
    case ActionTypes['@ui/SHOW_APP_MENU_PANEL']:
      return {
        ...state,
        showProfilePanel: false,
        showMenuPanel: true,
        showNoticeBoardPanel: false,
        showNotificationPanel: false,
        showCoursePagePanel: false,
        showResetPasswordDialog: false,
        isProfileEditable:false,
        showSelectLanguageDialog: false,
      };
      case ActionTypes['@ui/SHOW_SELECT_LANGUAGE']:
      return {
        ...state,
        showSelectLanguageDialog: true,
        showProfilePanel: false,
        showMenuPanel: false,
        showNoticeBoardPanel: false,
        showNotificationPanel: false,
        showResetPasswordDialog: false,
        showCoursePagePanel: false,
        isProfileEditable:false,

      };
      case ActionTypes['@ui/HIDE_SELECT_LANGUAGE']:
      return {
        ...state,
        showSelectLanguageDialog: false,
        showProfilePanel: false,
        showMenuPanel: true,
        showNoticeBoardPanel: false,
        showNotificationPanel: false,
        isProfileEditable:false,
        showCoursePagePanel: false,
        showResetPasswordDialog: false,
      };
      case ActionTypes['@ui/ALLOW_PROFILE_EDIT']:
        return {
          ...state,
          showProfilePanel: true,
          isProfileEditable: true,
          showMenuPanel: false,
          showNoticeBoardPanel: false,
          showNotificationPanel: false,
          showResetPasswordDialog: false,
          showSelectLanguageDialog: false,
          showCoursePagePanel: false,
          
        };
    case ActionTypes['@ui/HIDE_APP_MENU_PANEL']:
      return {
        ...state,
        isProfileEditable:false,
        showMenuPanel: false,
      };
    case ActionTypes['@ui/SHOW_NOTIFICATION_PANEL']:
      return {
        ...state,
        showCoursePagePanel: false,
        showNotificationPanel: true,
        showNoticeBoardPanel: false,
        showMenuPanel: false,
        showProfilePanel: false,
        showResetPasswordDialog: false,
        isProfileEditable: false,
      };
    case ActionTypes['@ui/SHOW_HIDE_COURSE_PAGE_PANEL']:
      return {
        ...state,
        showNotificationPanel: false,
        showNoticeBoardPanel: false,
        showMenuPanel: false,
        showProfilePanel: false,
        showResetPasswordDialog: false,
        isProfileEditable: false,
        showMobileCommandBar: true,
        showCoursePagePanel: action.payload.status
        };
    case ActionTypes['@ui/HIDE_NOTIFICATION_PANEL']:
      return {
        ...state,
        showNotificationPanel: false
      };
    case ActionTypes['@ui/SHOW_NOTICEBOARD_PANEL']:
      return {
        ...state,
        showNotificationPanel: true,
        showNoticeBoardPanel: true,
        showMenuPanel: false,
        showProfilePanel: false,
        showResetPasswordDialog: false,
        isProfileEditable: false,
        showCoursePagePanel: false,
      };
    case ActionTypes['@ui/HIDE_NOTICEBOARD_PANEL']:
      return {
        ...state,
        showNoticeBoardPanel: false,
      };
    case ActionTypes['@ui/SHOW_APP_NAVBAR']:
      return {
        ...state,
        showAppNavbar: true
      };
    case ActionTypes['@ui/HIDE_APP_NAVBAR']:
      return {
        ...state,
        showAppNavbar: false,
        showProfilePanel: false,
        isProfileEditable: false,
        showMenuPanel: false,
        showNoticeBoardPanel: false,
        showNotificationPanel: false,
        showResetPasswordDialog: false,
        showCoursePagePanel: false,
      };
    case ActionTypes['@ui/SET_NETWORK_STATUS']:
      return {
        ...state,
        networkStatus: action.payload.status
      };
    case ActionTypes['@ui/SHOW_RESET_PWD_DIALOG']:
      return {
        ...state,
        showNotificationPanel: false,
        showNoticeBoardPanel: false,
        showMenuPanel: false,
        showProfilePanel: false,
        isProfileEditable: false,
        showResetPasswordDialog: true,
        showCoursePagePanel: false,
      };
    case ActionTypes['@ui/HIDE_RESET_PWD_DIALOG']:
      return {
        ...state,
        showResetPasswordDialog: false,
      };
    case ActionTypes['@ui/SHOW/HIDE_COMMAND_BAR']:
      return {
        ...state,
        showMobileCommandBar : action.payload.status,
      };
    default:
      return state;
  }
};

export default uiReducer;