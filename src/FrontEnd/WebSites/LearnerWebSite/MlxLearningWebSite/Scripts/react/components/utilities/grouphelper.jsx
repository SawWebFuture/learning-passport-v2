import React from 'react';
import Alert from 'react-s-alert';
import { _sortItems, DownloadReportsFromURL, validateIdpContact, noop } from '../utilities/commonhelper.jsx';
import { trackException, trackEvent, IEventNames, IEventPages, IEventTypes } from './AppInsighthelper.jsx';
import { toastHelper, toastType } from './toastHelper.jsx';
import { errorPopUp } from './ErrorPopUpHelper.jsx';
import { addTrackingIdForUserAction } from './AsyncWebJobHelper.js';
import { userActions } from './constants.jsx';

export function addGroupAjax(self, contactNumber) {
    const { translate } = self.props;
    const groupname = $.trim(self.refs.txtGroupName.props.value);
    const admincontact = contactNumber;
    const OrganizationId = self.state.activeGroup.OrganizationId ? self.state.activeGroup.OrganizationId : 1;
    if (groupname == '') {
        Alert.error(translate('InvalidName', { 0: translate('Group') }));
    }
    if (admincontact == null || admincontact.length == 0 || validateIdpContact(admincontact, false, translate)) {
        $.ajax({
            url: '/api/v1/Groups',
            type: 'POST',
            dataType: "json",
            data: JSON.stringify({ 'GroupName': groupname, 'AdminContact': admincontact, OrganizationId }),
            contentType: 'application/json',
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (data && data.Error == null) {
                    self.setState({ hideAddUserDialog: false });
                    getGroupsForAdminAjax(self);
                    self._closeGroupDialog();
                    var groupObj = data;
                    self.setState({
                        groupId: groupObj,
                        groupID: groupObj.GroupId,
                        activeGroupName: ''
                    });
                } else {
                    Alert.error(translate('ErrorUpdating'));
                }
            },
            error: function (err) {
                trackException(err, 'addGroupAjax');
                Alert.error(translate('ErrorUpdating'));
            }
        });
    }
}

export function getGroupsForAdminAjax(self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                self.setState({
                    groups: data
                });
            } else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'getGroupsForAdminAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function getGroupsSyncStatus(success, error) {
    $.ajax({
        url: '/api/v1/Groups/SyncStatus',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: success,
        error: function (err) {
            trackException(err, 'getGroupsSyncStatus');
        }
    })
}

export function syncGroupsForAdminAjax(success, error) {
    $.ajax({
        url: '/api/v1/Groups/Sync',
        type: 'POST',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: success,
        error: function (err) {
            trackException(err, 'syncGroupsForAdminAjax');
        }
    })
}

export function getGroupUsersSyncStatusAjax(groupId, self, timeout) {
    window.groupsSyncPoll = setTimeout(function () {
        $.ajax({
            url: '/api/v1/Groups/' + groupId + '/Users/SyncStatus',
            type: 'GET',
            contentType: 'application/json',
            headers: window.AntiforgeryHeader,
            success: function (data) {
                if (data && !data.Error) {
                    if (data !== 'Done') {
                        getGroupUsersSyncStatusAjax(groupId, self, 10000);
                    }
                    else {
                        // Make a call to update to users lists
                        self.getLearnerPerfData(0);

                        // Enable sync button
                        self.setState({ disableSyncButton: false });
                    }
                }
                else {
                    Alert.error(self.props.translate('ErrorUpdating'));
                    // Enable sync button
                    self.setState({ disableSyncButton: false });
                }
            },
            error: function (err) {
                trackException(err, 'getGroupUsersSyncStatusAjax');
                Alert.error(self.props.translate('ErrorUpdating'));
                // Enable sync button
                self.setState({ disableSyncButton: false })
            }
        })
    }, timeout)
}

