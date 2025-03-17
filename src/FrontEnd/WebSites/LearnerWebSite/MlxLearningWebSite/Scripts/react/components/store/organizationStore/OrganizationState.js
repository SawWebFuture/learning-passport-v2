import React, { createContext, useReducer } from 'react';
import OrganizationReducer from './OrganizationReducer';

const initialState = {
  isLoading: false,
  organizations: [],
  organizationAdmins: [],
  selectedOrganization: { id: -1, name: "", description: "", tenantId: "" },
  isOrganizationModalOpen: false,
  isOrganizationEditMode: false,
  isOrganizationAdminModalOpen: false,
  isOrganizationAdminEditMode: false,
  currentAdminContact: "",
  currentAdminOrganizations: []
};

export const OrganizationContext = createContext();

export const OrganizationProvider = ({ children }) => {
  const [state, dispatch] = useReducer(OrganizationReducer, initialState);

  return (
    <OrganizationContext.Provider value={[state, dispatch]}>
      {children}
    </OrganizationContext.Provider>
  );
};