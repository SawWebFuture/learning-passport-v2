import { getErrorMessage, getLogProperties } from "./helpers";
import { appInsights } from "../AppInsightHelper";
import { MetricsOptions, Sink } from "./types";
import { AppConfig } from "../../config/appConfig";
import { SeverityLevel } from '@microsoft/applicationinsights-web';

const { isAppInsightEnabled } = AppConfig;

export default function getAppInsightsSink(options: MetricsOptions): Sink {
    return {
      trackEvent: (event, metrics, error = undefined) => {
        const debug = options.sink.debug || false;  
        const properties = getLogProperties(options);
        
        if (isAppInsightEnabled && appInsights.appInsights.isInitialized()) {
          appInsights.trackEvent({
            name: event,
            properties: properties,
            measurements: metrics,
          });
    
          if (event === "error" && error) {
            properties.errorMessage = getErrorMessage(error);
    
            appInsights.trackTrace({
              message: properties.errorMessage!,
              severityLevel: SeverityLevel.Error,
              properties: properties,
              measurements: metrics,
            });
          }
        }
  
        if (debug) {
          console.log(
            `Tracking event: ${event.toUpperCase()}\nMetadata: ${JSON.stringify(
              properties,
              null,
              2
            )}\nMetrics: ${
              metrics ? JSON.stringify(metrics, null, 2) : "No metrics provided"
            }`
          );
        }
      }
    };
  }