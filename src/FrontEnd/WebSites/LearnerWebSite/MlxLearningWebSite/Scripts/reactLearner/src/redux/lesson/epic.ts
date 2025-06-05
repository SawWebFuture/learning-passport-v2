import { ofType, ActionsObservable, combineEpics } from 'redux-observable';
import { DexieError } from 'dexie';
import { ActionTypes } from '../actionTypes';
import { mergeMap, map, catchError, ignoreElements, filter } from 'rxjs/operators';
import { getCourseContent, getCourseCertificateApi, saveLessonProgressCheckpointApi, getLessonSASToken } from '../../api';
import { GetCourseContentRequest, GetCourseContentRecieve, GetCourseContentError, GetCourseContentCacheRecieve, GetCacheCourseContentError, GetCourseCertificateRequest, GetCourseCertificateReceive, GetCourseCertificateError, SaveLessonProgressCheckpointRequest, GetLessonSASTokenRequest, GetLessonSASTokenRecieve, GetLessonSASTokenError } from './actions';
import { AjaxError } from 'rxjs/ajax';
import { Observable, of } from 'rxjs';
import { IContent } from './models';
import { trackException } from '../../utils/AppInsightHelper';
import { getCourseContentFromOfflineStore, updateCourseContentCache, updateCourseCertificateCache } from '../../offline/lesson/OfflineLessonManager';
import { AppRuntimeContext } from '../ui/models';
import { GetAppRuntimeContext } from '../../utils/AppRuntimeContextHelper';
import { GetCourseModalRequest, SetCourseModalRequest } from '../course/actions';

/**
 * Epic GetCourseContent Request
 *
 * @param {ActionsObservable<AppActions>} action$
 */
const GetCourseContentEpic = (action$: ActionsObservable<GetCourseContentRequest>) => action$.pipe(
    ofType(ActionTypes['@lesson/GET_COURSE_CONTENT_REQUEST']),
    mergeMap((action: GetCourseContentRequest) =>
    getCourseContent(action.payload.courseId).pipe(
      map((response: IContent) => GetCourseContentRecieve.create({
        content: response,
        courseId: action.payload.courseId
      })),
      catchError((error: AjaxError): Observable<GetCourseContentError | GetCourseModalRequest | SetCourseModalRequest> => {
        trackException(error, 'GET_COURSE_CONTENT_REQUEST');
        
        if (error.response?.error?.code === "Forbidden") {
          if (action.payload.isUserRegistered) {
            return of(GetCourseModalRequest.create({
              courseId: action.payload.courseId,
              courseItemId: 0,
              checkRegistrationType: true,
            }));
          }
          return of(SetCourseModalRequest.create({}));
        }
        
        return of(
          GetCourseContentError.create({
            error,
            courseId: action.payload.courseId,
            isUserRegistered: action.payload.isUserRegistered,
            appRuntimeContext: GetAppRuntimeContext(),
          })
        );
      })
    )
  )
);

const GetCourseContentFromOfflineStoreEpic = (action$: ActionsObservable<GetCourseContentError>) => action$.pipe(
  ofType(ActionTypes['@lesson/GET_COURSE_CONTENT_ERROR']),
  filter(() => GetAppRuntimeContext() === AppRuntimeContext.PWA),
  mergeMap((action: GetCourseContentError) =>
    getCourseContentFromOfflineStore(action.payload.courseId).pipe(
      map((response: IContent | undefined) => GetCourseContentCacheRecieve.create({ 
        content: response,
        courseId: action.payload.courseId, 
      })),
      catchError((error: DexieError) => {
        trackException(error, 'GET_COURSE_CONTENT_CACHE_RECIEVE');
        return of(GetCacheCourseContentError.create({ error: error, courseId: action.payload.courseId }));
      })
    )
  )
);

/**
 * Epic Update Course content in IndexedDB
 * 
 * @param {ActionsObservable<GetCourseContentRecieve>} action$ 
 */
