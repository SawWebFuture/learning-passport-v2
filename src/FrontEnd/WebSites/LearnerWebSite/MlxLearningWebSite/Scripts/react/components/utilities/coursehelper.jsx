import React from 'react';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { GetL2sAndL3sForAdmin } from './categoryhelper.jsx'
import { getIconUrl, uploadFile } from './commonContentHelper.jsx'
import { uploadToBlobUrl } from "./ApiPathConstants.jsx";
import Alert from 'react-s-alert';
import { trackException } from './AppInsighthelper.jsx';
import { MctCourseContentId, DigitalContentContentId, MsLearnContentId,userActions } from './constants';
import { toastHelper , toastType} from './toastHelper.jsx';
import { randomString } from './commonhelper.jsx'
import { ErrorInvalidHTMLZip, ErrorFileExtensionNotSupported } from '../common/ErrorConstans.jsx';
import * as constants from './constants.jsx';
import { addTrackingIdForUserAction } from './AsyncWebJobHelper.js';

const { BlobServiceClient } = require('@azure/storage-blob');

const Entities = require("html-entities").Html5Entities;
const entities = new Entities();
const INTERVAL_INCREMENT = .01;

const {
    AntiforgeryHeader,
    LessonCoursePublishStatus_NoLessons,
    LessonCoursePublishStatus_NoContentInLesson,
    LessonCoursePublishStatus_VideoUploadInProgress,
    QuizCoursePublishStatus_NoQuizzes,
    QuizCoursePublishStatus_NoQuestionInQuiz,
    SuperAdministrator,
    Administrator,
    Instructor,
    CourseMap,
    isAsyncDisabled,
} = window;

export function AddCourse(self, categoryId) {
    const { translate } = self.props;
    var coursename = $.trim(self.courseNameInputRef.current.props.value);
    if (coursename == "" || $.trim(coursename).length == 0) {
        $("." + self.courseNameInputRef.current.props.className).focus();
        return false;
    }
    var coursedescription = self.refs.txtCourseDescription.props.value;
    var iconUrl = "";
    var isCertificate = self.state.activecourse.IsCertificate === true ? 1 : 0;
    var learningFlowType = self.state.activecourse.LearningFlowType === true ? 1 : 0;

    const certificateTemplateId = isCertificate === 1 ? self.state.activecourse.CertificateTemplateId : 0;

    var feedbackFormUrl = self.state.activecourse.IsFeedbackEnabled ? self.state.activecourse.FeedbackFormUrl : null;
    var offlineSync = self.state.activecourse.OfflineSync?1:0;
    
    $(".coursespinner").removeClass("hide");

    if (self.refs.imagefile.state.selectedImage !== null) {
        iconUrl = getIconUrl(self, "Course");
    }
    var enrollmentType = self.state.activecourse.EnrollmentType;
    const ParentCourseId = self.state.activecourse.ParentCourseId === self.state.activecourse.Id ? 0: self.state.activecourse.ParentCourseId;
    $.ajax({
        url: '/api/v1/Category/' + categoryId + "/Course",
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            'CourseName': coursename, 'CourseDesc': coursedescription, 'ImgUrl': iconUrl, 'CourseRegistrationFlow': enrollmentType, 'CertificateStatus': isCertificate, 'LearningFlowType': learningFlowType, CertificateTemplateId: certificateTemplateId, 'FeedbackFormUrl': feedbackFormUrl,
            "ContentLanguage": self.state.activecourse.ContentLanguage, "ParentCourseId": ParentCourseId,OfflineSync: offlineSync
        }),
        headers: AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            $(".coursespinner").addClass("hide");
            if (jqXHR.status == 201) {
                Alert.success(translate('CourseCreateSuccess'));
                self.props.history.push("/course/" + ParentCourseId === 0 ? data : ParentCourseId);
                GetL2sAndL3sForAdmin(self, categoryId);
                self._closeCourse(ParentCourseId != 0 && data);
                var myVar = setTimeout(function () {
                    try {
                        if ($(".navcourseId" + data)[0]) {
                            $(".navcourseId" + data)[0].click();
                            clearTimeout(myVar);
                        }
                    }
                    catch (err) {
                        clearTimeout(myVar);
                    }
                }.bind(this), 1000);
            } else {
                Alert.error(translate('Sh_AddCourse_ErAdd'));
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'AddCourse');
            $(".coursespinner").addClass("hide");
            Alert.error(translate('Sh_AddCourse_ErAdd'));
        }
    });
    return false;
}
export function getIconUrlFromFile(fileRef, translate) {
    var url = "";
    if (fileRef) {
        url = uploadFile(fileRef, "image", "Course");
        if (url == "") {
            Alert.error(translate('ErrorUploadImage'));
            return;
        } else {
            return url;
        }
    } else {
        return "";
    }
};
export function UpdateCourseIcon(course, userfiles, parentContext, context) {
    var iconUrl = "";
    const { translate } = context.props;
    iconUrl = getIconUrlFromFile(userfiles[0], translate);
    $.ajax({
        type: "POST",
        url: "/api/v1/EditCourse/" + course.Id + "/CourseMetadata",
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify({
            CourseRegistrationFlow: course.EnrollmentType,
            CourseName: course.Name,
            CourseDesc: course.Description,
            ImgUrl: iconUrl,
            Authors: "test",
            Lync: "",
            Skype: "",
            StartDate: "",
            EndDate: "",
            RegCode: "",
            Tags: "",
            CertificateStatus: (course.IsCertificate == true ? 1 : 0),
            LearningFlowType: course.LearningFlowType,
            FeedbackFormUrl: course.FeedbackFormUrl,
            ContentLanguage: course.ContentLanguage,
            ParentCourseId: course.ParentCourseId,
        }),
        headers: AntiforgeryHeader,
        success: function (value,textStatus, jqXHR) {
            if (jqXHR.status == 200) {
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdatingCourseImage)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
            }
            if (value == "true") {
                Alert.success(translate('SuccessReplaceImage'));
                context.setState({
                    editImageInfo: false,
                    userfiles: []
                });
                if (course.ParentCourseId != course.Id) {
                    context.updateChildCourses();
                }
                GetL2sAndL3sForAdmin(parentContext, course.ParentId);
            } else {
                Alert.error(value);
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'UpdateCourseIcon');
            Alert.error(translate('ErrorUpdating'));
        }
    });
};

