import React from 'react';
import { NavLink } from "react-router-dom";
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { DefaultButton, DirectionalHint } from 'office-ui-fabric-react';
import { Translate } from 'react-localize-redux';

const {
  SuperAdministrator,
  GroupAdministrator,
  Administrator,
  Instructor,
  LearningPathAdministrator,
  OrganizationAdministrator,
  isMultiOrgDeployment
} = window;
const contentHomePagePaths = ["/administration/home", "/learningpath/home"];
class MenuBar extends React.Component {

  getHomeUrl = () => {
    let path = "/Administration/home";
    if (LearningPathAdministrator === "True" && Instructor === "False" && Administrator === "False") {
      path = "/learningpath/home";
    }
    return path;
  }

  render() {
    const getActive = (match, location) => {
      var path = location.pathname;
      if (contentHomePagePaths.includes(path.toString().toLowerCase()) || /^[/]course[/][0-9]\d/.test(path) || /^[/]learningpath[/][0-9]\d/.test(path)) {
        return true;
      } else {
        return false;
      }
    }
    return (
      <Translate>
        {({ translate }) => (
          <div className="nav-sidebar">
            <ul className="nav-menu">
              {(SuperAdministrator === 'True' || Administrator === 'True' || Instructor === 'True' || LearningPathAdministrator === 'True') &&
                <li className="home">
                  <NavLink exact to={this.getHomeUrl()} isActive={getActive} data-automation-id="admin-content-link">
                    <Icon iconName='ReadingMode' className='ms-Icon' />
                    <span data-automation-id="admin-content-tab">
                      {translate('GroupContent')}
                    </span>
                  </NavLink>
                </li>
              }

              {(SuperAdministrator === 'True') &&
                <li className="analytics">
                  <NavLink to="/analytics" activeClassName="active" data-automation-id="admin-analytics-link">
                    <Icon iconName='PieSingle' className='ms-Icon' />
                    <span>
                      {translate('AnalyticsTitle')}
                    </span>
                  </NavLink>
                </li>
              }
              {(SuperAdministrator === 'True' || OrganizationAdministrator === 'True') &&
                <li className="users">
                  <NavLink to="/users/allusers" activeClassName="active" data-automation-id="admin-users-link">
                    <Icon iconName='Group' className='ms-Icon' />
                    <span>
                      {translate('Users')}
                    </span>
                  </NavLink>
                </li>
              }

              {(SuperAdministrator === 'False' && GroupAdministrator === 'True' && OrganizationAdministrator === 'False') &&
                <li className="users">
                  <NavLink to="/users/-1" activeClassName="active" data-automation-id="admin-users-link">
                    <Icon iconName='Group' className='ms-Icon' />
                    <span>
                      {translate('Users')}
                    </span>
                  </NavLink>
                </li>
              }
               {(SuperAdministrator === "True" ||
                (OrganizationAdministrator === "True" && isMultiOrgDeployment)) && (
                <li className="settings">
                  <NavLink
                    to="/settings"
                    activeClassName="active"
                    data-automation-id="admin-settings-link"
                  >
                    <Icon iconName="Settings" className="ms-Icon" />
                    <span>{translate("Settings")}</span>
                  </NavLink>
                </li>
              )}
              <li className="support">
                <DefaultButton
                  text={translate('SupportLabel')}
                  directionalHint={DirectionalHint.rightBottomEdge}
                  directionalHintFixed={true}
                  styles={{
                    root: {
                      position: 'fixed',
                      bottom: 0,
                      maxWidth: '100px',
                      minWidth: 'unset',
                      width: '10%',
                      backgroundColor: 'transparent',
                      height: '10%',
                      color: '#fff',
                      fontWeight: 'unset',
                      padding: '0px',
                      opacity: 0.8,
                      borderTop: '1px solid rgba(255,255,255,0.2)',
                      selectors: {

                        '@media screen and (max-width: 975px)': {
                          width: '8%',
                          marginLeft: '3px'
                        },
                        '@media screen and (max-width: 765px)': {
                          width: '6.7%'
                        },
                        '@media screen and (max-width: 638px)': {
                          width: '8%'
                        },
                        '@media screen and (max-width: 480px)': {
                          width: '5.4%',
                          borderTop: 'none !important'
                        }
                      }
                    },
                    rootHovered: {
                      backgroundColor: 'transparent',
                      borderLeft: '3px solid #fbb20d',
                      color: '#fbb20d'
                    },
                    rootExpanded: {
                      backgroundColor: 'transparent',
                      borderLeft: '3px solid #fbb20d',
                      color: '#fbb20d'
                    },
                    label: {
                      display: 'block',
                      fontSize: '12px',
                      fontWeight: 'unset',
                      marginTop: '12px',
                      selectors: {
                        '@media screen and (max-height: 767px)': {
                          marginTop: '4px'
                        },
                        '@media screen and (max-width: 767px)': {
                          display: 'none'
                        }
                      }
                    },
                    flexContainer: {
                      height: '75%',
                      flexDirection: 'column',
                      alignItems: 'center',
                      justifyContent: 'center',
                      paddingTop: '17px',
                      paddingBottom: '17px',
                      selectors: {
                        '@media screen and (max-width: 975px)': {
                          paddingTop: '7.5px',
                          paddingBottom: '7.5px'
                        },
                        '@media screen and (max-width: 765px)': {
                          paddingTop: '9.5px',
                          paddingBottom: '9.5px'
                        },
                        '@media screen and (max-width: 638px)': {
                          paddingTop: '7.5px',
                          paddingBottom: '7.5px'
                        },
                        '@media screen and (max-width: 480px)': {
                          paddingTop: '2px',
                          paddingBottom: '2px',
                        }
                      }
                    },
                    icon: {
                      fontSize: '24px',
                      selectors: {
                        '@media screen and (max-height: 767px)': {
                          fontSize: '12px'
                        },
                        '@media screen and (max-width: 500px)': {
                          fontSize: '8px'
                        }
                      }
                    },
                    iconHovered: {
                      color: '#fbb20d'
                    },
                    iconExpanded: {
                      color: '#fbb20d'
                    },
                    menuIcon: {
                      display: 'none'
                    }
                  }}
                  iconProps={{ iconName: 'Info' }}
                  data-automation-id="admin-support-btn"
                  menuProps={{
                    shouldFocusOnMount: true,
                    directionalHint: DirectionalHint.bottomRightEdge,
                    items: [
                      {
                        key: 'Help',
                        text: translate('HelpLabel'),
                        onClick: () => window.location.assign('https://go.microsoft.com/fwlink/?linkid=2104629'),
                        "data-automation-id": "admin-help-link"
                      },
                      {
                        key: 'contact-us',
                        text: translate('ContactUs'),
                        onClick: () => window.location.assign('https://go.microsoft.com/fwlink/?linkid=2104630'),
                        "data-automation-id": "admin-contact-link"
                      }
                    ]
                  }}
                />
              </li>
            </ul>
          </div>
        )}
      </Translate>
    )
  }
}
export default MenuBar;
