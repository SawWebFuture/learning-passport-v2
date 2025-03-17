import { ActionTypes } from '../actionTypes';
import { AjaxError } from 'rxjs/ajax';
import { IContent, ExternalContentMetadata } from './models';
import { PostCourseForRegisterRequest } from '../../redux/course/actions';
import { AppRuntimeContext } from '../ui/models';

export class GetCourseContentRequest {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CONTENT_REQUEST'];
  public static create(payload: {
    courseId: number;
  }): GetCourseContentRequest {
    return Object.assign({}, new GetCourseContentRequest(payload));
  }
  constructor (public payload: {
    courseId: number;
  }) {}
}

export class GetCourseContentRecieve {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CONTENT_RECIEVE'];
  public static create(payload: {
    courseId: number;
    content: IContent;
  }): GetCourseContentRecieve {
    return Object.assign({}, new GetCourseContentRecieve(payload));
  }
  constructor (public payload: {
    courseId: number;
    content: IContent;
  }) {}
}

export class ResetActiveCourse {
  public readonly type = ActionTypes['@lesson/RESET_ACTIVE_COURSE'];
  public static create(payload: {}): ResetActiveCourse {
    return Object.assign({}, new ResetActiveCourse(payload));
  }
  constructor (public payload: {}) {}
}

export class GetCourseContentError {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CONTENT_ERROR'];
  public static create(payload: {
    courseId: number;
    error: AjaxError;
    appRuntimeContext: AppRuntimeContext
  }): GetCourseContentError | PostCourseForRegisterRequest {
    if (payload.error && payload.error.response && payload.error.response.ErrorCode &&
      (payload.error.response.ErrorCode === 1312 || payload.error.response.ErrorCode === 1313)) {
        return Object.assign({}, new PostCourseForRegisterRequest({courseId : payload.courseId}));
      } else {
        return Object.assign({}, new GetCourseContentError(payload));
      }
  }
  constructor (public payload: {
    courseId: number;
    error: AjaxError;
    appRuntimeContext: AppRuntimeContext
  }) {}
}

export class GetCourseContentClearError {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CONTENT_CLEAR_ERROR'];
  public static create(payload: {}): GetCourseContentClearError {
    return Object.assign({}, new GetCourseContentClearError(payload));
  }
  constructor (public payload: {}) {}
}

export class GetCacheCourseContentError {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CONTENT_CACHE_ERROR'];
  public static create(payload: {
    courseId: number;
    error: Error;
  }): GetCacheCourseContentError {
    return Object.assign({}, new GetCacheCourseContentError(payload));
  }
  constructor (public payload: {
    courseId: number;
    error: Error;
  }) {}
}

export class GetCourseContentCacheRecieve {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CONTENT_CACHE_RECIEVE'];
  public static create(payload: {
    courseId: number;
    content: IContent | undefined;
  }): GetCourseContentCacheRecieve {
    return Object.assign({}, new GetCourseContentCacheRecieve(payload));
  }
  constructor (public payload: {
    courseId: number;
    content: IContent | undefined;
  }) {}
}

export class SetCourseContentReload {
  public readonly type = ActionTypes['@lesson/SET_COURSE_CONTENT_RELOAD'];
  public static create(payload: {
    shouldReload: boolean
  }): SetCourseContentReload {
    return Object.assign({}, new SetCourseContentReload(payload));
  }
  constructor (public payload: {
    shouldReload: boolean
  }) { }
}

export class GetCourseCertificateRequest {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CERTIFICATE_REQUEST'];
  public static create(payload: {
    courseId: number,
    courseItemId: string | null,
  }): GetCourseCertificateRequest {
    return Object.assign({}, new GetCourseCertificateRequest(payload));
  }
  constructor (public payload: {
    courseId: number,
    courseItemId: string | null,
  }) { }
}

