import { defer, Observable } from "rxjs";
import { map, sortBy, partition } from "lodash";
import { trackException } from "../../utils/AppInsightHelper";
import { offlineDb } from "../OfflineDataStore";
import {
  CourseItemType,
  ICacheCourseContent,
  ICacheCourseItem,
  IContent,
  ICertificateData,
  ILessonContentCache,
  IContentDeleteHistory,
  ILessonData,
  LessonItemType,
} from "../../redux/lesson/models";
import { AppConfig } from "../../config/appConfig";
import { toastHelper } from "../../utils/toastHelper";
import { INotificationType } from "../../components/AppNotification/AppNotification";
import { PromiseExtended } from "dexie";

/**
 * Cold-promise observable returning course content from indexedDB
 * @returns {Observable<IContent | undefined>}
 */
export const getCourseContentFromOfflineStore = (
  courseId: number
): Observable<IContent | undefined> => {
  return defer(async () => {
    const [cachedCourseItems, cachedCourseContent] = await Promise.all([
      offlineDb.courseItem.where("CourseId").equals(courseId).toArray(),
      offlineDb.courseContent.where("CourseId").equals(courseId).first()
    ]);

    let mappedItems = sortBy(
      map(cachedCourseItems, (item) => item.CourseItem),
      [(item) => item.DisplayOrder]
    );

    let content: Partial<IContent> | undefined;

    if (cachedCourseContent) {
      if (cachedCourseContent.Certificate && mappedItems.length > 0) {
        mappedItems.push(cachedCourseContent.Certificate);
      }
      content = {
        courseName: cachedCourseContent.courseName,
        courseDescription: cachedCourseContent.courseDescription,
        CourseItems: mappedItems,
        FeedbackFormUrl: cachedCourseContent.FeedbackFormUrl,
        LearningFlowType: cachedCourseContent.LearningFlowType,
      };
    }

    return content as IContent | undefined;
  });
};

/**
 *
 * @returns {PromiseExtended<ILessonContentCache[]>} list of all downloaded lesson content
 */
export const getAllDownloadedLessonContent = (): PromiseExtended<
  ILessonContentCache[]
> => offlineDb.lessonContent.toArray();

/**
 *
 * @returns {PromiseExtended<IContentDeleteHistory[]>} list of all deleted lesson content for the last 90 days
 */

export const getDeletedLessonContent = (): PromiseExtended<
  IContentDeleteHistory[]
> => offlineDb.contentDeleteHistory.toArray();

/**
 *
 * @param courseItemId lesson unique identifier
 * processes the lesson content entry to delete and adds entry to delete history
 */
export const deleteLessonContent = async (courseItemId: number) => {
  try {
    await offlineDb.transaction(
      "rw",
      offlineDb.lessonContent,
      offlineDb.contentDeleteHistory,
      async () => {
        let lessonContentToDelete = await offlineDb.lessonContent.get(
          courseItemId
        );
        if (lessonContentToDelete) {
          const deleteHistoryItem: IContentDeleteHistory = {
            timestamp: new Date(),
            courseId: lessonContentToDelete.courseId,
            courseItemId: lessonContentToDelete.courseItemId,
            courseImage: lessonContentToDelete.courseImage,
            courseName: lessonContentToDelete.courseName,
            lessonName: lessonContentToDelete.lessonName,
            fileType: lessonContentToDelete.fileType,
            notifiedUsers: [GetUserInfo().Id],
          };

          await offlineDb.lessonContent.delete(courseItemId);
          await offlineDb.contentDeleteHistory.add(deleteHistoryItem);
        }
      }
    );
  } catch (error) {
    trackException(error as Error, "DELETE_LESSON_CONTENT_FROM_IDB");
  }
};

/**
 *
 * @param courseItemId lesson unique identifier
 * processes the lesson content entry to delete and adds entry to delete history
 */
export const deleteCourseContent = async (courseId: string) => {
  try {
    await offlineDb.transaction(
      "rw",
      offlineDb.lessonContent,
      offlineDb.contentDeleteHistory,
      async () => {
        await getLessonDownloadCount(courseId).then((value) => {
          value.forEach((courseContentToDelete) => {
            const deleteHistoryItem: IContentDeleteHistory = {
              timestamp: new Date(),
              courseId: courseContentToDelete.courseId,
              courseItemId: courseContentToDelete.courseItemId,
              courseImage: courseContentToDelete.courseImage,
              courseName: courseContentToDelete.courseName,
              lessonName: courseContentToDelete.lessonName,
              fileType: courseContentToDelete.fileType,
              notifiedUsers: [GetUserInfo().Id],
            };
            offlineDb.lessonContent.delete(courseContentToDelete.courseItemId);
            offlineDb.contentDeleteHistory.add(deleteHistoryItem);
          });
        });
      }
    );
  } catch (error) {
    trackException(error as Error, "DELETE_LESSON_CONTENT_FROM_IDB");
  }
};
/**
 *
 * delete content deleted before 90 days
 */
