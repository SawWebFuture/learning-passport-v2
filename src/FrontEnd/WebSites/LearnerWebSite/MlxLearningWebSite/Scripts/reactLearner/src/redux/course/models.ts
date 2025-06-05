import { AjaxError } from "rxjs/ajax";
import { Moment } from "moment";

export interface ICourse {
  CompletionPercentage: number;
  CourseDescription: string;
  CourseImage: string;
  CourseItemCount: number;
  CourseName: string;
  IsRegistered: boolean;
  LastLessonID: number;
  LastLessonUrl: string;
  ProductId: number;
  IsCertificateEnabled: boolean;
  CourseCompletionDate: string;
  Priority: string;
  ImportContentType: number;
  ImportContentURL: string;
  FeedbackFormUrl?: string;
  EntityType?: string;
  Locked?: boolean;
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


export interface ICacheCourse extends ICourse {
  CategoryId: number;
  CategoryName: string;
  PublishedLessonCount: number;
}

export interface ILesson {
  CourseId: number;
  Description: string;
  Id: number;
  CourseItemId?: number;
  IsRegistered: boolean;
  ThumbnailUrl: string;
  Title: string;
  Url: string;
}

export interface ICKBCommonResult {
  CourseItemId: string;
  LessonId: number;
  Title: string;
  FileType: string;
  LessonThumbnailUrl: string;
  CourseId: string;
  CourseName: string;
  CourseDescription: string;
  CourseThumbnailUrl: string;
  CategoryId: number;
  CategoryName: string;
  IsRegistered: boolean;
}

export interface ICKBSearchResult extends ICKBCommonResult {
  Score: number;
  Highlights: {
    [key: string]: string[];
  };
  ImportContentType: number;
  ImportContentURL: string;
}

export interface ICKBSearchResults {
  TotalResultsCount: number;
  Results: ICKBSearchResult[];
}

export interface ICourseModal {
  CourseDescription: string;
  ProductId: number;
  CourseImage: string;
  CourseName: string;
  IsRegistered: boolean;
  CourseItems: [];
  ImportContentType: number;
  ImportContentURL: string;
  CourseRegistrationFlow: string;
}

export interface IRegisterModalState {
  courseModal?: ICourseModal;
  courseId: number;
  courseItemId:number;
  loading: boolean;
  opened: boolean;
}

export interface ICourseCertificateState {
  courseId: number;
  courseName: string;
  generatedAt: string;
  url: string;
  certificateStatus: number;
}

export interface ICourseRegisterState {
  courseId: number;
  ImportContentType?: number;
  ImportContentURL?: string;
}

export interface ICourseDownloadProgress {
  [key: string]: boolean;
}

export interface ILearningPathCertificateState {
  generatedAt: string;
  learningPathId: number;
  learningPathName: string;
  url: string;
  certificateStatus: number;
}

export interface ICertificateState {
  courseCertificates: ICourseCertificateState[];
  learningPathCertificates: ILearningPathCertificateState[];
}
export interface ICourseState {
  courses: {
    [key: string]: ICourse;
  };
  allCourses: {
    [key: string]: ICourse;
  };
  allCourseRequest: {
    loading: boolean;
    completed: boolean;
    error?: AjaxError;
  };
  certificateDetails: ICertificateState;
  isCertificatesLoaded?: boolean;
  certifcateError: boolean;
  myCoursesRequest: {
    loading: boolean;
    completed: boolean;
    error?: AjaxError;
  };
  myCoursesCacheRequest: {
    loading: boolean;
    error?: Error;
    isResponseEmpty?: boolean;
  };
  myCoursesItemsCacheRequest:{
    error: AjaxError | undefined;
    lessonId: number;
    request: IPostCourseModuleStatusRequest;
  }
  searchResults: {
    courses: ICKBSearchResults[];
    lessons: ICKBSearchResults[];
    searchTerm: string;
    loading: boolean;
    error: AjaxError | undefined;
  };
  modalInfo: IRegisterModalState;
  offlineDownloadingCourses: ICourseDownloadProgress;
  error: AjaxError | undefined;
  showCourseRegistrationModal: boolean;
}

export enum CertificateStatus {
  NoActionNeeded = 0,
  Regenerate = 1,
  Generating = 2,
}

export interface StudyBuddyBotRequest {
  Query: string;
  ChatHistory: string[];
}