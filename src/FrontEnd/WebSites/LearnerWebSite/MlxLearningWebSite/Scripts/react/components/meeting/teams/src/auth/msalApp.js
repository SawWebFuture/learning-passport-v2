export const msalConfig = {
  auth: {
    clientId: window.meetingClientId,
    authority: "https://login.microsoftonline.com/common",
    redirectUri: "https://" + window.location.hostname + "/meeting",
  },
  cache: {
    cacheLocation: "sessionStorage",
    storeAuthStateInCookie: false,
  },
};

export const loginRequest = {
  scopes: [
    "User.Read",
    "offline_access",
    "openid",
    "profile",
    "email",
    "OnlineMeetings.ReadWrite",
    "Calendars.ReadWrite",
  ],
  resource: "https://graph.microsoft.com",
};
