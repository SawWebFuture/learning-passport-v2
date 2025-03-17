export const ScormLessonStatus = {
  Browsed: "browsed",
  Completed: "completed",
  Passed: "passed",
  Failed: "failed",
  NotCompleted: "notCompleted",
  NotAttempted: "not attempted",
};

export const isSCOComplete = (status: string) => {
  return (
    status === ScormLessonStatus.Completed ||
    status === ScormLessonStatus.Browsed ||
    status === ScormLessonStatus.Passed
  );
};