export function SummarizePost(courseId, courseName, forceGenerate, context) {
    const { translate } = context.props;
    $.ajax({
        type: "POST",
        async: false,
        url: "/api/v1/courses/" + courseId + "/summary?forceGenerate=" + forceGenerate,
        dataType: "json",
        headers: AntiforgeryHeader,
        contentType: 'application/json',
        headers: AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (data.SummaryGenerationStatus === "Failed") {
                Alert.error(data.Message);
            } else {
                Alert.success(data.Message);
            }
            context.UpdateContentSummarizationButton(data.SummaryGenerationStatus, context);
            const traceId = jqXHR.getResponseHeader('x-trace-id');
            traceId ? addTrackingIdForUserAction(traceId, translate('SummaryGeneration', { 0: courseName })) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'summarize');
            Alert.error('ErrorUpdating');
        }
    });
};

export function GetSummary(courseId, context) {
    const { translate } = context.props;
    context.setState({
        showModalLoader: true,
        showModal: true,
        hideSummarizeContentResponseDialog: true
    });
    $.ajax({
        type: "GET",
        async: false,
        url: "/api/v1/courses/" + courseId + "/summary",
        dataType: "json",
        headers: AntiforgeryHeader,
        contentType: 'application/json',
        headers: AntiforgeryHeader,
        success: function (data) {
            if (data.length > 0) {
                context.setState({
                    summarizeData: data,
                    showModalLoader: false
                });
            } else {
                Alert.error(data);
                context.setState({
                    showModalLoader: false,
                    showModal: false
                });
            }
        },
        error: function (errorThrown) {
            context.setState({
                showModal: false,
                showModalLoader: false,
                summarizeData: []
            });
            trackException(errorThrown, 'GetSummary');
            Alert.error(errorThrown.responseJSON.error.message);
        }
    });
};

function uploadFailed(self) {
    const { translate } = self.props;
    self.listview.UpdateState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
    self.listview.UpdatePublishButtonStatus();
    toastHelper(translate('CourseContentUploadFailed'), toastType.error);
}

