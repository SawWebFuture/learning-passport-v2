import { getErrorMessage, getLogProperties } from "./helpers";
import { MetricsOptions, Sink } from "./types";

/**
 * @name getConsoleLogSink
 * @description Get the console log sink
 * @param options 
 * @returns 
 */
export default function getConsoleLogSink(options: MetricsOptions): Sink {
  return {
    trackEvent: (event, metrics, error = undefined) => {
      let properties = getLogProperties(options)

      console.log(
        `Tracking event: ${event.toUpperCase()}\nMetadata: ${JSON.stringify(
          properties,
          null,
          2
        )}\nMetrics: ${metrics ? JSON.stringify(metrics, null, 2) : "No metrics provided"
        }`
      );

      if (event === "error" && error) {
        properties.errorMessage = getErrorMessage(error);

        console.error(`[error] Tracking event: ${event.toUpperCase()}\nMetadata: ${JSON.stringify(
          properties,
          null,
          2
        )}
        \n Error: ${error.details.message}`);
      }
    }
  };
}
