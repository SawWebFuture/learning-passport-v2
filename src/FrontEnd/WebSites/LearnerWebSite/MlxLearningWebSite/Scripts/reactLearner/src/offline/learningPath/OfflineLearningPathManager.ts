import { defer, Observable } from 'rxjs';
import { map, omit } from 'lodash';
import { ICacheLearningPath, ILearningPath } from '../../redux/learningpath/models';
import { offlineDb } from '../OfflineDataStore';
import { trackException } from '../../utils/AppInsightHelper';
import { ICacheCourse } from '../../redux/course/models';

/**
 * Cold-promise observable returning learning path
 * @returns {Observable<ILearningPath>}
 */
export const getLearningPathFromOfflineStore = (learningPathId: number): Observable<ILearningPath | undefined> => {
  return defer(async () => {
    const cachedLearningPath = await offlineDb.learningPath.where('id').equals(learningPathId).first();
    let learningPath: ILearningPath | undefined;
    
    if (cachedLearningPath) {
      if (cachedLearningPath.courseIds && cachedLearningPath.courseIds.length > 0) {
        const cachedCourses = await offlineDb.course.where('ProductId').anyOf(cachedLearningPath.courseIds).toArray();
        learningPath = cachedLearningPath.LearningPath;
        learningPath.courses = cachedCourses;
      }
    }

    return learningPath;
  });
}

  /**
 * 
 * @param learningPath learning path courses fetched from network
 * @returns Observable wrapper on the dexie query for updating the data store
 */
export const updateLearningPathCache = (learningPath: ILearningPath) => {
  return defer(async () => {
    try {
      await offlineDb.transaction('rw', offlineDb.learningPath, offlineDb.course, async () => {
        let incomingCourseIds: number[] = [];
        
        if (learningPath.courses) {
          // get & update cachedCourses with incoming data, if not found return incoming course
          incomingCourseIds = map(learningPath.courses, course => course.ProductId);
          const cachedCourses = await offlineDb.course.where('ProductId').anyOf(incomingCourseIds).toArray();
          const coursesToUpdate = map(learningPath.courses, (course) => {
            let cachedCourse = cachedCourses.find(c => c.ProductId == course.ProductId);
            if (cachedCourse) {
              cachedCourse.PublishedLessonCount = course.PublishedLessonCount;
              return cachedCourse;
            }
            return {
              ...course
            } as ICacheCourse;
          });

          await offlineDb.course.bulkPut(coursesToUpdate);

          learningPath = omit(learningPath, ['courses']);
        }
        const learningPathToUpdate = {
          id: learningPath.id,
          LearningPath: learningPath,
          courseIds: incomingCourseIds,
        } as ICacheLearningPath;
        await offlineDb.learningPath.put(learningPathToUpdate);
      });
    } catch (error) {
      trackException(error as Error, 'GET_LEARNINGPATH_COURSES_RECIEVE_UPDATE_CACHE');
    }
  })
};