function AddCourseItem(fileRef, courseId, lessonType, contentUrl, downloadUrl, thumbnailUrl, context) {
    const { translate } = context.props;
    const fileExtension = fileRef.name.split('.').pop().toLowerCase();
    const lessonTitle = `Recap of ${fileRef.name.split(".")[0]}`;
    const dataString = JSON.stringify({
        Id: 0,
        Title: lessonTitle,
        Description: "",
        Url: contentUrl,
        DownloadUrl: downloadUrl,
        ThumbnailUrl: thumbnailUrl,
        LessonType: lessonType,
        FileExtension: fileExtension,
        Tags: "",
        DisplayOrder: 9999,
        Metadata: ''
    });
    $.ajax({
        type: "POST",
        url: "/api/v1/EditCourse/" + courseId + "/Lesson",
        contentType: 'application/json',
        dataType: 'json',
        data: dataString,
        async: false,
        headers: window.AntiforgeryHeader,
        success: function (postResult) {
            context.UpdateComponentState(context)
        },
        error: function (err) {
            trackException(err, 'AddCourseItem');
            trackException(err, 'AddCourseItem');
            Alert.error(translate('ErrorCourseSaving', { 0: translate(CourseMap) }));
            context.listview.UpdateState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
            context.listview.UpdatePublishButtonStatus();

        }
    });
}

function uploadComplete(data, fileRef, courseId, context) {
    if (data && data.target && data.target.response === ErrorInvalidHTMLZip.code) {
        context.listview.UpdateState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
        context.listview.UpdatePublishButtonStatus();
        Alert.error('CourseHTMLContentUploadFailed');
        return;
    }
    else if (data && data.target && data.target.response === ErrorFileExtensionNotSupported.code) {
        context.listview.UpdateState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
        context.listview.UpdatePublishButtonStatus();
        Alert.error('ErrorFileExtensionNotSupported');
        return;
    }

    if (data) {
        var result = JSON.parse(data.target.response);
        AddCourseItem(fileRef, courseId, "Summary", result.Url, result.DownloadUrl, result.ThumbnailUrl, context);
    }
}

function processUploadedFile(fileName, auxType,fileRef,courseId,context) {
    var currentUploads = {};
    const { translate} = context.props;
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
            uploadPercentage = Math.ceil(uploadedSize / totalSize * 100);
            context.listview.UpdateState({
                percentComplete: uploadPercentage * INTERVAL_INCREMENT,
                isProcessing: false,
                percentCompleteDescription: `uploadPercentage ${translate('UploadPercentCompleted')}`
            });
        }
    }
    var body = new FormData();
    body.append('fileName', fileName);
    body.append("courseId", courseId);
    body.append("uploadType", auxType);
    var xhr = new XMLHttpRequest();
    xhr.upload.addEventListener("progress",uploadProgress, false);
    xhr.addEventListener("load", function (data) {
        uploadComplete(data,fileRef,courseId,context)
    }, false);
    xhr.addEventListener("error", function (data) {
        uploadFailed(context)
    }, false);
    var endpoint = uploadToBlobUrl;
    xhr.open("POST", endpoint);
    xhr.setRequestHeader(window.AntiforgeryHeaderName, window.Antiforgerytoken);
    xhr.send(body);
}