export const removeDeletedContent = async () => {
  try {
    const deletedContentFromDate = new Date();
    deletedContentFromDate.setUTCDate(
      deletedContentFromDate.getUTCDate() - AppConfig.deletedContentExpiration
    );
    await offlineDb.contentDeleteHistory
      .where("timestamp")
      .below(deletedContentFromDate)
      .delete();
  } catch (error) {
    trackException(error as Error, "DELETE_LESSON_CONTENTS");
  }
};

/**
 *
 * @param courseId courseId of the course content from the server
 * @param courseContent course content fetched from the server
 * @returns Observable wrapper on the dexie query for updating the data store
 */
export const updateCourseContentCache = (
  courseId: number,
  courseContent: IContent
) => {
  return defer(async () => {
    try {
      await offlineDb.transaction(
        "rw",
        offlineDb.courseContent,
        offlineDb.courseContent,
        offlineDb.courseItem,

        async () => {
          // separate the certificate from rest of lessons. Cannot store cert in courseitem table since certificate id is 0
          const [courseItems, certificateItem] = partition(
            courseContent.CourseItems,
            (item) => item.ItemType !== CourseItemType.Certificate
          );

          let courseItemsToCache: ICacheCourseItem[] = [];
          let courseItemIdsToCache: number[] = [];

          courseItems.forEach((c) => {
            courseItemsToCache.push({
              CourseItemId: c.CourseItemId,
              CourseId: courseId,
              CourseItem: c,
            });
            courseItemIdsToCache.push(c.CourseItemId);
          });

          // get stale course items
          let cachedCourseItemKeys = await offlineDb.courseItem
            .where("CourseId")
            .equals(courseId)
            .primaryKeys();

          let staleCourseItems = cachedCourseItemKeys.filter(
            (c) => !courseItemIdsToCache.includes(c)
          );

          // delete stale data & update db from incoming data
          await Promise.all([
            staleCourseItems.length
              ? offlineDb.courseItem.bulkDelete(staleCourseItems)
              : Promise.resolve(),
            offlineDb.courseItem.bulkPut(courseItemsToCache),
          ]);

          const cacheCourseContent: ICacheCourseContent = {
            CourseId: courseId,
            LearningFlowType: courseContent.LearningFlowType,
            FeedbackFormUrl: courseContent.FeedbackFormUrl,
            courseName: courseContent.courseName,
            courseDescription: courseContent.courseDescription,
            Certificate: certificateItem.length
              ? certificateItem[0]
              : undefined,
          };

          await offlineDb.courseContent.put(cacheCourseContent);
        }
      );
    } catch (error) {
      trackException(error as Error, "UPDATE_CACHE_COURSE_CONTENT");
    }
  });
};

/**
 *
 * @param courseItemId unique identifier for the lesson
 * @param downloadUrl download url of the lesson content
 */
export const downloadLessonContent = async (
  lessonName: string,
  fileType: LessonItemType,
  courseItemId: number,
  downloadUrl: string,
  courseName: string,
  courseId: string
) => {
  try {
    const response = checkOfficeDocumentLessonType(fileType) ? null : await fetch(downloadUrl);
    const fileLength = response !== null ? +(response.headers.get("Content-Length") || 0) : 1;

    if (fileLength <= AppConfig.maxLocalLessonDownloadSize) {
      const contentArrayBuffer = response !== null ? await response.arrayBuffer() : new ArrayBuffer(0);
      const contentType = response !== null ? response.headers.get("Content-type") as string : '';

      let courseContent = await offlineDb.course
        .where("ProductId")
        .equals(parseInt(courseId, 10))
        .first();

      const courseImage = courseContent?.CourseImage
        ? courseContent?.CourseImage
        : AppConfig.defaultCourseIcon;

      const totalCourses = courseContent?.CourseItemCount;
      const deletedContent = offlineDb.contentDeleteHistory
        .where("courseItemId")
        .equals(courseItemId);

      const deletedContentExists = (await deletedContent.count()) >= 1;

      if (deletedContentExists) {
        await deletedContent.delete();
      }

      const dataEntry: ILessonContentCache = {
        data: contentArrayBuffer,
        courseId,
        contentType,
        fileLength,
        courseItemId,
        courseName,
        lessonName,
        fileType,
        courseImage,
        totalCourses,
      };

      await offlineDb.lessonContent.put(dataEntry);
    } else {
      toastHelper(
        "DownloadFailedBody",
        "DownloadFailed",
        INotificationType.error
      );
    }
  } catch (error) {
    trackException(error as Error, "DOWNLOAD_CONTENT_FAILED");
    toastHelper(
      "DownloadFailedGenericBody",
      "DownloadFailed",
      INotificationType.error
    );
  }
};

