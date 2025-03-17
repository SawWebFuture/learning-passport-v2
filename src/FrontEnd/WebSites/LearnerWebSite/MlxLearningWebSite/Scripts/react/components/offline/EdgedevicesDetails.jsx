import React, { useEffect, useState } from "react";
import { Text } from "@fluentui/react";
import "./style.css";
import { PrimaryButton } from "office-ui-fabric-react/lib/Button";
import {
  getOfflineDeviceDetail,
  downloadLog,
} from "../utilities/offlineHelper";

const EdgedevicesDetails = ({ translate }) => {
  const [edgeDeviceDetails, setEdgeDeviceDetails] = useState({});
  useEffect(() => {
    getOfflineDeviceInfo();
  }, []);

  const getOfflineDeviceInfo = async () => {
    let res = await getOfflineDeviceDetail(translate);
    setEdgeDeviceDetails(res);
  };
  const getDeviceTotalSpace = (deviceSpace) => {
    let totalSpaceInfo = deviceSpace ? Math.round(deviceSpace) : 0;
    return `${totalSpaceInfo} ${translate("GB")}`;
  };
  const getAvailableSpace = (availableSpace) => {
    let availableSpaceInfo = availableSpace ? Math.round(availableSpace) : 0;
    return `${availableSpaceInfo} ${translate("GB")}`;
  };
  return (
    <div className="edge-device-detail-container">
      <div className="title-container">
        <div className="device-title">
          <Text className="offline-title-text">
            {translate("DeviceDetails")}
          </Text>
        </div>
        <div>
          <PrimaryButton
            iconProps={{ iconName: "Download" }}
            className="ms-button-yellow"
            onClick={() => {
              downloadLog(translate);
            }}
          >
            <Text className="download-button">{translate("DownloadLogs")}</Text>
          </PrimaryButton>
        </div>
      </div>
      <div className="edge-device-details-offline">
        {edgeDeviceDetails && Object.entries(edgeDeviceDetails).length > 0 ? (
          <>
            <div className="edge-device-summary">
              <Text className="device-details-feature">
                {translate("TotalSpace")} :{" "}
                {getDeviceTotalSpace(edgeDeviceDetails?.totalspace)}
              </Text>
            </div>
            <div className="edge-device-summary">
              <Text className="device-details-feature">
                {translate("AvailableSpace")} :{" "}
                {getAvailableSpace(edgeDeviceDetails?.availablespace)}
              </Text>
            </div>
          </>
        ) : (
          <div className="no-record-container-offline">
            <Text className="no-record-text">{translate("NoRecordText")}</Text>
          </div>
        )}
      </div>
    </div>
  );
};
export default EdgedevicesDetails;
