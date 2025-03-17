import { ISearchState } from './model';
import { AppActions } from '../models';
import { ActionTypes } from '../actionTypes';

const initial: ISearchState = {
  loading: false,
  searchString: undefined,
  courses: undefined,
  lessons: undefined,
  error: undefined,
  currentPageName: 'Home'
};

const searchReducer = (state: ISearchState = initial, action: AppActions): ISearchState => {
  switch(action.type) {
    case ActionTypes['@search/GET_SEARCH_RESULTS_REQUEST']:
      return {
        ...state,
        loading: true,
        searchString: action.payload.searchTerm,
      };
    case ActionTypes['@search/GET_SEARCH_RESULTS_RECIEVE']:
      return {
        ...state,
        loading: false,
        courses: action.payload.courses,
        lessons: action.payload.lessons,
        error: undefined
      };
    case ActionTypes['@search/GET_SEARCH_RESULTS_ERROR']:
      return {
        ...state,
        loading: false,
        error: action.payload.error
      };
    case ActionTypes['@course/SHOW_SEARCH_PAGE']:
      return {
        ...state,
        currentPageName: action.payload.currentPageName
      };
    case ActionTypes['@course/SET_SEARCH_STRING']:
      return {
        ...state,
        searchString: action.payload.searchString
      };
    default:
      return state;
  }
};

export default searchReducer;