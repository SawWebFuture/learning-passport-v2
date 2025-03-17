import { ICourseItem, CourseItemType } from '../redux/lesson/models';

export function GetLessonId (course?: ICourseItem): number | undefined {
  if (course) {
    switch(course.ItemType) {
      case CourseItemType.Lesson:
        return course.Data.Id;
      case CourseItemType.Quiz:
        return parseInt(course.Data.QuizData.Id, 10);
      case CourseItemType.Certificate:
        return course.CourseItemId;
    }
  }
  return undefined;
}