export function syncUsersForGroupAjax(groupId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Users/Sync',
        type: 'POST',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if (data && !data.Error) {
                if (data !== 'Done') {
                    // Disable sync button
                    getGroupUsersSyncStatusAjax(groupId, self, 0);
                }
            }
            else {
                Alert.error(translate('ErrorUpdating'));
                self.setState({ disableSyncButton: false })
            }
        },
        error: function (err) {
            trackException(err, 'syncUsersForGroupAjax');
            Alert.error(translate('ErrorUpdating'));
            self.setState({ disableSyncButton: false })
        }
    });
}

export function editGroupDetailsAjax(self, groupId) {
    const { translate } = self.props;
    var name = $.trim(self.refs.txtGroupName.props.value);
    $.ajax({
        url: '/api/v1/Groups/' + groupId,
        type: 'PUT',
        dataType: "json",
        data: JSON.stringify({ 'GroupName': name, OrganizationId: self.state.activeGroup.OrganizationId }),
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                self.setState({ contact: '' });
                getGroupsForAdminAjax(self);
                self._closeGroupDialog();
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'editGroupDetailsAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function deleteGroupAjax(groupId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups/' + groupId,
        type: 'DELETE',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                getGroupsForAdminAjax(self);
                self._closeUserDialog();
            }
            else {
                toastHelper(translate('ErrorUpdating'),toastType.error)
            }
        },
        error: function (err) {
            trackException(err, 'deleteGroupAjax');
            toastHelper(err.responseJSON.Reason,toastType.error)
        }
    });

}

export function getLearnerPerformanceDataInGroup(groupId, page, limit, translate, callback, errorCallback = noop) {
    var pagelmt = page * limit;
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/learners?offset=' + pagelmt,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                if (data != null && data.UserList != null) {
                    let _Items = _sortItems(data.UserList, "Name");
                    callback(_Items, data)
                }
                else {
                    callback(null, data);
                }
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'getLearnerPerformanceDataInGroup');
            Alert.error(translate('ErrorUpdating'));
            errorCallback();
        }
    });
}

export function downloadLearnerPerformaceDataInGroup(groupId, courseId, callback = noop, errorCallback = noop) {
    if (courseId == -1) {
        courseId = 0;
    }
    trackEvent({
        name: IEventNames.downloadGroupUsersClick,
        pageName: IEventPages.groupUsers,
        eventType: IEventTypes.click,
        metadata: { group_id: groupId, course_id: courseId }
    });
    var url_generating_pdf = '/api/v2/Reports/Users?groupId=' + groupId + '&courseId=' + courseId;
    DownloadReportsFromURL(url_generating_pdf, callback, errorCallback);
}

export function addUserToGroupAjax(groupId, self, usercontact, pagelimit, callback) {
    const { translate } = self.props;
    if (validateIdpContact(usercontact, true, translate)) {
        var usercontacts = [];
        usercontacts.push(usercontact);
        var usersdata = new FormData();
        usersdata.append('Contacts', JSON.stringify(usercontacts));
        $.ajax({
            url: '/api/v1/Groups/' + groupId + '/Users',
            type: 'POST',
            contentType: false,
            processData: false,
            data: usersdata,
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 204) {
                    self.setState({ contact: '' });
                    getLearnerPerformanceDataInGroup(groupId, 0, pagelimit, translate, callback);
                    Alert.success(translate('UserAddedSuccefully'));
                }
                else {
                    Alert.error(translate('ErrorUpdating'));
                }
            },
            error: function (err) {
                trackException(err, 'addUserToGroupAjax');
                errorPopUp(err, 'ErrorUpdating');
            }
        });
    }
}

export function bulkCSVImportUserToGroupAjax(fileRef, groupId, self, pagelimit, callback) {
    const { translate } = self.props;
    if (fileRef != null) {
        var uploadFile = new FormData();
        uploadFile.append("CsvDoc", fileRef);
        $.ajax({
            url: '/api/v1/Groups/' + groupId + '/Users',
            contentType: false,
            processData: false,
            data: uploadFile,
            type: 'POST',
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 204) {
                    Alert.success(translate('ConforAllUsers'));
                    getLearnerPerformanceDataInGroup(groupId, 0, pagelimit, translate, callback);
                    self.state.editorcomponentstate.setState({ refreshcontent: true })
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
                trackException(error, 'bulkCSVImportUserToGroupAjax');
                if (jqXHR && jqXHR.responseJSON) {
                    self.setState({
                        files: [],
                        csvUploadLoading: false,
                        csvUploadError: jqXHR.responseJSON
                    });
                }
                if (jqXHR?.responseJSON?.error?.code === "InvalidRequest") {
                  Alert.error(translate('BulkUploadUserFormatError'));
                } else {
                  errorPopUp(jqXHR, "BulkUploadFail");
                }   
            }
        }); return false;
    }
    Alert.error(translate('Upload'));
    return false;
}

