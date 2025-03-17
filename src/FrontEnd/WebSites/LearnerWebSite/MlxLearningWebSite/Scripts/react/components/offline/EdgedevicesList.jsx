import React, { useEffect, useState, useRef } from "react";
import { Text } from "@fluentui/react";
import "./style.css";
import {
  getDeviceList,
  getEdgeDeviceDetails,
  getPendingCourseDetails,
} from "../utilities/offlineHelper";

const EdgedevicesList = ({ translate }) => {
  const [deviceList, setDeviceList] = useState([]);
  const [deviceDetails, setDeviceDetails] = useState({});
  const [pendingCourseDetails, setPendingCourseDetails] = useState([]);
  const [pendingCourseCount, setPendingCourseCount] = useState("");
  const [deviceName, setDeviceName] = useState("");
  const firstItemRef = useRef(null);
  useEffect(() => {
    getOfflineDeviceList();
  }, []);
  const getOfflineDeviceList = async () => {
    let data = await getDeviceList(translate);
    if(data && data.edgeDevices && data.edgeDevices.length){
      let deviceId = data.edgeDevices[0].deviceId;
      let deviceName = data.edgeDevices[0].deviceName;
      setDeviceList(data.edgeDevices);
      setDeviceName(deviceName);
      getDeviceDetails(deviceId, deviceName);
    }
  };

  const getDeviceDetails = async (deviceId, deviceName) => {
    setDeviceName(deviceName);
    let res = await getEdgeDeviceDetails(translate, deviceId);
    setDeviceDetails(res);
    let data = await getPendingCourseDetails(translate, deviceId);
    if (data && data.pendingcourses && data.pendingcourses.length) {
      setPendingCourseDetails([...data.pendingcourses]);
      setPendingCourseCount(data.pendingcoursesynccount);
      firstItemRef.current?.scrollIntoView({ behavior: "smooth" });
    } else {
      setPendingCourseDetails([]);
      setPendingCourseCount(0);
    }
  };
  const getDeviceTotalSpace = (deviceSpace) => {
    let totalSpaceInfo = deviceSpace ? Math.round(deviceSpace) : 0;
    return `${totalSpaceInfo} ${translate("GB")}`;
  };
  const getDeviceUtilisedSpace = (usedspace) => {
    let usedSpaceInfo = usedspace ? Math.round(usedspace) : 0;
    return `${usedSpaceInfo} ${translate("GB")}`;
  };
  const getAvailableSpace = (availableSpace) => {
    let availableSpaceInfo = availableSpace ? Math.round(availableSpace) : 0;
    return `${availableSpaceInfo} ${translate("GB")}`;
  };
  return (
    <div className="main-body-container">
      <div className="body-container">
        <div className="device-detail">
          <Text className="offline-text">{translate("DeviceDetails")}</Text>
          <div className="main-content">
            <div className="edge-device-container">
              {deviceList && deviceList.length > 0 ? (
                deviceList.map((item) => {
                  return (
                    <div
                      key={item.deviceId}
                      className="edge-device-list"
                      onClick={(e) => {
                        getDeviceDetails(item.deviceId, item.deviceName);
                      }}
                    >
                      <Text className="device-name">{item.deviceName}</Text>
                    </div>
                  );
                })
              ) : (
                <div className="no-record-container">
                  <Text>{translate("NoRecordText")}</Text>
                </div>
              )}
            </div>
            {deviceDetails && Object.entries(deviceDetails).length > 0 && (
              <div className="edge-device-details">
                <div className="device-name-container">
                  <Text className="device-title">{deviceName}</Text>
                </div>
                <div className="edge-device-summary">
                  <Text className="device-details-feature">
                    {translate("PendingCourses")} :{" "}
                    {pendingCourseCount ? pendingCourseCount : 0}
                  </Text>
                </div>
                <div className="edge-device-summary">
                  <Text className="device-details-feature">
                    {translate("TotalSpace")} :{" "}
                    {getDeviceTotalSpace(deviceDetails?.totalspace)}
                  </Text>
                </div>
                <div className="edge-device-summary">
                  <Text className="device-details-feature">
                    {translate("UtilisedSpace")} :{" "}
                    {getDeviceUtilisedSpace(deviceDetails?.usedspace)}
                  </Text>
                </div>
                <div className="edge-device-summary">
                  <Text className="device-details-feature">
                    {translate("AvailableSpace")} :{" "}
                    {getAvailableSpace(deviceDetails?.availablespace)}
                  </Text>
                </div>
              </div>
            )}
          </div>
        </div>
        <div className="pending-course-container">
          <Text className="pending-courses-text">
            {translate("PendingCourses")}
          </Text>
          <div className="pending-course">
            <span ref={firstItemRef}></span>
            {pendingCourseDetails && pendingCourseDetails.length > 0 ? (
              pendingCourseDetails.map((item, index) => {
                return (
                  <div className="pending-course-details" key={index}>
                    <div className="pending-course-index-container">
                      <div className="pending-course-index">
                        <Text className="pending-course-index-text">
                          {index + 1}
                        </Text>{" "}
                      </div>
                      <div className="pending-course-name-container">
                        <Text className="pending-course-name">
                          {item.coursename}
                        </Text>
                      </div>
                    </div>
                    <div className="pending-course-feature-container">
                      <Text className="pending-course-feature">
                        {translate("UUID")} : {item.courseuuid}
                      </Text>
                    </div>
                    <div className="pending-course-feature-container">
                      <Text className="pending-course-feature">
                        {translate("RetryCount")} :{" "}
                        {item.retrycount ? item.retrycount : 0}
                      </Text>
                    </div>
                  </div>
                );
              })
            ) : (
              <div className="no-record-container">
                <Text>{translate("NoRecordText")}</Text>
              </div>
            )}
          </div>
        </div>
      </div>
    </div>
  );
};
export default EdgedevicesList;
