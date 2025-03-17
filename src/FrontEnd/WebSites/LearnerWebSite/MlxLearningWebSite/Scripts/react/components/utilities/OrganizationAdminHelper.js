import { apiConstants } from './ApiPathConstants';
import { formatPhoneIdentity } from './commonhelper';
import { AuthenticationIdentityType_Phone } from './constants';
import { trackException, trackEvent, IEventNames, IEventPages, IEventTypes } from './AppInsighthelper';
import Alert from 'react-s-alert';
import { isValidPhoneNumber } from 'react-phone-number-input';
import * as constants from './../utilities/constants.jsx';
const isMsTeams = (window.deploymentType === constants.MicrosoftTeams);

export const fetchOrganizations = async (dispatch) => {
  try {
    const res = await fetch(
      apiConstants.getOrganizations,
      {
        method: 'GET',
        headers: window.AntiforgeryHeader
      }
    );

    // if response status code is 4xx, throw error
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    // Verify if status code is 204, return empty array, else return data.
    if (res.status !== 204) {
      const organizations = await res.json();
      dispatch({ type: 'SET_ORGS', payload: organizations });
    } else {
      dispatch({ type: 'SET_ORGS', payload: [] });
    }

  } catch (error) {
    trackException(error, "fetchOrganizationsAsync");
    Alert.error(error.Reason);
  }
}

export const addOrganization = async (payload, dispatch, translate) => {
  try {

    if (isMsTeams && payload.tenantId) {
      if (!await validateTenant(payload.tenantId, dispatch, translate)) {
        return;
      }
    }
    trackEvent({
      name: IEventNames.addOrganizationClick,
      pageName: IEventPages.organizationAdministrators,
      eventType: IEventTypes.click,
    });
    const res = await fetch(
      apiConstants.addOrganization,
      {
        method: 'POST',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(payload)
      }
    );

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    const organizationId = await res.json();

    dispatch({ type: 'ADD_ORG', payload: { ...payload, id: organizationId } });
    dispatch({ type: 'CLOSE_ORG_MODAL' });
    Alert.success(translate('AddOrganizationSuccess'));
  } catch (error) {
    trackException(error, "addOrganizationAsync");
    Alert.error(error?.error?.message);
  }
}

export const updateOrganization = async (payload, dispatch, translate) => {
  try {
    const res = await fetch(
      apiConstants.updateOrganization(payload.id),
      {
        method: 'PUT',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(payload)
      }
    );

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    dispatch({ type: 'UPDATE_ORG', payload });
    dispatch({ type: 'CLOSE_ORG_MODAL' });

    Alert.success(translate('EditOrganizationSuccess'));
  } catch (error) {
    trackException(error, "updateOrganizationAsync");
    Alert.error(error.Reason);
  }
}

export const deleteOrganization = async (id, dispatch, translate) => {
  try {
    const res = await fetch(
      apiConstants.deleteOrganization(id),
      {
        method: 'DELETE',
        headers: window.AntiforgeryHeader
      }
    );

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    await fetchOrganizationAdmins(dispatch);
    dispatch({ type: 'DELETE_ORG', payload: id });

    Alert.success(translate('DeleteOrganizationSuccess'));
  } catch (error) {
    trackException(error, "deleteOrganizationAsync");
    Alert.error(error.Reason);
  }
}

export const fetchOrganizationAdmins = async (dispatch) => {
  try {
    const res = await fetch(
      apiConstants.getOrganizationAdmins,
      {
        method: 'GET',
        headers: window.AntiforgeryHeader
      }
    );

    // if response status code is 4xx, throw error
    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    // Verify if status code is 204, return empty array, else return data.
    if (res.status !== 204) {
      const organizationAdmins = await res.json();
      dispatch({ type: 'SET_ORG_ADMINS', payload: organizationAdmins });
    } else {
      dispatch({ type: 'SET_ORG_ADMINS', payload: [] });
    }

  } catch (error) {
    trackException(error, "fetchOrganizationAdminsAsync");
    Alert.error(error.Reason);
  }
}

