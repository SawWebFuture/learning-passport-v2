import { IUserState } from './models';
import { ActionTypes } from '../actionTypes';
import { AppActions } from '../models';
import { IProfileField, FieldMappingId } from '../profile/models';
import { AppConfig } from '../../config/appConfig';

const initial: IUserState = {
  userDetails: GetUserInfo(),
  userRole: {
    Processed: '',
    Role: ''
  },
  error: undefined,
  currentLanguage: undefined,
  updateUserPasswordStatus: undefined,
};

const userReducer = (state: IUserState = initial, action: AppActions): IUserState => {
  switch (action.type) {
    case ActionTypes['@profile/GET_PROFILE_RECIEVE']:
      const firstNameIndex = action.payload.profileItems.findIndex((field: IProfileField) => {
        return field.MappingId === AppConfig.FirstNameMappingId;
      });
      const lastNameIndex = action.payload.profileItems.findIndex((field: IProfileField) => {
        return field.MappingId ===  AppConfig.LastNameMappingId;
      });
      const profilePicIndex = action.payload.profileItems.findIndex((field: IProfileField) => {
        return field.MappingId === FieldMappingId.ProfilePic;
      });
      return {
        ...state,
        userDetails: {
          ...state.userDetails,
          ProfilePicUrl: action.payload.profileItems[profilePicIndex].Value
            ? action.payload.profileItems[profilePicIndex].Value!
            : state.userDetails.ProfilePicUrl,
          FirstName: action.payload.profileItems[firstNameIndex].Value!,
          LastName: action.payload.profileItems[lastNameIndex].Value!
        }
      };
    case ActionTypes['@user/INITIATE_USER_ROLE_POLLING']:
      return {
        ...state,
        error: undefined
      };
    case ActionTypes['@user/UPDATE_CURRENT_LANGUAGE']:
      return {
        ...state,
        currentLanguage: action.payload.languageCode,
      };
    case ActionTypes['@user/CONTINUE_USER_ROLE_POLLING']:
      return {
        ...state,
        error: undefined
      };
    case ActionTypes['@user/STOP_USER_ROLE_POLLING']:
      let newIsAdmin = false;
      if(
        action.payload.userRole.Processed === 'Processed' &&
        (action.payload.userRole.Role !== 'AnonymousAuthenticatedUser' && action.payload.userRole.Role !== 'Learner')
      ) {
        newIsAdmin = true;
      }
      return {
        ...state,
        userDetails: {
          ...state.userDetails,
          isAdmin: newIsAdmin
        },
        userRole: action.payload.userRole
      };
    case ActionTypes['@user/USER_ROLE_POLLING_ERROR']:
      return {
        ...state,
        error: action.payload.error
      };
    case ActionTypes['@user/RESET_UPDATE_PWD_STATUS']:
      return {
        ...state,
        updateUserPasswordStatus: undefined
      };
    case ActionTypes['@user/UPDATE_USER_PWD_STATUS']:
      return {
        ...state,
        updateUserPasswordStatus: action.payload
      };
    case ActionTypes['@user/UPDATE_USER_PWD_RESET_REQ']:
      return {
        ...state,
        userDetails: {
          ...state.userDetails,
          PasswordResetRequired:false,
      }
    }
    default:
    return state;
  }
};

export default userReducer;
