import { ICourse } from '../course/models';
import { ILearningPath } from '../learningpath/models';

export interface ICategory {
  CategoryDescription: string;
  CategoryId: number;
  CategoryImage: string;
  CategoryName: string;
  Courses: ICourse[];
}

export interface ICategoryMap {
  CategoryDescription: string;
  CategoryId: number;
  CategoryImage: string;
  CategoryName: string;
  Courses: number[];
}

export interface ICategoryState {
  categories: ICategory[];
  myCategoryMap: {
    [key: string]: ICategoryMap;
  };
  allCategoryMap: {
    [key: string]: ICategoryMap;
  };
  learningPaths: ILearningPath[];
  learningPathFilterCourseIds: Set<number>;
  certificatesCount: number;
}