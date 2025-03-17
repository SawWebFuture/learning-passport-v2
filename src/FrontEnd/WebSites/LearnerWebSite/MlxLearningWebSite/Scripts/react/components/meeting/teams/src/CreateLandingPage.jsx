import React, { useContext } from "react";
import { Stack, Text, PrimaryButton, FontWeights } from "@fluentui/react";
import { CHECK_FOR_SIGNEDIN_USER_COMMAND } from "./auth/actions";
import { SET_MEETING_COMMAND } from "./meeting-creator/actions";
import { Header } from "./components/header.jsx";
import { createDefaultMeetingInput } from "./meeting-creator/models";
import calendar from "../../../../assets/calendar.svg";
import { AuthContext } from "./auth/AuthStore/AuthState.js";
import { MeetingCreationContext } from "./meeting-creator/MeetingCreationStore/MeetingCreationState";
import "./Meeting.css";
import { history as hashHistory } from "./Meeting.jsx";

const boldStyle = { root: { fontWeight: FontWeights.semibold } };

const onNewMeeting = (dispatch) => {
  dispatch({
    type: SET_MEETING_COMMAND,
    meeting: createDefaultMeetingInput(),
  });
  hashHistory.push("/createMeeting");
};

const checkForSignedInUser = (dispatch) => {
  dispatch({
    type: CHECK_FOR_SIGNEDIN_USER_COMMAND,
  });
};

function CreateLandingPage(props) {
  const [authState, authDispatch] = useContext(AuthContext);
  const [meetingCreationState, meetingCreationDispatch] = useContext(
    MeetingCreationContext
  );

  React.useEffect(() => {
    checkForSignedInUser(authDispatch);
  }, []);

  return (
    <>
      <Header translate={props.translate} />
      <Stack
        className="container"
        horizontalAlign="center"
        verticalAlign="center"
        verticalFill
        tokens={{
          childrenGap: 35,
        }}
      >
        <img
          className="splashImage"
          src={calendar}
          alt={props.translate("MeetingLogoAltText")}
        />
        <Text variant="xLargePlus" styles={boldStyle}>
          {props.translate("MeetingScheduleHeader")}
        </Text>
        <Text variant="medium">{props.translate("MeetingSubHeader")}</Text>
        <PrimaryButton
          className="teamsButton"
          onClick={() => onNewMeeting(meetingCreationDispatch)}
          text={props.translate("CreateMeeting")}
          ariaLabel="Create meeting link"
        ></PrimaryButton>
      </Stack>
    </>
  );
}

export default CreateLandingPage;
