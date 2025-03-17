import { ajax, AjaxResponse } from 'rxjs/ajax';
import { map } from 'rxjs/operators';
import { apiConstants } from '../config/apiConstants';
import { Observable } from 'rxjs';
import {
  IPostQuizAnswersBody,
  IProfileResponse,
  IProfilePicResponse,
  IPostCourseModuleStatusRequest,
  IPostCourseModuleStatusResponse,
  INotificationStatusUpdate,
  IGetNotificationsResponse,
  IForumPostRequest,
  IGetQuizDataResponse,
  IUserRoleResponse
} from './models';
import { IProfileData, IOptionParam, ISearchOptionsParam, IGetProfileDetailsParam } from '../redux/profile/models';
import { INotification } from '../redux/notification/model';
import { ParseForumToTree } from '../utils/ParseForumsToTree';
import { IForum } from '../redux/forum/model';
import { QuizType } from '../redux/lesson/models';
import { store } from '../index';
import { GetAppRuntimeContext } from '../utils/AppRuntimeContextHelper';
import { IUserPasswords } from '../redux/user/models';
import { StudyBuddyBotRequest } from '../redux/course/models';
import { SetLocalStorageItem, LocalStorageKeys } from '../utils/localStorageHelper';

const commonHeaders = {
  'Content-Type': 'application/json; charset=utf-8'
};

const applicationContextHeader = () => ({
  'x-application-context': GetAppRuntimeContext()
});

const validationHeaders = {
  'RequestVerificationToken': GetUserInfo().authToken
};

const fetchLanguageHeaders = () => ({
  'accept-language': store.getState().user.currentLanguage,
});

export /**
 * Get My Courses Api Service
 *
 * @returns {Observable<any>}
 */
