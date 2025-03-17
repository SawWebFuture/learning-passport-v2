import { AjaxError } from 'rxjs/ajax';

export interface INotificationState {
  notifications: INotification[];
  loading: boolean;
  nextpageentity: INextPageEntity;
  error?: AjaxError;
  totalUnreadNotifications: number;
}

export interface INotificationDetails {
  CourseId: number;
  LessonId: number;
  CourseName: string;
  LessonName?:string;
  adminDetails: INotificationAdminDetails;
}

export interface INotificationAdminDetails {
  adminFirstName: string;
  adminLastName: string;
  adminPicture: string;
}

export interface INotification {
  Action: string;
  ActionLink: string;
  CreateDateTime: string;
  CreatedBy: number;
  DetailsJSON: INotificationDetails;
  Entity: string;
  Message: string;
  NotificationId: number;
  OrganizationId: number;
  Status: string;
  Type: NotificationType;
  UserId: number;
}

export interface INotificationRequest {
  id: number;
  status: string;
}

export interface INextPageEntity {
  NextPageLink?: string | null;
}

export enum NotificationType {
  Notification = 'Notification',
  Announcement = 'Announcement'
}