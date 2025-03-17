import Alert from 'react-s-alert';
import { trackException, trackEvent, IEventNames, IEventPages, IEventTypes } from './AppInsighthelper.jsx';
import { getIconUrl } from '../utilities/commonContentHelper.jsx';
import { noop } from '../utilities/commonhelper';
import { apiConstants } from './ApiPathConstants.jsx';
import { toastHelper, toastType } from './toastHelper.jsx';
import { errorPopUp } from './ErrorPopUpHelper.jsx';
import { userActions } from './constants.jsx';
import { addTrackingIdForUserAction } from './AsyncWebJobHelper.js';

export function GetLearningPathsForAdmin(self, activeLearningPathId) {
    var url = "/api/v2/learningpaths";
    $.ajax({
        type: "GET",
        url: url,
        contentType: 'application/json',
        dataType: 'json',
        headers: window.AntiforgeryHeader,
        success: function (response) {
            self.currentLearningCourse = response[0];
            self.setState({
                learningPaths: response,
                courses: response.CourseItems,
                learningPathId: activeLearningPathId > 0 ? activeLearningPathId : 0,
                loading: false
            });
        },
        error: function (err) {
            trackException(err, 'GetLearningPathsForAdmin');
            Alert.error(self.props.translate('ErrorLoadingLearningPath'));
        }
    });
}

