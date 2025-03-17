
const getQueryParameterValue = (queryString: string, parameterName: string) => {
    const params = new URLSearchParams(queryString);
    return params.get(parameterName);
}

export const isSASTokenExpired = (sasToken: string) => {  
    const expiryTimeStr = getQueryParameterValue(sasToken, 'se');
    if (!expiryTimeStr) {
      throw new Error('The SAS token does not contain an expiry time (se parameter).');
    }
  
    const expiryTime = new Date(expiryTimeStr);
    if (expiryTime.toString() === "Invalid Date") {
      throw new Error('The expiry time (se parameter) in the SAS token is invalid.');
    }
  
    const currentTime = new Date();
    return currentTime >= expiryTime;
  }