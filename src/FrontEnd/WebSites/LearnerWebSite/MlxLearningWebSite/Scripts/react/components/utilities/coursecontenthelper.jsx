import Alert from 'react-s-alert';
import { trackException } from './AppInsighthelper.jsx';
import { ErrorInvalidHTMLZip, ErrorFileExtensionNotSupported } from '../common/ErrorConstans.jsx';
import { randomString } from './commonhelper.jsx'
import { uploadToBlobUrl } from "./ApiPathConstants.jsx";
import * as constants from './constants.jsx';
import { toastHelper, toastType } from './toastHelper.jsx';
const { BlobServiceClient } = require('@azure/storage-blob');

const {
    CourseMap
} = window;
const INTERVAL_INCREMENT = .01;
var xhr;

export function ResetState(self, refreshcontent) {
    self.setState({
        refreshcontent: refreshcontent,
        percentComplete: 0,
        isProcessing: false,
        hideprogress: true,
        files: [],
        csvfiles: [],
        showAddCard: false,
        activelessonId: 0,
        showEditCard: false,
        activecourseItem: '',
        activekcId: -1,
        activequizItem: '',
        showQuizCard: false,
        showExamCard: false,
        showEditQuizCard: false,
        questions: [],
        lessonTitle: '',
        externalText: '',
        contenturl: '',
        quiztitle: '',
        disablesavebutton: true,
        progressValue: 50,
        answerBlanks: []
    });
    self.selectedlessonId = 0;
    clearInterval(self.interval);
    clearInterval(self.timeinterval);
    $("#videoUploadProgressHeader").html('');
    $("#videoUploadProgressHeader").addClass('hide');
    if (xhr && xhr != null) {
        xhr.abort();
    }
}

function GetParamValue(param, externalurl) {
    var value = "";
    param = param.replace(/[\[]/, "\\\[").replace(/[\]]/, "\\\]");
    var regex = new RegExp("[\\?&]" + param + "=([^&#]*)");
    var results = regex.exec(externalurl);

    if (results) {
        value = decodeURIComponent(results[1].replace(/\+/g, " "));
    }

    return value;
}

function GetFormattedYoutubeLink(externalUrl) {
    var youtubeEmbedUrl = "https://www.youtube.com/embed/";
    if (externalUrl.search(/youtube.com/i) != -1 && externalUrl.search(/watch[?]v=/i) != -1) {
        var videoguid = GetParamValue("v", externalUrl);
        if (videoguid != null && videoguid != 'undefined' && $.trim(videoguid) != '') {
            return youtubeEmbedUrl + videoguid + '?autoplay=1&modestbranding=1&rel=0';
        }
        else {
            externalUrl;
        }
    }
    else {
        externalUrl;
    }
    return externalUrl;
}

function AddCourseItem(courseId, ItemType, lessonType, fileExtension, contentUrl, downloadUrl, thumbnailUrl, activelessonId, additionalInfo, sourceMedialUrl, self) {
    const { translate } = self.props;
    var dataString, methodName;
    var lessontitle = $.trim(self.txtLessonName.current.props.value);
    var externallink = "";
    if (self.state.externalText) {
        externallink = $.trim(self.state.externalText);
    }
    if (externallink != null && externallink != 'undefined' && externallink != "") {
        var formattedurl = GetFormattedYoutubeLink(externallink);
        contentUrl = formattedurl;
        downloadUrl = formattedurl;
        lessonType = window.externalLinkLessonType;
        fileExtension = window.externalLinkLessonType;
        thumbnailUrl = "";
    }
    else if (lessonType == window.externalLinkLessonType && (externallink == null || externallink == 'undefined' || $.trim(externallink) == "")) {
        contentUrl = "";
        downloadUrl = "";
        lessonType = "Unknown";
        fileExtension = "";
        thumbnailUrl = "";
    }

    if ($.trim(lessontitle) != "") {
        if (ItemType == window.Lesson) {
            dataString = JSON.stringify({
                Id: activelessonId,
                Title: lessontitle,
                Description: "",
                Url: contentUrl,
                DownloadUrl: downloadUrl,
                ThumbnailUrl: thumbnailUrl,
                LessonType: lessonType,
                FileExtension: fileExtension,
                Tags: self.tags,
                DisplayOrder: 0,
                Metadata: additionalInfo,
                OriginalMediaBlobUrl: sourceMedialUrl
            });
            methodName = "Lesson";
        }

        $.ajax({
            type: "POST",
            url: "/api/v1/EditCourse/" + courseId + "/" + methodName,
            contentType: 'application/json',
            dataType: 'json',
            data: dataString,
            async: false,
            headers: window.AntiforgeryHeader,
            success: function (postResult) {
                if (methodName == "Lesson") {
                    var lessonId = window.LessonIdPrefix + parseInt(postResult);
                    self.props.UpdateComponentState(self.props.state);
                }
            },
            error: function (err) {
                trackException(err, 'AddCourseItem');
                Alert.error(translate('ErrorCourseSaving', { 0: translate(CourseMap) }));
                self.setState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
                self.UpdatePublishButtonStatus();
            }
        });
    }
}

