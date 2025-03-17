import React, { useState, useEffect } from "react";
import {
  notificationDropdownStyles,
  notificationsTitleStyles,
  notificationHeaderStyles,
  SpinnerStyles,
  IconButtonChromeClose,
} from "./styles";
import NotificationCard from "./NotificationCard";
import { Spinner, SpinnerSize } from "@fluentui/react";
import {
  getAllTrackingIdsInfo,
  GetAllJobsForTrackingIds,
} from "../utilities/AsyncWebJobHelper.js";
import { asyncJobStatuses } from "../utilities/constants";
import { formatDateFromDateTime } from "../utilities/commonhelper";
import { IconButton } from "office-ui-fabric-react/lib/Button";
import { trackException } from "../utilities/AppInsighthelper";
import { withLocalize } from 'react-localize-redux';

function NotificationDropdown(props) {

  const { toggleNotifications, translate } = props;
  const [loading, setLoading] = useState(true);
  const [notifications, setNotifications] = useState([]);

  useEffect(() => {
    async function fetchNotifications() {
      setLoading(true);

      try {
        const trackingIdInfos = await getAllTrackingIdsInfo(); // get all trackingIdInfos from the IndexedDB
        const trackingIds = trackingIdInfos.map((item) => item.trackingId);
        const jobs = await GetAllJobsForTrackingIds(trackingIds);
        const notificationsData = jobs
          .map((job) => ({
            id: job.JobId,
            createdatetime: formatDateFromDateTime(job.CreateDateTime),
            message: translate("Executing") + ": " + job.JobType,
            status: asyncJobStatuses[job.JobStatus],
            userAction: trackingIdInfos.find(
              (item) =>
                item.trackingId.toLowerCase() === job.TrackingId.toLowerCase()
            )?.userAction,
            progress: job.Progress,
            Metadata: job.Metadata,
          }));
        setNotifications(notificationsData);
      } catch (error) {
        trackException(error, 'FetchNotifications');
      } finally {
        setLoading(false);
      }
    }

    fetchNotifications();
  }, []);

  const handleCloseClick = () => {
    toggleNotifications();
  };

  return (
    <div style={notificationDropdownStyles}>
      <div style={notificationHeaderStyles}>
        <div style={notificationsTitleStyles}>{translate("Notify_Title_Text")}</div>
        <IconButton
              styles={IconButtonChromeClose}
              iconProps={{ iconName: "ChromeClose" }}
              onClick={handleCloseClick}
              ariaLabel={translate("CLOSE")}
            />
      </div>
      {loading && 
        <Spinner
            size={SpinnerSize.large}
            styles={SpinnerStyles}
          />}
      {!loading && notifications.length === 0 && <div>No notifications</div>}
      {!loading && notifications.length > 0 && (
        <div>
          {notifications.map((notification) => (
            <NotificationCard
              key={notification.id}
              notification={notification}
              translate={translate}
            />
          ))}
        </div>
      )}
    </div>
  );
}

export default withLocalize(NotificationDropdown);
