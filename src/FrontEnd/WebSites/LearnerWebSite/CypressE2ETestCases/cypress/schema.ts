export interface IForumComment {
  PostMessage: string;
  ReplyMessage: string;
}

export interface ILanguageLocalization {
  Name: string;
  GetStartedLocalizedString: string;
  SignInLocalizedString: string;
}

export interface IQuestion {
  QuestionName: string;
  Option1: string;
  Option2: string;
  Option3: string;
  Option4: string;
  CorrectAnswer: string;
  WrongAnswer: string;
}

export interface IQuiz {
  Name: string;
  Questions: IQuestion[];
  CompletionPercentage: string;
}

export interface IExam {
  Name: string;
  PassedCompletionPercentage: string;
  FailedCompletionPercentage: string;
  AverageCompletionPercentage: string;
  PassingPercentage: string;
  NoOfAttempts: string;
  Questions: IQuestion[];
}

export interface ILesson {
  Name: string;
  LessonUrl: string;
  VideoDuration?: string;
  LessonType: string;
  ForumComments: IForumComment[];
}

export interface ICourse {
  CourseName: string;
  CertificateEnabled: string;
  LearnerEnrollment: string;
  Lessons: ILesson[];
  Quizzes: IQuiz[];
  Exam: IExam[];
}

export interface ICategory {
  Name: string;
  Courses: ICourse[];
}

export interface ITestData {
  Categories: ICategory[];
}