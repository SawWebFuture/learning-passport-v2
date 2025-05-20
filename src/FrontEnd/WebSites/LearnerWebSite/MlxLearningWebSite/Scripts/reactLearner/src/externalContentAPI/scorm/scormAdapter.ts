import { ExternalContentMetadata } from "../../redux/lesson/models";
import { externalContentMiddleware } from "../externalContentMiddleware";
import { isSCOComplete, ScormLessonStatus } from "./scormHelper";

const getDataModel = (id: number, name: string) => {
  const scormDataModel = {
    "cmi.core.student_id": {
        "initialValue": id,
        "readWrite": "r",
        "writeErrorCode": "403"
    },
    "cmi.core.student_name": {
        "initialValue": name,
        "readWrite": "r",
        "writeErrorCode": "403"
    },
    "cmi.core.lesson_location": {
        "initialValue": "",
        "readWrite": "rw",
    },
    "cmi.core.lesson_status": {
        "initialValue": "not attempted",
        "readWrite": "rw",
    },
    "cmi.core._children": {
      "initialValue":"student_id,student_name,lesson_location,credit,lesson_status,entry,score,total_time,exit,session_time",
      "readWrite": "r",
      "writeErrorCode": "402"
    },
    "cmi.core.score._children": {
        "initialValue": "raw,min,max",
        "readWrite": "r",
        "writeErrorCode": "402"
    },
    "cmi.core.score.raw": {
        "initialValue": "",
        "readWrite": "rw",
    },
    "cmi.core.score.max": {
        "initialValue": "",
        "readWrite": "rw",
    },
    "cmi.core.score.min": {
        "initialValue": "",
        "readWrite": "rw",
    },
    "cmi.launch_data": {
        "initialValue": "",
        "readWrite": "rw",
    },
    "cmi.suspend_data": {
        "initialValue": "",
        "readWrite": "rw",
    },
    "cmi.core.credit": {
        "initialValue": "credit",
        "readWrite": "rw",
    },
    "cmi.core.entry": {
        "initialValue": "ab-initio",
        "readWrite": "rw",
    },
    "cmi.core.exit": {
        "initialValue": "",
        "readWrite": "rw",
    },
    "cmi.core.total_time": {
        "initialValue": "0000:00:00",
        "readWrite": "rw",
    },
    "cmi.core.session_time": {
        "initialValue": "",
        "readWrite": "rw",
    },
  }
  return scormDataModel;
}

const scormErrors = {
  "0": "No error",
  "101": "General exception",
  "201": "Invalid argument error",
  "202": "Element cannot have children",
  "203": "Element not an array. Cannot have count",
  "301": "Not initialized",
  "401": "Not implemented error",
  "402": "Invalid set value, element is a keyword",
  "403": "Element is read only",
  "404": "Element is write only",
  "405": "Incorrect data type",
};

const strTrue = "true";
const strFalse = "false";

export class ScormAdapter {
  private static currentScoID: string = "";
  private static nextScoID: string = "";
  private static courseItemId: number = -1;
  private static nextCourseItemId: number = -1;
  private static user = GetUserInfo();
  private static isInitialized = {};
  private static errorCode: string = "0";
  private static intialDataModel = {};
  private static isComplete = {};
  private static isFinishCalledBeforeInitialize: boolean = false;

  static initializeScormLessonMetadata = (scoIds: string[], courseItemId: number, isLessonChange: boolean, scoId: string) => {    
    ScormAdapter.isComplete[courseItemId] = false;
    ScormAdapter.errorCode = "0"; // No error
    ScormAdapter.nextCourseItemId = -1;
    ScormAdapter.intialDataModel = Object.assign({}, getDataModel(ScormAdapter.user.Id, ScormAdapter.user.Name));
    let scormLessonMetadata: ExternalContentMetadata = {};
    if (isLessonChange && ScormAdapter.courseItemId !== -1 && ScormAdapter.isInitialized[ScormAdapter.courseItemId] && !this.isFinishCalledBeforeInitialize) {
      ScormAdapter.nextCourseItemId = courseItemId;
      ScormAdapter.setNextScoId(scoId);
    }
    
    else {
      ScormAdapter.courseItemId = courseItemId;
      ScormAdapter.setCurrentScoId(scoId);
    }
    
    let learnerMetadata = externalContentMiddleware.GetCourseItemMetadata(courseItemId);
    if (!learnerMetadata) {
      for (let index = 0; index < scoIds.length; index++) {
        const scoid = scoIds[index];
        let data = {};
        for (const key in ScormAdapter.intialDataModel) {
          if (Object.prototype.hasOwnProperty.call(ScormAdapter.intialDataModel, key)) {
            data[key] = ScormAdapter.intialDataModel[key].initialValue;
          }
        } 
        scormLessonMetadata[scoid] = data;
      }
      externalContentMiddleware.SetCourseItemMetadata(courseItemId, scormLessonMetadata);
    }
  };

  static setCurrentScoId = (scoid: string) => {
    ScormAdapter.currentScoID = scoid;
  };

  static setNextScoId = (scoid: string) => {
    ScormAdapter.nextScoID = scoid;
  };

  private static _isLessonComplete = (courseItemId: number): boolean => {
    let isComplete = true;
    const metadata = externalContentMiddleware.GetCourseItemMetadata(courseItemId);
    for (const sco in metadata) {
      if (Object.prototype.hasOwnProperty.call(metadata, sco)) {
        const status = metadata[sco]["cmi.core.lesson_status"];
        if (!isSCOComplete(status)) {
          isComplete = false;
          break;
        }
      }
    }
    return isComplete;
  };