export function deleteUserFromGroupAjax(userIds, groupId, self, callback) {
    const Ids = Array.isArray(userIds) ? [...userIds] : [userIds];
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Users',
        type: 'DELETE',
        dataType: "json",
        contentType: 'application/json',
        data: JSON.stringify({ 'Ids': Ids }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(window.isAsyncDisabled ? translate('UserDeletionSuccess') : translate('UserDeletionSuccessAsync'));
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.DeletingGroupUser)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                getLearnerPerformanceDataInGroup(groupId, self.state.currentPage, 0, translate, callback);
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'deleteUserFromGroupAjax');
            Alert.error(err.responseJSON.Reason);
        }
    });
}

export function getCategoryCourseListAjax(groupId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/admin/group/' + groupId + '/categoriesAndCourses',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                var _panelcourseItems = data.CourseList;
                // Adding the ParentName to the Courses first to order them Alphabetically by ParentName
                data.CategoryList.forEach((panelcategoryItem) => {
                    _panelcourseItems.forEach((listItem, index, _panelcourseItems) => {
                        if (listItem.ParentId && (listItem.ParentId === panelcategoryItem.CategoryIdKey)) {
                            _panelcourseItems[index].ParentName = panelcategoryItem.CategoryName;
                        }
                    });
                });
                // Sorting CourseItems Alphabetically by ParentName (this automatically arranges the courses as well in alphabetical order)
                _panelcourseItems.sort((a, b) => {
                    var nameA = a.ParentName.toUpperCase(); // ignore upper and lowercase
                    var nameB = b.ParentName.toUpperCase(); // ignore upper and lowercase
                    if (nameA < nameB) {
                        return -1;
                    }
                    if (nameA > nameB) {
                        return 1;
                    }

                    // names must be equal
                    return 0;
                });
                var _panelcategoryItems = [];
                var _courseItems = self.state.coursesList;

                data.CategoryList.forEach((panelcategoryItem) => {
                    var isStartIndexFound = false;
                    var startIndex = 0;
                    var count = 0;
                    _panelcourseItems.forEach((listItem, index, _panelcourseItems) => {
                        if (listItem.ParentId && (listItem.ParentId === panelcategoryItem.CategoryIdKey)) {
                            if (!isStartIndexFound) {
                                startIndex = index;
                                isStartIndexFound = true;
                            }
                            count = count + 1;
                        }
                        let searchIndex = _courseItems.findIndex(item => item.CourseIdKey === listItem.CourseIdKey);
                        if (searchIndex > -1) {
                            _panelcourseItems[index].IsSelected = true;
                            _panelcourseItems[index].CoursePriority = _courseItems[searchIndex].CoursePriority;
                        }
                    });

                    // Filtered out categories that do not have any courses.
                    if (count !== 0) {
                        _panelcategoryItems.push({
                            key: panelcategoryItem.CategoryIdKey,
                            name: panelcategoryItem.CategoryName,
                            startIndex: startIndex,
                            count: count,
                            level: 0
                        });
                    }
                });

                self.setState({
                    panelcategoriesList: _panelcategoryItems,
                    panelcoursesList: _panelcourseItems
                });
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            errorPopUp(err,'ErrorUpdating');
            trackException(err, 'getCategoryCourseListAjax');
        }
    });
}

