import Alert from 'react-s-alert';
import { trackException, trackEvent, IEventNames, IEventPages, IEventTypes } from './AppInsighthelper.jsx';
import * as constants from './../utilities/constants.jsx';
import { getIconUrl } from '../utilities/commonContentHelper.jsx'
import { randomString } from './commonhelper.jsx'
import { toastHelper, toastType } from './toastHelper.jsx';
import { errorPopUp } from './ErrorPopUpHelper.jsx';
import { getLearningPathData, updateLearningPathDetails } from './learningPathHelper';
import { addTrackingIdForUserAction } from './AsyncWebJobHelper.js';
import { userActions } from './constants.jsx'
const { BlobServiceClient } = require('@azure/storage-blob');

const INTERVAL_INCREMENT = .01;
var orgId = window.defaultOrganizationId;

export function RemoveCategory(categoryId, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/Category/' + categoryId,
        type: 'DELETE',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('CategoryDeletionSuccess'));
                GetL2sAndL3sForAdmin(self, self.state.categoryId == categoryId ? 0 : self.state.categoryId);
            }
            else {
                Alert.error(translate('ErrorDeleting'));
                return false;
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'RemoveCategory');
            Alert.error(translate('ErrorDeleting'));
        }
    });
}

export function AddCategory(self) {
    const { translate } = self.props;
    const { Name, language, OrganizationId } = self.state.activecategory;
    let categoryname = $.trim(Name);
    if (categoryname == "" || $.trim(categoryname).length == 0) {
        $("." + self.refs.txtCategory.props.className).focus();
        return false;
    }

    $(".coursespinner").removeClass("hide");

    let iconUrl = "";
    if (self.refs.imagefile.state.selectedImage !== null) {
        iconUrl = getIconUrl(self, "College");
    }

    let OrgId = OrganizationId ? OrganizationId : 0;
    const reqBody = {
        'CategoryNames': [{ LanguageCode: language, Value: categoryname }],
        DefaultLanguageCode: language,
        'LogoUrl': iconUrl, OrganizationId: OrgId,
    };
    
    $.ajax({
        url: '/api/v2/Category',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(reqBody),
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 201) {
                trackEvent({
                    name: IEventNames.categoryCreateClick,
                    pageName: IEventPages.content,
                    eventType: IEventTypes.click,
                    metadata: { category_id: data }
                });
                Alert.success(translate('CategoryCreateSuccess'));
                window.location.assign(`/category/import/${data}`);
                $(".coursespinner").addClass("hide");
                self._closeCategory();
            }
            else {
                Alert.error(translate('Sh_AddCourse_ErAdd'));
                return;
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'AddCategory');
            Alert.error(translate('Sh_AddCourse_ErAdd'));
        }
    });
    return false;
}

export function GetL2sAndL3sForAdmin(self, activecategoryId, loadImportPage = false) {
    const { translate } = self.props;
    var url = "/api/v3/admin/categoriesAndCourses";
    $.ajax({
        type: "GET",
        url: url,
        contentType: 'application/json',
        dataType: 'json',
        headers: window.AntiforgeryHeader,
        success: function (response) {
            let parentToChildMap = new Map();
            let childToParentMap = new Map();

            response.CourseItems.map((childItem) => {
                childToParentMap.set(childItem.Id, response.Offers.filter((category) => {
                    return childItem.ParentId === category.Id;
                })[0]);
            });

            response.Offers.map((parentItem) => {
                parentToChildMap.set(parentItem.Id, response.CourseItems.filter((childItem) => {
                    return childItem.ParentId === parentItem.Id;
                }));
            });

            let currentCourse;
            if (self.state.courseId) {
                const course = response.CourseItems.find(g => g.Id == self.state.courseId);
                currentCourse = course || response.CourseItems[0];
                if(!course) {
                    self.props.history.push(`/course/${currentCourse.Id}`);
                }
            } else {
                currentCourse = response.CourseItems[0];
            }
            let categoryId = activecategoryId;
            if (!activecategoryId) {
                if (currentCourse) {
                    categoryId = currentCourse.ParentId;
                } else {
                    categoryId = response.Offers[0] ? response.Offers[0].Id : activecategoryId;
                }
            }
            let categoryForImport = self.state.categoryForImport;
            if (loadImportPage) {
                categoryForImport = response.Offers.find((obj) => obj.Id === +self.props.match.params.categoryId);
                categoryId = categoryForImport.Id;
            }
            let offers = response.Offers.map(obj => ({ ...obj, Name: getLearningPathData(obj, self.props.selectedLanguage, "Names") }))
            self.setState({
                childToParentMap: childToParentMap,
                parentToChildMap: parentToChildMap,
                categories: [ ...offers ],
                courses: response.CourseItems,
                categoryId: categoryId,
                loading: false,
                currentCourse,
                courseId: currentCourse ? currentCourse.Id : self.state.courseId,
                categoryForImport: categoryForImport,
            });
        },
        error: function (err) {
            trackException(err, 'GetL2sAndL3sForAdmin');
            errorPopUp(err, 'ErrorLoad_CategoriesAndModules');
        }
    });
}

