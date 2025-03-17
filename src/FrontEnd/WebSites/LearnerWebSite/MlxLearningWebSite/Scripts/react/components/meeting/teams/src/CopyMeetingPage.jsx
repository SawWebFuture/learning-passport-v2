import React, { useContext, useState } from "react";
import {
  Stack,
  Text,
  PrimaryButton,
  TextField,
  FontIcon,
  IconButton,
} from "@fluentui/react";
import { Header } from "./components/header";
import { MeetingContext } from "./meetingStore/MeetingState";
import "./Meeting.css";
import { MeetingCreationContext } from "./meeting-creator/MeetingCreationStore/MeetingCreationState.js";
import { history as hashHistory } from "./Meeting.jsx";
import meetingSuccess from "../../../../assets/meetingSuccess.svg";

const onCopyToClipboard = (meeting, setCopied, translate) => {
  setCopied(true);
  const str =
    document.getElementById("copy")?.innerHTML ||
    translate("CopyPageFailedCopy");

  function listener(e) {
    if (!e || !e.clipboardData) {
      return;
    }

    e.clipboardData.setData("text/html", str);
    e.clipboardData.setData(
      "text/plain",
      meeting?.joinWebUrl ?? translate("CopyPageFailedCopy")
    );
    e.preventDefault();
  }
  document.addEventListener("copy", listener);
  document.execCommand("copy");
  document.removeEventListener("copy", listener);
};

const editMeeting = (meeting, meetingContextDispatch, id) => {
  meetingContextDispatch({ type: "SET_ID", payload: id });
  meetingContextDispatch({ type: "SET_CREATED_MEETING", payload: meeting });
  hashHistory.push("/editMeeting");
};

function CopyMeetingPageComponent(props) {
  const [meetingContextState, meetingContextDispatch] = useContext(
    MeetingContext
  );
  const [meetingCreationState, meetingCreationDispatch] = useContext(
    MeetingCreationContext
  );
  const [copied, setCopied] = useState(false);
  var url = meetingCreationState.createdMeeting?.joinWebUrl;
  var startTime = meetingCreationState.createdMeeting?.startDateTime
    .local()
    .format("HH:mm");
  var endTime = meetingCreationState.createdMeeting?.endDateTime
    .local()
    .format("HH:mm");
  var startDay = meetingCreationState.createdMeeting?.startDateTime
    .local()
    .format("LL");
  var subject = meetingCreationState.createdMeeting?.subject;

  return (
    <>
      <Header translate={props.translate} />
      <Stack
        className="container"
        verticalFill
        tokens={{
          childrenGap: 35,
          padding: 10,
        }}
      >
        <Stack.Item align="center" className="meetingCardContainer">
          <img
            className="meetingSuccess"
            src={meetingSuccess}
            alt={props.translate("CopyPageMeetingSuccessful")}
          />

          <Text block variant="xLarge" className="meetingCardHeader">
            {props.translate("CopyPageHeader")}
          </Text>
          <Text
            block
            align="center"
            variant="large"
            className="meetingCardHeaderColour"
          >
            {meetingContextState.groupName}
          </Text>
          <Text
            block
            align="center"
            variant="large"
            className="meetingCardBody"
          >
            {props.translate("CopyPageTitle") + ": " + subject}
          </Text>
          <Stack horizontal align="center">
            <Stack.Item align="center" grow>
              <Text
                block
                align="center"
                variant="large"
                className="meetingCardBody"
              >
                {startDay + "  " + startTime + " - " + endTime}
              </Text>
            </Stack.Item>
            <Stack.Item align="left">
              <IconButton
                iconProps={{ iconName: "Edit" }}
                onClick={() =>
                  editMeeting(
                    meetingCreationState.createdMeeting,
                    meetingContextDispatch,
                    meetingCreationState.id
                  )
                }
                styles={{ icon: { color: "grey" } }}
              ></IconButton>
            </Stack.Item>
          </Stack>
        </Stack.Item>
        <Stack.Item align="center">
          <Text
            block
            align="left"
            variant="large"
            className="meetingCardBody"
          >
            {props.translate("CopyPageCopyLink")}
          </Text>
          <Text
            block
            align="left"
            variant="medium"
            className="meetingCardBody"
          >
            {props.translate("CopyPageLinkShare")}
          </Text>
          {url && (
            <Stack horizontal>
              <Stack.Item>
                <TextField readOnly defaultValue={url} />
              </Stack.Item>
              <Stack.Item>
                <PrimaryButton
                  className="teamsButton"
                  onClick={() =>
                    onCopyToClipboard(
                      meetingCreationState.createdMeeting,
                      setCopied,
                      props.translate
                    )
                  }
                  ariaLabel="Copy"
                >
                  {props.translate("CopyPageCopy")}
                </PrimaryButton>
              </Stack.Item>
            </Stack>
          )}
          {copied && (
            <Stack horizontal token={{ margin: 2 }}>
              <Stack.Item>
                <FontIcon
                  aria-label="Prompt to indicate successful copying"
                  iconName="SkypeCircleCheck"
                  className="meetingCopy"
                />
              </Stack.Item>
              <Stack.Item>
                <Text
                  block
                  align="left"
                  variant="medium"
                  className="meetingCardBodyCopy"
                >
                  {props.translate("CopyPageLinkCopy")}
                </Text>
              </Stack.Item>
            </Stack>
          )}
        </Stack.Item>
      </Stack>
    </>
  );
}

export default CopyMeetingPageComponent;
