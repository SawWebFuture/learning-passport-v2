import {
  SET_MEETING_COMMAND,
  MEETING_CREATED_EVENT,
  CREATE_MEETING_COMMAND,
  UPDATE_MEETING_COMMAND,
  SET_UPDATE_MEETING_COMMAND,
  RETURN,
  ERROR_BACK,
} from "../actions";
import _ from "lodash";
import { createDefaultMeetingInput } from "../models";

const loadInitialState = () => {
  return {
    inputMeeting: createDefaultMeetingInput(),
    creationInProgress: false,
  };
};

export default (state, action) => {
  switch (action.type) {
    case SET_MEETING_COMMAND:
      return {
        ...state,
        inputMeeting: _.cloneDeep(action.meeting),
      };
    case SET_UPDATE_MEETING_COMMAND:
      return {
        ...state,
        createdMeeting: action.oldMeeting,
      };
    case CREATE_MEETING_COMMAND:
      return {
        ...state,
        creationInProgress: true,
      };
    case UPDATE_MEETING_COMMAND:
      return {
        ...state,
        creationInProgress: true,
      };
    case MEETING_CREATED_EVENT:
      return {
        ...state,
        createdMeeting: action.meeting,
        id: action.meeting.id,
        creationInProgress: false,
      };
    case ERROR_BACK:
      return {
        ...state,
        creationInProgress: false,
      };
    case RETURN:
      return loadInitialState();
    // falls through
    default:
      return state;
  }
};
