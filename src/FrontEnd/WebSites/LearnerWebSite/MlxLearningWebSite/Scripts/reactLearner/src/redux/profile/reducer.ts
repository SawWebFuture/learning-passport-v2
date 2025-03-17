import { IProfileState } from './models';
import { ActionTypes } from '../actionTypes';
import { AppActions } from '../models';

const initial: IProfileState = {
  loading: false,
  profileData: [],
  error: undefined,
  putComplete: false,
  errorProfilePic: undefined,
  isProfilePicNotUploaded: false,
  profileFieldOptions: { value: [], nextPageLink: '' },
};

const profileReducer = (state: IProfileState = initial, action: AppActions): IProfileState => {
  switch (action.type) {
    case ActionTypes['@profile/GET_PROFILE_REQUEST']:
      return {
        ...state,
        loading: true,
        error: undefined,
        putComplete: false,
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/GET_PROFILE_RECIEVE']:
      return {
        ...state,
        profileData: action.payload.profileItems,
        loading: false,
        error: undefined,
        putComplete: false,
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/GET_PROFILE_ERROR']:
      return {
        ...state,
        error: action.payload.error,
        loading: false,
        putComplete: false,
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/PUT_PROFILE_REQUEST']:
      return {
        ...state,
        loading: true,
        error: undefined,
        putComplete: false,
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/PUT_PROFILE_RECIEVE']:
      return {
        ...state,
        loading: false,
        putComplete: true,
        error: undefined,
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/PUT_PROFILE_ERROR']:
      return {
        ...state,
        loading: false,
        putComplete: true,
        error: action.payload.error,
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/POST_PROFILE_PIC_REQUEST']:
      return {
        ...state,
        putComplete: false,
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/POST_PROFILE_PIC_RECIEVE']:
      return {
        ...state,
        putComplete: false,
        profileData: {
          ...state.profileData,
        },
        errorProfilePic: undefined,
        isProfilePicNotUploaded: false
      };
    case ActionTypes['@profile/POST_PROFILE_PIC_ERROR']:
      return {
        ...state,
        putComplete: false,
        errorProfilePic: action.payload.error,
        isProfilePicNotUploaded: true
      };
    case ActionTypes['@profile/GET_PROFILE_OPTIONS_REQUEST']:
      return {
        ...state,
        error: undefined,
      };
    case ActionTypes['@profile/GET_PROFILE_OPTIONS_RECIEVE']:
      return {
        ...state,
        profileFieldOptions: {
          value: [...state.profileFieldOptions.value, ...action.payload.options.value],
          nextPageLink: action.payload.options.nextPageLink,
        },
        loading: false,
        error: undefined,
      };
    case ActionTypes['@profile/UPDATE_PROFILE_OPTIONS']:
      return {
        ...state,
        profileFieldOptions: {
          value: [...action.payload.options.value],
          nextPageLink: action.payload.options.nextPageLink,
        },
        loading: false,
        error: undefined,
      };
    case ActionTypes['@profile/GET_PROFILE_OPTIONS_ERROR']:
      return {
        ...state,
        error: action.payload.error,
        loading: false,
      };
    case ActionTypes['@profile/GET_PROFILE_OPTIONS_SEARCH_RECIEVE']:
      return {
        ...state,
        profileFieldOptions: {
          value: [...action.payload.options],
          nextPageLink: '',
        },
        loading: false,
        error: undefined,
      };
    default:
      return state;
  }
};

export default profileReducer;