export const CreateLearningPath = (self, defaultLearningPath = true, dataObj = null, callback = null) => {
    const { translate } = self.props;
    const {
        language, CertificateStatus, OrderRestrictionEnabled, CertificateTemplateId,
        OrganizationId, Logo, Id, Name, Description
    } = !!dataObj ? dataObj : self.state.activeLearningPath;
    let name = $.trim(Name);
    if (defaultLearningPath && name.length == 0) {
        $(self.refs.txtName).focus();
        return;
    }
    let description = Description;
    let iconUrl = "";
    let isCertificateEnabled = CertificateStatus ? 1 : 0;
    let isOrderRestrictionEnabled = OrderRestrictionEnabled ? true : false;
    let certificateTemplateId = isCertificateEnabled ? CertificateTemplateId : 0;
    const organizationId = OrganizationId ? OrganizationId : 0;
    let requestBody;
    let endpoint = '/api/v2/learningpath';
    let learningPathId = -1;
    let requestMethod = 'POST';
    if (defaultLearningPath) {
    $(".coursespinner").removeClass("hide");
    if (self.refs.imagefile.state.selectedImage !== null) {
        iconUrl = getIconUrl(self, "LearningPath");
    } else {
        iconUrl = Logo;
    }
    requestBody = {
        "Names": [{"LanguageCode": language, "Value": name}],
        "Descriptions": [{"LanguageCode": language, "Value": description}],
        "DefaultLanguageCode": language,
        "Logo": iconUrl,
        "CertificateStatus": isCertificateEnabled,
        "CertificateTemplateIds": [{"LanguageCode": language, "CertificateTemplateId": certificateTemplateId}],
        "OrderRestrictionEnabled": isOrderRestrictionEnabled,
        "OrganizationId": organizationId
    }
} else {
    const { currentLearningPath } = self.state;
        learningPathId = Id;
        endpoint = '/api/v2/learningpath/' + learningPathId + '/metadata';
        requestMethod = 'PUT';
    requestBody = {
        Names: [ ...currentLearningPath.Names, {"LanguageCode": language, "Value": name}],
        Descriptions: [ ...currentLearningPath.Descriptions, {"LanguageCode": language, "Value": description}],
        CertificateTemplateIds: [ ...currentLearningPath.CertificateTemplateIds, {"LanguageCode": language, "CertificateTemplateId": certificateTemplateId}],
        "OrderRestrictionEnabled": isOrderRestrictionEnabled,
        "OrganizationId": organizationId,
        "DefaultLanguageCode": self.state.currentLearningPath.DefaultLanguageCode,
        "Logo": iconUrl,
        "CertificateStatus": isCertificateEnabled,
    };
}

    $.ajax({
        url: endpoint,
        type: requestMethod,
        contentType: 'application/json',
        data: JSON.stringify(requestBody),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            defaultLearningPath && $(".coursespinner").addClass("hide");
            if (jqXHR.status === 201 || jqXHR.status === 204) {
                if (defaultLearningPath) {
                    self.props.history.push("/learningpath/" + data);
                    trackEvent({
                        name: IEventNames.createLearningPathClick,
                        pageName: IEventPages.learningpath,
                        eventType: IEventTypes.click,
                        metadata: { learningpath_id: data }
                      });
                } 
                !!callback && callback();
                GetLearningPathsForAdmin(self, learningPathId);
                self._closeLearningPathDialog();
                Alert.success(translate(defaultLearningPath ? 'LearningPathCreateSuccess' : 'LearningPathUpdateSuccess'));
            } else {
                Alert.error(defaultLearningPath ? translate('ErrorAddingLearningPath') : translate('ErrorUpdatingLearningPath'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, defaultLearningPath ? 'AddLearningPath' : 'UpdateLearningPath');
            defaultLearningPath && $(".coursespinner").addClass("hide");
            Alert.error(defaultLearningPath ? translate('ErrorAddingLearningPath') : translate('ErrorUpdatingLearningPath'));
        }
    });
    return false;
}

export function UpsertLearningPath(self, isLanguageUpdate = false, requestObj = {}, callback = null) {
    const { translate } = self.props;
    let requestBody;
    let learningPathId;
    let requestMethod = 'PUT';
    if (isLanguageUpdate) {
        learningPathId = requestObj.Id;
        requestBody = { ...requestObj };
    } else {

    const {
        language, CertificateStatus, OrderRestrictionEnabled, CertificateTemplateId,
        OrganizationId, Logo, Id, Name, Description
    } = self.state.activeLearningPath;
    let name = $.trim(Name);
    if (name.length == 0) {
        $(self.refs.txtName).focus();
        return;
    }
    let description = Description;
    let iconUrl = "";
    let isCertificateEnabled = CertificateStatus ? 1 : 0;
    let isOrderRestrictionEnabled = OrderRestrictionEnabled ? true : false;
    let certificateTemplateId = isCertificateEnabled ? CertificateTemplateId : 0;
    const organizationId = OrganizationId ? OrganizationId : 0;
    $(".coursespinner").removeClass("hide");
    if (self.refs.imagefile.state.selectedImage !== null) {
        iconUrl = getIconUrl(self, "LearningPath");
    } else {
        iconUrl = Logo;
    }

    learningPathId = Id;
    const { currentLearningPath } = self.state;
        requestBody = { 
            Names: updateLearningPathDetails(currentLearningPath, 'Names', Name, language),
            Descriptions:updateLearningPathDetails(currentLearningPath, 'Descriptions', description, language),
            CertificateTemplateIds: updateLearningPathDetails(currentLearningPath, 'CertificateTemplateIds', certificateTemplateId, language, 'CertificateTemplateId'),
            "OrderRestrictionEnabled": isOrderRestrictionEnabled,
            "OrganizationId": organizationId,
            "DefaultLanguageCode": language,
            "Logo": iconUrl,
            "CertificateStatus": isCertificateEnabled,
        };
    }
    let endpoint = '/api/v2/learningpath/' + learningPathId + '/metadata';
    $.ajax({
        url: endpoint,
        type: requestMethod,
        contentType: 'application/json',
        data: JSON.stringify(requestBody),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            $(".coursespinner").addClass("hide");
            if (jqXHR.status === 201 || jqXHR.status === 204) {
                trackEvent({
                    name: IEventPages.editLearningPathClick,
                    pageName: IEventPages.learningpath,
                    eventType: IEventTypes.click,
                    metadata: { learningpath_id: learningPathId }
                });
                !!callback && callback();
                GetLearningPathsForAdmin(self, learningPathId);
                self._closeLearningPathDialog();
                Alert.success(translate('LearningPathUpdateSuccess'));
            } else {
                Alert.error(translate('ErrorUpdatingLearningPath'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'UpdateLearningPath');
            $(".coursespinner").addClass("hide");
            Alert.error(translate('ErrorUpdatingLearningPath'));
        }
    });
    return false;
}

export function RemoveLearningPath(learningPathId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/learningpath/' + learningPathId,
        type: 'DELETE',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('LPDeletionSuccess'))
                GetLearningPathsForAdmin(self, 0);
                if (self.state.selectedLearningpathId === self.state.learningPathId) {
                    window.location.assign('/learningpath/home');
                }
            }
            else {
                Alert.error(translate('ErrorDeleting'));
                return false;
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'RemoveLearningPath');
            Alert.error(translate('ErrorDeleting'));
        }
    });
    return false;
}

