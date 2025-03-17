import React from "react";
import { NavLink, Redirect } from "react-router-dom";
import { Translate } from "react-localize-redux";
import { Dropdown } from "@fluentui/react";
import { fetchOrganizationsForAdmin } from "../utilities/OrganizationAdminHelper";
import * as constants from "../utilities/constants.jsx";

const { isMultiOrgDeployment, isGlobalContentEnabled } = window;
const organizationNameIdMap = {};
const superAdministrator =
  window.SuperAdministrator.toLowerCase() === "true" ? true : false;

class SimpleSidebar extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      adminOrganizations: [],
      selectedOrgId: null,
    };
  }

  componentDidMount = () => {
    if(isMultiOrgDeployment){
      this.getAllAdminOrganizations();
    }
  };
  getAllAdminOrganizations = async () => {
    let allOrganizationsForAdmin = await fetchOrganizationsForAdmin();
    let selectedOrganizationOption;
    allOrganizationsForAdmin = allOrganizationsForAdmin.map((org) => {
      organizationNameIdMap[`${org.id}`] = org.name;
      return { key: org.id, text: org.name };
    });
    if (superAdministrator) {
      allOrganizationsForAdmin.push(
        isMultiOrgDeployment && isGlobalContentEnabled
          ? constants.AppConfig.commonOrganization
          : constants.AppConfig.defaultOrganization
      );
      selectedOrganizationOption = constants.AppConfig.defaultOrganization.key;
    } else {
      selectedOrganizationOption = allOrganizationsForAdmin[0].key;
    }
    this.setState({
      adminOrganizations: allOrganizationsForAdmin,
      selectedOrgId: selectedOrganizationOption,
    });
  };

  handleLanguageChange = (event, option) => {
    this.setState({ selectedOrgId: option.key });
  };

  render() {
    return (
      <Translate>
        {({ translate }) => (
          <div className="nav-sub-sidebar">
            {!isMultiOrgDeployment && <div>
              <h3 className="sidebar-title ms-font-xxl ms-fontWeight-semibold">{translate('Settings')}</h3>
            <ul className="nav-simple-menu">
              <li><NavLink exact={true} to="/settings" activeClassName="active" className="ms-font-l ms-fontColor-black ms-fontColor-black--hover" data-automation-id="general-settings-link">{translate('General')}</NavLink></li>
              <li><NavLink to="/settings/branding" activeClassName="active" className="ms-font-l ms-fontColor-black ms-fontColor-black--hover" data-automation-id="branding-settings-link">{translate('Branding')}</NavLink></li>
              { !window.isHubDevice && (
              <li><NavLink to="/settings/extendedprofile" activeClassName="active" className="ms-font-l ms-fontColor-black ms-fontColor-black--hover" data-automation-id="extend-settings-link">{translate('ExtendedProfiles')}</NavLink></li>
              )}
              <li>
                <NavLink
                  to="/settings/templates"
                  activeClassName="active"
                  className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                  data-automation-id="certificate-settings-link">
                  {translate('CertificateTemplatesString')}
                </NavLink>
              </li>
             {superAdministrator && (window.isOfflineCloud || window.isHubDevice) &&(
              <li>
                <NavLink
                  to="/settings/edgeDevices"
                  activeClassName="active"
                  className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                  data-automation-id="manage-device-link"
                >
                  {window.isOfflineCloud ? translate('DeviceManagement') : translate('DeviceDetails')}
                </NavLink>
              </li>
              )}
              {window.mobileAppInstallEnabled && 
                <li><NavLink to="/settings/mobileAppConfig" activeClassName="active" className="ms-font-l ms-fontColor-black ms-fontColor-black--hover" data-automation-id="mobile-settings-link">{translate('MobileApplication')}</NavLink></li>
              }
            </ul>

            </div>}
            {isMultiOrgDeployment && <div>
            <h3 className="sidebar-title ms-font-xxl ms-fontWeight-semibold">
              {translate("Settings")}
            </h3>
            {superAdministrator && (
              <div>
                <div className="settings-sidenav-group-heading">
                  <h4>{translate("GlobalSettings")}</h4>
                </div>
                <ul className="nav-simple-menu settings-list">
                  <li>
                    <NavLink
                      to="/settings/globalGeneralSettings"
                      activeClassName="active"
                      className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                      data-automation-id="global-general-settings-link"
                    >
                      {translate("General")}
                    </NavLink>
                  </li>
                  <li>
                    <NavLink
                      to="/settings/templates"
                      activeClassName="active"
                      className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                      data-automation-id="certificate-settings-link"
                    >
                      {translate("CertificateTemplatesString")}
                    </NavLink>
                  </li>
                  {superAdministrator && (window.isOfflineCloud || window.isHubDevice) &&(
                    <li>
                      <NavLink
                        to="/settings/edgeDevices"
                        activeClassName="active"
                        className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                        data-automation-id="manage-device-tab"
                      >
                        {window.isOfflineCloud ? translate('DeviceManagement') : translate('DeviceDetails')}
                      </NavLink>
                    </li>
                    )}
                 {!window.isHubDevice && (
                  <li>
                    <NavLink
                      to="/settings/extendedprofile"
                      activeClassName="active"
                      className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                      data-automation-id="extend-settings-link"
                    >
                      {translate("ExtendedProfiles")}
                    </NavLink>
                  </li>
                  )}
                  <li>
                    <NavLink
                      to="/settings/ManageOrganizations"
                      activeClassName="active"
                      className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                      data-automation-id="manage-org-settings-link"
                    >
                      {translate("ManageOrganizations")}
                    </NavLink>
                  </li>
                </ul>
              </div>
            )}
            <div>
              <div className="settings-sidenav-group-heading">
                <h4>{translate("Organizationsettings")}</h4>
                <Dropdown
                  options={this.props.adminOrganizations}
                  onChange={this.props.onselectOrganization}
                  styles={{ root: { width: "100%" } }}
                  selectedKey={this.props.selectedOrganizationId}
                  dropdownWidth="auto"
                  data-automation-id = "settings-org-dropdown"
                  aria-label="Available languages"
                  onRenderOption = {(props , defaultRender)=> (
                    <span data-automation-id={`org-${props.key}`} 
                      className={defaultRender(props)?.props?.className}>{props.text}</span>
                  )}
                />
              </div>
              <ul className="nav-simple-menu settings-list">
                <li>
                  <NavLink
                    exact={true}
                    to="/settings"
                    activeClassName="active"
                    className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                    data-automation-id="org-general-settings-link"
                  >
                    {translate("General")}
                  </NavLink>
                </li>
                <li>
                  <NavLink
                    to="/settings/branding"
                    activeClassName="active"
                    className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                    data-automation-id="branding-settings-link"
                  >
                    {translate("Branding")}
                  </NavLink>
                </li>
                {window.mobileAppInstallEnabled && (
                  <li>
                    <NavLink
                      to="/settings/mobileAppConfig"
                      activeClassName="active"
                      className="ms-font-l ms-fontColor-black ms-fontColor-black--hover"
                      data-automation-id="mobile-settings-link"
                    >
                      {translate("MobileApplication")}
                    </NavLink>
                  </li>
                )}
              </ul>
            </div>
            </div>}
          </div>
        )}
      </Translate>
    );
  }
}

export default SimpleSidebar;