function uploadSummaryFile(fileRef, courseId, context) {
    const { translate } = context.props;
    $.ajax({
        url: '/api/v1/Category/Upload/SAS',
        type: 'GET',
        contentType: 'application/json',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 200) {
                var randomFileName = randomString(9) + "." + fileRef.name.substr(fileRef.name.lastIndexOf('.') + 1);
                const blobServiceClient = new BlobServiceClient(data);
                const containerClient = blobServiceClient.getContainerClient(constants.ClientContentUploadContainer);
                const blockBlobClient = containerClient.getBlockBlobClient(randomFileName);
                blockBlobClient.uploadBrowserData(fileRef, {
                    onProgress: (ev) => {
                        context.listview.UpdateState({
                            percentComplete: (ev.loadedBytes / fileRef.size * 100 * INTERVAL_INCREMENT),
                            isProcessing: false,
                            percentCompleteDescription: `${(ev.loadedBytes / fileRef.size * 100 * INTERVAL_INCREMENT)} ${translate('UploadPercentCompleted')}`
                        });
                    },
                    blobHTTPHeaders: { blobContentType: "application/pdf" }
                }).then(response => {
                    if (response.errorCode != null) {
                        trackException(response.errorCode, 'uploadFailed');
                        toastHelper(translate('CourseContentUploadFailed'), toastType.error)
                    }
                    else {
                        processUploadedFile(randomFileName, 'Lesson', fileRef, courseId, context);
                    }
                });
            }
            else {
                toastHelper(translate('CourseContentUploadFailed'), toastType.error)
                return;
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'AddUpdateLesson');
            Alert.error(translate('CourseContentUploadFailed'));
        }
    });
}
export function ReviewAndCreate(contents, context, courseId, self) {
    const { translate } = context.props;
    fetch(
        "/api/v1/courses/" + courseId + "/summary/pdf",
        {
            method: 'POST',
            headers: {
                ...window.AntiforgeryHeader,
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                ...contents
            })
        }
    ).then((response) => {
        const reader = response.body.getReader();
        return new ReadableStream({
            start(controller) {
                return pump();
                function pump() {
                    return reader.read().then(({ done, value }) => {
                        if (done) {
                            controller.close();
                            return;
                        }
                        controller.enqueue(value);
                        return pump();
                    });
                }
            }
        });
    }).then((stream) => new Response(stream))
        .then((response) => response.blob())
        .then((blob) => {
            var file = new File([blob], `${contents.courseName}.pdf`, { lastModified: new Date(), type: "application/pdf" });
            uploadSummaryFile(file, courseId, context)
            return URL.createObjectURL(blob)
        })
        .catch(error => {
            Alert.error(error);
          });
};

export function UpdateCourse(self, course) {
    const { translate } = self.props;
    var coursename = $.trim(self.courseNameInputRef.current.props.value);
    if (coursename == "" || $.trim(coursename).length == 0) {
        $("." + self.courseNameInputRef.current.props.className).focus();
        return false;
    }
    var coursedescription = self.refs.txtCourseDescription.props.value;
    var iconUrl = "";

    var isCertificate = self.state.activecourse.IsCertificate === true ? 1 : 0;
    var learningFlowType = self.state.activecourse.LearningFlowType === true ? 1 : 0;

    const certificateTemplateId = isCertificate === 1 ? self.state.activecourse.CertificateTemplateId : 0;

    var feedbackFormUrl = self.state.activecourse.IsFeedbackEnabled ? self.state.activecourse.FeedbackFormUrl : null;
    var offlineSync = self.state.activecourse.OfflineSync?1:0;

    var iconUrl = "";
    if (self.refs.imagefile.state.selectedImage !== null) {
        iconUrl = getIconUrl(self, "Course");
    } else {
        iconUrl = course.Logo;
    }

    $(".coursespinner").removeClass("hide");

    var enrollmentType = self.state.activecourse.EnrollmentType;
    $.ajax({
        type: "POST",
        url: "/api/v1/EditCourse/" + course.Id + "/CourseMetadata",
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify({
            CourseRegistrationFlow: enrollmentType,
            CourseName: coursename,
            CourseDesc: coursedescription,
            ImgUrl: iconUrl,
            Authors: "test",
            Lync: "",
            Skype: "",
            StartDate: "",
            EndDate: "",
            RegCode: "",
            Tags: "",
            CertificateStatus: isCertificate,
            LearningFlowType: learningFlowType,
            CertificateTemplateId: certificateTemplateId,
            FeedbackFormUrl: feedbackFormUrl,
            ContentLanguage: course.ContentLanguage,
            ParentCourseId: course.ParentCourseId,
            OfflineSync: offlineSync
        }),
        headers: AntiforgeryHeader,
        success: function (value,textStatus, jqXHR) {
            if (jqXHR.status == 200) {
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdatingCourse)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
            }
            if (value == "true") {
                Alert.success(translate('CourseUpdateSuccess'));
                GetL2sAndL3sForAdmin(self, course.ParentId);
                self._closeCourse(value);
            }
            else
                Alert.error(value);
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'UpdateCourse');
            $(".coursespinner").addClass("hide");
            if (errorThrown.responseJSON && errorThrown.responseJSON.ErrorCode === 1356) {
                Alert.error(translate('AutoEnrollTranslationError'));
            } else {
                Alert.error(translate('ErrorUpdating'));
            }
        }
    });
};

