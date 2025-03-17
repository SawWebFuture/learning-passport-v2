import React from "react";
import { useDispatch } from "react-redux";
import { createWorkerFactory, useWorker } from "@shopify/react-web-worker";

import { ICourseItem } from "../../redux/lesson/models";
import {
  AddOfflineDownloadingCourseId,
  DeleteOfflineDownloadingCourseId,
} from "../../redux/course/actions";

import { Translation } from "react-i18next";
import { PrimaryButton } from "@fluentui/react";
import { engTranslateOption } from "../../utils/TranslationsHelper";
import { SaveCourseButtonStyles } from "./styles";

interface IProps {
  lessonsList: ICourseItem[];
  courseId: string;
  courseName: string;
  updateCourseDowloadedStatus: () => void;
}

const workerFactory = createWorkerFactory(() => import("./ContentDownloadWorker"));

const WorkersComponent = ({ lessonsList, courseId, courseName, updateCourseDowloadedStatus }: IProps) => {
  const worker = useWorker(workerFactory);
  const dispatch = useDispatch();

  const updateStatus = (courseId: string) => {
    dispatch(DeleteOfflineDownloadingCourseId.create({ courseId: courseId }));

    // Update the status after download the all lessons
    updateCourseDowloadedStatus();
  };

  /**
   * Click handler to initiate course download to indexedDB for offline viewing
   * This event is performing on another thread
   */
  const runWorker = () => {
    dispatch(AddOfflineDownloadingCourseId.create({ courseId: courseId }));

    worker.onSaveCourseForOffline(
      updateStatus,
      lessonsList,
      courseId,
      courseName
    );
  };

  return (
    <Translation>
      {(translate) =>
        <PrimaryButton
          text={translate("SaveCourseForOffline") as string}
          aria-label={translate("SaveCourseForOffline", engTranslateOption)}
          onClick={runWorker}
          styles={SaveCourseButtonStyles()} />
      }
    </Translation>
  );
};
export default WorkersComponent;