export function getCategoryRestrictedCourseListAjax(groupId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/admin/group/' + groupId + '/categoriesAndCourses?restrictCourse=true',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                var _panelcourseItems = data.CourseList;
                // Adding the ParentName to the Courses first to order them Alphabetically by ParentName
                data.CategoryList.forEach((panelcategoryItem) => {
                    _panelcourseItems.forEach((listItem, index, _panelcourseItems) => {
                        if (listItem.ParentId && (listItem.ParentId === panelcategoryItem.CategoryIdKey)) {
                            _panelcourseItems[index].ParentName = panelcategoryItem.CategoryName;
                        }
                    });
                });
                // Sorting CourseItems Alphabetically by ParentName (this automatically arranges the courses as well in alphabetical order)
                _panelcourseItems.sort((a, b) => {
                    var nameA = a.ParentName.toUpperCase(); // ignore upper and lowercase
                    var nameB = b.ParentName.toUpperCase(); // ignore upper and lowercase
                    if (nameA < nameB) {
                        return -1;
                    }
                    if (nameA > nameB) {
                        return 1;
                    }

                    // names must be equal
                    return 0;
                });
                var _panelcategoryItems = [];
                var _courseItems = data.RestrictedCourseList;

                data.CategoryList.forEach((panelcategoryItem) => {
                    var isStartIndexFound = false;
                    var startIndex = 0;
                    var count = 0;
                    _panelcourseItems.forEach((listItem, index, _panelcourseItems) => {
                        if (listItem.ParentId && (listItem.ParentId === panelcategoryItem.CategoryIdKey)) {
                            if (!isStartIndexFound) {
                                startIndex = index;
                                isStartIndexFound = true;
                            }
                            count = count + 1;
                        }
                        if (_courseItems.findIndex(item => item.CourseIdKey === listItem.CourseIdKey) > -1) {
                            _panelcourseItems[index].IsSelected = true;
                        }
                    });

                    // Filtered out categories that do not have any courses.
                    if (count !== 0) {
                        _panelcategoryItems.push({
                            key: panelcategoryItem.CategoryIdKey,
                            name: panelcategoryItem.CategoryName,
                            startIndex: startIndex,
                            count: count,
                            level: 0
                        });
                    }
                });

                self.setState({
                    panelrestrictedcategoriesList: _panelcategoryItems,
                    panelrestrictedcoursesList: _panelcourseItems
                });
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'getCategoryRestrictedCourseListAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function getCategoryCourseInGroupListAjax(groupId, self, callback) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Courses',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                const sortedCourses = [];
                let _courseItems = data.CourseList;
                let _categoryItems = [];
                let _coursesListDropdown = [];
                _coursesListDropdown.push({ key: -1, text: translate('AllCourses'), ariaLabel: translate('AllCourses') });
                _courseItems.forEach(item => {
                    _coursesListDropdown.push({ key: item.CourseIdKey, text: item.CourseName });
                });
                let startIndex;
                data.CategoryList.map(function (categoryItem) {

                    let isStartIndexFound = false;
                    let count = 0;
                    _courseItems.forEach((item, index) => {
                        if (item.ParentId && item.ParentId === categoryItem.CategoryIdKey) {
                            if (!isStartIndexFound) {
                                startIndex = sortedCourses.length;
                                isStartIndexFound = true;
                            }
                            sortedCourses.push(item);
                            count = count + 1;
                        }
                    });
                    _categoryItems.push({
                        key: categoryItem.CategoryIdKey,
                        name: categoryItem.CategoryName,
                        startIndex: startIndex,
                        count: count,
                        level: 0
                    });
                });
                self.setState({
                    categoriesList: _categoryItems,
                    coursesList: [ ...sortedCourses ],
                    courseList: _coursesListDropdown
                }, () => callback && callback());
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'getCategoryCourseInGroupListAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function getCourseFilteredAnalyticsForGroup(courseId, groupId, page, limit, translate, callback, errorCallback = noop) {
    let pageLimit = page * limit;
    $.ajax({
        url: '/api/v1/groups/' + groupId + '/courses/' + courseId + '/learners?offset=' + pageLimit,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                if (data != null && data.UserList != null) {
                    let _Items = _sortItems(data.UserList, "Name");
                    callback(_Items, data)
                }
                else {
                    callback(null, data);
                }
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'FilteredAnalyticsForGroup');
            Alert.error(translate('ErrorUpdating'));
            errorCallback();
        }
    });
}

