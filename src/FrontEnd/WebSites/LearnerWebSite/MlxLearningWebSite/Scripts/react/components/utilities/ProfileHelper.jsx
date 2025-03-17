import Alert from "react-s-alert";
import { trackException } from "./AppInsighthelper.jsx";

const orgId = window.currentOrganizationId;

export const getUserProfileAjax = async (userId) => {
  try {
    const res = await fetch(
      `/api/v2/Organizations/${orgId}/UserProfiles/${userId}`,
      {
        method: 'GET',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        },
      }
    );
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    const profilefields = await res.json();
    return profilefields;
  } catch (error) {
    trackException(error, "getUserProfileAjax");
    Alert.error(error.Reason);
  }
}

export const putUserProfileAjax = async (userId, profileData) => {
  try {
    const res = await fetch(
      `/api/v2/Organizations/${orgId}/UserProfiles/${userId}`,
      {
        method: 'POST',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        },
        body: JSON.stringify(profileData),
      }
    );
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    const response = await res.json();
    return response;
  } catch (error) {
    trackException(error, "putUserProfileAjax");
    Alert.error(error.Reason);
  }
}

export const updateUserPassword = async (data) => {
  try {
    const res = await fetch(
      `/api/v1/offline/manage/setPassword`,
      {
        method: 'POST',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        },
        body: JSON.stringify(data),
      }
    );
    if (!res.ok || res.status !== 204) {
      const error = await res.json();
      throw error;
    }
    return res.status;
  } catch (error) {
    trackException(error, "updateUserPassword offline");
    Alert.error(error.Reason);
  }
}

export const getProfileFieldOptions = async (queryParam, mappingId) => {
  try {
    const res = await fetch(
      `/api/v2/Organizations/${orgId}/CustomProfileFields/${mappingId}/Options${queryParam}`,
      {
        method: 'GET',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        },
      }
    );
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    const profileOptions = await res.json();
    return profileOptions;
  } catch (error) {
    trackException(error, "getProfileFieldOptions");
    Alert.error(error.Reason);
  }
};

export const getProfileFieldSearchOptions = async (searchTerm, mappingId, resultCount=20, associationValue) => {
  try {
    const res = await fetch(
      `/api/v2/Organizations/${orgId}/CustomProfileFields/${mappingId}/Search?searchTerm=${searchTerm}&resultCount=${resultCount}${associationValue?`&associationValue=${associationValue}`:``}`,
      {
        method: 'GET',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        },
      }
    );
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    const profileOptions = await res.json();
    return profileOptions;
  } catch (error) {
    trackException(error, "getProfileFieldSearchOptions");
    Alert.error(error.Reason);
  }
};
