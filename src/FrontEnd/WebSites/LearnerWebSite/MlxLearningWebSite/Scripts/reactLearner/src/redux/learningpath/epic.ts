import { ofType, ActionsObservable, combineEpics } from 'redux-observable';
import { mergeMap, map, catchError, ignoreElements, filter } from 'rxjs/operators';
import { ActionTypes } from '../actionTypes';
import { getLearningPathCoursesApi, getLearningPathCertificateApi } from '../../api';
import {
  GetLearningPathCoursesRequest,
  GetLearningPathCoursesRecieve,
  GetLearningPathCoursesError,
  GetLearningPathCoursesCacheRecieve,
  GetLearningPathCoursesCacheError,
  GetLearningPathCertificateRequest,
  GetLearningPathCertificateError,
  GetLearningPathCertificateRecieve,
} from './actions';
import { of } from 'rxjs';
import { ILearningPath } from '../learningpath/models';
import { AjaxError } from 'rxjs/ajax';
import { trackException } from '../../utils/AppInsightHelper';
import { getLearningPathFromOfflineStore, updateLearningPathCache } from '../../offline/learningPath/OfflineLearningPathManager';
import { DexieError } from 'dexie';
import { AppRuntimeContext } from '../ui/models';
import { GetAppRuntimeContext } from '../../utils/AppRuntimeContextHelper';

/**
 * Epic GetLearningPathCoursesRequest Api Request
 *
 * @param {ActionsObservable<GetLearningPathCoursesRequest>} action$
 */

const GetLearningPathCoursesEpic = (action$: ActionsObservable<GetLearningPathCoursesRequest>) => action$.pipe(
  ofType(ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_REQUEST']),
  mergeMap((action: GetLearningPathCoursesRequest) => 
    getLearningPathCoursesApi(action.payload.learningPathId).pipe(
      map((response: ILearningPath ) => GetLearningPathCoursesRecieve.create(response)),
      catchError((error: AjaxError) => {
        trackException(error, 'GET_LEARNINGPATH_COURSES_REQUEST');
        return of(
          GetLearningPathCoursesError.create({
            error: error,
            learningPathId: action.payload.learningPathId,
            appRuntimeContext: GetAppRuntimeContext(),
          })
        );
      })
    ),
  )
);

/**
 * Epic Get Learning Path from IndexedDB
 * 
 * @param {ActionsObservable<GetLearningPathCoursesError>} action$ 
 */
const GetLearningPathFromOfflineStoreEpic = (action$: ActionsObservable<GetLearningPathCoursesError>) => action$.pipe(
  ofType(ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_ERROR']),
  filter(() => GetAppRuntimeContext() === AppRuntimeContext.PWA),
  mergeMap((action: GetLearningPathCoursesError) =>
    getLearningPathFromOfflineStore(action.payload.learningPathId).pipe(
      map((response: ILearningPath | undefined ) => GetLearningPathCoursesCacheRecieve.create(response)),
      catchError((error: DexieError) => {
        trackException(error, 'GET_LEARNINGPATH_COURSES_CACHE_RECIEVE');
        return of(GetLearningPathCoursesCacheError.create({ error }));
      }),
    )
  )
);

/**
 * Epic Update Learning Path Courses in IndexedDB
 * 
 * @param {ActionsObservable<GetLearningPathCoursesRecieve>} action$ 
 */
const UpdateLearningPathCoursesCacheEpic = (action$: ActionsObservable<GetLearningPathCoursesRecieve>) => action$.pipe(
  ofType(ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_RECIEVE']),
  mergeMap((action: GetLearningPathCoursesRecieve) =>
    updateLearningPathCache(action.payload)
  ),
  ignoreElements()
);

/**
 * Epic Get learning path certificate URL
 * 
 * @param {ActionsObservable<GetLearningPathCertificateRequest>} action$
 */
const GetLearningPathCertificateEpic = (
  action$: ActionsObservable<GetLearningPathCertificateRequest>
) =>
  action$.pipe(
    ofType(ActionTypes["@learningpath/GET_LEARNINGPATH_CERTIFICATE_REQUEST"]),
    mergeMap((action: GetLearningPathCertificateRequest) =>
      getLearningPathCertificateApi(action.payload.learningPathId).pipe(
        map((response: string) =>
          GetLearningPathCertificateRecieve.create({
            certificateURL: response,
            learningPathId: action.payload.learningPathId,
          })
        ),
        catchError((error: AjaxError) => {
          trackException(error, 'GET_LEARNINGPATH_CERTIFICATE_ERROR');
          return of(GetLearningPathCertificateError.create({ error }));
        })
      )),
    ignoreElements() // No further action required currently. Remove this if response or error need to be processed further.
  );

export default combineEpics(
  GetLearningPathCoursesEpic,
  GetLearningPathFromOfflineStoreEpic,
  UpdateLearningPathCoursesCacheEpic,
  GetLearningPathCertificateEpic);