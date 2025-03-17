
import { INotification, NotificationType} from '../redux/notification/model';

const SplitNotificationsByType = (notifications: INotification[]) => {
  return notifications.reduce((acc: any, curr: INotification, index: number) => {
      if(curr.Type === NotificationType.Announcement) {
        acc.announcements.push(curr);
      } else {
        acc.notifications.push(curr);
      }
      return acc;
    }, {
      announcements: [],
      notifications: []
    });
};

export default SplitNotificationsByType;