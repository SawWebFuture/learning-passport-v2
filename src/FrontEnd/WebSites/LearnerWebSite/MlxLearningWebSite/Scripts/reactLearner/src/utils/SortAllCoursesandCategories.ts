import { ICourse } from '../redux/course/models';
import { ICategoryMap } from '../redux/categories/models';
import { ILearningPathCategory } from '../redux/learningpath/models';

export function GetAllSortedCourses(courses: ICourse[]): ICourse[] {
    courses.sort(function (a: ICourse, b: ICourse): number {
        if (a.CourseName && b.CourseName) {
            const textA = a.CourseName.toUpperCase();
            const textB = b.CourseName.toUpperCase();
            return (textA < textB) ? -1 : (textA > textB) ? 1 : 0;
        }
        return 0;
    });
    return courses;
}

export function GetAllSortedCategories(categories:ICategoryMap[]): ICategoryMap[] {
    categories.sort(function (a: ICategoryMap, b: ICategoryMap): number {
        if (a.CategoryName && b.CategoryName) {
            const textA = a.CategoryName.toUpperCase();
            const textB = b.CategoryName.toUpperCase();
            return (textA < textB) ? -1 : (textA > textB) ? 1 : 0;
        }
        return 0;
    });
    return categories;
}

export function GetAllSortedLearningPathCategories(categories:ILearningPathCategory[]): ILearningPathCategory[] {
    categories.sort(function (a: ILearningPathCategory, b: ILearningPathCategory): number {
        if (a.categoryName && b.categoryName) {
            const textA = a.categoryName.toUpperCase();
            const textB = b.categoryName.toUpperCase();
            return (textA < textB) ? -1 : (textA > textB) ? 1 : 0;
        }
        return 0;
    });
    return categories;
}

