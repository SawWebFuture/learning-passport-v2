import React, { useEffect, useContext } from "react";
import { MeetingContext } from "./meetingStore/MeetingState";

function MeetingDispatch(props) {
  const [state, dispatch] = useContext(MeetingContext);

  useEffect(() => {
    dispatch({ type: "SET_ITEMS", payload: props.items });
    dispatch({ type: "SET_NAME", payload: props.groupName });
    dispatch({ type: "SET_USERS", payload: props.users });
    dispatch({ type: "SET_CONTEXT", payload: props.parentContext });
    dispatch({ type: "SET_HISTORY_URL", payload: window.location.pathname });
    props.parentContext.props.history.push("/meeting");
  }, []);
  
  return <></>;
}

export default MeetingDispatch;
