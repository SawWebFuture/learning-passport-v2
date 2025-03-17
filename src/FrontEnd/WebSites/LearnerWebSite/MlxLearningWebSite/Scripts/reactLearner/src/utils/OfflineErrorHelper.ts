import { AjaxError } from "rxjs/ajax";

export const getErrorDisplayFlags = (
  error: AjaxError | undefined,
  showStaleDataError: boolean
) => {
  return {
    showOffline: error && !error.response,
    showServerError: error && error.response,
    showStaleError: error && error.response && showStaleDataError,
  };
};