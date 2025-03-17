import { ActionsObservable, ofType, combineEpics, StateObservable } from 'redux-observable';
import { ActionTypes } from '../actionTypes';
import {
  GetLessonForumsRequest,
  GetLessonForumsRecieve,
  GetLessonForumsError,
  PostLessonForumsRequest,
  PostLessonForumsRecieve,
  PostLessonForumsError
} from
 './actions';
import { getForumsApi, postForumsApi } from '../../api';
import { map, catchError, mergeMap } from 'rxjs/operators';
import { of } from 'rxjs';
import { IForum } from './model';
import { AjaxError } from 'rxjs/ajax';
import { IAppState } from '../models';
import { trackException } from '../../utils/AppInsightHelper';

const GetForumsEpic = ($action: ActionsObservable<GetLessonForumsRequest>) => $action.pipe(
  ofType(ActionTypes['@forum/GET_FORUMS_REQUEST']),
  mergeMap((action: GetLessonForumsRequest) =>
  getForumsApi(action.payload.lessonId).pipe(
      map((response: IForum[]) => GetLessonForumsRecieve.create({
        forums: response,
        lessonId: action.payload.lessonId
      })),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_FORUMS_REQUEST');
        return of(GetLessonForumsError.create({ error }))
      })
    )
  )
);

const PostForumEpic = ($action: ActionsObservable<PostLessonForumsRequest>, state: StateObservable<IAppState>) => $action.pipe(
  ofType(ActionTypes['@forum/POST_FORUMS_REQUEST']),
  mergeMap((action: PostLessonForumsRequest) =>
    postForumsApi(action.payload.req ,action.payload.lessonId).pipe(
        map((response: IForum) => PostLessonForumsRecieve.create({
          lessonId: action.payload.lessonId,
          message: {
            ...response,
            isOpened: false,
            threadPosts: []
          }
        })),
        catchError((error: AjaxError) => {
          trackException(error);
          return of(PostLessonForumsError.create({ error }))
        })
      )
    )
);

export default combineEpics(GetForumsEpic, PostForumEpic );
