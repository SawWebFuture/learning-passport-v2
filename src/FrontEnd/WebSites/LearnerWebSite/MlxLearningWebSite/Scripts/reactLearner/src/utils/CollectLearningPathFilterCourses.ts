import { ILearningPath } from '../redux/learningpath/models';

//TODO merge utility methods later
export function CollectLearningPathFilterCourses(learningPaths: ILearningPath[]): Set<number> {
  return learningPaths.reduce((acc: Set<number>, curr: ILearningPath) => {
    curr.adminEnrolledCourseIds && curr.adminEnrolledCourseIds.forEach(courseId => acc.add(courseId));
    return acc;
  }, new Set<number>());
}