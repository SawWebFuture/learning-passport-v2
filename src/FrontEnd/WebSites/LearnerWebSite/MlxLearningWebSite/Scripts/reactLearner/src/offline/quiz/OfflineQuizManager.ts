import { defer } from 'rxjs';
import { IQuizItem } from '../../redux/lesson/models';
import { trackException } from '../../utils/AppInsightHelper';
import { offlineDb } from '../OfflineDataStore';

export const updateQuizCompletionStatusCache = (
    quizId: number,
    isCompleted: boolean,
    score: number,
) => {
  return defer(async () => {
    try {
      await offlineDb.transaction('rw', offlineDb.courseItem, async () => {
        let cachedQuiz = await offlineDb.courseItem.where('CourseItemId').equals(quizId).first();
        if (cachedQuiz) {
          let quiz = cachedQuiz.CourseItem as IQuizItem;
          if (isCompleted) {
            quiz.CompletionPercentage = 100;
          }
          quiz.Data.QuizData.NumOfUserAttempts += 1;
          quiz.Data.QuizData.Score = parseFloat(score.toFixed(1));
          cachedQuiz.CourseItem = quiz;
          await offlineDb.courseItem.put(cachedQuiz);
        }
      });
    } catch (error) {
      trackException(error as Error, 'UPDATE_QUIZ_COMPLETION_STATUS_CACHE');
      throw error;
    }
  });
};
