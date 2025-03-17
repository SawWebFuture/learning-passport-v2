import { AppConfig } from "../config/appConfig";
import { 
  IEventType, 
  ITrackEventNames, 
  trackEvent 
} from "./AppInsightHelper";

const { IsTeamsDeployment } = AppConfig;

export const NavigateToAdmin = () => {
  if (IsTeamsDeployment && window.location !== window.parent.location) {
    window.open("/Home/Admin");
  } else {
    window.location.assign("/Home/Admin");
  }
  trackEvent(ITrackEventNames.viewAsAdminClick, {
    type: IEventType.click,
  });
};