import React from "react";
import {
  notificationCardStyles,
  dateTimeStyles,
  messageStyles,
  statusStyles,
  statusColorMap,
  notificationStatusStyles
} from "./styles";
import ProgressElement from "./ProgressElement";
import { withLocalize } from "react-localize-redux";
import { asyncJobStatuses, userActions } from "../utilities/constants";

function NotificationCard(props) {
  const { notificationKey, notification, translate} = props;
  const statusColor = statusColorMap[notification.status] || statusStyles.color;
  const errorMessage = (notification.Metadata ? JSON.parse(notification.Metadata).ErrorMessage ? ("-" + JSON.parse(notification.Metadata).ErrorMessage) : "" : "")

  const getNotificationUserAction = (userAction, status) => {
    if(userAction == userActions.BulkMigration) {
      if (status == asyncJobStatuses.Succeeded) {
        return translate('MigrationJobCompleted')
      } else if (status == asyncJobStatuses.InProgress) {
        return translate('MigrationJobProgress')
      } else {
        return translate('MigrationJobFailed')
      }
    } else {
      return userAction;
    }
  };

  return (
    <div style={notificationCardStyles}>
      <div style={dateTimeStyles}>
        {getNotificationUserAction(notification.userAction, notification.status)} | {notification.createdatetime}
      </div>
      <div style={messageStyles}>{notification.message}</div>
      <div style={{ ...statusStyles, display: "flex" }}>
        <ProgressElement notification={notification} />
        <div style={notificationStatusStyles(statusColor)}>
          {translate(notification.status) + errorMessage}
        </div>
      </div>
    </div>
  );
}

export default withLocalize(NotificationCard);
