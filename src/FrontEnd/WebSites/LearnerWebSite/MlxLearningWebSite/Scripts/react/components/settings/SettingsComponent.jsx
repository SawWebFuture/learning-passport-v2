import React, { useState, useEffect, useContext } from "react";
import { Route } from "react-router-dom";
import SimpleSidebar from "./SimpleSidebarComponent.jsx";
import Branding from "./brandingComponent.jsx";
import General from "./generalComponent.jsx";
import MobileApplication from "./mobileAppComponent.jsx";
import Extendedprofile from "./extendedProfileComponent.jsx";
import CertificateTemplates from "./certificateTemplates/CertificateTemplates";
import { CertificateProvider } from "../store/certificateStore/CertificateState";
import ErrorBoundary from "../utilities/ErrorBoundary.jsx";
import OrganizationPanel from "../users/OrganizationAdmin/OrganizationPanel.jsx";
import { OrganizationContext } from "../store/organizationStore/OrganizationState.js";
import { fetchOrganizationsForAdmin } from "../utilities/OrganizationAdminHelper.js";
import GlobalDefaultSettings from "./globalDefaultSettings.jsx";
import Edgedevices from "../offline/EdgeDevices.jsx";
import * as constants from "../utilities/constants";

const superAdministrator =
  window.SuperAdministrator.toLowerCase() === "true" ? true : false;
const OrganizationAdministrator =
  window.OrganizationAdministrator.toLowerCase() === "true" ? true : false;
const { isMultiOrgDeployment } = window;

const Settings = () => {
  const [state, dispatch] = useContext(OrganizationContext);
  const [selectedOrganizationId, setSelectedOrganization] = useState(null);
  const [organizationsForAdmin, setorganizationsForAdmin] = useState([]);

  useEffect(() => {
    const fetchOrganizationsAndAdminsAsync = async () => {
      dispatch({ type: "IS_ORG_LOADING " });
      await Promise.all([
        fetchOrganizationsForAdmin().then((res) => {
          if (res.length > 0) {
            setSelectedOrganization(res[0].id);
            let allOrganizationsForAdmin = res.map((org) => {
              return { key: org.id, text: org.name };
            });
            if (superAdministrator) {
              allOrganizationsForAdmin.push(
                isMultiOrgDeployment && isGlobalContentEnabled
                  ? constants.AppConfig.commonOrganization
                  : constants.AppConfig.defaultOrganization
              );
            }
            setorganizationsForAdmin(allOrganizationsForAdmin);
          }
          else{
            const singleOrganization = [(
              isMultiOrgDeployment && isGlobalContentEnabled
                ? constants.AppConfig.commonOrganization
                : constants.AppConfig.defaultOrganization
            )];
            setorganizationsForAdmin(singleOrganization);
            setSelectedOrganization(constants.AppConfig.defaultOrganization.key);
          }
          dispatch({ type: "SET_ORGS_WITH_DEFAULT", payload: res });
        }),
      ]);

      dispatch({ type: "IS_ORG_LOADED " });
    };

    fetchOrganizationsAndAdminsAsync();
  }, []);
  const onOrganizationClick = (event, option) => {
    setSelectedOrganization(option.key);
  };
  if (isMultiOrgDeployment && selectedOrganizationId === null) return <React.Fragment />;

  return (
    <React.Fragment>
      <SimpleSidebar
        {...(isMultiOrgDeployment && {
          selectedOrganizationId: selectedOrganizationId,
          adminOrganizations: organizationsForAdmin,
          onselectOrganization: onOrganizationClick,
        })}
      />
      {(superAdministrator ||
        (OrganizationAdministrator && isMultiOrgDeployment)) && (
        <ErrorBoundary>
          <Route
            exact={true}
            path="/settings"
            render={() => {
              return (
                <General
                  {...(isMultiOrgDeployment && {
                    selectedOrganizationId: selectedOrganizationId,
                  })}
                />
              );
            }}
          />
        </ErrorBoundary>
      )}
      {superAdministrator && isMultiOrgDeployment && (
        <ErrorBoundary>
          <Route
            path="/settings/ManageOrganizations"
            render={() => {
              return <OrganizationPanel />;
            }}
          />
        </ErrorBoundary>
      )}
      {(superAdministrator ||
        (OrganizationAdministrator && isMultiOrgDeployment)) && (
        <ErrorBoundary>
          <Route
            path="/settings/branding"
            render={() => {
              return (
                <Branding
                  {...(isMultiOrgDeployment && {
                    selectedOrganizationId: selectedOrganizationId,
                  })}
                />
              );
            }}
          />
        </ErrorBoundary>
      )}
      {superAdministrator && !window.isHubDevice && (
        <ErrorBoundary>
          <Route
            path="/settings/extendedprofile"
            render={() => {
              return <Extendedprofile />;
            }}
          />
        </ErrorBoundary>
      )}
      {superAdministrator && isMultiOrgDeployment && (
        <ErrorBoundary>
          <Route
            path="/settings/globalGeneralSettings"
            render={() => {
              return <GlobalDefaultSettings />;
            }}
          />
        </ErrorBoundary>
      )}
      <CertificateProvider>
        {superAdministrator && (
          <ErrorBoundary>
            <Route
              path="/settings/templates"
              render={() => {
                return <CertificateTemplates />;
              }}
            />
          </ErrorBoundary>
        )}
        </CertificateProvider>
      {superAdministrator && (window.isOfflineCloud || window.isHubDevice) &&(
          <ErrorBoundary>
            <Route
              path="/settings/edgeDevices"
              render={() => {
                return <Edgedevices />;
              }}
            />
          </ErrorBoundary>
        )}
      {window.mobileAppInstallEnabled && (
        <ErrorBoundary>
          <Route
            path="/settings/mobileAppConfig"
            render={() => {
              return (
                <MobileApplication
                  {...(isMultiOrgDeployment && {
                    selectedOrganizationId: selectedOrganizationId,
                  })}
                />
              );
            }}
          />
        </ErrorBoundary>
      )}
    </React.Fragment>
  );
};

export default Settings;
