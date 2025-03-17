import { ICategoryState } from './models';
import { AppActions } from '../models';
import { ActionTypes } from '../actionTypes';
import { ParseCategoryMap } from '../../utils/ParseCategoryMap';
import { CollectLearningPathFilterCourses } from '../../utils/CollectLearningPathFilterCourses';

const initial: ICategoryState = {
  categories: [],
  myCategoryMap: {},
  allCategoryMap: {},
  learningPaths: [],
  learningPathFilterCourseIds: new Set<number>(),
  certificatesCount: 0,
};

const categoryReducer = (state: ICategoryState = initial, action: AppActions) => {
  switch (action.type) {
    case ActionTypes['@course/GET_MY_COURSES_REQUEST']:
      return {
        ...state,
        myCategoryMap: {},
        learningPaths: [],
        learningPathFilterCourseIds: new Set<number>()
      };
    case ActionTypes['@course/GET_ALL_COURSES_RECIEVE']:
      return {
        ...state,
        allCategoryMap: {
          ...state.allCategoryMap,
          ...ParseCategoryMap(action.payload.categories)
        },
        learningPaths: action.payload.learningPaths,
        learningPathFilterCourseIds: CollectLearningPathFilterCourses(action.payload.learningPaths)
      };

    case ActionTypes['@course/GET_MY_COURSES_RECIEVE']:
      return {
        ...state,
        myCategoryMap: {
          ...ParseCategoryMap(action.payload.categories)
        },
        learningPaths: action.payload.learningPaths,
        learningPathFilterCourseIds: CollectLearningPathFilterCourses(action.payload.learningPaths),
        certificatesCount: action.payload.certificatesCount
      };

    case ActionTypes['@course/GET_MY_COURSES_CACHE_RECIEVE']:
      if (!action.payload.categories.length && !action.payload.learningPaths.length) {
        return state;
      }
      
      return {
        ...state,
        myCategoryMap: {
          ...ParseCategoryMap(action.payload.categories)
        },
        learningPaths: action.payload.learningPaths,
        learningPathFilterCourseIds: CollectLearningPathFilterCourses(action.payload.learningPaths)
      };
    default:
      return state;
  }
};

export default categoryReducer;