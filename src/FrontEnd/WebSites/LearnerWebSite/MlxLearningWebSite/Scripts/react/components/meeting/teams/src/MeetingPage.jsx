import React, { useEffect, useState, useContext } from "react";
import {
  Stack,
  Text,
  FontWeights,
  PrimaryButton,
  DefaultButton,
  StackItem,
  TextField,
  Spinner,
  SpinnerSize,
  FontIcon,
  mergeStyles,
} from "@fluentui/react";
import _ from "lodash";
import moment from "moment";
import {
  SET_MEETING_COMMAND,
  CREATE_MEETING_COMMAND,
  UPDATE_MEETING_COMMAND,
  SET_UPDATE_MEETING_COMMAND,
} from "./meeting-creator/actions";
import { hasValidSubject } from "./meeting-creator/validators";
import { MeetingContext } from "./meetingStore/MeetingState";
import "./Meeting.css";
import { MeetingCreationContext } from "./meeting-creator/MeetingCreationStore/MeetingCreationState.js";
import { history as hashHistory } from "./Meeting.jsx";
import DateTimePicker from "./components/DateTimePicker";
import { NormalPeoplePicker } from "office-ui-fabric-react";

const boldStyle = { root: { fontWeight: FontWeights.semibold } };

const meetingIconClass = mergeStyles({
  fontSize: 16,
  height: 20,
  width: 20,
  margin: "0 7px",
  position: "relative",
  backgroundColor: "#6264a7",
  color: "#ffffff",
  borderRadius: "3px",
  padding: "0px 0px 3px 2px",
});

const inputIconClass = mergeStyles({
  position: "relative",
  top: 7,
});

const setMeeting = (dispatch, meeting) => {
  dispatch({
    type: SET_MEETING_COMMAND,
    meeting,
  });
};

const createMeeting = (dispatch, meeting, items) => {
  dispatch({
    type: CREATE_MEETING_COMMAND,
    meeting,
    items,
  });
};

const updateMeeting = (dispatch, meeting, items, id) => {
  dispatch({
    type: UPDATE_MEETING_COMMAND,
    meeting,
    items,
    id,
  });
};

const cancel = () => {
  hashHistory.goBack();
};

const cancelEdit = (dispatch, oldMeeting) => {
  dispatch({
    type: SET_UPDATE_MEETING_COMMAND,
    oldMeeting,
  });
  hashHistory.go(-3);
};