export function getSearchBox(courseFilter, val, groupId, page, limit, translate, callback, errorCallback = noop) {
    let pageLimit = page * limit;
    let url = courseFilter == -1 ? '/api/v1/Groups/' + groupId + '/learners?offset=' + pageLimit + '&searchTerm=' + val :
        '/api/v1/groups/' + groupId + '/courses/' + courseFilter + '/learners?offset=' + pageLimit + '&searchTerm=' + val;
    $.ajax({
        url: url,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                if (data != null && data.UserList != null) {
                    let _Items = _sortItems(data.UserList, "Name");
                    _Items = _Items.filter(item => {
                        let monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
                        if (item.CourseEndDate) {
                            let d = new Date(item.CourseEndDate);
                            item.CourseEndDate = d.getDate() + " " + monthNames[d.getMonth()] + " " + d.getFullYear();
                        }
                        return item;
                    });
                    callback(_Items, data)
                }
                else {
                    callback(null, data);
                }
            }
            else {
                trackException(data.error, 'SearchBoxUserGroup');
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'SearchBoxUserGroup');
            Alert.error(translate('ErrorUpdating'));
            errorCallback();
        }
    });
}

export function updateCoursesinGroupAjax(groupId, self, selectedCourseItems, courseItemsPriority, deselectedCourseItems, shouldClosePanel) {
    const { translate } = self.props;
    trackEvent({
        name: IEventNames.updateCoursesGroupClick,
        pageName: IEventPages.groupUsers,
        eventType: IEventTypes.click,
        metadata: { group_id: groupId, selected_course_items: selectedCourseItems, deselected_course_items: deselectedCourseItems }
    });
    if (selectedCourseItems.length > 0) {
        var list = [];
        selectedCourseItems.map(e => list.push({ "CourseId": e.key, "Priority": (courseItemsPriority[e.key] ? courseItemsPriority[e.key] : "Default") }));
        $.ajax({
            url: '/api/v1/Groups/' + groupId + '/Courses',
            type: 'POST',
            dataType: "json",
            contentType: 'application/json',
            data: JSON.stringify(list),
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 204) {
                    const traceId = jqXHR.getResponseHeader('x-trace-id');
                    traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdatingGroupCourse)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                    selectedCourseItems = [];
                    removeCoursesFromGroupAjax(groupId, self, deselectedCourseItems, shouldClosePanel)
                }
                else {
                    Alert.error(translate('ErrorUpdating'));
                }
            },
            error: function (err) {
                trackException(err, 'updateCoursesinGroupAjax');
                Alert.error(translate('ErrorUpdating'));
            }
        });
    }
    else if (deselectedCourseItems.length > 0) {
        removeCoursesFromGroupAjax(groupId, self, deselectedCourseItems, shouldClosePanel);
    }
    else {
        if (shouldClosePanel) {
            self.closeAddCoursePanel();
        }
    }
}

