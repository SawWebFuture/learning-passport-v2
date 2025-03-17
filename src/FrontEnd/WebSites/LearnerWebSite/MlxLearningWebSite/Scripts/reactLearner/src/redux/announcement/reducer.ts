import { IAnnouncementState } from './model';
import { AppActions } from '../models';
import { ActionTypes } from '../actionTypes';

const initial: IAnnouncementState = {
  announcements: [],
  loading: false,
  error: undefined,
  nextpageentity: {
    NextPageLink: undefined
  },
  totalUnreadAnnouncements: 0
};

const announcementReducer = (state: IAnnouncementState = initial, action: AppActions): IAnnouncementState => {
  switch(action.type) {
    case ActionTypes['@announcement/GET_ANNOUNCEMENTS_REQUEST']:
      return {
        ...state,
        loading: true,
      };
    case ActionTypes['@announcement/GET_ANNOUNCEMENTS_RECIEVE']:
      const response = action.payload.response;
      return {
        ...state,
        announcements: response ? state.announcements.concat(response.Notifications) : state.announcements,
        nextpageentity: {
          ...state.nextpageentity,
          NextPageLink: (response.NextPageEntity === null || !response.NextPageEntity) ?  undefined : response.NextPageEntity.NextPageLink
        },
        loading: false,
        totalUnreadAnnouncements: response ? response.TotalUnreadNotifications : state.totalUnreadAnnouncements
      };
    case ActionTypes['@announcement/GET_ANNOUNCEMENTS_ERROR']:
      return {
        ...state,
        loading: false,
        error: action.payload
      };
    case ActionTypes['@announcement/ANNOUNCEMENTS_RESET']:
      return { ...initial };
    default:
      return state;
  }
};

export default announcementReducer;