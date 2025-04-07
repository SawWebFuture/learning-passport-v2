import { ApplicationInsights, SeverityLevel } from '@microsoft/applicationinsights-web';
import { ReactPlugin } from "@microsoft/applicationinsights-react-js";
import { detect } from 'detect-browser';
import { AppConfig } from '../config/appConfig';
const { appInsightsConnectionString, isAppInsightEnabled } = AppConfig;
const browser = detect();

export const appInsights = new ApplicationInsights({
  config: {
    connectionString: appInsightsConnectionString,
    maxBatchInterval: 0,
    disableFetchTracking: true
  }
});

isAppInsightEnabled && appInsights.loadAppInsights();

interface ITrackEventProps {
  type?: string;
  selectedLanguageCode?: string;
}

export enum ITrackEventNames {
  learnerCourseSearch = "Learner_course_search",
  learnerNotificationClick = "Learner_notification_click",
  learnerAnnouncementClick = "Learner_announcement_click",
  learnerLogoutClick = "Learner_logout_click",
  learnerAssessmentSubmitClick = "Learner_assessment_submit_click",
  learnerLanguageSelectClick = "Learner_language_select_click",
  learnerCourseRegistrationClick = "Learner_course_registration_click",
  viewAsAdminClick = "View_as_admin_click",
  learnerProfileUpdateClick = "Learner_profile_update_click",
  learnerExternalWebsiteClick = "Learner_external_website_click",
  SignInWebsite = "Sign_in_website_click",
  ChatbotClick = "Chatbot_click",
}

export enum IEventType {
  click = "Click",
  search = "Search",
}

export const trackException = (error: Error, scenario?: string): void => {
  const properties = {
    'scenario': scenario,
    'stacktrace': error,
    'browser': browser!.name,
    'os': browser!.os,
    'version': browser!.version,
    'url': window.location.href,
    'userIdHash': window.GetUserInfo().userIdHash
  };
  if (isAppInsightEnabled) {
    appInsights.trackException({ exception: error, severityLevel: SeverityLevel.Error, properties: properties });
  }
};

export const trackTrace = (traceMessage: string): void => {
  if (isAppInsightEnabled) {
    appInsights.trackTrace({ message: traceMessage });
  }
};

export const trackEvent = (eventMessage: string, properties?: ITrackEventProps): void => {
  if (isAppInsightEnabled) {
    const eventMandatoryProps = {
      userIdHash: window.GetUserInfo().userIdHash,
      publishedTelemetry: true
    }
    appInsights.trackEvent({
      name: eventMessage,
      properties: { ...properties, ...eventMandatoryProps },
    });
  }
};

/**
 * Track metrics from client
 * @param metricName Name of metric
 * @param metricValue Value of metric
 * @param customDimensions Custom properties to be added to the metric
 * @returns {void}
 */
export const trackMetric = (
  metricName: string,
  metricValue: number,
  customDimensions: Map<string, any>
): void => {
  if (!isAppInsightEnabled) {
    return;
  }

  appInsights.trackMetric({ name: metricName, average: metricValue, properties: Object.fromEntries(customDimensions) });
}

let reactPlugin = new ReactPlugin();
let appInsightsStandard: ApplicationInsights | null = null;

const createTelemetryService = () => {
  const initialize = (
    appInsightsConnectionString: string,
    browserHistory: object
  ): void => {
    if (browserHistory && appInsightsConnectionString) {

      appInsightsStandard = new ApplicationInsights({
        config: {
          connectionString: appInsightsConnectionString,
          maxBatchInterval: 0,
          autoTrackPageVisitTime: true,
          disableFetchTracking: true,
          extensions: [reactPlugin],
          extensionConfig: {
            [reactPlugin.identifier]: {
              history: browserHistory,
            },
          },
        },
      });

      isAppInsightEnabled && appInsightsStandard.loadAppInsights();
    }
  };

  return { reactPlugin, appInsightsStandard, initialize };
};

export const ai = createTelemetryService();
export const getAppInsights = () => appInsightsStandard;