export function removeCoursesFromGroupAjax(groupId, self, deselectedCourseItems, shouldClosePanel) {
    const { translate } = self.props;
    var list = [];
    list = [...deselectedCourseItems.map(e => e.key)];
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Courses',
        type: 'DELETE',
        dataType: "json",
        contentType: 'application/json',
        data: JSON.stringify({ 'CourseIds': list }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdatingGroupCourse)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                deselectedCourseItems = [];
                if (shouldClosePanel) {
                    self.closeAddCoursePanel();
                }
                Alert.success(window.isAsyncDisabled ? translate('AddCoursesToGroupStatus') : translate('AddCoursesToGroupStatusAsync'));

                getCategoryCourseInGroupListAjax(groupId, self, () => {
                    getCategoryCourseListAjax(groupId, self);
                    getLearningPathCourseList(groupId, self);
                });
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'removeCoursesFromGroupAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}
export function updateRestrictedCoursesinGroupAjax(groupId, self, selectedCourseItems, deselectedCourseItems) {
    const { translate } = self.props;
    if (selectedCourseItems.length > 0) {
        var list = [];
        list = [...selectedCourseItems.map(e => e.key)];
        $.ajax({
            url: '/api/v1/Groups/' + groupId + '/RestrictedCourses',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify({ 'CourseIds': list }),
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 201) {
                    selectedCourseItems = [];
                    removeRestrictedCoursesFromGroupAjax(groupId, self, deselectedCourseItems)
                }
                else {
                    Alert.error(translate('ErrorUpdating'));
                }
            },
            error: function (err) {
                trackException(err, 'updateRestrictedCoursesinGroupAjax');
                Alert.error(translate('ErrorUpdating'));
            }
        });
    }
    else if (deselectedCourseItems.length > 0) {
        removeRestrictedCoursesFromGroupAjax(groupId, self, deselectedCourseItems);
    }
    else {
        self.closeAddRestrictedCoursePanel();
    }
}

export function removeRestrictedCoursesFromGroupAjax(groupId, self, deselectedCourseItems) {
    const { translate } = self.props;
    var list = [];
    list = [...deselectedCourseItems.map(e => e.key)];
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/RestrictedCourses',
        type: 'DELETE',
        dataType: "json",
        contentType: 'application/json',
        data: JSON.stringify({ 'CourseIds': list }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                deselectedCourseItems = [];
                self.closeAddRestrictedCoursePanel();
                Alert.success(window.isAsyncDisabled ? translate('AddCoursesToGroupStatus') : translate('AddCoursesToGroupStatusAsync'));
                //also remove the course from course group
                getCategoryCourseInGroupListAjax(groupId, self, () => getCategoryRestrictedCourseListAjax(groupId, self));
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'removeRestrictedCoursesFromGroupAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function getAdminsInGroupAjax(groupId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Administrators',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.Error == null) {
                let _AdminItems = _sortItems(data, "Name");
                self.setState({
                    AdminItems: _AdminItems,
                    refreshContent: true
                });
            } else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'getAdminsInGroupAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function getSearchGroups(self, searchTerm) {
    $.ajax({
        url: '/api/v1/Groups/Search?searchTerm='+ searchTerm,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {             
              self.setState({
                searchResultList: data,
                showSearchResult: true,
              });
            } else {
              Alert.error(this.props.translate('EnterThreeCharacters'));
            }
        },
        error: function (err) {
          Alert.error(this.props.translate('EnterThreeCharacters'));
        }
    });
}

export function addGroupAdminAjax(groupId, self, childContext, admincontact) {
    const { translate } = self.props;
    if (validateIdpContact(admincontact, true, translate)) {
        var admincontacts = [];
        admincontacts.push(admincontact);
        $.ajax({
            url: '/api/v1/Groups/' + groupId + '/Administrators',
            type: 'POST',
            dataType: "json",
            contentType: 'application/json',
            data: JSON.stringify({ 'Contacts': admincontacts }),
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 204) {
                    if (childContext != null) {
                        childContext.setState({
                            isOpenfisrtCallout: false,
                            contact: ''
                        });
                    }

                    getAdminsInGroupAjax(groupId, self);
                    self._closeAdminDialog();
                    self.setState({ refreshcontent: true });
                    Alert.success(translate('UserAddedSuccefully'));
                } else {
                    Alert.error(translate('ErrorUpdating'));
                }
            },
            error: function (err) {
                trackException(err, 'addGroupAdminAjax');
                Alert.error(translate('ErrorUpdating'));
            }
        });
    }
}

