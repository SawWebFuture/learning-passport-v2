import { IAnswer } from '../redux/quiz/model';
import { IProfileField } from '../redux/profile/models';
import { INotification } from '../redux/notification/model';
import { ICKBSearchResults } from '../redux/course/models';
import { IForum } from '../redux/forum/model';
import { IQuestion, QuizType } from '../redux/lesson/models';
import { IUserRole } from '../redux/user/models';

export interface IPostQuizAnswersBody {
  quizId: number;
  submittedAnswers: IAnswer[];
}

export interface IGetSearchResultsResponse {
  Course?: ICKBSearchResults;
  Lessons?: ICKBSearchResults;
}

export type IProfilePicResponse = string;
export type IProfileResponse = IProfileField[];
export type IForumGetResponse = IForum[];
export type IUserRoleResponse = IUserRole;

export interface IForumPostRequest {
  ParentPost?: string;
  PostMessage?: string;
}

export interface IForumPostResponse {
  AuthorFirstName: string;
    AuthorId: number;
    AuthorLastName: string;
    DatePosted: string;
    ETag: string;
    FeedbackUsers: string;
    Likes: number;
    ParentPost?: string;
    PartitionKey: string;
    PostMessage: string;
    RowKey: string;
    Timestamp: {
      DateTime: string;
      OffsetMinutes: number;
    };
}
export interface IGetNotificationsResponse {
  NextPageEntity: {
    NextPageLink: string;
  };
  Notifications: INotification[];
  TotalUnreadNotifications: number;
}

export interface INotificationStatusUpdate {
  ErrorCode: number;
  ErrorMessage?: string;
  Id: number;
  Status: boolean;
}

export interface IGetAnnouncementsResponse {
  NextPageEntity: {
    NextPageLink?: string | null;
  };
  Announcements: INotification[];
  totalUnreadAnnouncements: number;
}

export interface IAnnouncementStatusUpdate {
  ErrorCode: number;
  ErrorMessage?: string;
  Id: number;
  Status: boolean;
}

export interface IPostCourseModuleRequestItem {
  id: number;
  status: string;
  score?: number;
  metadata?: string;
}

export interface IPostCourseModuleStatusRequest {
  courseModuleStatus: IPostCourseModuleRequestItem[];
}

export interface IPostCourseModuleItem {
  ErrorCode: number;
  ErrorMessage: null;
  Id: number;
  Status: string;
}

export interface IPostCourseModuleStatusResponse {
  updateCourseModuleStatus: IPostCourseModuleItem[];
}

export interface IGetQuizDataResponse {
  m_Item1: {
    Description?: string;
    EndTime: string;
    Id: string;
    IsAnswerCorrectnessHidden: boolean;
    IsCertificationKc: boolean;
    IsShuffleQuestions: boolean;
    IsSurvey: boolean;
    MaxQuestionsOnShuffle: number;
    MessageOnQuizEnd?: string;
    NumOfAttempts: number;
    NumOfUserAttempts: number;
    PassingPercent: number;
    QuestionIds: string;
    QuizType: QuizType | number;
    ReminderBeforeDays: number;
    Score: number;
    StartTime: string;
    ThumbnailUrl: string;
    Title: string;
    TotalScore: string;
  };
  m_Item2: IQuestion[];
}

export interface IPostQuizAnswerResponse {
  QuizId: number;
  TotalCorrectAnswers: number;
  RemainingAttempts: number;
  BestScore: string;
  QuizType: string;
}
