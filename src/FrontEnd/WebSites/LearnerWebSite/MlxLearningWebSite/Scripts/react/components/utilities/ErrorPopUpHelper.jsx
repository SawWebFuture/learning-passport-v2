import { toastHelper, toastType } from "./toastHelper.jsx";

export const errorPopUp = (errorResponse, defaultError) => {
  const responseJson = errorResponse.responseJSON;
  if (responseJson.error) {
    toastHelper(responseJson.error.message, toastType.error);
  } else if (responseJson.Reason) {
    toastHelper(responseJson.Reason, toastType.error);
  } else {
    if (defaultError) {
      toastHelper(translate(`${defaultError}`), toastType.error);
    }
  }
};
