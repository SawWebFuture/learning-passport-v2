import { IForumsState } from './model';
import { AppActions } from '../models';
import { ActionTypes } from '../actionTypes';
import AppendChatToForum from '../../utils/AppendChatToForum';

const initial: IForumsState = {
  forumsById: {},
  loading: false,
  loadingPost: false,
  hasGetError: false,
  hasPutError: false,
  error: undefined
};

const forumReducer = (state: IForumsState = initial, action: AppActions): IForumsState => {
  switch(action.type) {
    case ActionTypes['@forum/GET_FORUMS_REQUEST']:
      return {
        ...state,
        hasGetError: false,
        loading: true
      };
    case ActionTypes['@forum/GET_FORUMS_RECIEVE']:
      return {
        ...state,
        forumsById: {
          ...state.forumsById,
          [action.payload.lessonId]: action.payload.forums
        },
        hasGetError: false,
        loading: false
      };
    case ActionTypes['@forum/GET_FORUMS_ERROR']:
      return {
        ...state,
        loading: false,
        hasGetError: true,
        error: action.payload.error
      };
    case ActionTypes['@forum/POST_FORUMS_REQUEST']:
      return {
        ...state,
        loadingPost: true,
        hasPutError: false
      };
    case ActionTypes['@forum/POST_FORUMS_RECIEVE']:
      const newForums = AppendChatToForum(state.forumsById[action.payload.lessonId], action.payload.message);
      return {
        ...state,
        forumsById: {
          ...state.forumsById,
          [action.payload.lessonId]: newForums
        },
        hasPutError: false,
        loadingPost: false
      };
    case ActionTypes['@forum/POST_FORUMS_ERROR']:
      return {
        ...state,
        loadingPost: false,
        hasPutError: true,
        error: action.payload.error
      };
    default:
      return state;
  }
};

export default forumReducer;