export function deleteAdminFromGroup(adminId, groupId, self) {
    const { translate } = self.props;
    var adminIds = [];
    adminIds.push(adminId);
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Administrators',
        type: 'DELETE',
        dataType: "json",
        contentType: 'application/json',
        data: JSON.stringify({ 'Ids': adminIds }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                getAdminsInGroupAjax(groupId, self);
                self._closeAdminDialog();
                self.state.editorcomponentstate.setState({ refreshcontent: true })
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'deleteAdminFromGroup');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}
export function SendGroupNotification(self, items, groupId, announcementMessage) {
    const { translate } = self.props;
    var url = '/api/v1/Notifications/GroupAnnouncement?groupId=' + groupId;
    var postobject = '';
    if (items.length > 0 && items.length == 1 && items[0].groupannouncement == true) {
        postobject = JSON.stringify({ 'announcementMessage': announcementMessage });
    } else {
        var userIds = items.map(x => x.key).join(",");
        postobject = JSON.stringify({ 'announcementMessage': announcementMessage, 'userIds': userIds });
    }
    $.ajax({
        url: url,
        type: 'POST',
        dataType: "json",
        contentType: 'application/json',
        data: postobject,
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                toastHelper(translate('AnnouncementSuccessMessage'),toastType.success)
                self.setState({ showNotificationPanel: false, confirmSendDialog: true, announcementMessage: '', pastAnnouncements: {} });
                self._selection.setItems(self.state.Items, true);
            } else {
                self.setState({ confirmSendDialog: true, announcementMessage: '' });
                toastHelper(translate('AnnouncementErrorMessage'),toastType.success)
            }
        },
        error: function (error) {
            trackException(error, 'SendGroupNotification');
            self.setState({ confirmSendDialog: true });
            Alert.error(translate('AnnouncementErrorMessage'));
        }
    });
}

export function PastNotifications(self, groupId, pagingurl) {
    var url = '/api/v1/Notifications/GroupAnnouncement';

    if (pagingurl != '') {
        url = url + pagingurl;
    } else {
        url = url + '?groupId=' + groupId;
    }

    $.ajax({
        url: url,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && !data.Error) {
                if (self.state.pastAnnouncements && self.state.pastAnnouncements.Notifications) {
                    var notifications = self.state.pastAnnouncements.Notifications || [];
                    notifications = [...notifications, ...data.Notifications];
                    self.state.pastAnnouncements.Notifications = notifications;
                    self.state.pastAnnouncements.NextPageEntity = data.NextPageEntity ? data.NextPageEntity : '';
                    self.setState({ pastAnnouncements: self.state.pastAnnouncements })
                } else {
                    self.setState({ pastAnnouncements: data })
                }
            } else if (data && data.Error != null) {
                Alert.success(self.translate.translate('RetrieveAnnouncementErrorMessage'));
            } else if (jqXHR.status == 204) {
                if (self.state.pastAnnouncements && self.state.pastAnnouncements.Notifications) {
                    self.state.pastAnnouncements.NextPageEntity = '';
                    self.setState({ pastAnnouncements: self.state.pastAnnouncements })
                } else {
                    self.setState({ pastAnnouncements: {} })
                }
            }
        },
        error: function (error) {
            trackException(error, 'PastNotifications');
            Alert.error(self.translate.translate('RetrieveAnnouncementErrorMessage'));
        }
    });
}

export function GetProfileFields(organizationId, translate, callback) {
    const orgId = organizationId || window.currentOrganizationId;
    $.ajax({
        url: `/api/v2/Organizations/${orgId}/CustomProfileFields?optionsLimit=10`,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if (data && !data.Error) {
                callback(data);
            }
        },
        error: function (error) {
            trackException(error, 'GetProfileFields');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function UpdateRulesInGroup(groupId, jsonData, callback, self, pageLimit) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Rules',
        type: 'POST',
        dataType: "json",
        contentType: 'application/json',
        data: jsonData,
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdatingRule)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                self.setState({
                    hideAutomaticDialog: true
                });
                getGroupsForAdminAjax(self);
                getLearnerPerformanceDataInGroup(groupId, 0, pageLimit, translate, callback);
                Alert.success(translate('UpdateRulesInGroupSuccessStatus'));
                if (callback) {
                    callback();
                }
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (error) {
            trackException(error, 'UpdateRulesInGroup');
            Alert.error(error.responseJSON.Reason);
        }
    });
}

export function getGroupsRulesAjax(groupId, translate, callback) {
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/Rules',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && !data.Error) {
                if (callback) {
                    callback(data);
                }
            }
        },
        error: function (error) {
            trackException(error, 'getGroupsRulesAjax');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}