export function OnContentUploadClicked(courseId, fileRef, activelessonId, courseitem, self) {
    const { translate } = self.props;
    let lessonType = "Unknown", fileExtension="", contentUrl = "", downloadUrl = "", thumbnailUrl = "", externallink = "", additionalInfo = "", sourceMedialUrl = "";

    if ($.trim(self.txtLessonName.current.props.value) == "") {
        $("#txtLessonName").focus();
        return;
    }

    if (self.txtExternalLink.current) {
        externallink = self.txtExternalLink.current.props.value;
    }

    if (!self.state.showEditCard && $.trim(externallink) == "" && self.state.files.length === 0) {
        $(".coursecontenterrormsg").removeClass("hide");
        return;
    }

    self.setState({ disablesavebutton: true });
    self.props.disablepublishbutton(true);
    var fileUploadPercentage = 100;
    if (fileRef) {
        fileExtension = fileRef.name.split('.').pop().toLowerCase();
        
        if (fileExtension && $.inArray("." + fileExtension, window.uploadVideofileformats) != -1) {
            lessonType = window.videoLessonType;
        }
        else if (fileExtension && $.inArray("." + fileExtension, window.uploadAudiofileformats) != -1) {
            lessonType = window.audioLessonType;
        }
        else if (fileExtension && $.inArray("." + fileExtension, window.uploadHTMLFileFormats) != -1) {
            lessonType = window.htmlLessonType;
        }
        else {
            lessonType = constants.FileExtensionLessonType[fileExtension];
            if(!lessonType){
                lessonType = "Unknown";
            }
        }
    }

    var uploadPendingCount = 0, abort = false;
    var currentUploads = {};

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
                percentComplete: uploadPercentage * INTERVAL_INCREMENT,
                isProcessing: false,
                percentCompleteDescription: `uploadPercentage ${translate('UploadPercentCompleted')}`
            });
        }
    }

    function uploadComplete(data, auxType) {
        if (abort == true || (data && data.target && (data.target.status != 200 || (data.target.responseURL && data.target.responseURL.indexOf('Error.html') != -1)))) {
            self.setState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
            self.UpdatePublishButtonStatus();
            if (auxType === 'scormLesson') {
                try {
                    let resObj = JSON.parse(data.target.response);
                    // to-do - Scorm error messages are in English, will have to be localized
                    toastHelper(resObj ? resObj.ErrorMessage : translate('CourseContentUploadFailed'), toastType.error);
                } catch (err) {
                    toastHelper(translate('CourseContentUploadFailed'), toastType.error);
                }
            }
            else {
              toastHelper(translate('CourseContentUploadFailed'), toastType.error);
            }
            return;
        }
        if (data && data.target && data.target.response == ErrorInvalidHTMLZip.code) {
            self.setState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
            self.UpdatePublishButtonStatus();
            Alert.error(translate('CourseHTMLContentUploadFailed'));
            return;
        }
        else if (data && data.target && data.target.response === ErrorFileExtensionNotSupported.code) {
            self.setState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
            self.UpdatePublishButtonStatus();
            Alert.error(translate('ErrorFileExtensionNotSupported'));
            return;
        }

        uploadPendingCount--;
        if (data) {
            var result = JSON.parse(data.target.response);
            switch (auxType) {
                case "lesson":
                    contentUrl = result.Url;
                    downloadUrl = result.DownloadUrl;
                    thumbnailUrl = result.ThumbnailUrl;
                    sourceMedialUrl = result.OriginalMediaBlobUrl ?? null;
                    break;
                case "scormLesson":
                    contentUrl = result.Url;
                    downloadUrl = result.DownloadUrl;
                    thumbnailUrl = result.ThumbnailUrl;
                    additionalInfo = result.AdditionalInfo;
                    lessonType = constants.scormLessonType;
                    fileExtension = ".zip";
                    break;
                default:
                    break;
            }
        }
        else if (courseitem != "" && activelessonId > 0) {
            contentUrl = courseitem.Data.Url;
            downloadUrl = courseitem.Data.DownloadUrl;
            thumbnailUrl = courseitem.Data.ThumbnailUrl;
            lessonType = courseitem.Data.LessonType;
            fileExtension = courseitem.Data.FileExtension;
        }

        if (uploadPendingCount == 0) {
            AddCourseItem(courseId, window.Lesson, lessonType, fileExtension, contentUrl, downloadUrl, thumbnailUrl, activelessonId, additionalInfo, sourceMedialUrl, self);
        }
    }

    function uploadFailed(err, auxType) {
        abort = true;
        self.setState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
        self.UpdatePublishButtonStatus();
        if (auxType === 'scormLesson') {
          let resObj = JSON.parse(err.target.response);
          // to-do - Scorm error messages are in English, will have to be localized
          toastHelper(resObj ? resObj.ErrorMessage: translate('CourseContentUploadFailed'), toastType.error);
        }
        else {
            toastHelper(translate('CourseContentUploadFailed'), toastType.error);
        }
    }

    function uploadCanceled() {
        abort = true;
        self.setState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
        self.UpdatePublishButtonStatus();
        //Alert.error(translate('CourseContentUploadFailed'));
    }

    function processUploadedFile(fileName, auxType) {
        var body = new FormData();
        body.append('fileName', fileName);
        body.append("courseId", courseId);
        body.append("uploadType", auxType);
        var xhr = new XMLHttpRequest();
        xhr.upload.addEventListener("progress", uploadProgress, false);
        xhr.addEventListener("load", function (data) {
            uploadComplete(data, auxType)
        }, false);
        xhr.addEventListener("error", function (data) {
            uploadFailed(data, auxType)
        }, false);
        var endpoint = uploadToBlobUrl;
        xhr.addEventListener("abort", uploadCanceled, false);
        xhr.open("POST", endpoint);
        xhr.setRequestHeader(window.AntiforgeryHeaderName, window.Antiforgerytoken);
        xhr.send(body);
    }

    function uploadFile(auxType) {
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
                            self.setState({
                                percentComplete: (ev.loadedBytes / fileRef.size * 100 * INTERVAL_INCREMENT),
                                isProcessing: false,
                                percentCompleteDescription: `${(ev.loadedBytes / fileRef.size * 100 * INTERVAL_INCREMENT)} ${translate('UploadPercentCompleted')}`
                            });
                        },
                        blobHTTPHeaders: { blobContentType: fileRef.type }
                    }).then(response => {
                        if (response.errorCode != null) {
                            trackException(response.errorCode, 'uploadFailed');
                            toastHelper(translate('CourseContentUploadFailed'),toastType.error)
                        }
                        else {
                            processUploadedFile(randomFileName, auxType);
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
        uploadPendingCount++;
        if (self.state.isSCORMZipFile) {
            uploadFile("scormLesson");
        }
        else {
            uploadFile("lesson");
        }
    }
    else {
        uploadPendingCount++;
        uploadComplete(null, null);
    }
};

export function IsWebUrlValid(userInput, translate) {
    var res = userInput.match(/^(https:\/\/www\.|https:\/\/)[a-zA-Z0-9]+([\-\.]{1}[a-zA-Z0-9]+)*\.[a-zA-Z]{2,5}(:[0-9]{1,5})?(\/.*)?$/);
    if (res == null) {
        toastHelper(translate('WebUrl_Error'), toastType.error);
        return false;
    }
    else
        return true;
}

export function videoEncodeStatus(self, courseId, showprogress) {

    UpdateVideoEncodeUI(self, courseId, showprogress);

    if (showprogress) {
        self.interval = setInterval(() => {
            UpdateVideoEncodeUI(self, courseId, showprogress);
        }, self.timeintervalperiod);
    }
    else {
        self.timeinterval = setInterval(() => {
            UpdateVideoEncodeUI(self, courseId, showprogress);
        }, self.timeintervalperiod);
    }
}


/**
 *  These values are defined in the Backend. See ActiveMediaJobEncodingStatus.cs
 *  - QUEUED - The creation of the encoding job has been queued, but there is no instance yet.
 *  - RUNNING - The encoding job is running.
 *  - FINISHED - The encoding job has finished successfully.
 *  - ERROR - The encoding job has failed and reached the retry limit.
 *  - PENDING_RETRY - The encoding job has failed but has not reached the retry limit.
 */
var jobStateArray = ["QUEUED", "PENDING_RETRY", "RUNNING"];
var errjobStateArray = ["ERROR"];
var successjobStateArray = ["FINISHED"];

export function UpdateVideoEncodeUI(self, courseId, showprogress) {
    const { translate } = self.props;
    $.ajax({
        url: "/api/v1/EditCourse/" + courseId + "/uploadsprogress",
        type: 'GET',
        dataType: 'json',
        headers: window.AntiforgeryHeader,
        success: function (LessonStatuses) {
            var disablePolling = true;
            if (LessonStatuses && LessonStatuses.length > 0) {
                $.map(LessonStatuses, function (LessonStatus) {
                    if (showprogress || LessonStatus.LessonId != self.selectedlessonId) {
                        if ($.inArray(LessonStatus.EncodingStatus, errjobStateArray) != -1 || $.inArray(LessonStatus.ThumbnailStatus, errjobStateArray) != -1) {
                            if (showprogress && LessonStatus.LessonId == self.selectedlessonId) {
                                DisplayHeaderMessage(translate('ErrorVideoUpload'))
                                self.setState({
                                    percentComplete: 0,
                                    isProcessing: false,
                                    hideprogress: true,
                                    disablesavebutton: false
                                });
                                self.UpdatePublishButtonStatus();
                            }
                            else {
                                self.setState({
                                    spinnerFlag: {
                                        ...self.state.spinnerFlag,
                                        [LessonStatus.LessonId]: false
                                    }
                                });
                            }
                        }
                        else if ($.inArray(LessonStatus.EncodingStatus, jobStateArray) != -1 || $.inArray(LessonStatus.ThumbnailStatus, jobStateArray) != -1) {
                            disablePolling = false;
                            var uploadPercentage = LessonStatus.EncodingProgress;
                            self.props.disablepublishbutton(true);
                            if (showprogress && LessonStatus.LessonId == self.selectedlessonId) {
                                self.setState({
                                    percentComplete: Math.floor(uploadPercentage) * INTERVAL_INCREMENT,
                                    isProcessing: true,
                                    percentCompleteDescription: `${Math.floor(uploadPercentage)} ${translate('UploadPercentCompleted')}`
                                });
                                DisplayHeaderMessage(translate('VideoUploadInProgress'))
                            }
                            else {
                                $(".lessonId" + LessonStatus.LessonId).html(Math.floor(uploadPercentage) + '%');
                                self.setState({
                                    spinnerFlag: {
                                        ...self.state.spinnerFlag,
                                        [LessonStatus.LessonId]: true
                                    }
                                });
                            }
                        }
                        else if ($.inArray(LessonStatus.EncodingStatus, successjobStateArray) != -1 && $.inArray(LessonStatus.ThumbnailStatus, successjobStateArray) != -1) {

                            if (showprogress && LessonStatus.LessonId == self.selectedlessonId) {
                                self.setState({
                                    percentComplete: 1,
                                    isProcessing: false,
                                    percentCompleteDescription: `100 ${translate('UploadPercentCompleted')}`
                                });
                                setTimeout(function () { return true; }, 2000);
                            }

                            if (self.state.spinnerFlag[LessonStatus.LessonId]) {
                                $(".lessonId" + LessonStatus.LessonId).html('100%');
                                self.setState({
                                    spinnerFlag: {
                                        ...self.state.spinnerFlag,
                                        [LessonStatus.LessonId]: false
                                    }
                                });
                                self.props.UpdateComponentState(self.props.state);
                            }
                        }
                    }
                });
            }
            if (disablePolling) {
                clearInterval(self.timeinterval);
            }
        },
        error: function (xhr, textStatus, error) {
            trackException(error, 'UpdateVideoEncodeUI');
            Alert.error(translate('SomethingWentWrong'));
            if (showprogress) {
                clearInterval(self.interval);
                self.setState({ disablesavebutton: false, hideprogress: true, percentComplete: 0, isProcessing: false });
                self.UpdatePublishButtonStatus();
            }
            else {
                clearInterval(self.timeinterval);
            }
        }
    });
}

function DisplayHeaderMessage(message) {
    $("#videoUploadProgressHeader").html(message);
    $("#videoUploadProgressHeader").removeClass('hide');
}

export function RemoveCourseItem(courseId, courseItemId, title) {
    $.ajax({
        type: "DELETE",
        async: false,
        url: "/api/v1/EditCourse/" + courseId + "/CourseItem",
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify({ courseItemId: courseItemId, title: title }),
        headers: window.AntiforgeryHeader,
        success: function (postResult) {

        },
        error: function (err) {
            trackException(err, 'RemoveCourseItem');
        }
    });
};

export function ChangeItemsOrder(courseId, activityIds, self) {
    var courseItemIdsCsv = activityIds.join(',');
    $.ajax({
        url: "/api/v1/EditCourse/" + courseId + "/ItemsOrder",
        contentType: 'application/json',
        dataType: 'json',
        data: JSON.stringify({
            courseItemIdsCsv: courseItemIdsCsv,
        }),
        type: 'PUT',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {

        },
        error: function (xhr, textStatus, error) {
            trackException(error, 'ChangeItemsOrder');
            Alert.error(xhr.responseText);
        }
    });
}

