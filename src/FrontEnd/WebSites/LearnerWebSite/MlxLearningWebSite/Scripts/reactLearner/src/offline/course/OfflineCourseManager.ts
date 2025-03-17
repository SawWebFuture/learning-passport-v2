import { defer, Observable } from "rxjs";
import { map, filter } from "lodash";
import { ICategory } from "../../redux/categories/models";
import { ICacheCourse, ICourse } from "../../redux/course/models";
import { ILessonItem } from "../../redux/lesson/models";
import {
  ICacheLearningPath,
  ILearningPath,
} from "../../redux/learningpath/models";
import { trackException } from "../../utils/AppInsightHelper";
import { offlineDb } from "../OfflineDataStore";

/**
 * Cold-promise observable returning category map and learning paths from indexedDB
 * @returns {Observable<{ Categories: ICategory[], LearningPaths: ILearningPath[] }>}
 */
export const getMyCoursesFromOfflineStore = (): Observable<{
  Categories: ICategory[];
  LearningPaths: ILearningPath[];
}> => {
  return defer(async () => {
    const [categories, learningPaths, courses] = await Promise.all([
      offlineDb.category.toArray(),
      offlineDb.learningPath.toArray(),
      offlineDb.course.toArray(),
    ]);

    const mappedCategories = map(categories, (category) => {
      const cachedCourses = filter(
        courses,
        (course) => course.CategoryId == category.CategoryId
      );
      category.Courses = cachedCourses;
      return category;
    });

    return {
      Categories: mappedCategories,
      LearningPaths: map(learningPaths, (lp) => lp.LearningPath),
    };
  });
};

/**
 *
 * @param categories categories fetched from network
 * @param learningPaths learning paths fetched from network
 * @returns Observable wrapper on the dexie query for updating the data store
 */
export const updateMyCoursesCache = (
  categories: ICategory[],
  learningPaths: ILearningPath[]
) => {
  return defer(async () => {
    try {
      await offlineDb.transaction(
        "rw",
        offlineDb.category,
        offlineDb.learningPath,
        offlineDb.course,
        async () => {
          // fetch LPs and categories which are no longer accessible to user
          const [staleLearningPathIds, staleCategoryIds] = await Promise.all([
            offlineDb.learningPath
              .where("id")
              .noneOf(learningPaths.map((lp) => lp.id))
              .keys(),
            offlineDb.category
              .where("CategoryId")
              .noneOf(categories.map((c) => c.CategoryId))
              .keys(),
          ]);

          // map categories, courses
          let incomingCourseIds: number[] = [];
          const incomingCourses = categories.reduce(
            (acc: ICacheCourse[], curr: ICategory) => {
              curr.Courses.map((course: ICourse) => {
                acc.push({
                  ...course,
                  CategoryId: curr.CategoryId,
                  CategoryName: curr.CategoryName,
                } as ICacheCourse);
                incomingCourseIds.push(course.ProductId);
              });
              return acc;
            },
            []
          );
          categories = map(categories, (category) => {
            category.Courses = [];
            return category;
          });
          const staleCourseIds = await offlineDb.course
            .where("ProductId")
            .noneOf(incomingCourseIds)
            .keys();

          // delete stale data
          let deleteStaleDataPromises = [];
          if (staleLearningPathIds.length) {
            deleteStaleDataPromises.push(
              offlineDb.learningPath.bulkDelete(staleLearningPathIds as Array<number>)
            );
          }
          if (staleCategoryIds.length) {
            deleteStaleDataPromises.push(
              offlineDb.category.bulkDelete(staleCategoryIds as Array<number>)
            );
          }
          if (staleCourseIds.length) {
            deleteStaleDataPromises.push(
              offlineDb.course.bulkDelete(staleCourseIds as Array<number>)
            );
          }
          await Promise.all(deleteStaleDataPromises);

          // get cachedCourses,cachedLPs & update cachedCourse with incoming course data or return incoming course
          const [cachedCourses, cachedLearningPaths] = await Promise.all([
            offlineDb.course.toArray(),
            offlineDb.learningPath.toArray(),
          ]);
          const coursesToUpdate = map(incomingCourses, (course) => {
            let cachedCourse = cachedCourses.find(
              (c) => c.ProductId == course.ProductId
            );
            if (cachedCourse && "PublishedLessonCount" in cachedCourse) {
              course.PublishedLessonCount = cachedCourse.PublishedLessonCount;
            }
            return course;
          });

          // update cachedLP with incoming LP data or return incoming LP
          const learningPathsToUpdate = map(learningPaths, (learningPath) => {
            let cachedLearningPath = cachedLearningPaths.find(
              (c) => c.id == learningPath.id
            );
            if (cachedLearningPath) {
              cachedLearningPath.LearningPath = learningPath;
              return cachedLearningPath;
            } else {
              return {
                id: learningPath.id,
                LearningPath: learningPath,
              } as ICacheLearningPath;
            }
          });

          // insert/update new data
          await Promise.all([
            offlineDb.learningPath.bulkPut(learningPathsToUpdate),
            offlineDb.category.bulkPut(categories),
            offlineDb.course.bulkPut(coursesToUpdate),
          ]);
        }
      );
    } catch (error) {
      trackException(error as Error, "GET_MY_COURSES_UPDATE_CACHE");
    }
  });
};

export const updateCourseItemCompletionStatusCache = (courseItemId: number) => {
  return defer(async () => {
    try {
      await offlineDb.transaction("rw", offlineDb.courseItem, async () => {
        let cachedCourseItemId = await offlineDb.courseItem
          .where("CourseItemId")
          .equals(courseItemId)
          .first();
        if (cachedCourseItemId) {
          let courseItem = cachedCourseItemId.CourseItem as ILessonItem;
          courseItem.CompletionPercentage = 100;
          cachedCourseItemId.CourseItem = courseItem;
          await offlineDb.courseItem.put(cachedCourseItemId);
        }
      });
    } catch (error) {
      trackException(
        error as Error,
        "UPDATE_COURSEITEM_COMPLETION_STATUS_CACHE"
      );
      throw error;
    }
  });
};
