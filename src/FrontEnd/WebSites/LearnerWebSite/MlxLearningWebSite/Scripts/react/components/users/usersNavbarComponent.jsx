import React from 'react';
import DOMPurify from 'dompurify';
import Alert from 'react-s-alert';
import { NavLink } from "react-router-dom";
import { DefaultButton, IconButton } from 'office-ui-fabric-react/lib/Button';
import { SearchBox } from 'office-ui-fabric-react/lib/SearchBox';
import { Icon } from 'office-ui-fabric-react/lib/Icon';
import { Link, Spinner, SpinnerSize } from 'office-ui-fabric-react';
import * as constants from './../utilities/constants.jsx';
import { getSearchGroups } from './../utilities/grouphelper.jsx';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../utilities/AppInsighthelper';

const { SuperAdministrator, OrganizationAdministrator  } = window;
const isMsTeams = (window.deploymentType === constants.MicrosoftTeams);

const searchBoxPadding = {
  root: {
    margin: '10px 0px 10px 0px',
    '&.group-search-box .ms-SearchBox-iconContainer': {
      display: 'none'
    }
  }
};

class UserSidebar extends React.Component {
  constructor(props) {
    super(props);
    this.state = {
      searchResultList: this.props.groupItems,
      showSearchResult: false,
      showGroupSearch: false
    }
    this._RenderNavAction = this._RenderNavBtmAction.bind(this);
    this._onSearch = this._onSearch.bind(this);
    this._onchangeSearch = this._onchangeSearch.bind(this);
  }
  groupSearchRef = React.createRef();

  showMyGroups = () => {
    this.setState({ showGroupSearch: true });
    setTimeout(() => this.groupSearchRef.current && this.groupSearchRef.current.focus(), 0);
  }

  hideSearchGroups = () => {
    this.setState({
      showGroupSearch: false,
      showSearchResult: false
    });
  }

  render() {
    const { groupItems, openNewUserDialog, openNewAdminDialog, openUploadPanel, DeleteGroup, openEditGroupDetailsDialog, translate } = this.props;
    const { searchResultList, showSearchResult, showGroupSearch } = this.state;
    let searchFinalList = [];

    if(showSearchResult){
        searchFinalList = searchResultList;
    } else{
        searchFinalList = groupItems;
    }
    return (
      <div className="nav-sub-sidebar">              
        <ul className="nav-item-menu column-flex-container">
          {(SuperAdministrator == 'True' || OrganizationAdministrator === 'True') && (
            <React.Fragment>
              <li>
                <NavLink to="/users/allusers" activeClassName="active" className="nav-link ms-fontColor-neutralPrimary"><span className="categoryTitle ms-font-l ms-fontWeight-semibold">{translate('Allusers')}</span></NavLink>
              </li>
              {SuperAdministrator == 'True' && (
                <li>
                  <NavLink to="/users/managesuperadmins" activeClassName="active" className="nav-link ms-fontColor-neutralPrimary">
                    <span className="categoryTitle ms-font-l ms-fontWeight-semibold" data-automation-id= 'global-admin-tab'>
                      {translate('GlobalAdministrators')}
                    </span>
                  </NavLink>
                </li>
              )}
              {window.isMultiOrgDeployment && (
                <li>
                  <NavLink to="/users/organizationadministrators" activeClassName="active" className="nav-link ms-fontColor-neutralPrimary">
                    <span className="categoryTitle ms-font-l ms-fontWeight-semibold" data-automation-id= "org-admin-tab">{translate('OrganizationAdministrators')}</span></NavLink>
                </li>
              )}
            </React.Fragment>
          )}
          <li className={`${showGroupSearch ? "groupsSearchBackGround" : "groupsBackGround"}`} onClick={this.showMyGroups}>
            <div className="nav-link ms-fontColor-neutralPrimary my-groups">
              <span className="categoryTitle ms-font-l ms-fontWeight-semibold">{translate('MyGroups')}</span>
              <Icon iconName="Search" styles={{ root: { paddingTop: 3 }}} />
            </div>
          </li>
          {showGroupSearch && <li className={`${showGroupSearch ? "groupsSearchBackGround" : "groupsBackGround"} groupsSearchBox`}>
            <SearchBox
              componentRef={this.groupSearchRef}
              className="group-search-box"
              styles={searchBoxPadding}
              placeholder={translate('SearchForGroups')}
              onSearch={newValue => this._onSearch(newValue)}
              onChange={newValue => this._onchangeSearch(newValue)}
              ariaLabel='Search for Groups'
              iconProps={{ iconName: ''}}
              onClear={this.hideSearchGroups}
              data-automation-id="groups-search-input"
          />
         </li>}
         <li className={`${showGroupSearch && 'groupsSearchBackGround'} group-search-results`}>
          <ul className={`remove-bullets`}>
          {searchFinalList.map((item, index) => {
            return (
              <li key={item.GroupId}>
                <div className="nav-Itemmenu">
                  <NavLink to={`/users/${item.GroupId}`} data-automation-id ={`my-group-${item.GroupId}`} className={`${!showGroupSearch && 'groupsBackGround'} ms-font-l ms-fontColor-black ms-fontColor-white--hover`} activeClassName="active" aria-label={DOMPurify.sanitize(item.GroupName)}>
                    {item.Rules
                      ? <span><Icon iconName="LightningBolt" className="list-icon" /></span>
                      : undefined
                    }
                    {DOMPurify.sanitize(item.GroupName)}
                    {isMsTeams ? undefined : (
                      <IconButton
                        title={translate('More')}
                        ariaLabel='More'
                        menuIconProps={{
                          iconName: 'More',
                          styles: {
                            root: {
                              fontSize: '17px',
                              fontWeight: '300'
                            }
                          }
                        }}
                        menuProps={{
                          shouldFocusOnMount: true,
                          className: "ms-sidebar-callout",
                          items: [
                            ...(item.Rules ? [] : [{
                              key: 'user',
                              iconProps: { iconName: 'Group' },
                              name: translate('AdduserLabel'),
                              onClick: (e) => openNewUserDialog(item,constants.addSingleUserClickFromSideBar),
                              'data-automation-id': 'navbar-add-user-btn'
                            },
                            {
                              key: 'upload',
                              iconProps: { iconName: 'CloudUpload', },
                              name: translate('ImportUsers'),
                              onClick: (e) => openUploadPanel(item),
                              'data-automation-id': 'navbar-upload-users-btn'
                            }]),
                            {
                              key: 'admin',
                              iconProps: { iconName: 'Badge' },
                              name: translate('AddAdmin'),
                              onClick: () => openNewAdminDialog(item),
                              'data-automation-id': 'navbar-add-administrator-btn'
                            },
                            {
                              key: 'edit',
                              iconProps: { iconName: 'Edit' },
                              name: translate('EditGroupDetails'),
                              onClick: () => openEditGroupDetailsDialog(item),
                              'data-automation-id': 'navbar-edit-group-btn'
                            },
                            {
                              key: 'delete',
                              iconProps: { iconName: 'Delete' },
                              name: translate('DeleteGroup'),
                              onClick: () => DeleteGroup(item),
                              'data-automation-id': 'navbar-delete-group-btn'
                            }
                          ]
                        }}
                      />
                    )}
                  </NavLink>
                </div>
              </li>
            )
          })
          }
          </ul>
          </li>
        </ul>
        {this._RenderNavBtmAction(isMsTeams)}
      </div>
    );
  }

