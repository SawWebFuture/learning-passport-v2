import { ICategory } from '../redux/categories/models';
import { ICourse } from '../redux/course/models';

export function ParseCourseMap(categories: ICategory[]): { [key: string]: ICourse } {
  return categories.reduce((acc: { [key: string]: ICourse }, curr: ICategory) => {
    curr.Courses.map((course: ICourse) => {
      acc[course.ProductId] = course;
    });
    return acc;
  }, {});
}