/**
 *
 * @param currentUser unique userId to check if user has been notified of the deleted content
 * @returns resolved promise to true if if user has been notified of the deleted content
 *
 * resolved promise to false if user has not been notified of the deleted content
 */

export const checkUserNotified = (currentUser: number) => {
  return offlineDb.contentDeleteHistory
    .toArray()
    .then((item) => {
      const isNotified = Object.entries(item).filter(([_, value]) => {
        return !value.notifiedUsers?.includes(currentUser);
      });
      return isNotified;
    })
    .then((res) => {
      return res.length > 0 ? true : false;
    });
};

/**
 *
 * @param currentUser unique userId to check if user has been notified of the deleted content
 * @returns updates notified users when user checks all the deleted contents
 */

export const updateNotifiedUsers = async (currentUser: number) => {
  await offlineDb.transaction(
    "rw",
    offlineDb.contentDeleteHistory,
    async () => {
      const getDeletedLessonContent =
        await offlineDb.contentDeleteHistory.toArray();
      Object.entries(getDeletedLessonContent).map(([key, value]) => {
        const notifiedUsers = !value.notifiedUsers?.includes(currentUser);
        if (notifiedUsers) {
          value.notifiedUsers?.push(currentUser);
          offlineDb.contentDeleteHistory.update(value.courseItemId, value);
        }
        return value;
      });
    }
  );
};

export const checkLocalMediaExists = (
  lessonId: number
): Promise<{
  isLessonDownloaded: boolean;
  lessonContent: ILessonContentCache | undefined;
}> => {
  return new Promise<{
    isLessonDownloaded: boolean;
    lessonContent: ILessonContentCache | undefined;
  }>((resolve: Function) => {
    offlineDb.lessonContent
      .get(lessonId)
      .then((value) =>
        resolve({ isLessonDownloaded: true, lessonContent: value })
      )
      .catch(() =>
        resolve({ isLessonDownloaded: false, lessonContent: undefined })
      );
  });
};

/**
 * @param courseId courseId of the course content
 * @param certificateURL certificate URL from the server
 * @returns Observable wrapper on the dexie query for updating the data store
 */
export const updateCourseCertificateCache = (
  courseId: number,
  certificateURL: string
) => {
  return defer(async () => {
    try {
      await offlineDb.transaction("rw", offlineDb.courseContent, async () => {
        let courseContent = await offlineDb.courseContent
          .where("CourseId")
          .equals(courseId)
          .first();
        if (courseContent && courseContent.Certificate) {
          let certData = courseContent.Certificate.Data as ICertificateData;
          certData.URL = certificateURL;
          await offlineDb.courseContent.put(courseContent);
        }
      });
    } catch (error) {
      trackException(error as Error, "UPDATE_COURSE_CERTIFICATE");
    }
  });
};

/**
 *
 * @returns whether the file type is supported for offline viewing
 * in Progressive Web App installation
 */
export const checkPWAOfflineSupport = (
  currentLesson: ILessonData
) => {
  switch (currentLesson.LessonType) {
    case LessonItemType.Pdf:
    case LessonItemType.Video:
    case LessonItemType.Audio:
    case LessonItemType.Epub:
      return true;
      
    case LessonItemType.HTML:
      if (currentLesson.FileExtension === '.html' || currentLesson.FileExtension === '.htm') {
        return true;
      } else {
        return false;
      }

    default:
      return false;
  }
};

/**
 *
 * @returns whether the file type is supported for offline viewing
 * in Trusted Web Activity launch mode
 */
export const checkTWAOfflineSupport = (
  currentLesson: ILessonData
) => {
  return checkPWAOfflineSupport(currentLesson) || checkOfficeDocumentLessonType(currentLesson.LessonType);
};

export const checkOfficeDocumentLessonType = (
  lessonType: LessonItemType
): boolean => {
  switch (lessonType) {
    case LessonItemType.Docx:
    case LessonItemType.Doc:
    case LessonItemType.Pptx:
    case LessonItemType.Ppt:
    case LessonItemType.Xlsx:
    case LessonItemType.Xls:
      return true;

    default:
      return false;
  }
};

export const getLessonDownloadCount = async (courseId: string) => {
  const item = await offlineDb.lessonContent
    .where({ courseId })
    .toArray();

  return item;
};

export const checkLessonDownloaded = async (lessonId: number) => {
  const item = await offlineDb.lessonContent
    .where("courseItemId")
    .equals(lessonId)
    .first();

  if (item) {
    return true;
  }

  return false;
};