const UpdateCourseContentCacheEpic = (action$: ActionsObservable<GetCourseContentRecieve>) => action$.pipe(
  ofType(ActionTypes['@lesson/GET_COURSE_CONTENT_RECIEVE']),
  mergeMap((action: GetCourseContentRecieve) => (
    updateCourseContentCache(action.payload.courseId, action.payload.content)
  )),
  ignoreElements()
);

/**
 * Epic Get course certificate URL
 * 
 * @param {ActionsObservable<GetCourseCertificateRequest>} action$
 */
const GetCourseCertificateEpic = (
  action$: ActionsObservable<GetCourseCertificateRequest>
) =>
  action$.pipe(
    ofType(ActionTypes["@lesson/GET_COURSE_CERTIFICATE_REQUEST"]),
    mergeMap((action: GetCourseCertificateRequest) =>
      getCourseCertificateApi(action.payload.courseId).pipe(
        map((response: string) =>
          GetCourseCertificateReceive.create({
            certificateURL: response,
            courseId: action.payload.courseId,
            courseItemId: action.payload.courseItemId,
          })
        ),
        catchError((error: AjaxError) => {
          trackException(error, "GET_COURSE_CERTIFICATE_REQUEST");
          return of(GetCourseCertificateError.create({ error: error }));
        })
      )
    )
  );

/**
 * Epic Update course certificate URL
 * 
 * @param {ActionsObservable<GetCourseCertificateReceive>} action$
 */
const UpdateCourseCertificateEpic = (
  action$: ActionsObservable<GetCourseCertificateReceive>
) =>
  action$.pipe(
    ofType(ActionTypes["@lesson/GET_COURSE_CERTIFICATE_RECEIVE"]),
    mergeMap((action: GetCourseCertificateReceive) =>
      updateCourseCertificateCache(
        action.payload.courseId,
        action.payload.certificateURL
      )
    ),
    ignoreElements()
  );

  /**
   * Epic save lesson progress status
   * 
   * @param {ActionsObservable<SaveLessonProgressCheckpointRequest>} action$
   */
  const SaveLessonProgressCheckpointEpic = (
  action$: ActionsObservable<SaveLessonProgressCheckpointRequest>) =>
  action$.pipe(
    ofType(ActionTypes["@lesson/SAVE_LESSON_PROGRESS_CHECKPOINT_REQUEST"]),
    mergeMap((action: SaveLessonProgressCheckpointRequest) =>
      saveLessonProgressCheckpointApi(
        action.payload.courseId, action.payload.lessonId, action.payload.courseModuleProgress
      )
    ),
    ignoreElements()
  );

  /**
 * Epic GetCourseContent Request
 *
 * @param {ActionsObservable<AppActions>} action$
 */
const GetLessonSASTokenEpic = (action$: ActionsObservable<GetLessonSASTokenRequest>) => action$.pipe(
  ofType(ActionTypes['@lesson/GET_LESSON_SAS_TOKEN_REQUEST']),
  mergeMap((action: GetLessonSASTokenRequest) =>
    getLessonSASToken(action.payload.lessonId, action.payload.blobUrl).pipe(
      map((response: {
        BlobUrl: string
      }) => GetLessonSASTokenRecieve.create({ blobUrl: response.BlobUrl, lessonId: action.payload.lessonId})),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_LESSON_SAS_TOKEN_ERROR');
        return of(
          GetLessonSASTokenError.create({
            error,
            lessonId: action.payload.lessonId
          })
        );
      })
    )
  )
);

export default combineEpics(
  GetCourseContentEpic,
  GetCourseContentFromOfflineStoreEpic,
  UpdateCourseContentCacheEpic,
  GetCourseCertificateEpic,
  UpdateCourseCertificateEpic,
  SaveLessonProgressCheckpointEpic,
  GetLessonSASTokenEpic
);