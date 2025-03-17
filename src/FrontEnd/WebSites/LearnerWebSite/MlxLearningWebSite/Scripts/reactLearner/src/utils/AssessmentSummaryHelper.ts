import { QuizType } from "../redux/lesson/models";

/**
 * Helper methods related to Assessment summary.
 * */
export class AssessmentSummaryHelper {
  /**
   * Get Assessment Summary Button details including button text, button Href and aria-label
   *
   * @public
   * @param {boolean} hasMoreLessons
   * @param {()=> string} getNextLessonURL
   * @param {boolean} passed
   * @param {string | number} courseId
   * @param {string | number} lessonId
   * @param {string} quizType
   * @returns {string[]}
   * @memberof AssessmentSummaryHelper
   */
  public static GetSummaryButtonDetails(
    hasMoreLessons: boolean,
    getNextLessonURL: () => string,
    passed: boolean,
    courseId: string | number,
    lessonId: string | number,
    quizType: string,
    setReloadCourseContent: (value: boolean) => void
  ): string[] {
    let route: string = "";
    let buttonText: string = "";

    const handleCloseAndExit = () => {
      route = "/course/my-courses";
      buttonText = "CloseAndExit";
    };

    const handleHasMoreLessons = () => {
      if (hasMoreLessons) {
        route = getNextLessonURL();
        if (route.indexOf("#") == 0) {
          route = route.substr(1);
        }
        buttonText = "BackToCourse";
        setReloadCourseContent(false);
      } else {
        handleCloseAndExit();
        setReloadCourseContent(true);
      }
    };

    if (passed) {
      handleHasMoreLessons();
    } else {
      if (quizType == QuizType.Exam) {
        route = `/course/${courseId}/item/${lessonId}`;
        buttonText = "TakeCourseAgain";
        setReloadCourseContent(false);
      } else {
        handleHasMoreLessons();
      }
    }

    return [buttonText, route];
  }
}