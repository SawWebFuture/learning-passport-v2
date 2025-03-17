import React, { useEffect, useContext } from "react";
import { createHashHistory } from "history";
import { Router, Switch, Route } from "react-router-dom";
import SigninPage from "./SigninPage";
import MeetingPage from "./MeetingPage.jsx";
import CopyMeetingPage from "./CopyMeetingPage.jsx";
import CreateLandingPage from "./CreateLandingPage.jsx";
import ErrorPage from "./ErrorPage.jsx";
import moment from "moment";
import "moment/min/locales.min";
import { Modal } from "@fluentui/react";
import { MeetingContext } from "./meetingStore/MeetingState";
import { AuthProvider } from "./auth/AuthStore/AuthState.js";
import { MeetingCreationProvider } from "./meeting-creator/MeetingCreationStore/MeetingCreationState.js";

const defaultLocale = "en-US";

function getUserLocale() {
  if (navigator.languages) {
    return navigator.languages[0].toLowerCase();
  } else if (navigator.language) {
    return navigator.language.toLowerCase();
  } else {
    return defaultLocale;
  }
}
moment.locale(getUserLocale());

export const history = createHashHistory();

let modalStyles = {
  main: [
    {
          maxWidth: "1000px",
          minWidth: "1000px",
          "background-color": "#f3f2f1",
    },
 
  ],
};

function isMsalRedirect() {
  const msalParameters = [
    "access_token",
    "id_token",
    "code",
    "error",
    "error_description",
  ];
  const hash = window.location.hash;
  return msalParameters.some((param) => hash.indexOf(`${param}=`) >= 0);
}

function Meeting(props) {
  const [state, dispatch] = useContext(MeetingContext);

  const hideModal = () => {
    props.history.replace(state.historyUrl)
  };

  const redirect = !isMsalRedirect();
  const refreshed =
    (!state.items || state.items.length == 0) &&
    (!state.users || state.users.length === 0) &&
    (!state.context);

  useEffect(() => {
    if (refreshed) {
      window.location.assign("/Home/Admin");
    } else {
      window.location.hash = "/";
    }
  }, []);

  return (
    <>
      {redirect && !refreshed && (
        <Modal isOpen={true} styles={modalStyles} onDismiss={hideModal}>
          <AuthProvider>
            <MeetingCreationProvider>
              <Router history={history}>
                <Switch>
                  <Route exact path="/signin" render={(renderProps) => (<SigninPage {...renderProps} translate={props.translate} />)}  />
                  <Route
                    exact
                    path="/createMeeting"
                    render={() => (
                      <MeetingPage
                        items={state.items}
                        users={state.users}
                        groupName={state.groupName}
                        translate={props.translate}
                      />
                    )}
                  />
                  <Route
                    exact
                    path="/copyMeeting"
                    render={(renderProps) => (<CopyMeetingPage {...renderProps} translate={props.translate} />)}
                  />
                  <Route exact path="/error" render={(renderProps) => (<ErrorPage {...renderProps} translate={props.translate} />)} />
                  <Route
                    exact
                    path="/editMeeting"
                    render={() => (
                      <MeetingPage
                        items={state.items}
                        users={state.users}
                        id={state.id}
                        oldMeeting={state.createdMeeting}
                        groupName={state.groupName}
                        translate={props.translate}
                      />
                    )}
                  />
                  <Route render={(renderProps) => (<CreateLandingPage {...renderProps} translate={props.translate} />)} />
                </Switch>
              </Router>
            </MeetingCreationProvider>
          </AuthProvider>
        </Modal>
      )}
    </>
  );
}

export default Meeting;
