import React from "react";
import { progressBarContainerStyles , progressBarStyles } from "./styles";

import { asyncJobStatuses } from "../utilities/constants";
import style from "./style.css";

function ProgressElement({ notification }) {
  if (notification.status !== asyncJobStatuses.InProgress) {
    return null;
  }

  const progressBar = (
    <div style={{ ...progressBarContainerStyles }}>
      {notification.progress > 0 ? (
        <div
          style={{
            ...progressBarStyles,
            width: `${notification.progress}%`,
          }}
        ></div>
      ) : (
        <div
          style={{
            ...progressBarStyles,
            animation: "progress-bar 1s ease-in-out infinite",
          }}
        ></div>
      )}
    </div>
  );

  const progressLabel =
    notification.progress > 0 ? (
      <span style={{ marginLeft: "3px" }}>{notification.progress}%</span>
    ) : null;

  return (
    <div style={{ display: "flex", alignItems: "center" }}>
      {progressBar}
      {progressLabel}
    </div>
  );
}

export default ProgressElement;