export class GetCourseCertificateReceive {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CERTIFICATE_RECEIVE'];
  public static create(payload: {
    certificateURL: string,
    courseId: number,
    courseItemId: string | null,
  }): GetCourseCertificateReceive {
    return Object.assign({}, new GetCourseCertificateReceive(payload));
  }
  constructor (public payload: {
    certificateURL: string,
    courseId: number,
    courseItemId: string | null,
  }) { }
}

export class GetCourseCertificateError {
  public readonly type = ActionTypes['@lesson/GET_COURSE_CERTIFICATE_ERROR'];
  public static create(payload: {
    error: Error,
  }): GetCourseCertificateError {
    return Object.assign({}, new GetCourseCertificateError(payload));
  }
  constructor (public payload: {
    error: Error,
  }) { }
}

export class SetCourseItemScormMetadata {
  public readonly type = ActionTypes['@lesson/SET_COURSEITEM_SCORM_PROGRESS'];
  public static create(payload: {
    data: ExternalContentMetadata,
    courseItemId: number
  }): SetCourseItemScormMetadata {
    return Object.assign({}, new SetCourseItemScormMetadata(payload));
  }
  constructor (public payload: {
    data: ExternalContentMetadata,
    courseItemId: number
  }) { }
}

export class SaveLessonProgressCheckpointRequest {
  public readonly type = ActionTypes['@lesson/SAVE_LESSON_PROGRESS_CHECKPOINT_REQUEST'];

  constructor(public payload: {
    courseId: number;
    lessonId: number;
    courseModuleProgress: any;
  }) { }

  public static create(payload: {
    courseId: number;
    lessonId: number;
    courseModuleProgress: any;
  }): { type: string; payload: any } {
    const { courseId, lessonId, courseModuleProgress } = payload;
    return {
      type: ActionTypes['@lesson/SAVE_LESSON_PROGRESS_CHECKPOINT_REQUEST'],
      payload: { courseId, lessonId, courseModuleProgress }
    };
  }
}

export class GetLessonSASTokenRequest {
  public readonly type = ActionTypes['@lesson/GET_LESSON_SAS_TOKEN_REQUEST'];
  public static create(payload: {
    lessonId: number;
    blobUrl: string
  }): GetLessonSASTokenRequest {
    return Object.assign({}, new GetLessonSASTokenRequest(payload));
  }
  constructor (public payload: {
    lessonId: number;
    blobUrl: string
  }) {}
}

export class GetLessonSASTokenRecieve {
  public readonly type = ActionTypes['@lesson/GET_LESSON_SAS_TOKEN_RECEIVE'];
  public static create(payload: {
    lessonId: number;
    blobUrl: string;
  }): GetLessonSASTokenRecieve {
    return Object.assign({}, new GetLessonSASTokenRecieve(payload));
  }
  constructor (public payload: {
    lessonId: number;
    blobUrl: string;
  }) {}
}

export class GetLessonSASTokenError {
  public readonly type = ActionTypes['@lesson/GET_LESSON_SAS_TOKEN_ERROR'];
  public static create(payload: {
    lessonId: number;
    error: AjaxError;
  }): GetLessonSASTokenError {
    return Object.assign({}, new GetLessonSASTokenError(payload));
  }
  constructor (public payload: {
    lessonId: number;
    error: AjaxError;
  }) {}
}

export type LessonActions =
    GetCourseContentRequest
  | GetCourseContentRecieve
  | GetCourseContentError
  | GetCourseContentClearError
  | GetCourseContentCacheRecieve
  | GetCacheCourseContentError
  | SetCourseContentReload
  | GetCourseCertificateRequest
  | GetCourseCertificateReceive
  | GetCourseCertificateError
  | SetCourseItemScormMetadata
  | ResetActiveCourse
  | SaveLessonProgressCheckpointRequest
  | GetLessonSASTokenRequest
  | GetLessonSASTokenRecieve
  | GetLessonSASTokenError;