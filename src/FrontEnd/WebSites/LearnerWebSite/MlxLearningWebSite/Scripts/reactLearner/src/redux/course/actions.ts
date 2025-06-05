import { ActionTypes } from "../actionTypes";
import {
  ICourseModal,
  ICertificateState,
  ICourseRegisterState,
} from "./models";
import { AjaxError } from "rxjs/ajax";
import {
  IPostCourseModuleStatusRequest,
} from "../../api/models";
import { ICategory } from "../categories/models";
import { ILearningPath } from "../learningpath/models";
import { AppRuntimeContext } from "../ui/models";

export class GetMyCoursesRequest {
  public readonly type = ActionTypes["@course/GET_MY_COURSES_REQUEST"];
  public static create(payload: {}): GetMyCoursesRequest {
    return Object.assign({}, new GetMyCoursesRequest(payload));
  }
  constructor(public payload: {}) {}
}

export class GetMyCoursesRecieve {
  public readonly type = ActionTypes["@course/GET_MY_COURSES_RECIEVE"];
  public static create(payload: {
    categories: ICategory[];
    learningPaths: ILearningPath[];
    certificatesCount: number;
  }): GetMyCoursesRecieve {
    return Object.assign({}, new GetMyCoursesRecieve(payload));
  }
  constructor(
    public payload: {
      categories: ICategory[];
      learningPaths: ILearningPath[];
      certificatesCount: number;
    }
  ) {}
}

export class GetMyCoursesError {
  public readonly type = ActionTypes["@course/GET_MY_COURSES_ERROR"];
  public static create(payload: {
    error: AjaxError;
    appRuntimeContext: AppRuntimeContext;
  }): GetMyCoursesError {
    return Object.assign({}, new GetMyCoursesError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError;
      appRuntimeContext: AppRuntimeContext;
    }
  ) {}
}

export class GetCourseItemCompletionStatusCache {
  public readonly type =
    ActionTypes["@course/GET_COMPLETION_COURSE_ITEM_CACHE"];
  public static create(payload: {
    error: AjaxError;
    lessonId: number;
    request: IPostCourseModuleStatusRequest;
  }): GetCourseItemCompletionStatusCache {
    return Object.assign({}, new GetCourseItemCompletionStatusCache(payload));
  }
  constructor(
    public payload: {
      error: AjaxError;
      lessonId: number;
      request: IPostCourseModuleStatusRequest;
    }
  ) {}
}

export class GetMyCoursesCacheError {
  public readonly type = ActionTypes["@course/GET_MY_COURSES_CACHE_ERROR"];
  public static create(payload: { error: Error }): GetMyCoursesCacheError {
    return Object.assign({}, new GetMyCoursesCacheError(payload));
  }
  constructor(
    public payload: {
      error: Error;
    }
  ) {}
}

// course library action creators
export class GetAllCoursesRequest {
  public readonly type = ActionTypes["@course/GET_ALL_COURSES_REQUEST"];
  public static create(payload: {}): GetAllCoursesRequest {
    return Object.assign({}, new GetAllCoursesRequest(payload));
  }
  constructor(public payload: {}) {}
}

export class GetAllCoursesRecieve {
  public readonly type = ActionTypes["@course/GET_ALL_COURSES_RECIEVE"];
  public static create(payload: {
    categories: ICategory[];
    learningPaths: ILearningPath[];
  }): GetAllCoursesRecieve {
    return Object.assign({}, new GetAllCoursesRecieve(payload));
  }
  constructor(
    public payload: {
      categories: ICategory[];
      learningPaths: ILearningPath[];
    }
  ) {}
}

export class GetAllCoursesError {
  public readonly type = ActionTypes["@course/GET_ALL_COURSES_ERROR"];
  public static create(payload: { error: AjaxError }): GetAllCoursesError {
    return Object.assign({}, new GetAllCoursesError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError;
    }
  ) {}
}

export class GetAllCertificatesDetails {
  public readonly type = ActionTypes["@course/GET_ALL_CERTIFICATES_REQUEST"];
  public static create(payload: {}): GetAllCertificatesDetails {
    return Object.assign({}, new GetAllCertificatesDetails(payload));
  }
  constructor(public payload: {}) {}
}

export class GetAllCertificatesRecieve {
  public readonly type = ActionTypes["@course/GET_ALL_CERTIFICATES_RECIEVE"];
  public static create(payload: ICertificateState): GetAllCertificatesRecieve {
    return Object.assign({}, new GetAllCertificatesRecieve(payload));
  }
  constructor(public payload: ICertificateState) {}
}