export function OnBulkContentUploadClicked(fileRef, self, callback) {
    var fileUploadPercentage = 100;
    var abort = false;
    var currentUploads = {};
    const { translate } = self.props;
    function uploadProgress(evt) {
        if (evt.lengthComputable == true) {
            currentUploads[evt.totalSize] = evt;
            var totalSize = 0, uploadedSize = 0, uploadPercentage = 0;
            for (var prop in currentUploads) {
                if (currentUploads.hasOwnProperty(prop)) {
                    var cur = currentUploads[prop];
                    totalSize += cur.totalSize || cur.total || 0;
                    uploadedSize += cur.loaded;
                }
            }
            uploadPercentage = Math.ceil(uploadedSize / totalSize * fileUploadPercentage);
            self.setState({
                bulkUploadProgress: uploadPercentage * INTERVAL_INCREMENT,
            });
        }
    }

    function uploadComplete(data) {
        self.setState({
            bulkUploadActive: false,
            bulkUploadProgress: 0
        });
        if (abort == true || (data && data.target && (data.target.status != 202 || (data.target.responseURL && data.target.responseURL.indexOf('Error.html') != -1)))) {
            self.fileInputRef.value = "";
            if (data.target && data.target.response) {
                Alert.error(JSON.parse(data.target.response)["Reason"]);
                trackException(new Error(data.target.response), 'uploadFailed');
            }
            else {
                Alert.error(translate('CourseContentUploadFailed'));
            }
            callback({ uploadFailed: true });
            return;
        }

        if (data) {
            GetL2sAndL3sForAdmin(self, self.state.categoryId === self.state.activecategory ? self.state.categoryId : self.state.activecategory);
            Alert.success(translate('BulkUploadSuccess'));
            callback({ uploadComplete: true });
        }
    }

    function uploadFailed(err) {
        trackException(err, 'uploadFailed');
        abort = true;
        self.setState({
            bulkUploadActive: false,
            bulkUploadProgress: 0
        });
        Alert.error(translate('CourseContentUploadFailed'));
        self.fileInputRef.value = "";
        callback({ uploadFailed: true });
    }

    function uploadCanceled() {
        abort = true;
        self.setState({
            bulkUploadActive: false,
            bulkUploadProgress: 0
        });
        self.fileInputRef.value = "";
        callback({ uploadFailed: true });
    }

    function processUploadedFile(fileName) {
        var body = new FormData();
        body.append('fileNames', fileName);
        var xhr = new XMLHttpRequest();
        xhr.upload.addEventListener("progress", uploadProgress, false);
        xhr.addEventListener("load", function (data) {
            uploadComplete(data)
        }, false);
        xhr.addEventListener("error", uploadFailed, false);
        xhr.addEventListener("abort", uploadCanceled, false);
        var endpoint = "";
        switch (self.state.bulkUploadLevel) {
            case "categories":
                endpoint = "/api/v1/organizations/" + orgId + "/Categories";
                break;
            case "courses":
                endpoint = "/api/v1/Category/" + self.state.activecategory + "/Courses";
                body = { "ImportType" : "UploadCoursesByFile", "Content" :  fileName};
                body = JSON.stringify(body);
                break;
            case "courseitems":
                endpoint = "/api/v1/EditCourse/" + self.state.activecourse + "/CourseItems";
                break;
        }
        xhr.open("POST", endpoint);
        if(self.state.bulkUploadLevel == "courses"){
            xhr.setRequestHeader('Content-Type', 'application/json');
        }
        xhr.setRequestHeader(window.AntiforgeryHeaderName, window.Antiforgerytoken);
        xhr.send(body);
    }

    function uploadFile() {
        $.ajax({
            url: '/api/v1/Category/Upload/SAS',
            type: 'GET',
            contentType: 'application/json',
            headers: window.AntiforgeryHeader,
            success: function (data, textStatus, jqXHR) {
                if (jqXHR.status == 200) {
                    var randomFileName = randomString(9) + ".zip"
                    const blobServiceClient = new BlobServiceClient(data);
                    const containerClient = blobServiceClient.getContainerClient(constants.ClientContentUploadContainer);
                    const blockBlobClient = containerClient.getBlockBlobClient(randomFileName);
                    blockBlobClient.uploadBrowserData(fileRef, {
                        onProgress: (ev) => {
                            self.setState({
                                bulkUploadProgress: (ev.loadedBytes / fileRef.size * 100 * INTERVAL_INCREMENT),
                            });
                        },
                        blobHTTPHeaders: { blobContentType: fileRef.type }
                    }).then(response => {
                        if (response.errorCode != null) {
                            trackException(response.errorCode, 'uploadFailed');
                            toastHelper(translate('CourseContentUploadFailed'),toastType.error)
                        }
                        else {
                            processUploadedFile(randomFileName);
                        }
                    });
                }
                else {
                    toastHelper(translate('CourseContentUploadFailed'),toastType.error)
                    return;
                }
            },
            error: function (errorThrown) {
                trackException(errorThrown, 'editCollegeAjax');
                Alert.error(translate('CourseContentUploadFailed'));
            }
        });

    }

    if (fileRef) {
        self.setState({
            bulkUploadActive: true,
            bulkUploadProgress: 0
        });
        self._closeCategory();
        uploadFile();
    }
};

