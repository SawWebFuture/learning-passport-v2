import { ICourseState, ICourseDownloadProgress } from "./models";
import { ActionTypes } from "../actionTypes";
import { AppActions } from "../models";
import { ParseCourseMap } from "../../utils/ParseCourseMap";
import { AppRuntimeContext } from "../ui/models";

const initial: ICourseState = {
  courses: {},
  allCourses: {},
  offlineDownloadingCourses: {},
  allCourseRequest: {
    loading: false,
    completed: false,
    error: undefined,
  },
  certificateDetails: {
    courseCertificates: [],
    learningPathCertificates: [],
  },
  isCertificatesLoaded: false,
  certifcateError: false,
  myCoursesRequest: {
    loading: false,
    completed: false,
    error: undefined,
  },
  myCoursesCacheRequest: {
    loading: false,
  },
  searchResults: {
    courses: [],
    lessons: [],
    searchTerm: "",
    loading: false,
    error: undefined,
  },
  myCoursesItemsCacheRequest: {
    error: undefined,
    lessonId: 0,
    request: {
      courseModuleStatus: [],
    },
  },
  modalInfo: {
    courseModal: undefined,
    courseId: 0,
    courseItemId:0,
    loading: false,
    opened: false,
  },
  error: undefined,
  showCourseRegistrationModal: false
};

const courseReducer = (state: ICourseState = initial, action: AppActions) => {
  switch (action.type) {
    case ActionTypes["@course/GET_MY_COURSES_REQUEST"]:
      return {
        ...state,
        myCoursesRequest: {
          ...state.myCoursesRequest,
          loading: true,
        },
        myCoursesCacheRequest: {
          ...state.myCoursesCacheRequest,
          loading: true,
        },
        courses: {},
      };
    case ActionTypes["@course/GET_MY_COURSES_RECIEVE"]:
      return {
        ...state,
        myCoursesRequest: {
          ...state.myCoursesRequest,
          loading: false,
          completed: true,
          error: undefined,
        },
        myCoursesCacheRequest: {
          ...state.myCoursesCacheRequest,
          loading: false,
        },
        courses: {
          ...ParseCourseMap(action.payload.categories),
        },
      };

    case ActionTypes["@course/GET_MY_COURSES_CACHE_RECIEVE"]:
      if (
        !action.payload.categories.length &&
        !action.payload.learningPaths.length
      ) {
        return {
          ...state,
          myCoursesCacheRequest: {
            ...state.myCoursesCacheRequest,
            loading: state.myCoursesRequest.error
              ? false
              : state.myCoursesRequest.loading,
            isResponseEmpty: true,
          },
        };
      }

      return {
        ...state,
        myCoursesRequest: {
          ...state.myCoursesRequest,
          loading: false,
          completed: true,
        },
        myCoursesCacheRequest: {
          ...state.myCoursesCacheRequest,
          loading: false,
          error: undefined,
          isResponseEmpty: false,
        },
        courses: {
          ...ParseCourseMap(action.payload.categories),
        },
      };
    case ActionTypes["@course/GET_MY_COURSES_ERROR"]:
      return {
        ...state,
        myCoursesRequest: {
          ...state.myCoursesRequest,
          completed: true,
          error: action.payload.error,
          loading:
            action.payload.appRuntimeContext === AppRuntimeContext.PWA
              ? state.myCoursesCacheRequest.error ||
                state.myCoursesCacheRequest.isResponseEmpty
                ? false
                : state.myCoursesCacheRequest.loading
              : false,
        },
      };
    case ActionTypes["@course/GET_COMPLETION_COURSE_ITEM_CACHE"]:
      return {
        ...state,
        myCoursesItemsCacheRequest: {
          error: action.payload.error,
          request: action.payload.request,
          lessonId: action.payload.lessonId,
        },
      };
    case ActionTypes["@course/GET_MY_COURSES_CACHE_ERROR"]:
      return {
        ...state,
        myCoursesCacheRequest: {
          ...state.myCoursesCacheRequest,
          loading: state.myCoursesRequest.error
            ? false
            : state.myCoursesRequest.loading,
          error: action.payload.error,
        },
      };
    case ActionTypes["@course/GET_ALL_COURSES_REQUEST"]:
      return {
        ...state,
        allCourseRequest: {
          ...state.myCoursesRequest,
          loading: true,
        },
      };
    case ActionTypes["@course/GET_ALL_CERTIFICATES_RECIEVE"]:
      return {
        ...state,
        certificateDetails: action.payload,
        isCertificatesLoaded: true,
      };
    case ActionTypes["@course/GET_ALL_CERTIFICATES_ERROR"]:
      return {
        ...state,
        certificateDetails: {
          courseCertificates: [],
          learningPathCertificates: [],
        },
        isCertificatesLoaded: false,
        certifcateError: true,
      };
    case ActionTypes["@course/GET_ALL_COURSES_RECIEVE"]:
      return {
        ...state,
        allCourseRequest: {
          ...state.myCoursesRequest,
          loading: false,
          completed: true,
          error: undefined,
        },
        allCourses: {
          ...state.allCourses,
          ...ParseCourseMap(action.payload.categories),
        },
      };
    case ActionTypes["@course/GET_ALL_COURSES_ERROR"]:
      return {
        ...state,
        allCourseRequest: {
          ...state.myCoursesRequest,
          loading: false,
          completed: true,
          error: action.payload.error,
        },
      };
    case ActionTypes["@course/GET_COURSE_MODAL_REQUEST"]:
      return {
        ...state,
        modalInfo: {
          ...state.modalInfo,
          courseModal: undefined,
          courseId: 0,
          courseItemId: 0,
          opened: true,
          loading: true,
        },
        showCourseRegistrationModal: false,
      };
    case ActionTypes["@course/SET_COURSE_MODAL_REQUEST"]:
      return {
        ...state,
        showCourseRegistrationModal: true,
      };
    case ActionTypes["@course/GET_COURSE_MODAL_ERROR"]:
      return {
        ...state,
        error: action.payload.error,
        modalInfo: {
          ...state.modalInfo,
          opened: false,
          loading: false,
        },
      };
    case ActionTypes["@course/GET_COURSE_MODAL_CLEAR_ERROR"]:
      return {
        ...state,
        error: undefined,
      };
    case ActionTypes["@course/GET_COURSE_MODAL_RECIEVE"]:
      return {
        ...state,
        modalInfo: {
          ...state.modalInfo,
          courseModal: action.payload.courseItem,
          courseId: action.payload.courseId,
          courseItemId: action.payload.courseItemId,
          opened: true,
          loading: false,
        },
      };
    case ActionTypes["@course/CLOSE_REGISTER_MODAL"]:
      return {
        ...state,
        modalInfo: {
          ...state.modalInfo,
          opened: false,
        },
      };
    case ActionTypes["@course/ADD_COURSE_ID_FOR_LOADING_INPROGRESS"]:
      return {
        ...state,
        offlineDownloadingCourses: {
          ...state.offlineDownloadingCourses,
          [action.payload.courseId]: true,
        } as ICourseDownloadProgress,
      };
    case ActionTypes["@course/DELETE_COURSE_ID_FOR_LOADING_COMPLETED"]:
      const offlineDownloadingCourses: ICourseDownloadProgress = {
        ...state.offlineDownloadingCourses,
      };
      delete offlineDownloadingCourses[action.payload.courseId];
      return {
        ...state,
        offlineDownloadingCourses: {
          ...(offlineDownloadingCourses as ICourseDownloadProgress),
        },
      };
    default:
      return state;
  }
};

export default courseReducer;
