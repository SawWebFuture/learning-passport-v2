import { QuizType } from '../redux/lesson/models';

/**
 * Gets the Quiz Icon Image Url
 *
 * @param {QuizType} type
 * @returns {string}
 */
export const getQuizIcon = (type: QuizType): string => {
  switch (type) {
    case QuizType.Exam:
      // todo: shift to assets for sw caching (full offline)
      return require('../../../../Content/images/exam_icon.svg');
    case QuizType.Practice:
      return require('../assets/quiz-thumb.svg');
    default:
      return '';
  }
};