// Learning Path Admin Management - START //
export function GetAdminsForLearningPath(self, learningPathId) {
    var url = "/api/v2/learningpath/" + learningPathId + "/administrators";
    $.ajax({
        type: "GET",
        url: url,
        contentType: 'application/json',
        dataType: 'json',
        headers: window.AntiforgeryHeader,
        success: function (response) {
            response.forEach(element => {
                element['isEnableDelete'] = window.currentUserContact === element.Contact ? false : true;
                element['date'] = moment.utc(element.AddedDateTime).local().format('MM/DD/YYYY');
                element['key'] = element.Id;
            });
            self.setState({
                items: response,
                adminCount: response.length
            });
        },
        error: function (err) {
            trackException(err, 'GetAdminsForLearningPath');
            Alert.error(self.props.translate('ErrorRetrievingLearningPathAdministrator'));
        }
    });
}

export function AddLearningPathAdmin(learningPathId, contact, self, childContext) {
    const { translate } = self.props;
    if (contact == "") {
        return false;
    }
    $.ajax({
        url: '/api/v1/learningpath/' + learningPathId + '/administrators',
        contentType: 'application/json',
        type: 'POST',
        data: JSON.stringify({ 'Contacts': [contact] }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('UserAddedSuccefully'));
                GetAdminsForLearningPath(self, learningPathId);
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
            trackException(err, 'AddLearningPathAdmin');
            Alert.error(translate('Sh_AddCourse_ErAdd'));
        }
    });
    return false;
}

export function DeleteLearningPathAdmin(learningPathId, adminId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/learningpath/' + learningPathId + '/administrator/' + adminId,
        contentType: 'application/json',
        type: 'DELETE',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('SuccessDeletingLearningPathAdministrator'));
                GetAdminsForLearningPath(self, learningPathId);
            }
            else {
                Alert.error(translate('ErrorDeleting'));
                return false;
            }
        },
        error: function (err) {
            trackException(err, 'DeleteLearningPathAdmin');
            Alert.error(translate('ErrorDeleting'));
        }
    });
    return false;
}
// Learning Path Admin Management - END //

// Learning Path User Management - START //
export function AddLearningPathUser(learningPathId, contact, callback, childContext, translate) {
    if (!contact) {
        return false;
    }
    $.ajax({
        url: '/api/v1/learningpath/' + learningPathId + '/users',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({ 'Contacts': [contact] }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                toastHelper(translate('UserAddedSuccefully'),toastType.success);
                ManageLearningPathUsers(callback, learningPathId, childContext, 0, 1000, translate);
            } else {
                toastHelper(translate('Sh_AddCourse_ErAdd'),toastType.error);
                return false;
            }
        },
        error: function (jqXHR, textStatus, errorThrown) {
          trackException(errorThrown, "AddLearningPathUser");
          if (jqXHR?.responseJSON?.error?.code === "MultipleErrorsOccurred") {
            Alert.error(translate('LPAddUserError'));
          } else {
            errorPopUp(jqXHR, "Sh_AddCourse_ErAdd");
          }
        }
    });
    return false;
}

export function ManageLearningPathUsers(callback, learningPathId, childContext, page, limit, translate, errorCallback = noop){
    var url = `/api/v1/learningpath/${learningPathId}/users?skip=${page * limit}&pageSize=1000`;
    $.ajax({
        type: "GET",
        url: url,
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (response) {
            response.Users = transformUserData(response.Users);
            callback(response)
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
            trackException(err, 'ManageLearningPathUsers');
            Alert.error(translate('ErrorRetrievingLearningPathUsers'));
            errorCallback();
        }
    });
}

