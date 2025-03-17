import { ILessonState, IQuizItem, IQuizData, ILessonMapObject, ICertificateItem, ILessonItem, ILessonData } from './models';
import { ActionTypes } from '../actionTypes';
import { AppActions } from '../models';
import { ParseLessonMapObject } from '../../utils/ParseLessonMapObject';
import { AppRuntimeContext } from '../ui/models';

const initial: ILessonState = {
  error: undefined,
  complete: false,
  loading: false,
  cacheLoading: false,
  isCacheEmpty: false,
  courseContent: {},
  lessons: {},
  courseStatusUpdateRequest: {
    loading: false,
    completed: false,
    error: undefined
  },
  courseName: '',
  courseDescription: '',
  learningFlowType: true,
  feedbackFormUrl: "",
  shouldReloadCourseContent: true,
  currentCourseId: 0,
  contentLanguage: "",
  courseImage: "",
  isCertificateEnabled: false,
  parentCourseId: 0
};

const lessonReducer = (state: ILessonState = initial, action: AppActions): ILessonState => {
  switch (action.type) {
    case ActionTypes['@lesson/GET_COURSE_CONTENT_REQUEST']:
      return {
        ...state,
        complete: false,
        error: undefined,
        loading: true,
        cacheLoading: true,
        courseContent: {},
        lessons: {},
        courseName: '',
        courseDescription: ''
      };
    case ActionTypes['@lesson/GET_COURSE_CONTENT_RECIEVE']:
      const { courseName, learningFlowType, sortOrder, lessons, feedbackFormUrl, courseDescription } = ParseLessonMapObject(action.payload.content, action.payload.courseId);
      const {
        ContentLanguage = '',
        CourseImage = '',
        IsCertificateEnabled = false,
      } = action.payload.content;
      return{
        ...state,
        complete: true,
        error: undefined,
        loading: false,
        cacheLoading: false,
        courseContent: {
          ...state.courseContent,
          [action.payload.courseId]: sortOrder
        },
        lessons: {
          ...state.lessons,
          ...lessons
        },
        courseName: courseName,
        courseDescription: courseDescription,
        learningFlowType: learningFlowType,
        feedbackFormUrl: feedbackFormUrl,
        shouldReloadCourseContent: true,
        currentCourseId: action.payload.courseId,
        contentLanguage: ContentLanguage,
        courseImage: CourseImage,
        isCertificateEnabled: IsCertificateEnabled,
        parentCourseId: action.payload.courseId
      };
    case ActionTypes['@lesson/RESET_ACTIVE_COURSE']:
      return {
        ...state,
        currentCourseId: 0
      };
    case ActionTypes['@lesson/GET_COURSE_CONTENT_CACHE_RECIEVE']:
      let lessonMap: ILessonMapObject;
      if (action.payload.content) {
        lessonMap = ParseLessonMapObject(action.payload.content, action.payload.courseId);
      }
      else {
        return {
          ...state,
          cacheLoading: state.error ? false : state.loading,
          isCacheEmpty: true,
        };
      }
      
      return {
        ...state,
        complete: true,
        loading: false,
        cacheLoading: false,
        cacheError: undefined,
        isCacheEmpty: false,
        courseContent: {
          ...state.courseContent,
          [action.payload.courseId]: lessonMap.sortOrder
        },
        lessons: {
          ...state.lessons,
          ...lessonMap.lessons
        },
        courseName: lessonMap.courseName,
        courseDescription: lessonMap.courseDescription,
        learningFlowType: lessonMap.learningFlowType,
        feedbackFormUrl: lessonMap.feedbackFormUrl
      };
    case ActionTypes['@lesson/GET_COURSE_CONTENT_ERROR']:
      return {
        ...state,
        complete: true,
        error: action.payload.error,
        loading: action.payload.appRuntimeContext === AppRuntimeContext.PWA ? 
          (state.cacheError || 
          state.isCacheEmpty 
            ? false 
            : state.cacheLoading) : false
      };
    case ActionTypes['@lesson/GET_COURSE_CONTENT_CACHE_ERROR']:
      return {
        ...state,
        cacheLoading: state.error ? false : state.loading,
        cacheError: action.payload.error,
      };
    case ActionTypes['@lesson/GET_COURSE_CONTENT_CLEAR_ERROR']:
      return {
        ...state,
        error: undefined
      };
    case ActionTypes['@course/POST_COURSE_MODULE_STATUS_RECIEVE']:
      const lessonId = action.payload.lessonId;
      return {
        ...state,
        lessons: {
          ...state.lessons,
          [lessonId]: {
            ...state.lessons[lessonId],
            CompletionPercentage: action.payload.request.courseModuleStatus[0].status === 'completed' ? 100 : 0
          }
        }
      };
    case ActionTypes['@course/POST_COURSE_MODULE_STATUS_ERROR']:  // Not handling this on UI as this is not User Actionable
      return {
        ...state,
        courseStatusUpdateRequest: {
          ...state.courseStatusUpdateRequest,
          loading: false,
          completed: true,
          error: action.payload.error
        }
      };
    case ActionTypes['@quiz/POST_QUIZ_ANSWERS_RECIEVE']:
      const quizId = action.payload.lessonId;
      const quiz = state.lessons[quizId] as IQuizItem;
      return {
        ...state,
        lessons: {
          ...state.lessons,
          [quizId]: {
            ...quiz,
            CompletionPercentage: action.payload.isCompleted ? 100 : state.lessons[quizId].CompletionPercentage,
            Data: {
              ...state.lessons[quizId].Data,
              QuizData: {
                ...quiz.Data.QuizData,
                NumOfUserAttempts: quiz.Data.QuizData.NumOfUserAttempts + 1
              }
            } as IQuizData
          }
        },
      };
    case ActionTypes['@lesson/SET_COURSE_CONTENT_RELOAD']:
      return {
        ...state,
        shouldReloadCourseContent: action.payload.shouldReload
      };
    case ActionTypes['@lesson/GET_COURSE_CERTIFICATE_REQUEST']:
      return {
        ...state,
        loading: true,
      };
    case ActionTypes['@lesson/GET_COURSE_CERTIFICATE_RECEIVE']:
      const { certificateURL, courseItemId } = action.payload;
      return {
        ...state,
        loading: false,
        lessons: {
          ...state.lessons,
          ...(courseItemId) && {
            [courseItemId]: {
              ...state.lessons[courseItemId],
              Data: {
                ...state.lessons[courseItemId].Data,
                URL: certificateURL,
              }
            } as ICertificateItem
          }
        }
      };
    case ActionTypes['@lesson/GET_COURSE_CERTIFICATE_ERROR']:
      return {
        ...state,
        loading: false,
      };
    case ActionTypes['@lesson/SET_COURSEITEM_SCORM_PROGRESS']:
      const { data, courseItemId: scormLessonId } = action.payload;
      return {
        ...state,
        lessons: {
          ...state.lessons,
          [scormLessonId]: {
            ...state.lessons[scormLessonId],
            ParsedMetadata: data
          } as ILessonItem
        }
      }
    case ActionTypes['@lesson/GET_LESSON_SAS_TOKEN_RECEIVE']:
      const { blobUrl, lessonId: tokenLessonId } = action.payload;
      const tokenCourseItemId = Object.keys(state.lessons).find(key => (state.lessons[key].Data as ILessonData).Id === tokenLessonId)
      const PlaybackSASToken = `?${blobUrl.split('?')?.[1]}`;

      return {
        ...state,
        lessons: {
          ...state.lessons,
          [tokenCourseItemId!]: {
            ...state.lessons[tokenCourseItemId!],
            Data: {
              ...state.lessons[tokenCourseItemId!].Data,
              PlaybackSASToken
            } as ILessonData
          } as ILessonItem
        }
      }
    case ActionTypes['@lesson/GET_LESSON_SAS_TOKEN_ERROR']:
      const { lessonId: errorLessonId, error } = action.payload;
      const errorCourseItemId = Object.keys(state.lessons).find(key => (state.lessons[key].Data as ILessonData).Id === errorLessonId) as string

      return {
        ...state,
        lessons: {
          ...state.lessons,
          [errorCourseItemId]: {
            ...state.lessons[errorCourseItemId],
            Data: {
              ...state.lessons[errorCourseItemId].Data,
              PlaybackSASToken: "",
              PlaybackSASTokenError: error
            } as ILessonData
          } as ILessonItem
        }
      }
    default:
      return state;
  }
};

export default lessonReducer;