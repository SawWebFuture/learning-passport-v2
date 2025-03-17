import { ICourseItem, CourseItemType } from '../redux/lesson/models';

const GetLessonUrl = (
  courseId: string,
  lessonId: string,
  courseContent: { [key: string]: string[]},
  lessons: { [key: string]: ICourseItem },
  isNext: boolean,
  isHashRouting: boolean = true,
  ) => {
    const currentCourseSort = courseContent[courseId];
    const currentLessonIndex = currentCourseSort.indexOf(lessonId);
    const nextLessonIndex = isNext ? currentLessonIndex + 1 : currentLessonIndex - 1;
    const nextLessonId = currentCourseSort[nextLessonIndex];
    const nextLesson = lessons[nextLessonId];
    if (nextLesson) {
      if (nextLesson.ItemType === CourseItemType.Certificate) {
        if (nextLesson.Data.Availability !== 'NotApplicable') {
          return `${isHashRouting ? '#': ''}/course/${courseId}/item/${nextLessonId}`;
        }
      } else {
        return `${isHashRouting ? '#': ''}/course/${courseId}/item/${nextLessonId}`;
      }
    }
    return `${isHashRouting ? '#': ''}/course/${courseId}/item/${lessonId}`;
};

export const GetNextLessonUrl = (
  courseId: string,
  lessonId: string,
  courseContent: { [key: string]: string[]},
  lessons: { [key: string]: ICourseItem },
  isHashRouting?: boolean
  ) => {
    return GetLessonUrl(courseId, lessonId, courseContent, lessons, true, isHashRouting);
};

export const GetPreviousLessonUrl = (
  courseId: string,
  lessonId: string,
  courseContent: { [key: string]: string[]},
  lessons: { [key: string]: ICourseItem },
  isHashRouting?: boolean
  ) => {
    return GetLessonUrl(courseId, lessonId, courseContent, lessons, false, isHashRouting);
};