  private static _calculateScore = (metadata: ExternalContentMetadata): number => {
    let total = 0;
    for (const sco in metadata) {
      if (Object.prototype.hasOwnProperty.call(metadata, sco)) {
        if (metadata[sco].hasOwnProperty("cmi.core.score.raw")) {
          const score_raw = parseFloat(metadata[sco]["cmi.core.score.raw"]);
          if (!isNaN(score_raw)) {
            total += score_raw;
          }
        }
      }
    }
    return total;
  }

  static SCORMAPI = {
    LMSInitialize: (): boolean => {
      ScormAdapter.isInitialized[ScormAdapter.courseItemId] = true;
      this.isFinishCalledBeforeInitialize = false;
      return true;
    },
    LMSGetValue: (key: string): string => {
      if (!ScormAdapter.isInitialized[ScormAdapter.courseItemId]) {
        ScormAdapter.errorCode = "301"; // Not initialized - key not initialized
        return strFalse;
      }
      const metadata = externalContentMiddleware.GetCourseItemMetadata(ScormAdapter.courseItemId);
      if (metadata && ScormAdapter.currentScoID !== "" && metadata[ScormAdapter.currentScoID]) {
        if (metadata[ScormAdapter.currentScoID].hasOwnProperty(key)) {
          return metadata[ScormAdapter.currentScoID][key];
        }
        else {
          ScormAdapter.errorCode = "401"; // Not implemented error - key not present in metadata
          return strFalse;
        }
      }
      return strFalse;
    },
    LMSSetValue: (key: string, value: string): string => {
      if (!ScormAdapter.isInitialized[ScormAdapter.courseItemId]) {
        ScormAdapter.errorCode = "301"; // Not initialized - key not initialized
        return strFalse;
      }
      let courseItemId = ScormAdapter.courseItemId;
      const metadata = externalContentMiddleware.GetCourseItemMetadata(courseItemId);
      if (metadata && ScormAdapter.currentScoID !== "") {
        if (metadata[ScormAdapter.currentScoID]) {
          if (metadata[ScormAdapter.currentScoID].hasOwnProperty(key) &&
            ScormAdapter.intialDataModel[key]) {
            if (ScormAdapter.intialDataModel[key].readWrite !== "r") {
              metadata[ScormAdapter.currentScoID][key] = value;
            }
            else {
              ScormAdapter.errorCode = "404"; // Element(key) is write only - 
              return strFalse;
            }
          } else {
            metadata[ScormAdapter.currentScoID][key] = value;
          }
        }
        externalContentMiddleware.SetCourseItemMetadata(courseItemId, metadata);
        return strTrue;
      }
      return strFalse;
    },
    LMSCommit: (): boolean => {
      let courseItemId = ScormAdapter.courseItemId;
      if (!ScormAdapter.isInitialized[courseItemId]) {
        ScormAdapter.errorCode = "301"; // Not initialized - key not initialized
        return false;
      }
      let isCompleted = ScormAdapter._isLessonComplete(courseItemId) ? ScormLessonStatus.Completed : ScormLessonStatus.NotCompleted;
      externalContentMiddleware.UpdateCourseModuleStatus(courseItemId, isCompleted, 0);
      return true;
    },
    LMSFinish: (): boolean => {
      let courseItemId = ScormAdapter.courseItemId;
      if (!ScormAdapter.isInitialized[courseItemId]) {
        ScormAdapter.errorCode = "301"; // Not initialized - key not initialized
        return false;
      }
      
      const metadata = externalContentMiddleware.GetCourseItemMetadata(courseItemId);
      if (!metadata) {
        return false;
      }
      if (metadata[ScormAdapter.currentScoID]["cmi.core.lesson_status"] === ScormLessonStatus.NotAttempted) {
        metadata[ScormAdapter.currentScoID]["cmi.core.lesson_status"] = ScormLessonStatus.Completed;
      }

      //to do - check for quiz score whether it is actually complete or not, do not set complete status right away - check with PM
      externalContentMiddleware.SetCourseItemMetadata(courseItemId, metadata);
      ScormAdapter.isComplete[courseItemId] = true;
      if (ScormAdapter.nextScoID != "") {
        ScormAdapter.currentScoID = ScormAdapter.nextScoID;
      }
      if (ScormAdapter.nextCourseItemId !== -1) {
        ScormAdapter.courseItemId = ScormAdapter.nextCourseItemId;
      }

      const isCompleted = ScormAdapter._isLessonComplete(courseItemId) ? ScormLessonStatus.Completed : ScormLessonStatus.NotCompleted;
      const score = ScormAdapter._calculateScore(metadata);
      externalContentMiddleware.UpdateCourseModuleStatus(courseItemId, isCompleted, score);
      this.isFinishCalledBeforeInitialize = true;
      return true;
    },
    LMSGetLastError: (): string => {
      return ScormAdapter.errorCode;
    },
    LMSGetErrorString: (errorCode: string): string => {
      return scormErrors[errorCode] || scormErrors[ScormAdapter.errorCode];
    },
    LMSGetDiagnostic: (): string => {
        return scormErrors[ScormAdapter.errorCode];
    },
  };
}
