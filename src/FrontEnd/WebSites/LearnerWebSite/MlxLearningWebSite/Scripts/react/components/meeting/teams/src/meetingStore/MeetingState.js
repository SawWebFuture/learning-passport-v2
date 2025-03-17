import React, { createContext, useReducer } from "react";
import MeetingReducer from "./MeetingReducer";

const initialState = {
  items: [],
};

export const MeetingContext = createContext();

export const MeetingProvider = ({ children }) => {
  const [state, dispatch] = useReducer(MeetingReducer, initialState);

  return (
    <MeetingContext.Provider value={[state, dispatch]}>
      {children}
    </MeetingContext.Provider>
  );
};
