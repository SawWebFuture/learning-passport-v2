import {
  CREATE_MEETING_COMMAND,
  MEETING_CREATED_EVENT,
  UPDATE_MEETING_COMMAND,
} from "./actions";
import { createMeetingService, updateMeetingService } from "./service";
import { history as hashHistory } from "../Meeting.jsx";

export function MeetingCreationMiddleware(
  action,
  state,
  dispatch,
  instance,
  accounts
) {
  const service = createMeetingService();
  const updateService = updateMeetingService();

  if (action.type === CREATE_MEETING_COMMAND) {
    service
      .createMeeting(action.meeting, action.items, instance, accounts)
      .then((meeting) => {
        dispatch({
          type: MEETING_CREATED_EVENT,
          meeting,
        });
      })
      .catch((error) => {
        hashHistory.push("/error");
      });
  }

  if (action.type === UPDATE_MEETING_COMMAND) {
    updateService
      .updateMeeting(
        action.meeting,
        action.items,
        action.id,
        instance,
        accounts
      )
      .then((meeting) => {
        dispatch({
          type: MEETING_CREATED_EVENT,
          meeting,
        });
      })
      .catch((error) => {
        hashHistory.push("/error");
      });
  }

  if (action.type === MEETING_CREATED_EVENT) {
    hashHistory.push("/copyMeeting");
  }
}
