import { AppConfig } from "../../utilities/constants";
const { isMultiOrgDeployment, isGlobalContentEnabled } = window;
export default (state, action) => {
  switch (action.type) {
    case 'IS_ORG_LOADING ': {
      return {
        ...state,
        isLoading: true
      }
    }

    case 'IS_ORG_LOADED ': {
      return {
        ...state,
        isLoading: false
      }
    }

    case 'SET_ORGS': {
      return {
        ...state,
        organizations: action.payload
      };
    }
    case "SET_ORGS_WITH_DEFAULT": {
      return {
        ...state,
        organizations: [
          isMultiOrgDeployment && isGlobalContentEnabled
            ? AppConfig.commonOrganizationIdNamePair
            : AppConfig.defaultOrganizationIdNamePair,
          ...action.payload,
        ],
      };
    }

    case 'DELETE_ORG': {
      return {
        ...state,
        organizations: state.organizations.filter(t => t.id !== action.payload)
      }
    }

    case 'UPDATE_ORG': {
      const updatedOrganization = action.payload;
      return {
        ...state,
        organizations: state.organizations.map(d =>
          d.id === updatedOrganization.id ? updatedOrganization : d
        )
      };
    }

    case 'ADD_ORG': {
      const organizations = state.organizations;
      organizations.push(action.payload);
      return {
        ...state,
        organizations
      }
    }

    case 'SET_SELECT_ORG': {
      return {
        ...state,
        selectedOrganization: state.organizations.find(d => d.id === action.payload)
      }
    }

    case 'SET_ORG_ADMINS': {
      return {
        ...state,
        organizationAdmins: action.payload
      }
    }

    case 'SET_CURR_ORG_ADMIN': {
      return {
        ...state,
        currentAdminContact: action.payload.contact,
        currentAdminOrganizations: action.payload.organizations.map(d => ({ key: d.id, name: d.name }))
      }
    }

    case 'DELETE_ORG_ADMIN': {
      return {
        ...state,
        organizationAdmins: state.organizationAdmins.filter(da => da.contact !== action.payload)
      }
    }

    case 'OPEN_ORG_MODAL': {
      const { selectedOrganization } = state;
      return {
        ...state,
        isOrganizationModalOpen: true,
        isOrganizationEditMode: action.payload,
        selectedOrganization: action.payload ? selectedOrganization : { id: -1, name: "", description: "", tenantId: "" }
      }
    }

    case 'CLOSE_ORG_MODAL': {
      return {
        ...state,
        isOrganizationModalOpen: false,
      }
    }

    case 'OPEN_ORG_ADMIN_MODAL': {
      const { currentAdminContact, currentAdminOrganizations } = state;
      return {
        ...state,
        isOrganizationAdminModalOpen: true,
        isOrganizationAdminEditMode: action.payload,
        currentAdminContact: action.payload ? currentAdminContact : "",
        currentAdminOrganizations: action.payload ? currentAdminOrganizations : []
      }
    }

    case 'CLOSE_ORG_ADMIN_MODAL': {
      return {
        ...state,
        isOrganizationAdminModalOpen: false,
      }
    }
  }
};