const getMyCoursesApi = (): Observable<any> => {
  return ajax.get(apiConstants.getMyCourses, {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get Course Content Api Service
 *
 * @param {number} courseId
 * @returns {Observable<any>}
 */
const getCourseContent = (courseId: number): Observable<any> => {
  return ajax.get(apiConstants.getCourseContent(courseId), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get All Courses Api Service
 *
 * @returns {Observable<any>}
 */
const getAllCoursesApi = (): Observable<any> => {
  return ajax.get(apiConstants.getAllCourses, {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get All Certificates Api Service
 *
 * @returns {Observable<any>}
 */
const getAllCertificatesApi = (): Observable<any> => {
  return ajax.get(apiConstants.getAllCertificates, {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export const getModalRegisterApi = (courseId: number): Observable<any> => {
  return ajax.get(apiConstants.getCourseModal(courseId), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Register for course Post API.
 *
 * @param {number} courseId
 * @returns {Observable<any>}
 */
const getRegisterForCourseApi = (courseId: number): Observable<any> => {
  return ajax({
    url: apiConstants.postRegisterCourse(courseId),
    method: 'POST',
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders()
    }
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Post Course Module Status Reqeust API.
 *
 * @param {IPostCourseModuleStatusRequest} request
 * @returns {Observable<IPostCourseModuleStatusResponse>}
 */
const PostCourseModuleStatusApi = (request: IPostCourseModuleStatusRequest): Observable<IPostCourseModuleStatusResponse> =>  {
  return ajax({
    url: apiConstants.postCourseModuleStatus,
    method: 'PUT',
    body: JSON.stringify(request),
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders(),
      ...applicationContextHeader()
    }
  }).pipe(
    map((response: AjaxResponse) => response.response)
  );
};

export /**
 * Ms Learn Course Completion Status API.
 */
const CourseCompleteProgressApi = (id: number): Observable<any> =>  {
  return ajax({
    url: apiConstants.courseCompleteProgress(id),
    method: 'POST',
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders()
    }
  }).pipe(
    map((response: AjaxResponse) => response.response)
  );
};

export /**
 * Post Quiz Answers Request API.
 *
 * @param {IPostQuizAnswersBody} body
 * @returns {Observable<any>}
 */
const postQuizAnswersApi = (body: IPostQuizAnswersBody): Observable<any> => {
  return ajax({
    url: apiConstants.postQuizAnswers(body.quizId),
    method: 'POST',
    body: JSON.stringify(body),
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders(),
      ...applicationContextHeader()
    }
  }).pipe(
    map((response: AjaxResponse) => response.response)
  );
};

export /**
 * Get Profile Options API
 *
 * @param {IOptionParam} IOptionParam
 * @param {IGetProfileDetailsParam} params
 * @returns {Observable<IProfileResponse>}
 */
const getProfileOptionsApi = ({ nextPage, mappingId }: IOptionParam, { OrganizationId }: IGetProfileDetailsParam) => {
  return ajax.get(apiConstants.getProfileOptions(OrganizationId, mappingId, nextPage), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get Profile Options search API
 *
 * @returns {Observable<IProfileResponse>}
 */
const getProfileOptionsSearchApi = ({ searchTerm, mappingId, resultCount, associationValue }: ISearchOptionsParam, { OrganizationId }: IGetProfileDetailsParam) => {
  return ajax.get(apiConstants.getProfileSearchOptions(OrganizationId, mappingId, searchTerm, resultCount, associationValue), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get Profile API
 *
 * @param {IGetProfileDetailsParam} params
 * @returns {Observable<IProfileResponse>}
 */
const getProfileApi = ({ OrganizationId, Id }: IGetProfileDetailsParam): Observable<IProfileResponse> => {
  return ajax.get(apiConstants.getProfile(OrganizationId, Id), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * PUT Profile API
 *
 * @param {IProfileData} fieldobject
 * @param {IGetProfileDetailsParam} params
 * @returns
 */
const putProfileApi = (fieldobject: IProfileData, { OrganizationId, Id }: IGetProfileDetailsParam): Observable<any> => {
  const fieldsObj = JSON.stringify(fieldobject.ProfileFields);
  return ajax({
    url: apiConstants.getProfile(OrganizationId, Id),
    method: 'POST',
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders()
    },
    body: fieldsObj
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export
/**
 * GET User Role API
 *
 */
const getUserRoleApi = (): Observable<IUserRoleResponse> => {
  return ajax.get(apiConstants.getUserRole, {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * POST Profile Picture Request
 *
 * @param {FormData} data
 * @returns {Observable<IProfilePicResponse>}
 */
const ProfilePictureApi = (data: FormData): Observable<IProfilePicResponse> => {
  return ajax({
    url: apiConstants.postProfilePicture,
    method: 'POST',
    headers: {
      ...validationHeaders,
      ...fetchLanguageHeaders()
    },
    body: data,
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get Search Results API
 *
 * @param {string} searchTerm
 * @returns
 */
const getSearchResultsApi = (searchTerm: string) => {
  return ajax.get(apiConstants.getSearchResult(searchTerm), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get Notifications API
 *
 * @param {string} searchTerm
 * @returns
 */
const getNotificationApi = (
  pagingUrl: string | undefined,
  adminNotificationOnly: boolean,
  retrieveOnlyAnnouncements: boolean
): Observable<IGetNotificationsResponse> => {
  let reqUrl = `${apiConstants.getNotification}`;
  if(pagingUrl === '' && retrieveOnlyAnnouncements) {
    reqUrl += `?adminNotificationOnly=false&retrieveOnlyAnnouncements=${retrieveOnlyAnnouncements}`;
  }
  if (pagingUrl) {
    reqUrl += pagingUrl;
  }
  return ajax({
    url: reqUrl,
    method: 'GET',
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders()
      }
  }).pipe(
    map((response: AjaxResponse) => {
      let Notifications = [];
      let NextPageEntity = undefined;
      let TotalUnreadNotifications = undefined;
      if (response.status === 200 && response.response) {
        Notifications = response.response.Notifications.map(
          (item: INotification) => ({
            ...item,
            DetailsJSON: JSON.parse(String(item.DetailsJSON))
          })
        );
        NextPageEntity = response.response.NextPageEntity ? response.response.NextPageEntity : undefined;
        TotalUnreadNotifications = response.response.TotalUnreadNotifications ? response.response.TotalUnreadNotifications : undefined;
      }
      return {
        ...response.response,
        Notifications: Notifications,
        NextPageEntity: NextPageEntity,
        TotalUnreadNotifications: TotalUnreadNotifications
      };
    })
  );
};

export /**
* Put Notifications API
*
* @param {string} searchTerm
* @returns
*/
const putNotificationUpdateApi = (notificationArray: INotification[]): Observable<INotificationStatusUpdate[]> => {
    return ajax({
      url: apiConstants.putNotificationUpdate,
      method: 'PUT',
      headers: {
        ...commonHeaders,
        ...validationHeaders,
        ...fetchLanguageHeaders()
        },
      body: JSON.stringify({'NotificationList': notificationArray })
    }).pipe(
      map((response: AjaxResponse) => response.response),
    );
};

export /**
* Get Forums API
*
* @param {number} courseId
* @returns {Observable<IForum[]>}
*/
const getForumsApi = (courseId: number): Observable<IForum[]> => {
  return ajax.get(apiConstants.getLessonForums(courseId), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => ParseForumToTree(response.response)),
  );
};

export /**
* Post Forum Message API
*
* @param {IForumPostRequest} req
* @param {number} lessonId
* @returns {Observable<IForum>}
*/
const postForumsApi = (req: IForumPostRequest, lessonId: number): Observable<IForum> => {
  return ajax({
    url: apiConstants.postLessonForums(lessonId),
    method: 'POST',
    body:  JSON.stringify(req),
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders()
    }}).pipe(
      map((response: AjaxResponse) => response.response),
    );
};

export /**
 * Get Quiz Data API
 *
 * @param {string} quizId
 * @returns {Observable<IGetQuizDataResponse>}
 */
const getQuizDataApi = (quizId: string): Observable<IGetQuizDataResponse> => {
  return ajax({
    url: apiConstants.getQuizData(quizId),
    method: 'GET',
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders()
      }
  }).pipe(
    map((response: AjaxResponse) => response.response),
    map((result: IGetQuizDataResponse) => ({
      m_Item1: {
        ...result.m_Item1,
        QuizType: result.m_Item1.QuizType === 0 ? QuizType.Practice : QuizType.Exam
      },
      m_Item2: result.m_Item2
    }))
  );
};

export /**
 * Get Learning Path Courses Api Service
 *
 * @param {number} learningPathId
 * @returns {Observable<any>}
 */
const getLearningPathCoursesApi = (learningPathId: number): Observable<any> => {
  return ajax.get(apiConstants.getLearningPathCourses(learningPathId), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};

export /**
 * Get Course Certificate Api Service
 *
 * @param {number} courseId
 * @returns {Observable<any>}
 */
const getCourseCertificateApi = (courseId: number): Observable<any> => {
  return ajax.get(apiConstants.getCourseCertificate(courseId), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) =>  response.response),
  );
};

/**
 * updated user password
 * @returns {Observable<any>}
 */
 export const updateUserPasswordApi = (data: IUserPasswords): Observable<any> =>  {
  return ajax({
    url: apiConstants.updateOfflineUserPassword,
    body: JSON.stringify(data),
    method: 'POST',
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders()
    }
  }).pipe(
    map((response: AjaxResponse) => response.response)
  );
};

export /**
 * Get Learning Path Certificate Api Service
 *
 * @param {number} learningPathId
 * @returns {Observable<any>}
 */
const getLearningPathCertificateApi = (learningPathId: number): Observable<any> => {
  return ajax.get(apiConstants.getLearningPathCertificate(learningPathId), {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) =>  response.response),
  );
};

export /**
 * Update video duration progress for a specific lesson.
 *
 * @param {number} courseId - The identifier of the course.
 * @param {number} lessonId - The identifier of the lesson.
 * @param {CourseModuleProgress} courseModuleProgress - Latest progress checkpoint.
 * @returns {Observable<any>} - An Observable representing the result of the update operation.
 */
const saveLessonProgressCheckpointApi = (courseId: number, lessonId: number, courseModuleProgress: any): Observable<any> => {
  const url = apiConstants.saveLessonProgressCheckpoint(courseId, lessonId);
  return ajax({
    url: url,
    method: 'PUT',
    body: JSON.stringify(courseModuleProgress),
    headers: {
      ...commonHeaders,
      ...validationHeaders,
      ...fetchLanguageHeaders(),
      ...applicationContextHeader()
    }
  }).pipe(
    map((response: AjaxResponse) => response.response)
  );
};

export /**
 * Get Answer for Study Buddy AI Bot.
 * 
 * @param {StudyBuddyBotRequest} botRequest     
 * @returns {Promise<any>}
 */
const GetAnswerForStudyBuddyBotApiPromise = (studyBuddyLearnerBotRequest: StudyBuddyBotRequest, courseId: number): Promise<any> => {
  const headers: HeadersInit = {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders(),
    'accept-language': 'en-US'
  };

  return new Promise((resolve, reject) => {
    fetch(apiConstants.getAnswerForStudyBuddyBot(courseId), {
      method: "POST",
      body: JSON.stringify(studyBuddyLearnerBotRequest),
      headers: headers
    })
      .then(response => {
        return response.json();
      })
      .then(data => resolve(data))
      .catch(error => reject(error));
  });
};

export /**
 * Application logs API.
 * 
* @param {any} emittedMetrics
* @returns
 */
const emitAppLogs = (emittedMetrics : any) => {
  ajax({
    url: apiConstants.putEmittedLogs,
    method: 'POST',
    body: emittedMetrics,
    headers: {
      'Content-Type': 'application/json; charset=utf-8',
      'RequestVerificationToken': GetUserInfo().authToken
    },
  }).subscribe((res) => {
    if(res.status == 200) {
      SetLocalStorageItem(LocalStorageKeys.EmittedMetrics,'')
    }
  })
};

/**
 * phoneAuthMigration - get whether phone number exists in records
 * @returns {Promise<any>}
 */
export const DoesPhoneNumberMatched = (data: string): Promise<any> =>  {
   
  return new Promise((resolve, reject) => {
    fetch(apiConstants.getUserDetails , {
      method: "POST",
      body: JSON.stringify(data),
      headers: {
        ...commonHeaders,
        ...validationHeaders
      }
    })
      .then(response => {
        return response;
      })
      .then(data=> resolve(data))
      .catch(error => {
        return reject(error)
      });
  });
  
};

/**
 * phoneAuthMigration - request OTP
 * @returns {Promise<any>}
 */
export const requestOTP = (data: any): Promise<any> =>  {
  return new Promise((resolve, reject) => {
    fetch(apiConstants.getOTP, {
      method: "POST",
      body: JSON.stringify(data),
      headers: {
        ...commonHeaders,
        ...validationHeaders
      }
    })
      .then(response => {
        return response;
      })
      .then(data => resolve(data))
      .catch(error => {
        reject(error)
      });
  });
};

/**
 * phoneAuthMigration - validate OTP
 * @returns {Promise<any>}
 */
export const validateOTP = (data: any): Promise<any> =>  {
  return new Promise((resolve, reject) => {
    fetch(apiConstants.validateOTP, {
      method: "POST",
      body: new URLSearchParams(data),
      headers: {
        ...validationHeaders,
        'Content-Type': 'application/x-www-form-urlencoded'
      }
    })
      .then(response => {
        return response;
      })
      .then(data => resolve(data))
      .catch(error => {
        reject(error)
      });
  });
};

/**
 * phoneAuthMigration - send user auth migration
 * @returns {Promise<any>}
 */
export const sendMigrationRequest = (data: any): Promise<any> =>  {
   
  return new Promise((resolve, reject) => {
    fetch(apiConstants.sendAuthMigrationRequest, {
      method: "POST",
      body: JSON.stringify(data),
      headers: {
        ...commonHeaders,
        ...validationHeaders
      }
    })
      .then(response => {
        return response;
      })
      .then(data=> resolve(data))
      .catch(error => {
        return reject(error)
      });
  });
  
};

export /**
 * Get Lesson SAS Token request
 *
 * @param {number} lessonId
 * @param {string} blobLink
 * @returns {Observable<any>}
 */
const getLessonSASToken = (lessonId: number, blobUrl: string): Observable<any> => {
  return ajax.post(apiConstants.getLessonSASToken(lessonId), {blobUrl}, {
    ...commonHeaders,
    ...validationHeaders,
    ...fetchLanguageHeaders()
  }).pipe(
    map((response: AjaxResponse) => response.response),
  );
};
