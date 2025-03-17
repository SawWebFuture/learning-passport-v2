import { INotification} from '../redux/notification/model';

const NotificationIdsForStatusUpdate = (notifications: INotification[], ReadType: string) => {
    return notifications.reduce((notificatinarray: any[], curr: INotification) => {
        if (ReadType === 'ALL' && curr.Status === 'Unread') {
            const notificatinobject = {
                id: curr.NotificationId,
                status: 'Read'
            };
            notificatinarray.push(notificatinobject);
        } else if (
            ReadType === 'ActionPerformed' &&
            curr.Status === 'Read'
        ) {
            const notificatinobject = {
                id: curr.NotificationId,
                status: 'ActionPerformed'
            };
            notificatinarray.push(notificatinobject);
        }
        return notificatinarray;
    }, []);
  };

export default NotificationIdsForStatusUpdate;