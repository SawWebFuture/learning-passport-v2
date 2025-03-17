import Alert from "react-s-alert";
import { apiConstants } from "./ApiPathConstants";

export const getDeviceList = async (translate) => {
  const requestHeaders = {
    method: "GET",
    headers: window.AntiforgeryHeader,
  };
  let url = apiConstants.getofflineDeviceList();
  try {
    const res = await fetch(url, requestHeaders);
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    let data = await res.json();
    return data;
  } catch (error) {
    Alert.error(translate("DeviceListError"));
  }
};
export const getEdgeDeviceDetails = async (translate, deviceId) => {
  const requestHeaders = {
    method: "GET",
    headers: window.AntiforgeryHeader,
  };
  let url = apiConstants.getOfflineDeviceDetails(deviceId);
  try {
    let res = await fetch(url, requestHeaders);
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    let data = await res.json();
    return data;
  } catch (error) {
    Alert.error(translate("DeviceDetailsError"));
  }
};

export const getPendingCourseDetails = async (translate, deviceId) => {
  const requestHeaders = {
    method: "GET",
    headers: window.AntiforgeryHeader,
  };
  let url = apiConstants.getPendingCourses(deviceId);
  try {
    const res = await fetch(url, requestHeaders);
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    let data = await res.json();
    return data;
  } catch (error) {
    Alert.error(translate("PendingCoursesError"));
  }
};
export const getOfflineDeviceDetail = async (translate) => {
  const requestHeaders = {
    method: "GET",
    headers: window.AntiforgeryHeader,
  };
  let url = apiConstants.getOfflineEdgeDeviceDetails();
  try {
    let res = await fetch(url, requestHeaders);
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    let data = await res.json();
    return data;
  } catch (error) {
    Alert.error(translate("DeviceDetailsError"));
  }
};
export const downloadLog = async (translate) => {
  const requestHeaders = {
    method: "GET",
  };
  let url = apiConstants.downloadEdgeDeviceLogs();
  try {
    let res = await fetch(url, requestHeaders);
    if (!res.ok) {
      throw error;
    }
    let data = await res.blob();
    var a = document.createElement("a");
    a.href = window.URL.createObjectURL(data);
    a.download = "logs";
    a.click();
    Alert.success(translate("LogsDownloasSuccess"));
  } catch (error) {
    Alert.error(translate("LogsDownloadError"));
  }
};
