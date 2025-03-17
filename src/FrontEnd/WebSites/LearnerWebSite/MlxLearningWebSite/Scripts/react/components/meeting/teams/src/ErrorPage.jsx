import React, { useContext } from "react";
import {
  Stack,
  Text,
  FontWeights,
  PrimaryButton,
  DefaultButton,
} from "@fluentui/react";
import { CREATE_MEETING_COMMAND, ERROR_BACK } from "./meeting-creator/actions";
import { Header } from "./components/header";
import errorImage from "../../../../assets/genericError.svg";
import { MeetingCreationContext } from "./meeting-creator/MeetingCreationStore/MeetingCreationState.js";
import { history as hashHistory } from "./Meeting.jsx";
import "./Meeting.css";

const boldStyle = { root: { fontWeight: FontWeights.semibold } };

const back = (dispatch) => {
  dispatch({
    type: ERROR_BACK,
  });
  hashHistory.goBack();
};

const retryCreateMeeting = (dispatch, meeting) => {
  hashHistory.replace("/createMeeting");
  dispatch({
    type: CREATE_MEETING_COMMAND,
    meeting,
  });
};

function ErrorPageComponent(props) {
  const [meetingCreationState, meetingCreationDispatch] = useContext(
    MeetingCreationContext
  );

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
          src={errorImage}
          alt={props.translate("ErrorPageAltText")}
        />
        <Text variant="xLargePlus" styles={boldStyle}>
          {props.translate("ErrorPageHeading")}
        </Text>
        <Text variant="medium" className="uTextCenter">
          {props.translate("ErrorPageSubHeading")}
        </Text>
        <Stack horizontal tokens={{ childrenGap: 10 }}>
          <DefaultButton
            className="teamsButtonInverted"
            onClick={() => back(meetingCreationDispatch)}
            ariaLabel="Back"
          >
            {props.translate("ErrorPageBack")}
          </DefaultButton>
          <PrimaryButton
            className="teamsButton"
            onClick={() =>
              retryCreateMeeting(
                meetingCreationDispatch,
                meetingCreationState.inputMeeting
              )
            }
            ariaLabel="Try again"
          >
            {props.translate("ErrorPageTryAgain")}
          </PrimaryButton>
        </Stack>
      </Stack>
    </>
  );
}

export default ErrorPageComponent;