export function RemoveCourse(categoryId, courseId, self, deleteParentCourseId) {
    const { translate } = self.props;
    $.ajax({
        url: '/api/v1/EditCourse/' + courseId,
        type: 'DELETE',
        contentType: 'application/json',
        headers: AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
            if (jqXHR.status == 204) {
                toastHelper(isAsyncDisabled ? translate('CourseDeletionSuccess') : translate('CourseDeletionSuccessAsync'),toastType.success);
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.DeletingCourse)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
                if (deleteParentCourseId != courseId) {
                    self.CourseEditorRef.handleDelete(courseId);
                } else {
                    const courses = self.state.courses.filter(course => course.Id != courseId);
                    const list = self.state.parentToChildMap.get(categoryId);
                    const parentToChildMap = new Map(self.state.parentToChildMap).set(categoryId, list.filter((childItem) => {
                        return childItem.Id != courseId;
                    }));
                    let course = courses[0];
                    if (!!list.length) {
                        const remainingCourses = list.filter(course => course.Id != courseId);
                        course = !!remainingCourses.length ? remainingCourses[0] : courses[0];
                    }
                    const a = list.filter((childItem) => {
                        return childItem.Id != courseId;
                    });
                    const Id = course ? course.Id : '';
                    self.setState({
                        courses,
                        parentToChildMap,
                        currentCourse: course,
                        courseId: Id,
                    });
                    self.props.history.push(Id ? `/course/${Id}` : '/Administration/home');
                }
            } else {
                toastHelper(translate('ErrorDeleting'),toastType.error);
                return false;
            }
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'RemoveCourse');
            toastHelper(translate('ErrorDeleting'),toastType.error);
        }
    });
    return false;
}

const iconColor = {
    icon: {
        color: 'rgb(51, 51, 51)'
    }
};

export function childiconbutton(props, category, course) {
    const { translate } = props;
    const autoEnrolled = course.EnrollmentType == 1;
    const isMslearnCourse = course.ImportContentType === MsLearnContentId;
    const hasAccess = course.HasEditAccess;
    return <IconButton role="button" tabIndex={0} className="icon-more" styles={iconColor} iconProps={{ iconName: 'More' }} title={translate('More')} ariaLabel={translate('More')} menuProps={{
        shouldFocusOnMount: true,
        className: "ms-sidebar-callout",
        items: [
            ...(hasAccess ? [{
                key: 'manageusers',
                iconProps: {
                    iconName: 'Group',
                    className: autoEnrolled ? 'disable-command-bar-item' : ''
                },
                name: translate('ManageUsers'),
                onClick: (e) => props.manageUser(e, category, course, 'course'),
                title: autoEnrolled ? translate('ManageUsersNotSupported') : translate('ManageUsers'),
                disabled: autoEnrolled,
                "data-automation-id": "manage-users-menu"
            },
            {
                key: 'manage',
                iconProps: {
                    iconName: 'Badge',
                },
                name: translate('ManageAdmin'),
                onClick: (e) => props.manageAdmin(e, category, course, 'course'),
                "data-automation-id": "manage-admin-menu"
            }] : []),
            {
                key: 'analytics',
                iconProps: {
                    iconName: 'PieSingle',
                    disabled: isMslearnCourse
                },
                name: translate('ViewAnalytics'),
                disabled: isMslearnCourse,
                onClick: () => props.ShowAnalytics(category.Id, course.Id, course.Name),
                "data-automation-id": "view-analytics-menu"
            },
            ...(hasAccess ? [{
                key: 'editcourse',
                iconProps: {
                    iconName: 'Edit',
                },
                name: translate('EditCourseDetails', { 0: translate(CourseMap) }),
                onClick: () => props.EditChildDetails(category, course),
                "data-automation-id": "edit-course-menu"
            }] : []),
            ...(course.ImportContentType === MctCourseContentId && hasAccess ? [{
                key: 'bulk',
                iconProps: {
                    iconName: 'CloudUpload'
                },
                name: translate('BulkUploadLessonsTitle'),
                onClick: () => props.BulkUploadCourseItems(course.Id),
                "data-automation-id": "bulk-upload-menu"
            }] : []),
            ...((course.ImportContentType === MctCourseContentId || course.ImportContentType === DigitalContentContentId) ? [{
                key: 'export',
                iconProps: {
                    iconName: 'Download'
                },
                name: translate('DownloadCourseContent'),
                onClick: () => props.OnExportCoursesClicked(course.Id),
                "data-automation-id": "download-course-menu"
            }] : []),
            ...(hasAccess ? [{
                key: 'delete',
                iconProps: {
                    iconName: 'Delete'
                },
                name: translate('DeleteCourse', { 0: translate(CourseMap) }),
                onClick: () => props.DeleteChildDetails(course),
                "data-automation-id": "delete-course-menu"
            }]: [])
        ]
    }}
    data-automation-id="course-options-btn" />
}

