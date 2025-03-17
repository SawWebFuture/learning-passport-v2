import React, { createContext, useReducer } from "react";
import MeetingCreationReducer from "./MeetingCreationReducer";
import { MeetingCreationMiddleware } from "../middleware.js";
import { createDefaultMeetingInput } from "../models";
import { useMsal } from "@azure/msal-react";

const initialState = {
  inputMeeting: createDefaultMeetingInput(),
  creationInProgress: false,
};

export const MeetingCreationContext = createContext();

const useReducerWithMiddleware = (reducer, initialState, middleware) => {
  const [state, dispatch] = useReducer(reducer, initialState);
  const { instance, accounts } = useMsal();
  const dispatchUsingMiddleware = (action) => {
    middleware(action, state, dispatchUsingMiddleware, instance, accounts);
    dispatch(action);
  };
  return [state, dispatchUsingMiddleware];
};

export const MeetingCreationProvider = ({ children }) => {
  const [state, dispatch] = useReducerWithMiddleware(
    MeetingCreationReducer,
    initialState,
    MeetingCreationMiddleware
  );

  return (
    <MeetingCreationContext.Provider value={[state, dispatch]}>
      {children}
    </MeetingCreationContext.Provider>
  );
};
