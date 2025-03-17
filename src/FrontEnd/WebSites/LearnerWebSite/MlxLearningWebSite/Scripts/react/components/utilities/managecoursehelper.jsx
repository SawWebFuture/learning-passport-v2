import Alert from 'react-s-alert';
import { DownloadReportsFromURL, noop } from '../utilities/commonhelper.jsx';
import { apiConstants } from './ApiPathConstants.jsx';
import { trackException } from './AppInsighthelper.jsx';
import { toastHelper, toastType } from './toastHelper.jsx';
import { errorCodeConstants } from './ErrorCodeConstants.jsx';
import { errorPopUp } from './ErrorPopUpHelper.jsx';

//Course User calls ..start
export function AddCourseUser(courseId, contact, callback, childContext, translate) {
  if (!contact) {
    return false;
  }
  var usercontacts = [];
  usercontacts.push(contact);
  var usersdata = new FormData();
  usersdata.append('Contacts', JSON.stringify(usercontacts));
  $.ajax({
    url: '/api/v1/EditCourse/' + courseId + '/Users',
    type: 'POST',
    contentType: false,
    processData: false,
    data: usersdata,
    headers: window.AntiforgeryHeader,
    success: function (data, textStatus, jqXHR) {
      if (jqXHR.status == 204) {
        toastHelper(translate('UserAddedSuccefully'),toastType.success);
        if (childContext) {
          childContext.setState({
            userfiles: []
          });
        }
        ManageCourse(callback, courseId, childContext, 0, 1000);
      } else {
        toastHelper(translate('Sh_AddCourse_ErAdd'),toastType.error);
        return false;
      }
    },
    error: function (jqXHR, textStatus, errorThrown) {
      trackException(errorThrown, 'AddCourseUser');
      errorPopUp(jqXHR, 'Sh_AddCourse_ErAdd');
    }
  });
  return false;
}

export function ManageCourse(callback, courseId, childContext, page, limit, errorCallback = noop){
  var url = `/api/v1/course/administrators?courseId=${courseId}&skip=${page * limit}`;
  $.ajax({
    type: "GET",
    url: url,
    async: false,
    contentType: 'application/json',
    headers: window.AntiforgeryHeader,
    dataType: 'json',
    success: function (response) {
      callback(response);
      if (childContext != null) {
        childContext.setState({
          isOpenfisrtCallout: false,
          isOpensecondCallout: false,
          isOpenthirdCallout: false,
          contact: ''
        });
      }
    },
    error: function (err) {
      trackException(err, 'ManageCourse');
      Alert.error('error ' + err);
      errorCallback();
    }
  });
}
export function getSearchBox(val, courseId, translate, callback, errorCallback = noop){
  $.ajax({
    url: '/api/v1/Course/' + courseId + '/users?searchTerm=' + val,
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
    error: function (err) {
      trackException(err, 'getSearchBoxCourse');
      Alert.error(translate('ErrorUpdating'));
      errorCallback();
    }
  });
}

export function RemoveCourseUser(courseId, userId, translate, callback) {
  var userIds = [];
  userIds.push(userId);
  $.ajax({
    url: apiConstants.RemoveUserCourseEnrollment(courseId, userId),
    type: 'DELETE',
    dataType: 'json',
    contentType: 'application/json',
    headers: window.AntiforgeryHeader,
    success: function (data, textStatus, jqXHR) {
      if (jqXHR.status == 204) {
        Alert.success(translate('UserDeletionSuccess'));
        callback();
      }
      else {
        Alert.error(translate('ErrorDeleting'));
        return false;
      }
    },
    error: function (err) {
      trackException(err, 'RemoveCourseUser');
      Alert.error(translate('ErrorDeleting'));
    }
  });
}
//Course User calls ..end
//************************************************************//
//Course Admin Calls .. start
export function AddCourseAdmin(courseId, contact, callback, childContext, translate) {
  if (contact == "") {
    return false;
  }
  var admincontacts = [];
  admincontacts.push(contact);
  $.ajax({
    url: '/api/v1/EditCourse/' + courseId + '/Administrators',
    type: 'POST',
    contentType: 'application/json',
    dataType: 'json',
    data: JSON.stringify({ 'Contacts': admincontacts }),
    headers: window.AntiforgeryHeader,
    success: function (data, textStatus, jqXHR) {
      if (jqXHR.status == 204) {
        Alert.success(translate('UserAddedSuccefully'));
        ManageCourse(callback, courseId, childContext, 0, 1000);
      }
      else {
        Alert.error(translate('Sh_AddCourse_ErAdd'));
        return false;
      }
    },
    error: function (err) {
      trackException(err, 'AddCourseAdmin');
      Alert.error(translate('Sh_AddCourse_ErAdd'));
    }
  });
  return false;
}
export function RemoveCourseAdmin(courseId, adminId, translate, callback) {
  $.ajax({
    url: '/api/v1/editCourse/' + courseId + '/administrator/' + adminId,
    type: 'DELETE',
    contentType: 'application/json',
    dataType: 'json',
    headers: window.AntiforgeryHeader,
    success: function (data, textStatus, jqXHR) {
      if (jqXHR.status == 204) {
        Alert.success(translate('UserDeletionSuccess'));
        ManageCourse(callback, courseId, null, 0, 1000);
      }
      else {
        Alert.error(translate('ErrorDeleting'));
        return false;
      }
    },
    error: function (err) {
      trackException(err, 'RemoveCourseAdmin');
      Alert.error(translate('ErrorDeleting'));
    }
  });
}
export function DownloadCourseUsers(courseId, callback = noop, errorCallback = noop) {
  var url_generating_pdf = '/api/v2/Reports/Users?courseId=' + courseId;
  DownloadReportsFromURL(url_generating_pdf, callback, errorCallback);
}
export function SaveCourseUser(courseId, fileRef, self, childContext, translate) {
  if (fileRef != null) {
    var uploadFile = new FormData();
    uploadFile.append("CsvDoc", fileRef);
    //This condition is to avoid crashing the browser by uploading large files.
    if (parseInt(fileRef.size) / 1024 / 1024 > 50) {
      Alert.error(translate('UserFileSizeCheck'));
      return false;
    }
    $.ajax({
      url: "/api/v1/EditCourse/" + courseId + "/Users",
      contentType: false,
      processData: false,
      data: uploadFile,
      type: 'POST',
      headers: window.AntiforgeryHeader,
      success: function (data, textStatus, jqXHR) {
        if (jqXHR.status == 204) {
          Alert.success(translate('ConforAllUsers'));
          ManageCourse(self, courseId, childContext, 0, 1000);
        } else {
          toastHelper(translate('Upload'),toastType.error);
          return false;
        }
      },
      error: function (jqXHR, textStatus, error) {
        trackException(error, 'SaveCourseUser');
        errorPopUp(jqXHR, 'BulkUploadFail');
      }
    });
    return false;
  }
  Alert.error(translate('Upload'));
  return false;
}

export const GetCourseGroups = (courseId) => {
  let url = apiConstants.getCourseGroups(courseId);
  return $.ajax({
    type: "GET",
    url: url,
    contentType: 'application/json',
    headers: window.AntiforgeryHeader,
    dataType: 'json',
    success: function (response) {
    },
    error: function (err) {
      trackException(err, 'GetCourseGroups');
      Alert.error('error ' + err);
    }
  });
}