export class GetAllCertificatesError {
  public readonly type = ActionTypes["@course/GET_ALL_CERTIFICATES_ERROR"];
  public static create(payload: { error: AjaxError }): GetAllCertificatesError {
    return Object.assign({}, new GetAllCertificatesError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError;
    }
  ) {}
}

// get course register modal actions
export class GetCourseModalRequest {
  public readonly type = ActionTypes["@course/GET_COURSE_MODAL_REQUEST"];
  public static create(
    payload: {
      courseId: number;
      courseItemId: number;
      checkRegistrationType?: boolean;
    } = { courseId: 0, courseItemId: 0, checkRegistrationType: false }
  ): GetCourseModalRequest {
    return Object.assign({}, new GetCourseModalRequest(payload));
  }
  constructor(
    public payload: {
      courseId: number;
      courseItemId: number;
      checkRegistrationType?: boolean;
    }
  ) {}
}

export class SetCourseModalRequest {
  public readonly type = ActionTypes["@course/SET_COURSE_MODAL_REQUEST"];
  public static create(payload: {}): SetCourseModalRequest {
    return Object.assign({}, new SetCourseModalRequest(payload));
  }
  constructor(public payload: {}) {}
}

export class GetCourseModalRecieve {
  public readonly type = ActionTypes["@course/GET_COURSE_MODAL_RECIEVE"];
  public static create(payload: {
    courseId: number;
    courseItem: ICourseModal;
    courseItemId:number;
  }): GetCourseModalRecieve {
    return Object.assign({}, new GetCourseModalRecieve(payload));
  }
  constructor(
    public payload: {
      courseId: number;
      courseItem: ICourseModal;
      courseItemId:number;
    }
  ) {}
}

export class GetCourseModalError {
  public readonly type = ActionTypes["@course/GET_COURSE_MODAL_ERROR"];
  public static create(payload: { error: AjaxError }): GetCourseModalError {
    return Object.assign({}, new GetCourseModalError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError;
    }
  ) {}
}

export class GetCourseModalClearError {
  public readonly type = ActionTypes["@course/GET_COURSE_MODAL_CLEAR_ERROR"];
  public static create(payload: {}): GetCourseModalClearError {
    return Object.assign({}, new GetCourseModalClearError(payload));
  }
  constructor(
    public payload: {}) {}
}

export class CloseRegisterModal {
  public readonly type = ActionTypes["@course/CLOSE_REGISTER_MODAL"];
  public static create(payload: {}): CloseRegisterModal {
    return Object.assign({}, new CloseRegisterModal(payload));
  }
  constructor(public payload: {}) {}
}

// Course for register actions
export class PostCourseForRegisterRequest {
  public readonly type =
    ActionTypes["@course/POST_COURSE_FOR_REGISTER_REQUEST"];
  public static create(
    payload: ICourseRegisterState
  ): PostCourseForRegisterRequest {
    return Object.assign({}, new PostCourseForRegisterRequest(payload));
  }
  constructor(public payload: ICourseRegisterState) {}
}

export class PostCourseForRegisterRecieve {
  public readonly type =
    ActionTypes["@course/POST_COURSE_FOR_REGISTER_RECIEVE"];
  public static create(payload: {
    courseId: number;
  }): PostCourseForRegisterRecieve {
    return Object.assign({}, new PostCourseForRegisterRecieve(payload));
  }
  constructor(
    public payload: {
      courseId: number;
    }
  ) {}
}

export class PostCourseForRegisterError {
  public readonly type = ActionTypes["@course/POST_COURSE_FOR_REGISTER_ERROR"];
  public static create(payload: {
    error: AjaxError;
  }): PostCourseForRegisterError {
    return Object.assign({}, new PostCourseForRegisterError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError;
    }
  ) {}
}

export class PostCourseModuleStatusRequest {
  public readonly type =
    ActionTypes["@course/POST_COURSE_MODULE_STATUS_REQUEST"];
  public static create(payload: {
    request: IPostCourseModuleStatusRequest;
    lessonId: number;
  }): PostCourseModuleStatusRequest {
    return Object.assign({}, new PostCourseModuleStatusRequest(payload));
  }
  constructor(
    public payload: {
      request: IPostCourseModuleStatusRequest;
      lessonId: number;
    }
  ) {}
}

export class CourseCompletionsStatusRequest {
  public readonly type = ActionTypes["@course/POST_COURSE_COMPLETION_STATUS"];
  public static create(payload: {
    courseId: number;
  }): CourseCompletionsStatusRequest {
    return Object.assign({}, new CourseCompletionsStatusRequest(payload));
  }
  constructor(
    public payload: {
      courseId: number;
    }
  ) {}
}

