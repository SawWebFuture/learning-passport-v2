import { ActionTypes } from '../actionTypes';
import { ILearningPath } from './models';
import { AjaxError } from 'rxjs/ajax';
import { AppRuntimeContext } from '../ui/models';

export class GetLearningPathCoursesRequest {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_REQUEST'];
  public static create(payload: {
    learningPathId: number;
  }): GetLearningPathCoursesRequest {
    return Object.assign({}, new GetLearningPathCoursesRequest(payload));
  }
  constructor (public payload: {
    learningPathId: number;
  }) {}
}

export class GetLearningPathCoursesRecieve {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_RECIEVE'];
  public static create(payload: ILearningPath): GetLearningPathCoursesRecieve {
    return Object.assign({}, new GetLearningPathCoursesRecieve(payload));
  }
  constructor(public payload: ILearningPath) {}
}

export class GetLearningPathCoursesCacheRecieve {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_CACHE_RECIEVE'];
  public static create(payload: ILearningPath | undefined): GetLearningPathCoursesCacheRecieve {
    return Object.assign({}, new GetLearningPathCoursesCacheRecieve(payload));
  }
  constructor(public payload: ILearningPath | undefined) { }
}

export class GetLearningPathCoursesError {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_ERROR'];
  public static create(payload: {
    learningPathId: number;
    error: AjaxError;
    appRuntimeContext: AppRuntimeContext;
  }): GetLearningPathCoursesError {
    return Object.assign({}, new GetLearningPathCoursesError(payload));
  }
  constructor(public payload: {
    learningPathId: number;
    error: AjaxError;
    appRuntimeContext: AppRuntimeContext;
  }) {}
}

export class GetLearningPathCoursesCacheError {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_CACHE_ERROR'];
  public static create(payload: {
    error: Error
  }): GetLearningPathCoursesCacheError {
    return Object.assign({}, new GetLearningPathCoursesCacheError(payload));
  }
  constructor(public payload: {
    error: Error
  }) { }
}

export class SetLearningPathLocation {
  public readonly type = ActionTypes['@learningpath/SET_LEARNINGPATH_LOCATION'];
  public static create(payload: {
    learningPathLocation: string
  }): SetLearningPathLocation {
    return Object.assign({}, new SetLearningPathLocation(payload));
  }
  constructor(public payload: {
    learningPathLocation: string
  }) {}
}

export class GetLearningPathCertificateRequest {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_CERTIFICATE_REQUEST'];
  public static create(payload: {
    learningPathId: number,
  }): GetLearningPathCertificateRequest {
    return Object.assign({}, new GetLearningPathCertificateRequest(payload));
  }
  constructor (public payload: {
    learningPathId: number,
  }) { }
}

export class GetLearningPathCertificateRecieve {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_CERTIFICATE_RECIEVE'];
  public static create(payload: {
    learningPathId: number,
    certificateURL: string,
  }): GetLearningPathCertificateRecieve {
    return Object.assign({}, new GetLearningPathCertificateRecieve(payload));
  }
  constructor(public payload: {
    learningPathId: number,
    certificateURL: string,
  }) { }
}

export class GetLearningPathCertificateError {
  public readonly type = ActionTypes['@learningpath/GET_LEARNINGPATH_CERTIFICATE_ERROR'];
  public static create(payload: {
    error: Error,
  }): GetLearningPathCertificateError {
    return Object.assign({}, new GetLearningPathCertificateError(payload));
  }
  constructor(public payload: {
    error: Error,
  }) { }
}

export type LearningPathActions =
    GetLearningPathCoursesRequest
  | GetLearningPathCoursesRecieve
  | GetLearningPathCoursesError
  | SetLearningPathLocation
  | GetLearningPathCoursesCacheRecieve
  | GetLearningPathCoursesCacheError
  | GetLearningPathCertificateRequest
  | GetLearningPathCertificateRecieve
  | GetLearningPathCertificateError;