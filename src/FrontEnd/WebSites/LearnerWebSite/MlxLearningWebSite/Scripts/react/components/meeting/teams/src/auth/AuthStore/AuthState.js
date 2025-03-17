import React, { createContext, useReducer } from "react";
import AuthReducer from "./AuthReducer";
import { AuthMiddleware } from "../middleware.js";
import { useMsal } from "@azure/msal-react";

const initialState = {};

export const AuthContext = createContext();

const useReducerWithMiddleware = (reducer, initialState, middleware) => {
  const [state, dispatch] = useReducer(reducer, initialState);
  const { instance, accounts } = useMsal();
  const dispatchUsingMiddleware = (action) => {
    middleware(action, state, dispatchUsingMiddleware, instance, accounts);
    dispatch(action);
  };
  return [state, dispatchUsingMiddleware];
};

export const AuthProvider = ({ children }) => {
  const [state, dispatch] = useReducerWithMiddleware(
    AuthReducer,
    initialState,
    AuthMiddleware
  );

  return (
    <AuthContext.Provider value={[state, dispatch]}>
      {children}
    </AuthContext.Provider>
  );
};