export class CourseCompletionsStatusRecieve {
  public readonly type =
    ActionTypes["@course/POST_COURSE_COMPLETION_STATUS_RECIEVE"];
  public static create(payload: {}): CourseCompletionsStatusRecieve {
    return Object.assign({}, new CourseCompletionsStatusRecieve(payload));
  }
  constructor(public payload: {}) {}
}

export class PostCourseModuleStatusRecieve {
  public readonly type =
    ActionTypes["@course/POST_COURSE_MODULE_STATUS_RECIEVE"];
  public static create(payload: {
    lessonId: number;
    request: IPostCourseModuleStatusRequest;
  }): PostCourseModuleStatusRecieve {
    return Object.assign({}, new PostCourseModuleStatusRecieve(payload));
  }
  constructor(
    public payload: {
      lessonId: number;
      request: IPostCourseModuleStatusRequest;
    }
  ) {}
}

export class PostCourseModuleStatusError {
  public readonly type = ActionTypes["@course/POST_COURSE_MODULE_STATUS_ERROR"];
  public static create(payload: {
    error: AjaxError | string;
  }): PostCourseModuleStatusError {
    return Object.assign({}, new PostCourseModuleStatusError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError | string;
    }
  ) {}
}

export class CourseCompletionStatusError {
  public readonly type = ActionTypes["@course/POST_COURSE_MODULE_STATUS_ERROR"];
  public static create(payload: {
    error: AjaxError | string;
  }): CourseCompletionStatusError {
    return Object.assign({}, new CourseCompletionStatusError(payload));
  }
  constructor(
    public payload: {
      error: AjaxError | string;

    }
  ) {}
}

export class GetMyCoursesCacheRequest {
  public readonly type = ActionTypes["@course/GET_MY_COURSES_CACHE_REQUEST"];
  public static create(payload: {}): GetMyCoursesCacheRequest {
    return Object.assign({}, new GetMyCoursesCacheRequest(payload));
  }
  constructor(public payload: {}) {}
}

export class GetMyCoursesCacheRecieve {
  public readonly type = ActionTypes["@course/GET_MY_COURSES_CACHE_RECIEVE"];
  public static create(payload: {
    categories: ICategory[];
    learningPaths: ILearningPath[];
  }): GetMyCoursesCacheRecieve {
    return Object.assign({}, new GetMyCoursesCacheRecieve(payload));
  }
  constructor(
    public payload: {
      categories: ICategory[];
      learningPaths: ILearningPath[];
    }
  ) {}
}

export class AddOfflineDownloadingCourseId {
  public readonly type = ActionTypes["@course/ADD_COURSE_ID_FOR_LOADING_INPROGRESS"];
  public static create(payload: {
    courseId: string;
  }): AddOfflineDownloadingCourseId {
    return Object.assign({}, new AddOfflineDownloadingCourseId(payload));
  }
  constructor(
    public payload: {
      courseId: string;
    }
  ) {}
}

export class DeleteOfflineDownloadingCourseId {
  public readonly type = ActionTypes["@course/DELETE_COURSE_ID_FOR_LOADING_COMPLETED"];
  public static create(payload: {
    courseId: string;
  }): DeleteOfflineDownloadingCourseId {
    return Object.assign({}, new DeleteOfflineDownloadingCourseId(payload));
  }
  constructor(
    public payload: {
      courseId: string;
    }
  ) {}
}

export type CourseActions =
  | GetMyCoursesRequest
  | GetMyCoursesRecieve
  | GetMyCoursesError
  | GetAllCoursesRequest
  | GetAllCoursesRecieve
  | GetAllCoursesError
  | GetAllCertificatesDetails
  | GetAllCertificatesRecieve
  | GetAllCertificatesError
  | GetCourseModalRequest
  | SetCourseModalRequest
  | GetCourseModalRecieve
  | GetCourseModalError
  | GetCourseModalClearError
  | CloseRegisterModal
  | PostCourseForRegisterRequest
  | PostCourseForRegisterRecieve
  | PostCourseForRegisterError
  | PostCourseModuleStatusRequest
  | PostCourseModuleStatusRecieve
  | PostCourseModuleStatusError
  | GetMyCoursesCacheRequest
  | GetMyCoursesCacheRecieve
  | GetMyCoursesCacheError
  | AddOfflineDownloadingCourseId
  | GetCourseItemCompletionStatusCache
  | DeleteOfflineDownloadingCourseId;
