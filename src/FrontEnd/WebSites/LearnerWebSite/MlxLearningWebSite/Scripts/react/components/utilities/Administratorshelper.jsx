import React from 'react';
import Alert from 'react-s-alert';
import * as constants from './../utilities/constants.jsx';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { _sortItems, contactString, validateIdpContact } from '../utilities/commonhelper.jsx';
import { trackException } from './AppInsighthelper.jsx';

export function getAdministratorsAjax(self) {
  const { translate } = self.props;
  $.ajax({
    url: '/api/v1/admin/globaladministrators',
    type: 'GET',
    contentType: 'application/json',
    headers: window.AntiforgeryHeader,
    success: function (data) {

      if (data && data.error == null) {
        let _items = _sortItems(data.SuperAdminDetails, "Name");
        self.setState({
          Items: _items
        });
      }
      else {
        Alert.error(translate('ErrorUpdating'));
      }
    },
    error: function (errorThrown) {
      trackException(errorThrown, 'getAdministratorsAjax');
      Alert.error(translate('ErrorUpdating'));
    }
  });
}

export function deleteAdministratorsItem(adminEmailId, self) {
  const { translate } = self.props;
  var admincontacts = [];
  admincontacts.push(adminEmailId);
  $.ajax({
    url: '/api/v1/organizations/Administrators',
    type: 'DELETE',
    contentType: 'application/json',
    data: JSON.stringify({ 'Contacts': admincontacts }),
    headers: window.AntiforgeryHeader,
    success: function (data, textStatus, jqXHR) {
      if (jqXHR.status == 204) {
        Alert.success(translate('UserDeletionSuccess'))
        getAdministratorsAjax(self)
        self.dismissUsersDialog();
      }
      else {
        Alert.error(translate('ErrorUpdating'));
      }
    },
    error: function (errorThrown) {
      trackException(errorThrown, 'deleteAdministratorsItem');
      Alert.error(translate('ErrorUpdating'));
    }
  });
}

export function addAdminAjax(self, Admincontact) {
  const { translate } = self.props;
  if (validateIdpContact(Admincontact, true, translate)) {
    var admincontacts = [];
    admincontacts.push(Admincontact);
    $.ajax({
      url: '/api/v1/organizations/Administrators',
      type: 'POST',
      contentType: 'application/json',
      data: JSON.stringify({ 'Contacts': admincontacts }),
      headers: window.AntiforgeryHeader,
      success: function (data, textStatus, jqXHR) {
        if (jqXHR.status == 204) {
          self.setState({ contact: '', hideAdminDialog: true });
          getAdministratorsAjax(self);
          Alert.success(translate('UserAddedSuccefully'));
        }
        else {
          Alert.error(translate('ErrorUpdating'));
        }
      },
      error: function (errorThrown) {
        trackException(errorThrown, 'addAdminAjax');
        Alert.error(translate('ErrorUpdating'));
      }
    });
  }
}

export function Adminscolumns(self, maxColumnWidth) {
  const { translate } = self.props;
  const columns = [
    {
      key: 'column1',
      name: translate('FileType'),
      headerClassName: 'DetailsListExample-header--FileIcon',
      className: 'DetailsListExample-cell--FileIcon',
      iconClassName: 'DetailsListExample-Header-FileTypeIcon',
      iconName: 'Accept',
      isIconOnly: true,
      fieldName: 'ProfilePictureUrl',
      minWidth: 40,
      maxWidth: 40,
      onRender: (item) => {
        return (
          <img src={item.ProfilePictureUrl == null || item.ProfilePictureUrl == "" ? constants.defaultImage : item.ProfilePictureUrl} className="img-circle-rounded ms-grid-img" alt={item.Name} />
        );
      }
    },
    {
      key: 'Name',
      name: translate('Name'),
      fieldName: 'Name',
      minWidth: 200,
      maxWidth: maxColumnWidth,
      isResizable: true,
      isSorted: true,
      isSortedDescending: false,
      data: 'string',
      onColumnClick: self._onColumnClick,
      ariaLabel: 'Operations for value',
      onRender: (item) => {
        return (
          <span>{item.Name == "" ? translate('NotAvailable') : item.Name}</span>
        );
      }
    },
    {
      key: 'EmailAddress',
      name: contactString(translate),
      fieldName: 'EmailAddress',
      minWidth: 150,
      maxWidth: maxColumnWidth,
      isResizable: true,
      data: 'number',
      onColumnClick: self._onColumnClick,
      ariaLabel: 'Operations for name',
      onRender: (item) => {
        const disableDeleteIcon = item.EmailAddress === window.currentUserContact;
        return (<div>
          <span className="group-user-cell-custom" > {item.EmailAddress} </span>
          <span className="ms-textAlignCenter ms-hover-icon admin-delete-icon" >
            <IconButton data-automation-id={'remove-global-admin'} disabled={disableDeleteIcon} role="button" iconProps={{ iconName: 'UserRemove' }} title={disableDeleteIcon ? translate("SelfAdminRemoveInfo") : translate('RemoveAdministrator')} ariaLabel={translate('RemoveAdmin')} onClick={() => self.DeleteAdmin(item)} />
          </span> </div>);
      }
    }
  ];
  self.setState({ Columns: columns });
}