export function getLearningPathCourseList(groupId, self) {
    let groupedLearningPaths = [];
    let coursePriorityObjectMap = {};
    $.ajax({
        url: '/api/v1/learningpath/courses?groupId=' + groupId,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            self.state.panelcoursesList.forEach(course => {
                coursePriorityObjectMap[course.CourseIdKey] = course;
            });

            if (data && data.error == null) {
                data.Courses.forEach(course => {
                    let learningPath = {};
                    let learningPathIndex = groupedLearningPaths.findIndex((item) => { return item.id === course.LearningPathId });
                    if (learningPathIndex != -1) {
                        learningPath = groupedLearningPaths[learningPathIndex];
                    }
                    else {
                        learningPath = {
                            id: course.LearningPathId,
                            name: course.LearningPathName,
                            isSelected: data.AssignedLearningPathIds.indexOf(course.LearningPathId) != -1,
                            categories: [],
                            isCollapsed: false
                        };
                        groupedLearningPaths.push(learningPath);
                    }

                    let category = { id: course.CategoryId, level: 0, name: course.CategoryName, courses: [] };
                    let categoryIndex = learningPath.categories.findIndex((item) => { return item.id === course.CategoryId })
                    if (categoryIndex != -1) {
                        category = learningPath.categories[categoryIndex];
                    }
                    else {
                        learningPath.categories.push(category);
                    }

                    let coursePriorityObject = coursePriorityObjectMap[course.CourseId];
                    if (!coursePriorityObject) {
                        coursePriorityObject = {
                            CourseIdKey: course.CourseId,
                            CourseName: course.CourseName,
                            CoursePriority: course.Priority,
                            ParentId: course.CategoryId
                        };
                        coursePriorityObjectMap[course.CourseId] = coursePriorityObject;
                    }
                    category.courses.push(coursePriorityObject);
                });

                groupedLearningPaths.forEach(lp => {
                    lp.panelCategoryList = [];
                    lp.panelCourseList = [];
                    let startIndex = 0;
                    lp.categories.forEach(category => {
                        lp.panelCategoryList.push({
                            key: category.id,
                            count: category.courses.length,
                            level: 0,
                            name: category.name,
                            startIndex: startIndex
                        });
                        startIndex = startIndex + category.courses.length;
                        category.courses.forEach(courseItem => {
                            lp.panelCourseList.push(courseItem);
                        })
                    })
                });

                // todo: change tab state to enum instead of plain strings
                self.setState({
                    panelLearningPaths: groupedLearningPaths,
                    publishedLearningPaths: _.cloneDeep(groupedLearningPaths),
                    activeTab: groupedLearningPaths.length > 0 ? "learningpaths" : "courses"
                });
            }
        },
        error: function (error) {
            self.setState({
                panelLearningPaths: [],
                publishedLearningPaths:[],
                activeTab: "courses"
            });
            errorPopUp(error)
            trackException(error, 'getLearningPathCourseList');
        }
    });
}


export function upsertLearningPathCourses(self, groupId, learingPathDelta, shouldClosePanel) {
    trackEvent({
        name: IEventNames.upsertLearningPathCoursesClick,
        pageName: IEventPages.groupUsers,
        eventType: IEventTypes.click,
        metadata: { group_id: groupId, learingPath_data: learingPathDelta }
    });
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Groups/' + groupId + '/LearningPathCourses',
        type: 'POST',
        dataType: "json",
        data: JSON.stringify(learingPathDelta),
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.AssigningLearningPath)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                Alert.success(window.isAsyncDisabled ? translate('SuccessLearningPathAssignment') : translate('SuccessLearningPathAssignmentAsync'));
                if (shouldClosePanel) {
                    self.closeAddCoursePanel();
                }
                getCategoryCourseInGroupListAjax(groupId, self);
            }
            else {
                Alert.error(translate('ErrorUpdating'));
            }
        },
        error: function (err) {
            trackException(err, 'upsertLearningPathCourses');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}