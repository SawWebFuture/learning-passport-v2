import { AjaxError } from "rxjs/ajax";

export type ICourseItem = ILessonItem | IQuizItem | ICertificateItem;

export type IContent = {
  CourseItems: ICourseItem[];
  courseName: string;
  courseDescription: string;
  LearningFlowType: boolean;
  FeedbackFormUrl: string;
  ContentLanguage: string;
  CourseImage: string;
  IsCertificateEnabled: boolean;
};

export type workerMessageEvent = {
  data: OfflineDownloadData;
};

export type ICacheCourseContent = {
  CourseId: number;
  LearningFlowType: boolean;
  FeedbackFormUrl: string;
  courseName: string;
  courseDescription: string;
  Certificate?: ICourseItem;
};

export type ICacheCourseItem = {
  CourseItemId: number;
  CourseId: number;
  CourseItem: ICourseItem;
};

export interface ILessonMapObject {
  sortOrder: string[];
  lessons: {
    [key: string]: ICourseItem;
  };
  courseName: string;
  courseDescription: string;
  learningFlowType: boolean;
  feedbackFormUrl: string;
}

export interface ILessonState {
  error?: AjaxError;
  complete: boolean;
  loading: boolean;
  cacheLoading: boolean;
  cacheError?: Error;
  isCacheEmpty?: boolean;
  courseContent: {
    [key: string]: string[];
  };
  lessons: {
    [key: string]: ICourseItem;
  };
  courseStatusUpdateRequest: {
    loading: boolean;
    completed: boolean;
    error?: AjaxError | string;
  };
  courseName: string;
  courseDescription: string;
  learningFlowType: boolean;
  feedbackFormUrl: string;
  shouldReloadCourseContent: boolean;
  currentCourseId: number;
  contentLanguage: string;
  courseImage: string;
  isCertificateEnabled: boolean;
  parentCourseId: number;
}

export enum CourseItemType {
  "Lesson" = "Lesson",
  "Quiz" = "Quiz",
  "Certificate" = "Certificate",
}

export enum LessonItemType {
  Pdf = "Pdf",
  Doc = "Doc",
  Docx = "Docx",
  Xls = "Xls",
  Xlsx = "Xlsx",
  Ppt = "Ppt",
  Pptx = "Pptx",
  Epub = "Epub",
  Video = "Video",
  Audio = "Audio",
  ExternalLink = "ExternalLink",
  HTML = "HTML",
  Scorm1_2 = "Scorm1_2",
  Summary = "Summary",
}

export const MimeTypeMap = new Map([
  [LessonItemType.Docx, "application/vnd.openxmlformats-officedocument.wordprocessingml.document"],
  [LessonItemType.Doc, "application/msword"],
  [LessonItemType.Pptx, "application/vnd.openxmlformats-officedocument.presentationml.presentation"],
  [LessonItemType.Ppt, "application/vnd.ms-powerpoint"],
  [LessonItemType.Xlsx, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"],
  [LessonItemType.Xls, "application/vnd.ms-excel"]
]);

export interface OfflineDownloadData {
  index: number;
  lessonData: ILessonData;
  CourseItemId: number;
  courseName: string;
  courseId: string;
  lastIndex: number;
}

export interface ILessonItem {
  CompletionPercentage: number;
  CourseItemId: number;
  Data: ILessonData;
  DisplayOrder: number;
  IsPublished: boolean;
  ItemType: CourseItemType.Lesson;
  VideoProgressDuration: number;
  Metadata: string;
  ParsedMetadata?: ExternalContentMetadata;
}

export interface ExternalContentMetadata {
  [key: string]: {
    [key: string]: string;
  };
}

export interface ILessonData {
  Description: string;
  DownloadUrl: string;
  LessonType: LessonItemType;
  Id: number;
  IsChild: boolean;
  Tags: string;
  ThumbnailUrl: string;
  PlaybackUrl: string;
  PlaybackSASToken: string;
  PlaybackSASTokenError: AjaxError | undefined;
  Title: string;
  TotalDuration: number;
  Url: string;
  VideoTextTracks: string;
  HierarchialLessonItems: ScormLesson[] | null;
  FileExtension: string;
}

export interface ScormLesson {
  Identifier: string;
  Title: string;
  ChildItems: ScormLesson[];
  Url: string;
  IsExpanded: boolean;
  CompletionStatus: string;
}

export interface SCO {
  Identifier: string;
  Url: string;
  Title: string;
}

export interface IQuizItem {
  CompletionPercentage: number;
  CourseItemId: number;
  Data: IQuizData;
  DisplayOrder: number;
  IsPublished: boolean;
  ItemType: CourseItemType.Quiz;
  VideoProgressDuration: number;
}

export interface IQuizData {
  Questions: IQuestion[];
  QuizData: IQuizInfo;
}

export interface IQuestion {
  Answer: string;
  AnswerOptions: string;
  Id: number;
  IsCorrect: boolean;
  IsShuffleAnswers: boolean;
  QuestionContent: string;
  QuestionTypeId: number;
  UserAnswer: string;
  UserAnswerExplanation: string;
  AdditionalInfo: string;
}

export enum QuizType {
  Practice = "Practice",
  Exam = "Exam",
}

export interface IQuizInfo {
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
  QuizType: QuizType;
  ReminderBeforeDays: number;
  Score: number;
  StartTime: string;
  ThumbnailUrl: string;
  Title: string;
  TotalScore: string;
}

export interface ICertificateItem {
  CompletionPercentage: number;
  CourseItemId: number;
  Data: ICertificateData;
  DisplayOrder: number;
  IsPublished: boolean;
  ItemType: CourseItemType.Certificate;
  VideoProgressDuration: number;
}

export enum CertificateAvilability {
  "NotApplicable" = "NotApplicable",
  "Applicable" = "Applicable",
}

export interface ICertificateData {
  Availability: CertificateAvilability;
  URL: string;
}

export interface ILessonContentCache {
  courseId: string;
  courseItemId: number;
  lessonName: string;
  courseName: string;
  data: ArrayBuffer;
  contentType: string;
  fileType: string;
  fileLength: number;
  courseImage: string;
  totalCourses?: number;
}

export interface IContentDeleteHistory {
  timestamp: Date;
  courseId: string;
  courseItemId: number;
  courseImage: string;
  courseName: string;
  lessonName: string;
  fileType: string;
  notifiedUsers?: number[];
}

export interface TextTrack {
  kind: string;
  label: string;
  src: string;
  srclang: string;
}