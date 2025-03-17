import React from "react";
import { DefaultButton, Dialog, DialogFooter, DialogType } from "@fluentui/react";

import { ICourseItem } from "../../redux/lesson/models";

import { Translation } from "react-i18next";
import { engTranslateOption } from "../../utils/TranslationsHelper";
import SaveCourseButton from "../SaveCourseButton";

interface IProps {
  showDialog: boolean;
  courseName: string;
  courseDescription: string;
  dismissDownloadModal: () => void;
  courseId: string;
  lessonsList: ICourseItem[];
  updateCourseDowloadedStatus: () => void;
}

const SaveCourseDialog = ({
  showDialog,
  courseId,
  courseName,
  courseDescription,
  lessonsList,
  updateCourseDowloadedStatus,
  dismissDownloadModal
}: IProps) => {
  return (
    <Dialog
      hidden={!showDialog}
      onDismiss={dismissDownloadModal}
      dialogContentProps={{
        type: DialogType.largeHeader,
        title: courseName,
        subText: courseDescription
      }}
      modalProps={{
        isBlocking: true
      }}
      maxWidth={"75vw"}
    >
      <DialogFooter>
        <Translation>
          {(translate) =>
            <DefaultButton
              text={translate("Cancel")}
              aria-label={translate("Cancel", engTranslateOption)}
              onClick={dismissDownloadModal}
            />
          }
        </Translation>
        <SaveCourseButton
          updateCourseDowloadedStatus={updateCourseDowloadedStatus}
          key={courseId}
          lessonsList={lessonsList}
          courseName={courseName}
          courseId={courseId}
        />
      </DialogFooter>
    </Dialog>
  );
};

export default SaveCourseDialog;
