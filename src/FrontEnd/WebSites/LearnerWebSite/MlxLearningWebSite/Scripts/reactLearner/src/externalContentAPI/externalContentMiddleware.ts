import { store } from '../index';
import { PostCourseModuleStatusRequest } from '../redux/course/actions';
import { SetCourseItemScormMetadata } from '../redux/lesson/actions';
import { ILessonData, ILessonItem, ExternalContentMetadata } from '../redux/lesson/models';

interface IExternalContentMiddleware {
  UpdateCourseModuleStatus: (courseItemId: number, status: string, score: number) => void;
  GetCourseItemMetadata: (courseItemId: number) => ExternalContentMetadata | null;
  SetCourseItemMetadata: (courseItemId: number, metdata: ExternalContentMetadata) => void;
}

export const externalContentMiddleware: IExternalContentMiddleware = {
  UpdateCourseModuleStatus: (courseItemId: number, status: string, score: number): void => {
    const lesson = store.getState().lessons.lessons[courseItemId] as ILessonItem;
    store.dispatch(PostCourseModuleStatusRequest.create({
      request: {
        courseModuleStatus: [{
          id: (lesson.Data as ILessonData).Id,
          status,
          score,
          metadata: JSON.stringify(lesson.ParsedMetadata)
        }]
      },
      lessonId: lesson.CourseItemId
    }));
  },
  GetCourseItemMetadata: (courseItemId: number): ExternalContentMetadata | null => {
    const lessonItem = store.getState().lessons.lessons[courseItemId];
    const metadata = (lessonItem as ILessonItem).ParsedMetadata;
    return metadata ? metadata : null;
  },
  SetCourseItemMetadata: (courseItemId: number, metadata: ExternalContentMetadata): void => {
    store.dispatch(
      SetCourseItemScormMetadata.create({
        data: metadata,
        courseItemId: courseItemId,
      })
    );
  }
}