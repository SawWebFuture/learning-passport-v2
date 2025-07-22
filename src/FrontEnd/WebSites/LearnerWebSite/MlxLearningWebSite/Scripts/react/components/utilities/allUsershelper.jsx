import Alert from 'react-s-alert';
import { validateIdpContact, _sortItems, noop } from '../utilities/commonhelper.jsx';
import { apiConstants, addUserUrl, getAllUsersAjaxUrl, getSearchBoxUrl } from './ApiPathConstants.jsx';
import { trackException } from './AppInsighthelper.jsx';
import { toastHelper, toastType } from './toastHelper.jsx';
import { AppConfig,userActions } from './constants.jsx';
import { errorPopUp } from './ErrorPopUpHelper.jsx';
import { addTrackingIdForUserAction } from './AsyncWebJobHelper.js';

export function getAllUsersAjax(page, limit, translate, orgFilterId, callback, errorCallback = noop){
    $.ajax({
        url:getAllUsersAjaxUrl(orgFilterId,page,limit),
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                let _items = data.UserDetails;
                callback(_items, data)
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (errorThrown) {
            errorPopUp(errorThrown, 'ErrorUpdating');
            trackException(errorThrown, 'getAllUsersAjax');         
            errorCallback();
        }
    });
}
export function getSearchBox(val, translate, orgFilterId, callback) {
    $.ajax({
        url:getSearchBoxUrl(val,orgFilterId),
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                let _items = data;
                callback(_items)
            } else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (errorThrown) {
            errorPopUp(errorThrown, 'ErrorUpdating');
            trackException(errorThrown, 'getSearchBox');
        }
    });
}
   export const GetByContact = async (val) => {
     const res = await fetch(apiConstants.getUserDetails, {
       method: "POST",
       headers: {
         ...window.AntiforgeryHeader,
         "Content-Type": "application/json",
       },
       body: JSON.stringify(val),
     });
     return res.json();
   };