export const addOrganizationAdmin = async (contact, organizations, dispatch, translate) => {
  try {
    let payloadContact = contact;
    trackEvent({
      name: IEventNames.addOrganizationAdminClick,
      pageName: IEventPages.organizationAdministrators,
      eventType: IEventTypes.click
    });
    // validate phone contact
    if (window.idpType == AuthenticationIdentityType_Phone) {
      if (isValidPhoneNumber(contact)) {
        payloadContact = formatPhoneIdentity(contact);
      } else {
        Alert.error(translate('EnterValidPhoneNumber'));
        return;
      }
    }

    const requestPayload = {
      contact: payloadContact,
      organizationIds: organizations.map(d => d.key)
    }

    const res = await fetch(
      apiConstants.addOrganizationAdmin,
      {
        method: 'POST',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(requestPayload)
      }
    )

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    await fetchOrganizationAdmins(dispatch);
    dispatch({ type: 'CLOSE_ORG_ADMIN_MODAL' });
    Alert.success(translate('AddOrganizationAdminSuccess'));
  } catch (error) {
    trackException(error, "addOrganizationAdminAsync");
    Alert.error(error.Reason);
  }
}

export const updateOrganizationAdmin = async (contact, organizations, dispatch, translate) => {
  try {
    const requestPayload = {
      contact,
      organizationIds: organizations.map(d => d.key)
    }

    const res = await fetch(
      apiConstants.updateOrganizationAdmin,
      {
        method: 'PUT',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json'
        },
        body: JSON.stringify(requestPayload)
      }
    )

    if (!res.ok) {
      const error = res.json();
      throw error;
    }

    await fetchOrganizationAdmins(dispatch);
    dispatch({ type: 'CLOSE_ORG_ADMIN_MODAL' });
    Alert.success(translate('EditOrganizationAdminSuccess'));
  } catch (error) {
    trackException(error, "updateOrganizationAdminAsync");
    Alert.error(error.Reason);
  }
}

export const deleteOrganizationAdmin = async (contact, dispatch, translate) => {
  try {
    trackEvent({
      name: IEventNames.deleteOrganizationAdminClick,
      pageName: IEventPages.organizationAdministrators,
      eventType: IEventTypes.click
    });
    const res = await fetch(
      apiConstants.deleteOrganizationAdmin,
      {
        method: 'DELETE',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ 'Contacts': [contact] })
      }
    );

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    dispatch({ type: 'DELETE_ORG_ADMIN', payload: contact });
    Alert.success(translate('DeleteOrganizationAdminSuccess'));
  } catch (error) {
    trackException(error, "deleteOrganizationAdminAsync");
    Alert.error(error.Reason);
  }
}

export const fetchOrganizationsForAdmin = async () => {
  try {
    const res = await fetch(
      apiConstants.getOrganizationsForAdmin,
      {
        method: 'GET',
        headers: window.AntiforgeryHeader,
      }
    )

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    if (res.status !== 204) {
      const organizations = await res.json();
      return organizations;
    }

    return []
  } catch (error) {
    trackException(error, "fetchOrganizationsForAdmin");
    Alert.error(error.Reason);
  }
}

export const validateTenant = async (tenantId, dispatch, translate) => {
  try {

    // TenantId regex validation
    const regex = /[a-fA-F0-9]{8}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{4}-[a-fA-F0-9]{12}$/;
    if (!regex.test(tenantId)) {
      Alert.error(translate('InvalidTenantId'));
      return false;
    }

    const res = await fetch(
      apiConstants.validateTenant(tenantId),
      {
        method: 'GET',
      }
    )

    if (!res.ok) {
      Alert.error(translate('InvalidTenantId'));
      return false;
    }
    else {
      Alert.success(translate('ValidTenantId'));
      return true;
    }

  } catch (error) {
    Alert.error(error.Reason);
    return false;
  }
}