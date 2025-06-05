import { ofType, combineEpics, ActionsObservable } from "redux-observable";
import {
  mergeMap,
  map,
  catchError,
  ignoreElements,
  filter,
} from "rxjs/operators";
import { DexieError } from "dexie";
import { ActionTypes } from "../actionTypes";
import {
  getMyCoursesApi,
  getAllCoursesApi,
  getAllCertificatesApi,
  getModalRegisterApi,
  getRegisterForCourseApi,
  PostCourseModuleStatusApi,
  CourseCompleteProgressApi,
} from "../../api";
import {
  GetMyCoursesRecieve,
  GetMyCoursesError,
  GetAllCoursesRecieve,
  GetAllCoursesError,
  GetAllCertificatesRecieve,
  GetAllCertificatesError,
  GetCourseModalRequest,
  GetCourseModalRecieve,
  GetCourseModalError,
  PostCourseForRegisterRequest,
  PostCourseForRegisterError,
  PostCourseModuleStatusRequest,
  PostCourseModuleStatusRecieve,
  PostCourseModuleStatusError,
  GetMyCoursesRequest,
  PostCourseForRegisterRecieve,
  GetAllCoursesRequest,
  CourseCompletionsStatusRequest,
  CourseCompletionsStatusRecieve,
  CourseCompletionStatusError,
  CourseActions,
  GetMyCoursesCacheRecieve,
  GetMyCoursesCacheError,
  GetCourseItemCompletionStatusCache,
} from "./actions";
import { of } from "rxjs";
import { AppActions } from "../models";
import { ICategory } from "../categories/models";
import { ILearningPath } from "../learningpath/models";
import { ICourseModal, ICertificateState } from "./models";
import { AjaxError } from "rxjs/ajax";
import {
  IPostCourseModuleStatusResponse,
  IPostCourseModuleItem,
} from "../../api/models";
import { trackException } from "../../utils/AppInsightHelper";
import {
  getMyCoursesFromOfflineStore,
  updateMyCoursesCache,
  updateCourseItemCompletionStatusCache,
} from "../../offline/course/OfflineCourseManager";
import { AppRuntimeContext } from "../ui/models";
import { GetAppRuntimeContext } from "../../utils/AppRuntimeContextHelper";
import { ShowAppMenuPanel } from "../ui/actions";

/**
 * Epic GetMyCourses Api Request
 *
 * @param {ActionsObservable<AppActions>} action$
 */
const GetMyCoursesEpic = (action$: ActionsObservable<AppActions>) =>
  action$.pipe(
    ofType(ActionTypes["@course/GET_MY_COURSES_REQUEST"]),
    mergeMap(() =>
      getMyCoursesApi().pipe(
        map(
          (response: {
            Categories: ICategory[];
            LearningPaths: ILearningPath[];
            certificatesCount: number;
          }) =>
            GetMyCoursesRecieve.create({
              categories: response.Categories || [],
              learningPaths: response.LearningPaths || [],
              certificatesCount: response.certificatesCount || 0,
            })
        ),
        catchError((error: AjaxError) => {
          trackException(error, "GET_MY_COURSES_REQUEST");
          return of(
            GetMyCoursesError.create({
              error,
              appRuntimeContext: GetAppRuntimeContext(),
            })
          );
        })
      )
    )
  );

const GetMyCoursesFromOfflineEpic = (
  action$: ActionsObservable<GetMyCoursesError>
) =>
  action$.pipe(
    ofType(ActionTypes["@course/GET_MY_COURSES_ERROR"]),
    filter(() => GetAppRuntimeContext() === AppRuntimeContext.PWA),
    mergeMap(() =>
      getMyCoursesFromOfflineStore().pipe(
        map(
          (response: {
            Categories: ICategory[];
            LearningPaths: ILearningPath[];
          }) =>
            GetMyCoursesCacheRecieve.create({
              categories: response.Categories || [],
              learningPaths: response.LearningPaths || [],
            })
        ),
        catchError((error: DexieError) => {
          trackException(error, "GET_MY_COURSES_CACHE_RECEIVE");
          return of(GetMyCoursesCacheError.create({ error }));
        })
      )
    )
  );

