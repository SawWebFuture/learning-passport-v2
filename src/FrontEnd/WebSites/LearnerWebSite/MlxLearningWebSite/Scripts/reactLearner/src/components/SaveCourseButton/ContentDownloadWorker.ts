import {
  downloadLessonContent,
  checkLessonDownloaded,
  checkPWAOfflineSupport,
  checkOfficeDocumentLessonType,
} from "../../offline/lesson/OfflineLessonManager";
import { toastHelper } from "../../utils/toastHelper";
import { INotificationType } from "../AppNotification/AppNotification";
import {
  ICourseItem,
  CourseItemType,
  ILessonData,
} from "../../redux/lesson/models";
import { trackException } from "../../utils/AppInsightHelper";

/**
 *
 * @param updateState Function to update loading state if download is complete
 * @param lessonsList all lessons list in that course
 * @param courseId  pass this param to downloadLessonContent funtion
 * @param courseName pass this param to downloadLessonContent funtion
 */
export const onSaveCourseForOffline = async (
  updateState: Function,
  lessonsList: ICourseItem[],
  courseId: string,
  courseName: string
) => {
  // Filter the list of lessons basis offline
  // view support in PWA
  const filteredlessons = lessonsList.filter(
    (x: ICourseItem) =>
      x.ItemType === CourseItemType.Lesson &&
      checkPWAOfflineSupport(x.Data)
  );

  const officeLessons = lessonsList.filter(
    (x: ICourseItem) =>
      x.ItemType === CourseItemType.Lesson &&
    checkOfficeDocumentLessonType(x.Data.LessonType)
  );

  // List for maintaining downloaded completed lessons
  const downloadedLessons: Array<number> = [];

  /* eslint-disable no-await-in-loop */

  // process each lesson in sequence
  for (const lesson of filteredlessons) {
    try {
      const lessonData = lesson.Data as ILessonData;
      const lessonAvailableOffline = await checkLessonDownloaded(lesson.CourseItemId);

      // initiate download to indexedDB      
      if (!lessonAvailableOffline) {
        await downloadLessonContent(lessonData.Title, lessonData.LessonType, lesson.CourseItemId, lessonData.DownloadUrl, courseName, courseId);
        downloadedLessons.push(lesson.CourseItemId);
      } else {
        downloadedLessons.push(lesson.CourseItemId);
      }
    } catch (error) {
      trackException(error as Error, "SAVE_COURSE_FOR_OFFLINE");
    }
  }
  
  /* eslint-disable no-await-in-loop */

  if (downloadedLessons.length === filteredlessons.length) {
    updateState(courseId);

    // show success toast informing user
    // If course contains office files, show partial download message
    // else show all lessons are saved for viewing offline
    if(officeLessons.length > 0) {
      toastHelper(
        "PartialCourseDownloadSuccessBody",
        "PartialDownloadSuccess",
        INotificationType.generic,
        "",
        courseName
      );
    } else {
      toastHelper(
        "CourseDownloadSuccessBody",
        "DownloadSuccess",
        INotificationType.generic,
        "",
        courseName
      );
    }
  }
};
