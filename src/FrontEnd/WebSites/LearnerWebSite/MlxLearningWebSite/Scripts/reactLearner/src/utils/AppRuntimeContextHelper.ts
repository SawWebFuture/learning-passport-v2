import { SessionStorageKeys } from "../config/appConfig";
import { AppRuntimeContext } from "../redux/ui/models";

export const GetAppRuntimeContext = (): AppRuntimeContext => {
  const isStandalone = window.matchMedia('(display-mode: standalone)').matches;
  
  /* @ts-ignore */
  if (navigator.standalone || isStandalone) {
    return AppRuntimeContext.PWA;
  }
  return AppRuntimeContext.Web;
};

/**
 * Sets session parameter for native launch mode
 * if the web app is launched from within a Trusted Web Activity
 */
export const setTrustedWebActivityLaunchMode = () => {
  const queryParameters = new URLSearchParams(location.search);
  const launchModeQueryParameter = queryParameters.get("source");

  if (sessionStorage.getItem(SessionStorageKeys.NativeLaunchMode) === null) {
    if (launchModeQueryParameter && launchModeQueryParameter === "native") {
      sessionStorage.setItem(SessionStorageKeys.NativeLaunchMode, "true");
    } else {
      sessionStorage.setItem(SessionStorageKeys.NativeLaunchMode, "false");
    }
  }
}
