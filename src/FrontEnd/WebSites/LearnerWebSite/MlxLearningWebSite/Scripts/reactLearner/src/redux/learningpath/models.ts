import { AjaxError } from 'rxjs/ajax';
import { ICourse } from '../course/models';

export interface ILearningPathCourse {
  CategoryId: number;
  CategoryName: string;
  CompletionPercentage: number;
  CourseImage: string;
  CourseName: string;
  LastLessonID: number;
  Priority: string;
  ProductId: number;
  PublishedLessonCount: number;
  ImportContentType: number;
  ImportContentURL: string;
}

export interface ILearningPathCategory {
  categoryId: number;
  categoryName: string;
  courses: ICourse[];
  expanded: boolean;
}

export interface ILearningPath {
  completionPercentage: number;
  description: string;
  name: string;
  priority: string;
  id: number;
  isOrderRestrictionEnabled: boolean;
  logo: string;
  adminEnrolledCourseIds?: number[];
  courses?: ILearningPathCourse[];
  certificateStatus: number;
  certificateUrl?: string | undefined;
  ImportContentType: number;
  ImportContentURL: string;
}

export interface ICacheLearningPath {
  id: number;
  LearningPath: ILearningPath;
  courseIds: number[];
}

export interface ILearningPathState {
  learningPathData: ILearningPath;
  learningPathCoursesRequest: {
    loading: boolean;
    completed: boolean;
    error?: AjaxError;
  };
  learningPathCoursesCacheRequest: {
    loading: boolean;
    error?: Error;
    isResponseEmpty?: boolean;
  };
  learningPathLocation: string;
}