function MeetingPageComponent(props) {
  const [validationEnabled, setValidationEnabled] = useState(false);
  const [invalidSubject, setInvalidSubject] = useState(undefined);
  const [validationEnabledAttendees, setValidationEnabledAttendees] = useState(
    false
  );
  const [meeetingContextState, meetingContextDispatch] = useContext(
    MeetingContext
  );
  const [meetingCreationState, meetingCreationDispatch] = useContext(
    MeetingCreationContext
  );

  function onSubjectChanged(evt, newValue) {
    const nextMeeting = _.cloneDeep(meetingCreationState.inputMeeting);
    nextMeeting.subject = newValue ?? "";
    setMeeting(meetingCreationDispatch, nextMeeting);
  }

  function onBodyChanged(evt, newValue) {
    const nextMeeting = _.cloneDeep(meetingCreationState.inputMeeting);
    nextMeeting.body = newValue ?? "";
    setMeeting(meetingCreationDispatch, nextMeeting);
  }

  function onStartDateSelected(date) {
    const nextMeeting = _.cloneDeep(meetingCreationState.inputMeeting);
    nextMeeting.startDateTime = date ?? nextMeeting.startDateTime;

    if (nextMeeting.startDateTime.isSameOrAfter(nextMeeting.endDateTime)) {
      const existingDelta = moment(
        meetingCreationState.inputMeeting.endDateTime
      ).diff(moment(meetingCreationState.inputMeeting.startDateTime));
      const newEndDateTime = moment(nextMeeting.startDateTime).add(
        existingDelta
      );
      if (nextMeeting.startDateTime.isSameOrAfter(newEndDateTime)) {
        newEndDateTime.add(existingDelta);
      }
      nextMeeting.endDateTime = newEndDateTime;
    }

    setMeeting(meetingCreationDispatch, nextMeeting);
  }

  function onEndDateSelected(date) {
    const nextMeeting = _.cloneDeep(meetingCreationState.inputMeeting);
    const newEndDateTime = date ?? nextMeeting.endDateTime;

    if (!nextMeeting.startDateTime.isAfter(newEndDateTime)) {
      nextMeeting.endDateTime = newEndDateTime;
    }

    setMeeting(meetingCreationDispatch, nextMeeting);
  }

  useEffect(() => {
    setInvalidSubject(
      hasValidSubject(meetingCreationState.inputMeeting)
        ? undefined
        : props.translate("MeetingPageInvalidSubject")
    );
  }, [meetingCreationState.inputMeeting]);

  useEffect(() => {
    if (props.users && props.users.length > 0) {
      meetingContextDispatch({ type: "SET_ITEMS", payload: props.users });
    }
  }, []);

  function onCreate() {
    if (!!invalidSubject) {
      setValidationEnabled(true);
      return;
    }

    if (window.idpType !== "2" && props.validationFailuresAttendees) {
      setValidationEnabledAttendees(true);
      return;
    }

    if (!props.id) {
      createMeeting(
        meetingCreationDispatch,
        meetingCreationState.inputMeeting,
        props.items
      );
    } else {
      updateMeeting(
        meetingCreationDispatch,
        meetingCreationState.inputMeeting,
        props.items,
        props.id
      );
    }
  }

  if (meetingCreationState.creationInProgress) {
    return (
      <div className="spinnerContainer">
        <Spinner size={SpinnerSize.large} />
      </div>
    );
  }

  var itemsSelected = [];

  if (props.users && props.users.length !== 0) {
    itemsSelected = props.users?.map((item) => {
      return { key: item.Id, text: item.Name, imageUrl: item.ProfilePicUrl };
    });
  } else if (props.groupName) {
    itemsSelected = [{ key: props.groupName, text: props.translate("MeetingPageAllUsers") + " " + props.groupName }];
  }

  const getTextFromItem = (persona) => {
    return persona.text;
  };

  const validateInput = (input) => {
    if (input.indexOf("@") !== -1) {
      return ValidationState.valid;
    } else if (input.length > 1) {
      return ValidationState.warning;
    } else {
      return ValidationState.invalid;
    }
  };
  
  return (
    <div className="newMeetingContainer">
      <Stack
        className="container"
        verticalFill
        tokens={{
          childrenGap: 35,
        }}
      >
        <Stack horizontal tokens={{ childrenGap: 15 }}>
          <StackItem grow>
            <FontIcon iconName="Calendar" className={meetingIconClass} />
            <Text variant="xLarge" styles={boldStyle}>
              {props.id
                ? props.translate("MeetingPageEditHeader")
                : props.translate("MeetingPageHeader")}
            </Text>
          </StackItem>
          <StackItem align="end" className="newMeetingButtons">
            <Stack horizontal tokens={{ childrenGap: 10 }}>
              <PrimaryButton
                className="teamsButton"
                disabled={props.creationInProgress}
                onClick={() => onCreate()}
                ariaLabel={props.id ? "Edit" : "Create"}
              >
                {props.id
                  ? props.translate("MeetingPageEdit")
                  : props.translate("MeetingPageCreate")}
              </PrimaryButton>
              <DefaultButton
                className="teamsButtonInverted"
                disabled={props.creationInProgress}
                onClick={() =>
                  props.id ? cancelEdit(meetingCreationDispatch) : cancel()
                }
                ariaLabel="Cancel"
              >
                {props.translate("MeetingPageCancel")}
              </DefaultButton>
            </Stack>
          </StackItem>
        </Stack>
        <Stack horizontal>
          <StackItem className="newMeetingInputIcon">
            <FontIcon iconName="Edit" className={inputIconClass} />
          </StackItem>
          <StackItem grow>
            <TextField
              className="newMeetingInput"
              placeholder={props.translate("MeetingPageTitleInput")}
              value={meetingCreationState.inputMeeting?.subject}
              underlined
              onChange={onSubjectChanged}
              errorMessage={validationEnabled ? invalidSubject : undefined}
            />
          </StackItem>
        </Stack>
        {window.idpType !== "2" && (
          <Stack horizontal>
            <StackItem disableShrink className="newMeetingInputIcon">
              <FontIcon iconName="AddFriend" className={inputIconClass} />
            </StackItem>
            <StackItem
              grow
              styles={{
                root: {
                  overflow: "hidden",
                },
              }}
            >
              <NormalPeoplePicker
                getTextFromItem={getTextFromItem}
                className="ms-PeoplePicker"
                key="normal"
                onValidateInput={validateInput}
                resolveDelay={300}
                selectedItems={itemsSelected}
                disabled={true}
                inputProps={{
                  "aria-label": "List of attendees",
                }}
                selectionAriaLabel="Selected users"
                removeButtonAriaLabel="Remove"
              />
            </StackItem>
          </Stack>
        )}
        <div className="newMeetingDatePickerContainer">
          <FontIcon iconName="Clock" className={inputIconClass} />
          <div className="newMeetingPicker">
            <DateTimePicker
              dateTime={meetingCreationState.inputMeeting.startDateTime}
              minDate={moment()}
              onTimeUpdated={onStartDateSelected}
              includeDuration={false}
              iconName="ReplyAlt"
              translate={props.translate}
            />
            <DateTimePicker
              dateTime={meetingCreationState.inputMeeting.endDateTime}
              minDate={meetingCreationState.inputMeeting.startDateTime}
              onTimeUpdated={onEndDateSelected}
              includeDuration={true}
              translate={props.translate}
            />
          </div>
        </div>
        <Stack horizontal>
          <StackItem className="newMeetingInputIcon">
            <FontIcon iconName="BulletedTreeList" className={inputIconClass} />
          </StackItem>
          <StackItem grow>
            <TextField
              className="newMeetingInput"
              placeholder={props.id ? "" : props.translate("MeetingPageBodyInput")}
              value={meetingCreationState.inputMeeting?.body}
              disabled={props.id ? true: false}
              underlined
              multiline
              rows={7}
              onChange={onBodyChanged}
            />
          </StackItem>
        </Stack>
        <Stack horizontal>
          <Stack.Item>
            <FontIcon
              aria-label="Information"
              iconName="Info"
              styles={{ icon: { color: "grey" } }}
            />
          </Stack.Item>
          <Stack.Item>
            <Text
              block
              align="left"
              variant="small"
              className="meetingCardBody"
            >
              {props.translate("MeetingPagePopUp")}
            </Text>
          </Stack.Item>
        </Stack>
      </Stack>
    </div>
  );
}

export default MeetingPageComponent;
