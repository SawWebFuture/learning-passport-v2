import React from "react";
import "./style.css";
import { withLocalize } from "react-localize-redux";
import EdgedevicesDetails from "./EdgedevicesDetails";
import EdgedevicesList from "./EdgedevicesList";

const EdgedevicesComponent = ({ translate }) => {
  if (window.isHubDevice) {
    return <EdgedevicesDetails translate={translate} />;
  } else {
    return <EdgedevicesList translate={translate} />;
  }
};
export default withLocalize(EdgedevicesComponent);