export function SearchLearningPathUser(searchTerm, learningPathId, translate, callback, errorCallback = noop){
    $.ajax({
        url: '/api/v1/learningpath/' + learningPathId + '/users?searchTerm=' + searchTerm,
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                data.Users = transformUserData(data.Users);
                callback(data);
            } else {
                Alert.error(translate('ErrorLearningPathUserSearch'));
            }
        },
        error: function (err) {
            trackException(err, 'SearchLearningPathUser');
            Alert.error(translate('ErrorLearningPathUserSearch'));
            errorCallback();
        }
    });
}

export function RemoveLearningPathUser(learningPathId, userId, context, translate, callback) {
    $.ajax({
        url: apiConstants.RemoveUserLearningPathEnrollment(learningPathId, userId),
        type: 'DELETE',
        dataType: 'json',
        contentType: 'application/json',
        data: JSON.stringify({ 'Ids': [userId] }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('UserDeletionSuccess'));
                ManageLearningPathUsers(callback, learningPathId, context, 0, 1000, translate);
            }
            else {
                Alert.error(translate('ErrorDeleting'));
                return false;
            }
        },
        error: function (err) {
            if(err?.status==400){
                let message=JSON.parse(err.responseText)
                Alert.error(message?.error?.message);
            }
            else{
                trackException(err, 'RemoveLearningPathUser');
                Alert.error(translate('ErrorDeleting'));
            }
        }
    });
}

function transformUserData(rawUsers) {
    let users = [];
    (rawUsers).forEach(element => {
        users.push({
            Id: element.Id,
            key: element.Id,
            name: element.FirstName + " " + element.LastName,
            contact: element.EmailAddress,
            date: moment.utc(element.CreatedDateTime).local().format('MM/DD/YYYY')
        })
    });
    return users;
}
// Learning Path User Management - END //

// learning Path Course Management - START //
export function getAssignedCourses(context, learningPathId) {
    const { translate } = context.props;
    let viewContentData = { categories: [] };
    $.ajax({
        url: '/api/v1/admin/learningpath/' + learningPathId + '/courses',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data && data.error == null) {
                data.forEach(lpCourse => {
                    let categoryId = lpCourse.CategoryId;
                    let viewCategory = { courses: [], lessonCount: 0, courseCount: 0 };
                    let categoryIndex = viewContentData.categories.findIndex((item) => { return item.Id === categoryId });
                    if (categoryIndex != -1) {
                        viewCategory = viewContentData.categories[categoryIndex];
                    }
                    else {
                        viewCategory.DisplayOrder = viewContentData.categories.length;
                        viewContentData.categories.push(viewCategory);
                    }
                    viewCategory.Id = categoryId;
                    viewCategory.Name = lpCourse.CategoryName;
                    viewCategory.Logo = lpCourse.CategoryThumbnailUrl;
                    lpCourse.Id = lpCourse.CourseId;
                    lpCourse.Name = lpCourse.CourseName;
                    lpCourse.DisplayOrder = viewCategory.courses.length;
                    lpCourse.navigation = '/course/' + lpCourse.CourseId;
                    lpCourse.quizCount = lpCourse.NumPublishedQuizes;
                    lpCourse.lessonCount = lpCourse.NumPublishedLessons;
                    lpCourse.Logo = lpCourse.CourseThumbnailUrl;
                    viewCategory.courses.push(lpCourse);
                    viewCategory.lessonCount = viewCategory.lessonCount + lpCourse.lessonCount;
                    viewCategory.courseCount = viewCategory.courseCount + 1;
                });
                context.setState({ currentContentData: viewContentData, publishedCourses: data, courseCount: data.length });
            }
            else {
                Alert.error(translate('ErrorRetrievingLearningPathCourseAssignment'));
            }
        },
        error: function (err) {
            trackException(err, 'getAssignedCourses');
            Alert.error(translate('ErrorRetrievingLearningPathCourseAssignment'));
        }
    });
}

