import getAppInsightsSink from "./appInsightsSink";
import getConsoleLogSink from "./consoleLogSink";
import { MetricsOptions, Sink } from "./types";

const getSink = (options: MetricsOptions): Sink => {
    let sink;
    switch (options.sink.type) {
        case "CONSOLELOG":
            sink = getConsoleLogSink(options);
            break;
        case "APPLICATIONINSIGHTS":
            sink = getAppInsightsSink(options);
            break;
        default:
            sink = getConsoleLogSink(options);
    }

    return sink;
};

export default getSink;