export function deleteUsersItems(arrayOfUsers, self, limit, callback, orgFilterId = AppConfig.defaultOrganizationFilter) {
    const { translate } = self.props;
    $.ajax({
        url: "/api/v1/users",
        type: "DELETE",
        contentType: 'application/json',
        data: JSON.stringify({ 'Ids': arrayOfUsers }),
        dataType: 'json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                getAllUsersAjax(0, limit, translate, orgFilterId, callback)
                self.dismissUsersDialog();
                Alert.success(window.isAsyncDisabled ? translate('UserDeletionSuccess') : translate('UserDeletionSuccessAsync'));
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.DeletingUser)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (error) {
            trackException(error, 'deleteUsersItems');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}
export function modalLearnerReportCard(rowDataItem, self) {
    const { translate } = self.props;
    return new Promise(function (resolve, reject) {
        $.ajax({
            url: '/api/v1/Analytics/Learner/' + rowDataItem.Id + '/ReportCard',
            type: 'GET',
            contentType: 'application/json',
            headers: window.AntiforgeryHeader,
            success: function (data) {
                if (data && data.error == null) {
                    self.setState({
                        ModalId: rowDataItem.Id,
                        EnrolledItems: data.ModuleDetails,
                        ReportCardData: data,
                        _isModal: true
                    });
                    resolve("success");
                } else {
                    Alert.error(translate('LearnerReportNotAvailable'));
                    reject("Error");
                }
            },
            error: function (error) {
                trackException(error, 'modalLearnerReportCard');
                Alert.error(translate('LearnerReportNotAvailable'));
                reject("Error");
            }
        });
    });
}

export function getUserGroups(userId, self) {
    const { translate } = self.props;
    return new Promise(function (resolve, reject) {
        $.ajax({
            url: apiConstants.getUserGroups(userId),
            type: 'GET',
            contentType: 'application/json',
            headers: window.AntiforgeryHeader,
            success: function (data) {
                if (data && data.error == null) {
                    self.setState({ userGroups: data });
                    resolve("success");
                } else {
                    Alert.error(translate('UserGroupsUnavailable'));
                    reject("Error");
                }
            },
            error: function (error) {
                trackException(error, 'fetchUserGroups');
                Alert.error(translate('UserGroupsUnavailable'));
                reject("Error");
            }
        });
    });
}

export function getUserLearningPaths(userId, self) {
    const { translate } = self.props;
    return new Promise(function (resolve, reject) {
        $.ajax({
            url: apiConstants.getUserLearningPaths(userId),
            type: 'GET',
            contentType: 'application/json',
            headers: window.AntiforgeryHeader,
            success: function (data) {
                if (data && data.error == null) {
                    self.setState({ userLearningPaths: data });
                    resolve("success");
                } else {
                    Alert.error(translate('UserLearningPathsUnavailable'));
                    reject("Error");
                }
            },
            error: function (error) {
                trackException(error, 'fetchUserLearningPaths');
                Alert.error(translate('UserLearningPathsUnavailable'));
                reject("Error");
            }
        });
    });
}

export function bulkCSVImportUserAjax(fileRef, organization, self, pagelimit, callback) {
    const { translate } = self.props;
    if (fileRef != null) {
        var uploadFile = new FormData();
        uploadFile.append("CsvDoc", fileRef);
        self.setState({
            csvUploadLoading: true,
            csvUploadSuccess: undefined
        });
        $.ajax({
            url: `/api/v1/Users${organization?`?orgId=${organization}`:``}`,
            contentType: false,
            processData: false,
            data: uploadFile,
            type: 'POST',
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 204) {
                    const traceId = jqXHR.getResponseHeader('x-trace-id');
                    traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UploadingBulkUser)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                    Alert.success(translate('ConforAllUsers'));
                    self.setState({
                        contact: '',
                        currentPage: 0,
                        csvUploadLoading: false,
                        csvUploadError: undefined,
                        csvUploadSuccess: true
                    })
                    getAllUsersAjax(0, pagelimit, translate, organization ? organization : AppConfig.defaultOrganizationFilter, callback);
                }
                else {
                    Alert.error(translate('ErrorUpdating'));
                    self.setState({
                        csvUploadLoading: false,
                        csvUploadError: {
                            Reason: translate('ErrorUpdating')
                        }
                    })
                }
            },
            error: function (jqXHR, textStatus, error) {
                trackException(error, 'bulkCSVImportUserAjax');
                if (jqXHR && jqXHR.responseJSON) {
                    self.setState({
                        files: [],
                        csvUploadLoading: false,
                        csvUploadError: jqXHR.responseJSON
                    });
                }
                errorPopUp(jqXHR, 'BulkUploadFail');
            }
        }); return false;
    }
    Alert.error(translate('Upload'));
    return false;
}
export function addUserAjax(self, usercontact, organization, pagelimit, callback,updateOrganization=false) {
    const { translate } = self.props;
    if (updateOrganization || validateIdpContact(usercontact, true, translate)) {
        var usercontacts = [];
        usercontacts.push(usercontact);
        var usersdata = new FormData();
        usersdata.append('Contacts', JSON.stringify(usercontacts));
        $.ajax({
            url: addUserUrl(organization),
            type: 'POST',
            contentType: false,
            processData: false,
            data: usersdata,
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 204) {
                    if(updateOrganization){
                        toastHelper(translate('OrganizationUpdateSuccess'),toastType.success);
                    }
                    else{
                        self.setState({ contact: '' });
                        toastHelper(translate('UserAddedSuccefully'),toastType.success);
                    }    
                    callback();
                }
                else {
                    toastHelper(translate('ErrorUpdating'),toastType.error);
                }
            },
            error: function (errorThrown) {
                trackException(errorThrown, 'addUserAjax');
                Alert.error(translate('ErrorUpdating'));
            }
        });
    }
}

export function addUserOfflineAjax(data, pagelimit, translate, callback) {
    $.ajax({
        url: "/api/v1/offline/manage/addUser",
        type: "POST",
        contentType: 'application/json',
        dataType: 'json',
        headers: window.AntiforgeryHeader,
        data: JSON.stringify(data),
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 200 || jqXHR.status == 204) {
                toastHelper(translate('UserAddedSuccefully'),toastType.success);
                getAllUsersAjax(0, pagelimit, translate, AppConfig.defaultOrganizationFilter, callback);
            } else {
                Alert.error(JSON.parse(jqXHR.responseText).Reason || translate('ErrorUpdating'));
            }
        },
        error: function (jqXHR) {
            trackException(jqXHR, 'addUserOffline');
            Alert.error(JSON.parse(jqXHR.responseText).Reason || translate('ErrorUpdating'));
        }
    });
}