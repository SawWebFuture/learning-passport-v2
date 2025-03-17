import React, { Component, Fragment } from "react";
import { withAITracking } from "@microsoft/applicationinsights-react-js";
import { ai } from "./AppInsightHelper";
import { AppConfig } from "../config/appConfig";
const { appInstrumentationKey } = AppConfig;
import { RouteComponentProps, withRouter } from "react-router-dom";

interface IProps extends RouteComponentProps {
  history: any;
  after: any;
}

class TelemetryProvider extends Component<IProps> {
  state = {
    initialized: false,
  };

  componentDidMount() {
    const { history } = this.props;
    const { initialized } = this.state;
    const AppInsightsInstrumentationKey = appInstrumentationKey;
    if (!initialized && AppInsightsInstrumentationKey && history) {
      ai.initialize(AppInsightsInstrumentationKey, history);
      this.setState({ initialized: true });
    }

    this.props.after();
  }

  render() {
    const { children } = this.props;
    return <Fragment>{children}</Fragment>;
  }
}

export default withRouter(withAITracking(ai.reactPlugin, TelemetryProvider));