  _RenderNavBtmAction(isTeams) {
    const { exportUserDataClicked, importUserDataClicked, openNewGroupDialog, translate } = this.props;
    return !isTeams ? (
      <div className="user-sidebar-buttons-container">
        { window.isHubDevice && <DefaultButton className="users-nav-bar-button" ariaLabel="Export user data" name={translate('ExportUserProgress')} text={translate('ExportUserProgress')} onClick={exportUserDataClicked} iconProps={{ iconName: "DownloadDocument" }} data-automation-id="export-users-btn" />}
        { (window.isOfflineCloud || window.isHubDevice) && <DefaultButton className="users-nav-bar-button" ariaLabel="Import user data" name={translate('ImportUserProgress')} text={translate('ImportUserProgress')} onClick={importUserDataClicked} iconProps={{ iconName: "BulkUpload" }} data-automation-id="import-users-btn" />}
        <DefaultButton className="users-nav-bar-button" ariaLabel="New Group" name={`${translate('New')} ${translate('Group')}`} text={`${translate('New')} ${translate('Group')}`} onClick={openNewGroupDialog} iconProps={{ iconName: "AddGroup" }} data-automation-id="add-group-btn" />
      </div>
    ) : (
      <div className="btm-sidebar flex-row">
        <p>{decodeURI(translate('TeamViewAccessLabel'))}</p>
        {this.props.syncing
          ? <Spinner size={SpinnerSize.small} />
          : <Link onClick={(e) => this.props.syncGroupsForAdmin(e)} data-automation-id="sync-group-link">{translate('Refresh')}</Link>
        }
      </div>
    )
  }

  _onSearch(val) {
    let that = this;
    trackEvent({
      name: IEventNames.groupSearchChange,
      pageName: IEventPages.groupUsers,
      eventType: IEventTypes.search,
      metadata: { searchValue: val }
    });
    if (val.length >= constants.MinimumLengthOfSearchQuery) {
      getSearchGroups(this, val);      
    } else {
      Alert.error(this.props.translate('EnterThreeCharacters'));
    }
  }

  _onchangeSearch(val) {
    if (val && val.target && !val.target.value) {
      this.setState({
        showSearchResult: false,
      });
    }
  }
}

export default UserSidebar;
