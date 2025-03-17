import { checkOfficeDocumentLessonType, checkPWAOfflineSupport, checkTWAOfflineSupport } from "../offline/lesson/OfflineLessonManager";
import { CourseItemType, ICourseItem } from "../redux/lesson/models";

export function GetTWADownloadableLessonsCountInCourse(lessonsList:ICourseItem[]): number {
    const twaDownloadableLessonsCount = lessonsList.filter(
            (x) =>
                x.ItemType === CourseItemType.Lesson && checkTWAOfflineSupport(x.Data)
            ).length;
    return twaDownloadableLessonsCount;
}

export function GetPWADownloadableLessonsCountInCourse(lessonsList:ICourseItem[]): number {
    const pwaDownloadableLessonsCount = lessonsList.filter(
            (x) =>
                x.ItemType === CourseItemType.Lesson && checkPWAOfflineSupport(x.Data)
            ).length;
    return pwaDownloadableLessonsCount;
}

export function GetOfficeFilesCountInCourse(lessonsList:ICourseItem[]): number {
    const officeFilesCountInCourse = lessonsList.filter(
            (x) =>
                x.ItemType === CourseItemType.Lesson && checkOfficeDocumentLessonType(x.Data.LessonType)
            ).length;
    return officeFilesCountInCourse;
}