/**
 * Epic Update MyCourses in IndexedDB
 *
 * @param {ActionsObservable<GetMyCoursesRecieve>} action$
 */
const UpdateMyCoursesCacheEpic = (
  action$: ActionsObservable<GetMyCoursesRecieve>
) =>
  action$.pipe(
    ofType(ActionTypes["@course/GET_MY_COURSES_RECIEVE"]),
    mergeMap((action: GetMyCoursesRecieve) =>
      updateMyCoursesCache(
        action.payload.categories,
        action.payload.learningPaths
      )
    ),
    ignoreElements()
  );

/**
 * Epic GetAllCourses Api Request
 *
 * @param {ActionsObservable<AppActions>} action$
 */
const GetAllCoursesEpic = (action$: ActionsObservable<CourseActions>) =>
  action$.pipe(
    ofType(ActionTypes["@course/GET_ALL_COURSES_REQUEST"]),
    mergeMap(() =>
      getAllCoursesApi().pipe(
        map(
          (response: {
            Categories: ICategory[];
            LearningPaths: ILearningPath[];
          }) =>
            GetAllCoursesRecieve.create({
              categories: response.Categories || [],
              learningPaths: response.LearningPaths || [],
            })
        ),
        catchError((error: AjaxError) => {
          trackException(error, "GET_ALL_COURSES_REQUEST");
          return of(GetAllCoursesError.create({ error }));
        })
      )
    )
  );

/**
 * Epic GetAllCertificates Api Request
 *
 * @param {ActionsObservable<AppActions>} action$
 */
const GetAllCertificatesEpic = (action$: ActionsObservable<CourseActions>) =>
  action$.pipe(
    ofType(ActionTypes["@course/GET_ALL_CERTIFICATES_REQUEST"]),
    mergeMap(() =>
      getAllCertificatesApi().pipe(
        map((response: ICertificateState) =>
          GetAllCertificatesRecieve.create({ ...response })
        ),
        catchError((error: AjaxError) => {
          trackException(error, "GET_ALL_CERTIFICATES_ERROR");
          return of(GetAllCertificatesError.create({ error }));
        })
      )
    )
  );

// get course modal Epic
const GetModalRegisterEpic = (
  action$: ActionsObservable<GetCourseModalRequest>
) =>
  action$.pipe(
    ofType(ActionTypes["@course/GET_COURSE_MODAL_REQUEST"]),
    mergeMap((action: GetCourseModalRequest) =>
      getModalRegisterApi(action.payload.courseId).pipe(
        map((response: ICourseModal) => {
          if (action.payload.checkRegistrationType && response.CourseRegistrationFlow !== "SelfSignup") {
            throw new Error("Invalid registration type");
          }
          return GetCourseModalRecieve.create({
            courseItem: response,
            courseId: action.payload.courseId,
            courseItemId: action.payload.courseItemId,
          });
        }),
        catchError((error: AjaxError | Error) => {
          if (error instanceof Error) {
            return of(
              GetCourseModalError.create({
                error: { response: { message: error.message } } as any,
              })
            );
          }
          trackException(error, "GET_COURSE_MODAL_REQUEST");
          return of(GetCourseModalError.create({ error }));
        })
      )
    )
  );

