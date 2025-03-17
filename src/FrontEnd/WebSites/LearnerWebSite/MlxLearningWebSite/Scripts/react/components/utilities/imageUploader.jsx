import Alert from "react-s-alert";
import { uploadToBlobUrl } from "../utilities/ApiPathConstants.jsx";
import { AppConfig } from "./constants.jsx";

const validFileTypeList = AppConfig.acceptedQuizImageTypes;
var contentEndpointPlaceholder = window.contentEndpointPlaceholder;
var blobManifestApiPath = window.blobManifestApiPath;

export function uploadImage (file, translate) {
    return new Promise((resolve, reject) => {               
        if (!file || !validFileTypeList.includes(file.type)) {            
            Alert.error(translate('ErrorUnsupportedQuestionImageFileExtension'));
            reject(translate('ErrorUnsupportedQuestionImageFileExtension'));
            return;
        }
        if (!file || Math.round((file.size / 1024)) > AppConfig.maxSize) {
            Alert.error(translate('ErrorQuestionImageFileSizeExceeded'));
            reject(translate('ErrorQuestionImageFileSizeExceeded'));
        }
        let data = new FormData();
        data.append("file", file);
        data.append("courseId", "");
        data.append("entityType", "College");
        data.append("uploadType", "image");
        let xhr = new XMLHttpRequest();
        xhr.open("POST", uploadToBlobUrl, false);
        xhr.setRequestHeader(window.AntiforgeryHeaderName, window.Antiforgerytoken);
        xhr.send(data);
        const imageUrl = JSON.parse(xhr.responseText).Url.replace(contentEndpointPlaceholder, blobManifestApiPath);
        resolve(imageUrl);
    });
}

export function optionImageUploader(file) {
    let data = new FormData();    
    data.append("file", file);
    data.append("courseId", "");
    data.append("entityType", "College");
    data.append("uploadType", "image");
    let xhr = new XMLHttpRequest();
    xhr.open("POST", uploadToBlobUrl, false);
    xhr.setRequestHeader(window.AntiforgeryHeaderName, window.Antiforgerytoken);
    xhr.send(data);
    const imageUrl = JSON.parse(xhr.responseText).Url;
    return imageUrl;
}