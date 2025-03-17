export interface IUIState {
  showMenuPanel: boolean;
  showProfilePanel: boolean;
  showNotificationPanel: boolean;
  showCoursePagePanel: boolean,
  showNoticeBoardPanel: boolean;
  showAppNavbar: boolean;
  networkStatus: NetworkConnectivityStatus;
  showResetPasswordDialog: boolean;
  showSelectLanguageDialog: boolean,
  isProfileEditable?:boolean;
  showMobileCommandBar: boolean;
}

export enum NetworkConnectivityStatus {
  Offline = 0,
  Online = 1
}

export enum AppRuntimeContext {
  'Web' = 'Web',
  'PWA' = 'PWA',
}