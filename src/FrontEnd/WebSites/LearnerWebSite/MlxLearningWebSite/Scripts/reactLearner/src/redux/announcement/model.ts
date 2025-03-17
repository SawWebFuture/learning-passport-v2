import { INotification, INextPageEntity } from '../notification/model';
import { AjaxError } from 'rxjs/ajax';

export interface IAnnouncementState {
  announcements: INotification[];
  loading: boolean;
  nextpageentity: INextPageEntity;
  error?: AjaxError;
  totalUnreadAnnouncements: number;
}