import { ILearningPath, ILearningPathState } from './models';
import { ActionTypes } from '../actionTypes';
import { AppActions } from '../models';
import { AppRuntimeContext } from '../ui/models';

const initialLearningPathData: ILearningPath = {
  completionPercentage: 0,
  description: '',
  name: '',
  priority: '',
  id: -1,
  isOrderRestrictionEnabled: false,
  logo: '',
  certificateStatus: 0,
}

const initial: ILearningPathState = {
  learningPathData: initialLearningPathData,
  learningPathCoursesRequest: {
    loading: false,
    completed: false,
    error: undefined
  },
   learningPathCoursesCacheRequest: {
     loading: false
   },
  learningPathLocation: ''
};

const learningPathReducer = (state: ILearningPathState = initial, action: AppActions): ILearningPathState => {
  switch (action.type) {
    case ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_REQUEST']:
      return {
        ...state,
        learningPathData: initialLearningPathData,
        learningPathCoursesRequest: {
          ...state.learningPathCoursesRequest,
          loading: true
        },
         learningPathCoursesCacheRequest: {
           loading: true
         },
      };
    case ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_RECIEVE']:
      return {
        ...state,
        learningPathCoursesRequest: {
          ...state.learningPathCoursesRequest,
          loading: false,
          completed: true,
          error: undefined
        },
         learningPathCoursesCacheRequest: {
           loading: false
         },
        learningPathData: action.payload
      };
    case ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_CACHE_RECIEVE']:
      if (!(action.payload && action.payload.courses)) {
        return {
          ...state,
          learningPathCoursesCacheRequest: {
            ...state.learningPathCoursesCacheRequest,
            loading: state.learningPathCoursesRequest.error
              ? false
              : state.learningPathCoursesRequest.loading,
            isResponseEmpty: true
          },
          learningPathData: initialLearningPathData
        };
      }
      return {
        ...state,
        learningPathData: action.payload,
        learningPathCoursesRequest: {
          ...state.learningPathCoursesRequest,
          completed: true,
          loading: false,
        },
         learningPathCoursesCacheRequest: {
           ...state.learningPathCoursesCacheRequest,
           error: undefined,
           loading: false,
           isResponseEmpty: false
         }
      };
    case ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_ERROR']:
      return {
        ...state,
        learningPathCoursesRequest: {
          ...state.learningPathCoursesRequest,
          completed: true,
          loading: action.payload.appRuntimeContext === AppRuntimeContext.PWA ?
            (state.learningPathCoursesCacheRequest.error ||
            state.learningPathCoursesCacheRequest.isResponseEmpty
              ? false
              : state.learningPathCoursesCacheRequest.loading) : false,
          error: action.payload.error,
        },
      };
    case ActionTypes['@learningpath/GET_LEARNINGPATH_COURSES_CACHE_ERROR']:
      return {
        ...state,
        learningPathCoursesCacheRequest: {
          ...state.learningPathCoursesCacheRequest,
          loading: state.learningPathCoursesRequest.error
            ? false
            : state.learningPathCoursesRequest.loading,
          error: action.payload.error,
        },
      };
    case ActionTypes['@learningpath/SET_LEARNINGPATH_LOCATION']:
      return {
        ...state,
        learningPathLocation: action.payload.learningPathLocation
      };
    default:
      return state;
  }
};

export default learningPathReducer;
