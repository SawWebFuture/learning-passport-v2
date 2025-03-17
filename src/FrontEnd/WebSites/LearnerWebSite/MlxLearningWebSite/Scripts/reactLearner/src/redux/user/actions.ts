import { ActionTypes } from '../actionTypes';
import { AjaxError } from 'rxjs/ajax';
import { IUserRoleResponse } from '../../api/models';
import { IUserPasswords, IUserPasswordStatus } from './models';

export class InititateUserRolePolling {
  public readonly type = ActionTypes['@user/INITIATE_USER_ROLE_POLLING'];
  public static create(payload: {}): InititateUserRolePolling {
    return Object.assign({}, new InititateUserRolePolling(payload));
  }
  constructor(public payload: {}) {}
}

export class UpdateActiveLanguage {
  public readonly type = ActionTypes['@user/UPDATE_CURRENT_LANGUAGE'];
  public static create(payload: {
    languageCode: string;
  }): UpdateActiveLanguage {
    return Object.assign({}, new UpdateActiveLanguage(payload));
  }
  public constructor(public payload: {
    languageCode: string;
  }) { }
}

export class ContinueUserRolePolling {
  public readonly type = ActionTypes['@user/CONTINUE_USER_ROLE_POLLING'];
  public static create(payload: {}): ContinueUserRolePolling {
    return Object.assign({}, new ContinueUserRolePolling(payload));
  }
  constructor(public payload: {}) {}
}

export class StopUserRolePolling {
  public readonly type = ActionTypes['@user/STOP_USER_ROLE_POLLING'];
  public static create(payload: {
    userRole: IUserRoleResponse;
  }): StopUserRolePolling {
    return Object.assign({}, new StopUserRolePolling(payload));
  }
  constructor(
    public payload: {
      userRole: IUserRoleResponse;
    }
  ) {}
}

export class UserRolePollingError {
  public readonly type = ActionTypes['@user/USER_ROLE_POLLING_ERROR'];
  public static create(payload: { error: AjaxError }): UserRolePollingError {
    return Object.assign({}, new UserRolePollingError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError;
    }
  ) {}
}

export class UpdateUserPassword {
  public readonly type = ActionTypes['@user/UPDATE_USER_PWD'];
  public static create(payload: IUserPasswords): UpdateUserPassword {
    return Object.assign({}, new UpdateUserPassword(payload));
  }
  public constructor(public payload: IUserPasswords) { }
}

export class UpdateUserPasswordStatus {
  public readonly type = ActionTypes['@user/UPDATE_USER_PWD_STATUS'];
  public static create(payload: IUserPasswordStatus): UpdateUserPasswordStatus {
    return Object.assign({}, new UpdateUserPasswordStatus(payload));
  }
  constructor(
    public payload: IUserPasswordStatus
  ) {}
}
export class UpdateUserResetPassword {
  public readonly type = ActionTypes['@user/UPDATE_USER_PWD_RESET_REQ'];
  public static create(payload: {}): UpdateUserResetPassword {
    return Object.assign({}, new UpdateUserResetPassword(payload));
  }
  constructor(
    public payload: {}
  ) {}
}

export class ResetUpdatePasswordStatus {
  public readonly type = ActionTypes['@user/RESET_UPDATE_PWD_STATUS'];
  public static create(payload: {}): ResetUpdatePasswordStatus {
    return Object.assign({}, new ResetUpdatePasswordStatus(payload));
  }
  constructor(
    public payload: {}
  ) {}
}

export type UserActions =
  | InititateUserRolePolling
  | ContinueUserRolePolling
  | StopUserRolePolling
  | UserRolePollingError
  | UpdateActiveLanguage
  | UpdateUserPassword
  | UpdateUserPasswordStatus
  | ResetUpdatePasswordStatus;