export function manageCategoryCourseList(context, setPanelContent, learningPathId) {
    const { translate } = context.props;
    let { currentContentData } = context.state;
    let currentCourses = [];
    currentContentData.categories.forEach(category => {
        currentCourses.push(...category.courses);
    })
    $.ajax({
        url: apiConstants.getCategoriesAndCoursesUrl(learningPathId),
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data) {
            if (data && data.error == null) {
                let assignableCategoryDictionary = {};
                let assignableCourseDictionary = {};
                var _panelCourseItems = data.CourseItems;

                // Adding the ParentName to the Courses first to order them Alphabetically by ParentName
                data.Offers.forEach((panelCategoryItem) => {
                    assignableCategoryDictionary[panelCategoryItem.Id] = panelCategoryItem;
                    _panelCourseItems.forEach((listItem, index, _panelCourseItems) => {
                        if (listItem.ParentId && (listItem.ParentId === panelCategoryItem.Id)) {
                            _panelCourseItems[index].ParentName = panelCategoryItem.Name;
                        }
                        assignableCourseDictionary[listItem.Id] = listItem;
                    });
                });

                // Sorting CourseItems Alphabetically by ParentName (this automatically arranges the courses as well in alphabetical order)
                _panelCourseItems.sort((a, b) => {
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

                var _panelCategoryItems = [];
                data.Offers.forEach((panelCategoryItem) => {
                    var isStartIndexFound = false;
                    var startIndex = 0;
                    var count = 0;
                    _panelCourseItems.forEach((listItem, index, _panelCourseItems) => {
                        if (listItem.ParentId && (listItem.ParentId === panelCategoryItem.Id)) {
                            if (!isStartIndexFound) {
                                startIndex = index;
                                isStartIndexFound = true;
                            }
                            count = count + 1;
                        }
                        if (currentCourses.findIndex(item => item.Id === listItem.Id) > -1) {
                            _panelCourseItems[index].IsSelected = true;
                        }
                        else {
                            _panelCourseItems[index].IsSelected = false;
                        }
                    });

                    // Filtered out categories that do not have any courses.
                    if (count !== 0) {
                        _panelCategoryItems.push({
                            key: panelCategoryItem.Id,
                            name: panelCategoryItem.Name,
                            startIndex: startIndex,
                            count: count,
                            level: 0
                        });
                    }
                });

                context.setState({ assignableCategoryDictionary, assignableCourseDictionary });
                if (setPanelContent === true) {
                    context.setState({
                        panelCategoriesList: _panelCategoryItems,
                        panelCoursesList: _panelCourseItems
                    });
                }
            }
            else {
                Alert.error(translate('ErrorRetrievingLearningPathAccessibleCourses'));
            }
        },
        error: function (err) {
            trackException(err, 'manageCategoryCourseList');
            errorPopUp(err, 'ErrorRetrievingLearningPathAccessibleCourses');
        }
    });
}

export function UpdateLearningPathCourses(learningPathId, newCourses, reorderedCourses, removedCourseIds, context) {
    const { translate } = context.props;
    $.ajax({
        url: '/api/v1/admin/learningpath/' + learningPathId + '/courses',
        type: 'POST',
        dataType: 'json',
        contentType: 'application/json',
        data: JSON.stringify({
            'ReorderedCourses': reorderedCourses,
            'RemovedCourseIds': removedCourseIds,
            'AddedCourses': newCourses
        }),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status != 204) {
                Alert.error(translate('ErrorUpdating'));
                return false;
            }
            else {
                Alert.success(translate('LearningPathUpdateSuccess'));
                getAssignedCourses(context, learningPathId);
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdateLearningPathCourses)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
            }
        },
        error: function (err) {
            trackException(err, 'UpdateLearningPathCourses');
            Alert.error(translate('ErrorUpdating'));
        }
    });
}
// learning Path Course Management - END //

export const GetLearningPathGroups = (learningPathId) => {
    let url = apiConstants.getLearningPathGroups(learningPathId);
    return $.ajax({
      type: "GET",
      url: url,
      contentType: 'application/json',
      headers: window.AntiforgeryHeader,
      dataType: 'json',
      success: function (response) {
      },
      error: function (err) {
        trackException(err, 'GetLearningPathGroups');
        Alert.error('error ' + err);
      }
    });
  }

