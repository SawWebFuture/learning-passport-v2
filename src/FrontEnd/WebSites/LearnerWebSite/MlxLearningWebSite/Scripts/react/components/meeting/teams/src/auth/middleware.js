import { loginRequest } from "./msalApp";
import {
  CHECK_FOR_SIGNEDIN_USER_COMMAND,
  OPEN_SIGNIN_DIALOG_COMMAND,
  SIGNIN_COMPLETE_EVENT,
  SIGNOUT_COMMAND,
  SIGNOUT_COMPLETE_EVENT,
} from "./actions";
import { history as hashHistory } from "../Meeting.jsx";

export function AuthMiddleware(action, state, dispatch, instance, accounts) {
  if (action.type === CHECK_FOR_SIGNEDIN_USER_COMMAND) {
    if (accounts.length !== 1) {
      hashHistory.replace("/signin");
    }
  }

  if (action.type === OPEN_SIGNIN_DIALOG_COMMAND) {
    instance
      .loginPopup(loginRequest)
      .then((response) => {
        dispatch({
          type: SIGNIN_COMPLETE_EVENT,
          idToken: response.idToken,
        });
      })
      .catch((e) => {
      });
  }

  if (action.type === SIGNIN_COMPLETE_EVENT) {
    hashHistory.replace("/");
  }

  if (action.type === SIGNOUT_COMMAND) {
    instance.logoutPopup({
      postLogoutRedirectUri:
        "https://" + window.location.hostname + "/Home/Admin",
      mainWindowRedirectUri:
        "https://" + window.location.hostname + "/Home/Admin",
    });
    dispatch({
      type: SIGNOUT_COMPLETE_EVENT,
    });
  }
}
