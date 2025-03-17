import Alert from 'react-s-alert';
import { trackException } from './AppInsighthelper.jsx';

export function AddCategoryAdmin(offerId, contact, self, childContext) {
    const { translate } = self.props;
    if (contact == "") {
        return false;
    }
    var admincontacts = [];
    admincontacts.push(contact);
    $.ajax({
        url: '/api/v1/Category/' + offerId + '/Administrators',
        contentType: 'application/json',
        type: 'POST',
        data: JSON.stringify({ 'Contacts': admincontacts }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('UserAddedSuccefully'));
                GetCategoryAdmins(self, offerId, childContext);
                if (childContext != null) {
                    childContext.setState({
                        isOpenfisrtCallout: false,
                        contact: ''
                    });
                }
            } else {
                Alert.error(translate('Sh_AddCourse_ErAdd'));
                return false;
            }
        },
        error: function (err) {
            trackException(err, 'AddCategoryAdmin');
            Alert.error(translate('Sh_AddCourse_ErAdd'));
        }
    });
    return false;
}

export function GetCategoryAdmins(self, offerId, childContext) {
    var url = "/api/v1/category/administrators?offerId=" + offerId + "&organizationId=" + window.defaultOrganizationId;
    $.ajax({
        type: "GET",
        url: url,
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        dataType: 'json',
        success: function (response) {
            self.setState({
                Admins: response.adminModel.Admins,
                currentUserRole: response.currentUserRole,
                categoryId: offerId,
                refreshContent: true,
                adminCount: response.adminModel.Admins.length
            });

        },
        error: function (err) {
            trackException(err, 'GetCategoryAdmins');
            Alert.error('error ' + err);
        }
    });

}

export function RemoveCategoryAdmin(offerId, adminId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/category/' + offerId + '/administrator/' + adminId,
        contentType: 'application/json',
        type: 'DELETE',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('UserDeletionSuccess'));
                GetCategoryAdmins(self, offerId);
            } else {
                Alert.error(translate('ErrorDeleting'));
                return false;
            }
        },
        error: function (err) {
            trackException(err, 'RemoveCategoryAdmin');
            Alert.error(translate('ErrorDeleting'));
        }
    });
}