export const fetchLanguageOptions = (selectedLanguage, availableLanguages) => {
    const supportedLangCodes = availableLanguages || window.languagesEnabled;
    return supportedLangCodes?.split?.(";")?.map(code => ({
        key: code,
        text: window.LanguagesSupported[code],
        disabled: code === selectedLanguage
    }));
}

export const getLearningPathData = (lp, selectedLanguage, keyName, dataAccessKey = 'Value') => {
    let data = (lp[keyName] || []).find(obj => obj.LanguageCode === selectedLanguage);
    data = !data ? (lp[keyName] || []).find(obj => obj.LanguageCode === lp.DefaultLanguageCode) : data;
    return data ? data[dataAccessKey] : '';
}

export const getLearningPathLanguages = (lp, keyName) => {
    let languageArray = [];
    (lp[keyName] || []).forEach((obj) => {
        let value = LanguagesSupported[obj.LanguageCode];
        if (obj.LanguageCode != lp.DefaultLanguageCode) {
            languageArray.push(value);
        }
    });
    return languageArray;
}

export const getLanguagesToAdd = (lp, keyName ,availableLanguages) => {
    const languages = availableLanguages || languagesEnabled
    const filteredArray = (languages.split(";")).filter(value => !lp[keyName].some(obj => obj.LanguageCode === value));
    return filteredArray.map(langCode => ({
        key: langCode,
        text: LanguagesSupported[langCode]
    }));
}
export const updateLearningPathDetails = (lp, keyName, value, langCode, objKey = 'Value') => {
    if (lp[keyName].length === 0) {
        const data = [{ LanguageCode: langCode, [objKey]: value }];
        return data;
    }
    return (lp[keyName] || []).map(obj => {
        const data = { ...obj };
        if(data.LanguageCode === langCode) {
            data[objKey] = value;
        }
        return data;
    })
}

export const getAddedLanguages = (lp) => {
    let options = []; 
    (lp.Names || []).forEach(obj => {
        if(lp.DefaultLanguageCode != obj.LanguageCode) {
            options.push({
                key: obj.LanguageCode,
                text: LanguagesSupported[obj.LanguageCode]
            });
        }
    });
    return options;
}

export const getLpDataForSpecificLanguage = (lp, selectedLanguage, keyName, dataAccessKey = 'Value') => {
    let data = (lp[keyName] || []).find(obj => obj.LanguageCode === selectedLanguage);
    return data ? data[dataAccessKey] : '';
}

export const updateLanguageData = (data, lp) => {
    const learningPath = { ...lp };
    Object.keys(data).forEach((lang) => {
        learningPath.Names = updateLearningPathDetails(learningPath, 'Names', data[lang].Name, lang);
        learningPath.Descriptions = updateLearningPathDetails(learningPath, 'Descriptions', data[lang].Description, lang);
        learningPath.CertificateTemplateIds = updateLearningPathDetails(learningPath, 'CertificateTemplateIds', data[lang].CertificateTemplateId || 0, lang, 'CertificateTemplateId');
    });
    learningPath.OrderRestrictionEnabled = !!learningPath.OrderRestrictionEnabled;
    return learningPath;
}

export const clearLanguage = (lp, lang) => {
    return {
      ...lp,
      Names: lp.Names.filter(obj => obj.LanguageCode != lang),
      Descriptions: lp.Descriptions.filter(obj => obj.LanguageCode != lang),
      CertificateTemplateIds: lp.CertificateTemplateIds.filter(obj => obj.LanguageCode != lang)
    };
}

export const addLanguageData = (newLangData, currentLP) => {
    const langCode = newLangData.language
    return {
      ...currentLP,
      Names: [...currentLP.Names, {LanguageCode : langCode, Value : newLangData.Name}],
      Descriptions: [...currentLP.Descriptions, {LanguageCode : langCode, Value : newLangData.Description}],
      CertificateTemplateIds: [...currentLP.CertificateTemplateIds, {LanguageCode : langCode, CertificateTemplateId : newLangData.CertificateTemplateId}]
    };
}