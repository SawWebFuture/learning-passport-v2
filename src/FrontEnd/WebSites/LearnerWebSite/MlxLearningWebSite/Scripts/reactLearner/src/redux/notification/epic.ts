import { ActionsObservable, ofType, combineEpics } from 'redux-observable';
import { ActionTypes } from '../actionTypes';
import {
  GetNotificationRequest,
  GetNotificationRecieve,
  GetNotificationError,
  PutUpdateNotificationRequest,
  PutUpdateNotificationRecieve,
  PutUpdateNotificationError
} from './actions';
import { getNotificationApi, putNotificationUpdateApi } from '../../api';
import { map, catchError, mergeMap } from 'rxjs/operators';
import { of } from 'rxjs';
import { IGetNotificationsResponse, INotificationStatusUpdate } from '../../api/models';
import { AjaxError } from 'rxjs/ajax';
import { trackException } from '../../utils/AppInsightHelper';

const GetNotificationEpic = ($action: ActionsObservable<GetNotificationRequest>) => $action.pipe(
  ofType(ActionTypes['@notification/GET_NOTIFICATIONS_REQUEST']),
  mergeMap((action: GetNotificationRequest) =>
    getNotificationApi(action.payload.pagingUrl, action.payload.adminNotificationOnly, action.payload.retrieveOnlyAnnouncements).pipe(
      map((response: IGetNotificationsResponse | undefined) =>  response && GetNotificationRecieve.create({ response })),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_NOTIFICATIONS_REQUEST');
        return of(GetNotificationError.create(error))
      })
    )
  )
);

// Notification update Epic
const PutNotificationUpdateEpic = (action$: ActionsObservable<PutUpdateNotificationRequest>) => action$.pipe(
  ofType(ActionTypes['@notification/PUT_NOTIFICATIONS_UPDATE_REQUEST']),
  mergeMap((action: PutUpdateNotificationRequest) =>
  putNotificationUpdateApi(action.payload.notificationArray).pipe(
          map((response: INotificationStatusUpdate[]) => PutUpdateNotificationRecieve.create({ updates: response })),
          catchError((error: AjaxError) => {
            trackException(error, 'PUT_NOTIFICATIONS_UPDATE_REQUEST');
            return of(PutUpdateNotificationError.create({ error }))
          })
      )
  )
);

export default combineEpics(GetNotificationEpic, PutNotificationUpdateEpic);