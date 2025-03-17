import { ICategoryMap, ICategory } from '../redux/categories/models';
import { ICourse } from '../redux/course/models';

export function ParseCategoryMap(categories: ICategory[]): { [key: string]: ICategoryMap } {
  return categories.reduce((acc: { [key: string]: ICategoryMap }, curr: ICategory) => {
    const Courses = curr.Courses.map((item: ICourse) => item.ProductId);
    return {
      ...acc,
      [curr.CategoryId]: {
        ...curr,
        Courses
      }
    };
  }, {});
}