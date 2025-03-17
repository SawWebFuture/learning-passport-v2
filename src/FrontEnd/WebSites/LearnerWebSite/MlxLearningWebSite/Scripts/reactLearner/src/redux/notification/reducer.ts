import { INotificationState, INotification } from './model';
import { AppActions } from '../models';
import { ActionTypes } from '../actionTypes';
import { INotificationStatusUpdate } from '../../api/models';

const initial: INotificationState = {
  notifications: [],
  loading: false,
  error: undefined,
  nextpageentity: {
    NextPageLink: undefined
  },
  totalUnreadNotifications: 0
};

const updateNotification = (updates: INotificationStatusUpdate[], notification: INotification[]): INotification[] => {
  let updatedNotifs: INotification[] = [];
  updates.forEach((update: INotificationStatusUpdate) => {
    updatedNotifs = notification.map((notif: INotification) => notif.NotificationId === update.Id ? ({
      ...notif,
      Status: 'ActionPerformed'
    }) : notif );
  });
  return updatedNotifs;
};

const notificationReducer = (state: INotificationState = initial, action: AppActions): INotificationState => {
  switch(action.type) {
    case ActionTypes['@notification/GET_NOTIFICATIONS_REQUEST']:
      return {
        ...state,
        loading: true,
      };
    case ActionTypes['@notification/NOTIFICATIONS_RESET']:
      return { ...initial };
    case ActionTypes['@notification/GET_NOTIFICATIONS_RECIEVE']:
      const response = action.payload.response;
      return {
        ...state,
        notifications: response ? state.notifications.concat(response.Notifications) : state.notifications,
        nextpageentity: {
          ...state.nextpageentity,
          NextPageLink: (response.NextPageEntity === null || !response.NextPageEntity) ?  undefined : response.NextPageEntity.NextPageLink
        },
        loading: false,
        totalUnreadNotifications: response ? response.TotalUnreadNotifications : state.totalUnreadNotifications
      };
    case ActionTypes['@notification/GET_NOTIFICATIONS_ERROR']:
      return {
        ...state,
        loading: false,
        error: action.payload
      };
    case ActionTypes['@notification/PUT_NOTIFICATIONS_UPDATE_RECIEVE']:
     const updatedNotifications = updateNotification(action.payload.updates, state.notifications);
      return {
          ...state,
          notifications: updatedNotifications,
          totalUnreadNotifications: state.totalUnreadNotifications - (action.payload.updates != null ? action.payload.updates.length :  0)
    };
    default:
      return state;
  }
};

export default notificationReducer;