export function loadJsonDoc(courseId, context) {
    var JsonDOM;
    $.ajax({
        type: "GET",
        async: false,
        url: "/api/v1/EditCourse/" + courseId + "/content",
        dataType: "json",
        headers: AntiforgeryHeader,
        success: function (data) {
            JsonDOM = data;
            $.each(JsonDOM, function (i, item) {
                if (item.ItemType === "Quiz") {
                    $.each(item.Data.Questions, function (j, question) {
                        question.QuestionContent = entities.decode(question.QuestionContent)
                    });
                }
            });
        },
        error: function (jqXHR, textStatus, errorThrown) {
            trackException(errorThrown, 'loadJsonDoc');
            Alert.error(errorThrown);
        }
    });

    return {
        getJsonDOM: function () {
            if (JsonDOM) return JsonDOM;
        }
    }
}

export const fetchChildCourses = (courseId) => {
    var JsonDOM;
    $.ajax({
        type: "GET",
        async: false,
        url: `/api/v1/EditCourse/${courseId}/ChildCourses`,
        dataType: "json",
        headers: AntiforgeryHeader,
        success: function (data) {
            JsonDOM = data;
        },
        error: function (errorThrown) {
            trackException(errorThrown, 'fetchChildCourses');
            Alert.error(errorThrown);
        }
    });

    return {
        getJsonDOM: function () {
            if (JsonDOM) return JsonDOM;
        }
    }
}
export function publishCourse(courseId, self) {
    const { translate } = self.props;
    $.ajax({
        type: "POST",
        url: "/api/v1/EditCourse/" + courseId + "/Publish",
        contentType: 'application/json',
        dataType: 'json',
        data: null,
        headers: AntiforgeryHeader,
        success: function (response,textStatus, jqXHR) {
            if (jqXHR.status == 200) {
                const traceId = jqXHR.getResponseHeader('x-trace-id');
                traceId ? addTrackingIdForUserAction(traceId, translate(userActions.PublishingCourse)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
            }
            if (self.props.course.ImportContentType === MsLearnContentId) {
                self.msLearnPublishStatus();
                toastHelper(translate('Home_Courses_PublishCompl'), toastType.success);
            } else {
                if (response.ErrorMessageLesson == LessonCoursePublishStatus_NoLessons && response.ErrorMessageQuiz == QuizCoursePublishStatus_NoQuizzes) {
                    toastHelper(translate('ErrorPublishCourseWithoutLessonAndQuiz', { 0: translate(CourseMap) }), toastType.warn);
                }
                else if (response.ErrorMessageLesson == LessonCoursePublishStatus_NoContentInLesson && response.ErrorMessageQuiz == QuizCoursePublishStatus_NoQuestionInQuiz) {
                    toastHelper(`${translate('ErrorPublishCourseLessonAndQuizWithoutContent', { 0: translate(CourseMap) })} ${response.IndexOfLesson} ${translate('ErrorPublishCourseLessonAndQuizWithoutContentMiddle', { 0: translate(CourseMap) })} ${response.IndexOfQuiz} ${translate('ErrorPublishCourseQuizBeforePublishing', { 0: translate(CourseMap) })}`, toastType.warn);
                }
                else if (response.ErrorMessageLesson == LessonCoursePublishStatus_NoContentInLesson) {
                    toastHelper(`${translate('ErrorPublishCourseLessonWithoutContent', { 0: translate(CourseMap) })} ${response.IndexOfLesson} ${translate('ErrorPublishCourseQuizBeforePublishing', { 0: translate(CourseMap) })}`, toastType.warn);
                }
                else if (response.ErrorMessageLesson == LessonCoursePublishStatus_VideoUploadInProgress) {
                    toastHelper(translate('ErrorPublishCourseLessonWithVideoInProgress'), toastType.warn);
                }
                else if (response.ErrorMessageQuiz == QuizCoursePublishStatus_NoQuestionInQuiz) {
                    toastHelper(`${translate('ErrorPublishCourseQuizWithoutQuestion', { 0: translate(CourseMap) })} ${response.IndexOfQuiz} ${translate('ErrorPublishCourseQuizBeforePublishing', { 0: translate(CourseMap) })}`, toastType.warn);
                }
                else {
                    self.props.IsPublished(true);
                    self.props.disablepublishbutton(true);
                    self.props.showPreviewbutton(true);
                    toastHelper(translate('Home_Courses_PublishCompl'), toastType.success);
                }
            }
        },
        error: function (errorThrown) {
            if (errorThrown.responseJSON && errorThrown.responseJSON.ErrorCode && errorThrown.responseJSON.ErrorCode == 1411) {
                toastHelper(errorThrown.responseJSON.Reason, toastType.error);
                return;
            }
            trackException(errorThrown, 'publishCourse');
            toastHelper(translate('Home_Courses_FailedToPub', { 0: translate(CourseMap) }), toastType.error);
        }
    });
}

export function ShowCourseAnalytics(categoryId, courseId, courseName, context) {
    context.history.push(`/analytics/course?offerId=` + categoryId + `&courseId=` + courseId + `&courseName=` + courseName);
}

export function AddTextTrack(courseId, lessonId, file, lang, translate, success, error) {
    const url = `/api/v1/editCourse/${courseId}/lesson/${lessonId}/textTracks?language=${lang}`;
    const data = new FormData();
    data.append('TextTrack', file)
    $.ajax({
        type: "POST",
        url: url,
        async: false,
        processData: false,
        contentType: false,
        data: data,
        headers: AntiforgeryHeader,
        success: function (response) {
            success(response)
        },
        error: function (err) {
            const errorString = err && err.responseJSON ? err.responseJSON.Reason : translate('Sh_AddCourse_ErAdd')
            error(errorString);
        }
    })
}

export function DeleteTextTracks(courseId, activelessonId, language, translate, success, error) {
    $.ajax({
        type: "DELETE",
        async: false,
        url: "/api/v1/editCourse/" + courseId + "/lesson/" + activelessonId + "/textTracks?language=" + language,
        processData: false,
        contentType: false,
        headers: AntiforgeryHeader,
        success: function (data) {
            success(data)
        },
        error: function (err) {
            const errorString = err && err.responseJSON ? err.responseJSON.Reason : translate('ErrorDeleting')
            error(errorString);
        }
    });
}

/** Should be handled at Backend */
export const formatLanguageCode = (languageCode = '') => {
    if (languageCode) {
        languageCode = languageCode.split('-');
        languageCode[0] = languageCode[0].toLowerCase();
        languageCode = languageCode.join('-')
    }
    return languageCode;
}

export const getChildCourseStyles = (className) => {
    const modifiedClass = `&.${className}`
    return ({
        root: {
            [modifiedClass]: {
                backgroundColor: '#40116D',
                color: '#FFF',
                paddingRight: 15,
                paddingLeft: 15,
                borderRight: '1px solid #310A57',
                boxShadow: '5px 0px 18px rgba(0, 0, 0, 0.25)',
                '.ms-Button-label': {
                    opacity: 0.6
                },
            },
            selectors: {
                ':hover': {
                    '.ms-Button-label': {
                        opacity: 1
                    }
                }
            },
            '&.active': {
                backgroundColor: '#4B1D77',
                '.ms-Button-label': {
                    opacity: 1,
                    color: '#FFF'
                }
            },
        }
    })
}
