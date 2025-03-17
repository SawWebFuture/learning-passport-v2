import { ActionTypes } from '../actionTypes';
import { IGetNotificationsResponse, INotificationStatusUpdate } from '../../api/models';
import { AjaxError } from 'rxjs/ajax';
import { INotification } from './model';

export class GetNotificationRequest {
  public readonly type = ActionTypes['@notification/GET_NOTIFICATIONS_REQUEST'];
  public static create(payload: {
    pagingUrl: string,
    adminNotificationOnly: boolean,
    retrieveOnlyAnnouncements: boolean
  }): GetNotificationRequest {
    return Object.assign({}, new GetNotificationRequest(payload));
  }
  constructor(public payload: {
    pagingUrl: string;
    adminNotificationOnly: boolean,
    retrieveOnlyAnnouncements: boolean
  }) {}
}

export class GetNotificationRecieve {
  public readonly type = ActionTypes['@notification/GET_NOTIFICATIONS_RECIEVE'];
  public static create(payload: {
    response: IGetNotificationsResponse;
  }): GetNotificationRecieve {
    return Object.assign({}, new GetNotificationRecieve(payload));
  }
  constructor(public payload: {
    response: IGetNotificationsResponse;
  }) {}
}

export class GetNotificationError {
  public readonly type = ActionTypes['@notification/GET_NOTIFICATIONS_ERROR'];
  public static create(payload: AjaxError): GetNotificationError {
    return Object.assign({}, new GetNotificationError(payload));
  }
  constructor(public payload: AjaxError) {}
}

export class PutUpdateNotificationRequest {
  public readonly type = ActionTypes['@notification/PUT_NOTIFICATIONS_UPDATE_REQUEST'];
  public static create(payload: {notificationArray: INotification[];}): PutUpdateNotificationRequest {
    return Object.assign({}, new PutUpdateNotificationRequest(payload));
  }
  constructor(public payload: {
    notificationArray: INotification[];
  }) {}
}

export class PutUpdateNotificationRecieve {
  public readonly type = ActionTypes['@notification/PUT_NOTIFICATIONS_UPDATE_RECIEVE'];
  public static create(payload: {
    updates: INotificationStatusUpdate[]
  }): PutUpdateNotificationRecieve {
    return Object.assign({}, new PutUpdateNotificationRecieve(payload));
  }
  constructor(public payload: {
    updates: INotificationStatusUpdate[]
  }) {}
}

export class PutUpdateNotificationError {
  public readonly type = ActionTypes['@notification/PUT_NOTIFICATIONS_UPDATE_ERROR'];
  public static create(payload: {
    error: AjaxError;
  }): PutUpdateNotificationError {
    return Object.assign({}, new PutUpdateNotificationError(payload));
  }
  constructor(public payload: {
    error: AjaxError;
  }) {}
}

export class NotificationReset {
  public readonly type = ActionTypes['@notification/NOTIFICATIONS_RESET'];
  public static create(payload: {}): NotificationReset {
    return Object.assign({}, new NotificationReset(payload));
  }
  constructor(public payload: {}) {}
}

export type NotificationActions =
  | GetNotificationRequest
  | GetNotificationRecieve
  | GetNotificationError
  | PutUpdateNotificationRequest
  | PutUpdateNotificationRecieve
  | PutUpdateNotificationError
  | NotificationReset;