// Register for course Epic
const GetCourseForRegisterEpic = (
  action$: ActionsObservable<PostCourseForRegisterRequest>
) =>
  action$.pipe(
    ofType(ActionTypes["@course/POST_COURSE_FOR_REGISTER_REQUEST"]),
    mergeMap((action: PostCourseForRegisterRequest) =>
      getRegisterForCourseApi(action.payload.courseId).pipe(
        mergeMap(() => {
          if (action.payload.ImportContentType === 1) {
            window.open(action.payload.ImportContentURL, "_blank");
          } else {
            ShowAppMenuPanel.create({id: undefined})
            // window.location.assign(
            //   `#/course/${action.payload.courseId}/item/null`
            // );
            window.location.reload();
          }
          return of(
            PostCourseForRegisterRecieve.create({
              courseId: action.payload.courseId,
            }),
            GetMyCoursesRequest.create({}),
            GetAllCoursesRequest.create({}),
            action.payload.ImportContentType === 1 &&
              CourseCompletionsStatusRequest.create({
                courseId: action.payload.courseId,
              })
          );
        }),
        catchError((error: AjaxError) => {
          trackException(error, "POST_COURSE_FOR_REGISTER_REQUEST");
          return of(PostCourseForRegisterError.create({ error }));
        })
      )
    )
  );

const PostCourseModuleStatus = (
  action$: ActionsObservable<PostCourseModuleStatusRequest>
) =>
  action$.pipe(
    ofType(ActionTypes["@course/POST_COURSE_MODULE_STATUS_REQUEST"]),
    mergeMap((action: PostCourseModuleStatusRequest) =>
      PostCourseModuleStatusApi(action.payload.request).pipe(
        map((response: IPostCourseModuleStatusResponse) => {
          let errorFlag = false;
          response.updateCourseModuleStatus.forEach(
            (update: IPostCourseModuleItem) => {
              if (update.Status !== "Success") {
                errorFlag = true;
              }
            }
          );
          return !errorFlag
            ? PostCourseModuleStatusRecieve.create({
                request: action.payload.request,
                lessonId: action.payload.lessonId,
              })
            : PostCourseModuleStatusError.create({ error: "Error" });
        }),
        catchError((error: AjaxError) => {
          trackException(error, "@course/GET_COMPLETION_COURSE_ITEM_CACHE");
          return of(
            GetCourseItemCompletionStatusCache.create({
              error,
              request: action.payload.request,
              lessonId: action.payload.lessonId,
            })
          );
        })
      )
    )
  );

const UpdateCourseItemCompletionEpic = (
  action$: ActionsObservable<GetCourseItemCompletionStatusCache>
) =>
  action$.pipe(
    ofType(ActionTypes["@course/GET_COMPLETION_COURSE_ITEM_CACHE"]),
    mergeMap((action: GetCourseItemCompletionStatusCache) =>
      updateCourseItemCompletionStatusCache(action.payload.lessonId).pipe(
        map(() => {
          if (action.payload.error.status) {
            return PostCourseModuleStatusError.create({
              error: action.payload.error,
            });
          }
          return PostCourseModuleStatusRecieve.create({
            request: action.payload.request,
            lessonId: action.payload.lessonId,
          });
        }),
        catchError((error: AjaxError) => {
          trackException(error, "POST_COURSE_MODULE_STATUS_REQUEST");
          return of(PostCourseModuleStatusError.create({ error }));
        })
      )
    )
  );

const CourseCompletionStatus = (
  action$: ActionsObservable<CourseCompletionsStatusRequest>
) =>
  action$.pipe(
    ofType(ActionTypes["@course/POST_COURSE_COMPLETION_STATUS"]),
    mergeMap((action: CourseCompletionsStatusRequest) =>
      CourseCompleteProgressApi(action.payload.courseId).pipe(
        map((response: any) => {
          return CourseCompletionsStatusRecieve.create({});
        }),
        catchError((error: AjaxError) => {
          trackException(error, "POST_COURSE_COMPLETION_STATUS");
          return of(CourseCompletionStatusError.create({ error }));
        })
      )
    )
  );

export default combineEpics(
  GetMyCoursesEpic,
  GetMyCoursesFromOfflineEpic,
  GetAllCoursesEpic,
  GetAllCertificatesEpic,
  GetModalRegisterEpic,
  GetCourseForRegisterEpic,
  PostCourseModuleStatus,
  CourseCompletionStatus,
  UpdateMyCoursesCacheEpic,
  UpdateCourseItemCompletionEpic
);
