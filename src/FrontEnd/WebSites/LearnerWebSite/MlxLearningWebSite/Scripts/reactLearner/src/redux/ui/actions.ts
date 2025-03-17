import { ActionTypes } from '../actionTypes';
import { NetworkConnectivityStatus } from './models';

export class ShowProfilePanel {
  public readonly type = ActionTypes['@ui/SHOW_PROFILE_PANEL'];
  public static create(payload: {}): ShowProfilePanel {
    return Object.assign({}, new ShowProfilePanel(payload));
  }
  constructor(public payload: {}) { }
}

export class AllowProfileEdit {
  public readonly type = ActionTypes['@ui/ALLOW_PROFILE_EDIT'];
  public static create(payload: {}): AllowProfileEdit {
    return Object.assign({}, new AllowProfileEdit(payload));
  }
  constructor(public payload: {}) { }
}

export class HideProfilePanel {
  public readonly type = ActionTypes['@ui/HIDE_PROFILE_PANEL'];
  public static create(payload: {}): HideProfilePanel {
    return Object.assign({}, new HideProfilePanel(payload));
  }
  constructor(public payload: {}) { }
}

export class ShowOrHideCommandBar {
  public readonly type = ActionTypes['@ui/SHOW/HIDE_COMMAND_BAR'];
  public static create(payload: { status: boolean }): ShowOrHideCommandBar {
    return Object.assign({}, new ShowOrHideCommandBar(payload));
  }
  constructor(public payload: { status: boolean }) { }
}

export class ShowAppMenuPanel {
  public readonly type = ActionTypes['@ui/SHOW_APP_MENU_PANEL'];
  public static create(payload: {}): ShowAppMenuPanel {
    return Object.assign({}, new ShowAppMenuPanel(payload));
  }
  constructor(public payload: {}) { }
}

export class HideAppMenuPanel {
  public readonly type = ActionTypes['@ui/HIDE_APP_MENU_PANEL'];
  public static create(payload: {}): HideAppMenuPanel {
    return Object.assign({}, new HideAppMenuPanel(payload));
  }
  constructor(public payload: {}) { }
}

export class ShowNotificationPanel {
  public readonly type = ActionTypes['@ui/SHOW_NOTIFICATION_PANEL'];
  public static create(payload: {}): ShowNotificationPanel {
    return Object.assign({}, new ShowNotificationPanel(payload));
  }
  constructor(public payload: {}) { }
}

export class ShowOrHideCoursePagePanel {
  public readonly type = ActionTypes['@ui/SHOW_HIDE_COURSE_PAGE_PANEL'];
  public static create(payload: {status: boolean}): ShowOrHideCoursePagePanel {
    return Object.assign({}, new ShowOrHideCoursePagePanel(payload));
  }
  constructor(public payload: {status: boolean}) { }
}

export class HideNotificationPanel {
  public readonly type = ActionTypes['@ui/HIDE_NOTIFICATION_PANEL'];
  public static create(payload: {}): HideNotificationPanel {
    return Object.assign({}, new HideNotificationPanel(payload));
  }
  constructor(public payload: {}) { }
}

export class ShowNoticeBoardPanel {
  public readonly type = ActionTypes['@ui/SHOW_NOTICEBOARD_PANEL'];
  public static create(payload: {}): ShowNoticeBoardPanel {
    return Object.assign({}, new ShowNoticeBoardPanel(payload));
  }
  constructor(public payload: {}) { }
}

export class HideNoticeBoardPanel {
  public readonly type = ActionTypes['@ui/HIDE_NOTICEBOARD_PANEL'];
  public static create(payload: {}): HideNoticeBoardPanel {
    return Object.assign({}, new HideNoticeBoardPanel(payload));
  }
  constructor(public payload: {}) { }
}

export class ShowAppNavbar {
  public readonly type = ActionTypes['@ui/SHOW_APP_NAVBAR'];
  public static create(payload: {}): ShowAppNavbar {
    return Object.assign({}, new ShowAppNavbar(payload))
  }
  constructor(public payload: {}) { }
}

export class HideAppNavbar {
  public readonly type = ActionTypes['@ui/HIDE_APP_NAVBAR'];
  public static create(payload: {}): HideAppNavbar {
    return Object.assign({}, new HideAppNavbar(payload))
  }
  constructor(public payload: {}) { }
}

export class SetNetworkStatus {
  public readonly type = ActionTypes['@ui/SET_NETWORK_STATUS'];
  public static create(payload: {
    status: NetworkConnectivityStatus;
  }): SetNetworkStatus {
    return Object.assign({}, new SetNetworkStatus(payload))
  }
  constructor(public payload: {
    status: NetworkConnectivityStatus;
  }) { }
}

export class ShowResetPasswordDialog {
  public readonly type = ActionTypes['@ui/SHOW_RESET_PWD_DIALOG'];
  public static create(payload: {}): ShowResetPasswordDialog {
    return Object.assign({}, new ShowResetPasswordDialog(payload));
  }
  constructor(public payload: {}) { }
}

export class HideResetPasswordDialog {
  public readonly type = ActionTypes['@ui/HIDE_RESET_PWD_DIALOG'];
  public static create(payload: {}): HideResetPasswordDialog {
    return Object.assign({}, new HideResetPasswordDialog(payload));
  }
  constructor(public payload: {}) { }
}
export class ShowSelectLanguage {
  public readonly type = ActionTypes['@ui/SHOW_SELECT_LANGUAGE'];
  public static create(payload: {}): ShowSelectLanguage {
    return Object.assign({}, new ShowSelectLanguage(payload));
  }
  constructor(public payload: {}) { }
}

export class HideSelectLanguage {
  public readonly type = ActionTypes['@ui/HIDE_SELECT_LANGUAGE'];
  public static create(payload: {}): HideSelectLanguage {
    return Object.assign({}, new HideSelectLanguage(payload));
  }
  constructor(public payload: {}) { }
}

export type UIActions =
  ShowProfilePanel
  | HideProfilePanel
  | ShowAppMenuPanel
  | HideAppMenuPanel
  | ShowNotificationPanel
  | HideNotificationPanel
  | ShowNoticeBoardPanel
  | HideNoticeBoardPanel
  | ShowAppNavbar
  | HideAppNavbar
  | SetNetworkStatus
  | ShowResetPasswordDialog
  | HideResetPasswordDialog
  | ShowSelectLanguage
  | HideSelectLanguage
  | AllowProfileEdit
  | ShowOrHideCoursePagePanel
  | ShowOrHideCommandBar;
