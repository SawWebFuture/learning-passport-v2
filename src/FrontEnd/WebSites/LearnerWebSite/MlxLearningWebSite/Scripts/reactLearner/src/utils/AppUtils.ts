import { NetworkConnectivityStatus } from "../redux/ui/models";

const NETWORK_POLLING_URL = 'online.txt';
const iosRegex = /iPhone/

/**
 * 
 * @returns {Promise<NetworkConnectivityStatus>} promise that resolves to true if server sent response
 * else resolves to false if network connectivity error
 */
export const CheckNetworkConnectivityStatus = (): Promise<NetworkConnectivityStatus> => {
  return new Promise<NetworkConnectivityStatus>((resolve: Function) => {
    fetch(NETWORK_POLLING_URL, {
      method: 'HEAD',
      mode: 'no-cors'
    })
      .then(() => resolve(NetworkConnectivityStatus.Online))
      .catch(() => resolve(NetworkConnectivityStatus.Offline))
  });
}

/**
 * Utility method for building intent URIs for android
 * interoperability
 */
export const intentUriBuilder = (
  host: string,
  queryParameters: URLSearchParams
): string => {
  const intentScheme = location.hostname.split('.')[0];
  return `${intentScheme}://${host}?${queryParameters.toString()}`;
}

/**
 * Enum for native android intent hosts
 */
export enum IntentHost {
  FileDownload = "download",
  FileView = "view"
};

/**
 * Checks whether current runtime is iOS
 * @returns {boolean}
 */
export const isIOS = (): boolean => {
  const userAgent = window.navigator.userAgent;
  if (iosRegex.test(userAgent) && 'ontouchstart' in window && navigator.maxTouchPoints > 0) {
    return true;
  }

  return false
}