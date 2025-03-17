import { ActionsObservable, ofType, combineEpics } from 'redux-observable';
import { ActionTypes } from '../actionTypes';
import {
  GetAnnouncementRequest,
  GetAnnouncementRecieve,
  GetAnnouncementError
} from './actions';
import { getNotificationApi } from '../../api';
import { map, catchError, mergeMap } from 'rxjs/operators';
import { of } from 'rxjs';
import { IGetNotificationsResponse } from '../../api/models';
import { AjaxError } from 'rxjs/ajax';
import { trackException } from '../../utils/AppInsightHelper';

const GetAnnouncementEpic = ($action: ActionsObservable<GetAnnouncementRequest>) => $action.pipe(
  ofType(ActionTypes['@announcement/GET_ANNOUNCEMENTS_REQUEST']),
  mergeMap((action: GetAnnouncementRequest) =>
  getNotificationApi(action.payload.pagingUrl, action.payload.adminNotificationOnly, action.payload.retrieveOnlyAnnouncements).pipe(
      map((response: IGetNotificationsResponse | undefined) => response && GetAnnouncementRecieve.create({ response })),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_ANNOUNCEMENTS_REQUEST');
        return of(GetAnnouncementError.create(error))
      })
    )
  )
);

export default combineEpics(GetAnnouncementEpic);