function getActiveCategoryId(self, response) {
    if (self.props && self.props.match && self.props.match.params && self.props.match.params.courseId) {
        var courseId = self.props.match.params.courseId;
        var course = $.grep(response.CourseItems, function (courseitem) {
            return courseitem.Id == courseId;
        });
        if (course.length > 0) {
            return course[0].ParentId;
        }
        else {
            return response.CourseItems.length ? response.CourseItems[0].ParentId : 0;
        }
    }
    else {
        return response.CourseItems.length ? response.CourseItems[0].ParentId : 0;
    }
}

export function UpdateCategory(self, category) {
    const { currentCategory, activecategory } = self.state;
    var categoryname = $.trim(activecategory.Name);
    if (categoryname == "" || $.trim(categoryname).length == 0) {
        $("." + self.refs.txtCategory.props.className).focus();
        return false;
    }

    $(".coursespinner").removeClass("hide");

    var iconUrl = "";
    if (self.refs.imagefile.state.selectedImage !== null) {
        iconUrl = getIconUrl(self, "College");
    } else {
        iconUrl = category.Logo;
    }
    if ($.trim(categoryname) != "") {
        trackEvent({
            name: IEventNames.categoryEditClick,
            pageName: IEventPages.content,
            eventType: IEventTypes.click,
            metadata: { category_id: category.Id }
        });
        const obj = {
            'CategoryNames': updateDefualtCategory(currentCategory, currentCategory.DefaultLanguageCode, activecategory.Name),
            'LogoUrl': iconUrl,
            OrganizationId: activecategory.OrganizationId,
            DefaultLanguageCode: currentCategory.DefaultLanguageCode
        };
        editCollegeAjax(category.Id, obj, self);
    } else {
        return;
    }
    return false;
}

export function editCollegeAjax(categoryId, reqObj, self) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v2/Category/' + categoryId,
        type: 'PUT',
        data: JSON.stringify(reqObj),
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                Alert.success(translate('CategoryUpdateSuccess'));
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdatingCategory)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                GetL2sAndL3sForAdmin(self, categoryId);
                $(".coursespinner").addClass("hide");
                self._closeCategory();
            }
            else {
                Alert.error(translate('ErrorUpdating'));
                return;
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'editCollegeAjax');
            errorPopUp(errorThrown, 'ErrorUpdating');
        }
    });
}

export function ShowCategoryAnalytics(categoryId, categoryName, context) {
    context.history.push(`/analytics/catergory?offerId=` + categoryId + `&OfferName=` + categoryName);
    // var url = '/Administration/ManageReports/?offerId='+ categoryId +'&OrganizationId=' + window.organizationId + '&OfferName=' + categoryName;        
    // window.open(url  , '_blank');
}

export const fetchLanguagesEnabled = async (orgId) => {
    try {
      const res = await fetch(`/api/v1/organization/${orgId}/config`, {
        method: "GET",
        headers: window.AntiforgeryHeader,
      });

      if (!res.ok) {
        const error = await res.json();
        throw error;
      }

      if (res.status !== 204) {
        const config = await res.json();
        return config.OrganizationSetting.LanguagesEnabled;
      }

      return "";
    } catch (error) {
      trackException(error, "fetchLanguagesEnabled");
      Alert.error(error.Reason);
    }
}

export const getCategoryLanguages = (category, orgSupportedLanguages) => {
    let languageArray = [];
    (category.Names || []).forEach((obj) => {
        if ((obj.LanguageCode != category.DefaultLanguageCode) && 
            orgSupportedLanguages.includes(obj.LanguageCode)) {
            languageArray.push({
                LanguageCode: obj.LanguageCode,
                Value: obj.Value,
                isEdit: true
            });
        }
    });
    return languageArray;
};

export const createUpdateObject = (data, currentCategory) => {
    const currentObj = { ...currentCategory };
    const Names = data.filter(obj => !!obj.Value && !! obj.LanguageCode);
    currentObj.Names = [ ...Names.map(obj => ({
        LanguageCode: obj.LanguageCode,
        Value: obj.Value
    })) ];
    return currentObj;
};

export const updateDefualtCategory = (category, lang, value) => {
    const langNames = [...category.Names]
    const currentDefaultLangIndex = (category.Names).findIndex(obj => obj.LanguageCode === lang)
    if(currentDefaultLangIndex > -1) {
        langNames[currentDefaultLangIndex].Value = value
    } else {
        langNames.push({
            LanguageCode : lang,
            Value : value
        })
    }
    return langNames;
};

export const getLanguagesToAdd = (category , availableLanguages) => {
    const languages = availableLanguages || languagesEnabled
    const filteredArray = (languages.split(";")).filter(value => value != category.DefaultLanguageCode);
    return filteredArray.map(langCode => ({
        key: langCode,
        text: LanguagesSupported[langCode]
    }));
}
