import { ActionTypes } from '../actionTypes';
import { IGetNotificationsResponse } from '../../api/models';
import { AjaxError } from 'rxjs/ajax';

export class GetAnnouncementRequest {
  public readonly type = ActionTypes['@announcement/GET_ANNOUNCEMENTS_REQUEST'];
  public static create(payload: {
    pagingUrl: string,
    adminNotificationOnly:boolean,
    retrieveOnlyAnnouncements:boolean
  }): GetAnnouncementRequest {
    return Object.assign({}, new GetAnnouncementRequest(payload));
  }
  constructor(public payload: {
    pagingUrl: string;
    adminNotificationOnly:boolean,
    retrieveOnlyAnnouncements:boolean
  }) {}
}

export class GetAnnouncementRecieve {
  public readonly type = ActionTypes['@announcement/GET_ANNOUNCEMENTS_RECIEVE'];
  public static create(payload: {
    response: IGetNotificationsResponse;
  }): GetAnnouncementRecieve {
    return Object.assign({}, new GetAnnouncementRecieve(payload));
  }
  constructor(public payload: {
    response: IGetNotificationsResponse;
  }) {}
}

export class GetAnnouncementError {
  public readonly type = ActionTypes['@announcement/GET_ANNOUNCEMENTS_ERROR'];
  public static create(payload: AjaxError): GetAnnouncementError {
    return Object.assign({}, new GetAnnouncementError(payload));
  }
  constructor(public payload: AjaxError) {}
}

export class AnnouncementReset {
  public readonly type = ActionTypes['@announcement/ANNOUNCEMENTS_RESET'];
  public static create(payload: {}): AnnouncementReset {
    return Object.assign({}, new AnnouncementReset(payload));
  }
  constructor(public payload: {}) {}
}

export type AnnouncementActions =
  | GetAnnouncementRequest
  | GetAnnouncementRecieve
  | GetAnnouncementError
  | AnnouncementReset;
