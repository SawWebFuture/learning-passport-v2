import React from 'react';
import Alert from 'react-s-alert';
import { IconButton } from 'office-ui-fabric-react/lib/Button';
import { formatPhoneNumber, isValidPhoneNumber } from 'react-phone-number-input';
import { AuthenticationIdentityType_Phone, appLanguages } from './constants';
import streamSaver from 'StreamSaver';
import { apiConstants } from './ApiPathConstants';

const { idpType, SuperAdministrator, disableProfileEditForNonSuperAdmin, currentUserContact, DefaultLanguage } = window;

export const noop = () => { };

export function contactString(translate) {
    if (idpType == 1) {
        // Email Id        
        return translate('AuthenticationIdentityType_1');
    }
    else if (idpType == 2) {
        // Phone number           
        return translate('AuthenticationIdentityType_2');
    }
    else if (idpType == 4) {
        // Azure AD
        return translate('AuthenticationIdentityType_4');
    }
    else if (idpType == 6) {
        // Offline
        return translate('AuthenticationIdentityType_6');
    }
}

export function pluralizeString(zeroText, singularText, pluralText, count) {
    if (count == 0) {
        return zeroText;
    }
    else if (count == 1) {
        return singularText;
    }
    else {
        return pluralText;
    }
}

export function contactOnChange(value, context) {
    if (idpType == 0 && value.length > 12) {
        context.setState({
            contact: value.substr(0, 12),
        });

    }
    else if ((idpType == 1 || idpType == 3 || idpType == 4) && value.length > 200) {
        context.setState({
            contact: value.substr(0, 200)
        });
    }
    else if (idpType == 2 && value.length > 20) {
        context.setState({
            contact: value.substr(0, 20)
        });
    }
    else if (idpType == 5 && value.length > 20) {
        context.setState({
            contact: value.substr(0, 20)
        });
    }
}

//// This function format the phone number entered in PhoneInput in the format <countr_code><space><phone_number>
export function getFormattedPhoneNumber(contact, translate) {
    if (isValidPhoneNumber(contact)) {
        var formatedPhone = formatPhoneNumber(contact, 'INTERNATIONAL').split(' ');
        var cc = formatedPhone.shift();
        var phone = formatedPhone.join('');
        var contactNumber = cc + " " + phone;
        return contactNumber;
    }
    else {
        Alert.error(translate('EnterValidPhoneNumber'));
        return null;
    }
}

// adding similar function as above to use with try catch logic.
// [Todo] - move all formatting to use below function.
export const formatPhoneIdentity = (contact) => {
    let formattedContact = formatPhoneNumber(contact, 'INTERNATIONAL').split(' ');
    let countryCode = formattedContact.shift();
    let phoneNumber = formattedContact.join('');
    return `${countryCode} ${phoneNumber}`
}

export function validateIdpContact(contact, isMandatory, translate) {
    if ((idpType == 1 && ((isMandatory && contact.length == 0) || contact.length > 200))) {
        //Email Id or User name
        Alert.error(translate('EnterValidContact'));
        return false;
    }
    else if (idpType == 2 && ((isMandatory && contact.length == 0) || (!/^\+?(\d[\d-. ]+)?(\([\d-. ]+\))?[\d-. ]+\d$/.test(contact)))) {
        //Phone number
        Alert.error(translate('EnterValidPhoneNumber'));
        return false;
    }
    else if (idpType == 4 && ((isMandatory && contact == "") || contact.length > 200 || contact.indexOf('@') < 0)) {
        // Azure AD
        Alert.error(translate('EnterValidEmailId'));
        return false;
    }
    return true;
}
export function _sortItems(items, sortBy, descending = false) {
    let x;
    let y;
    if (descending) {
        return items.sort((a, b) => {
            x = (sortBy == "Name" ? a[sortBy].toLowerCase() : a[sortBy]);
            y = (sortBy == "Name" ? b[sortBy].toLowerCase() : b[sortBy]);
            if (x < y) {
                return 1;
            }
            if (x > y) {
                return -1;
            }
            return 0;
        });
    } else {
        return items.sort((a, b) => {
            x = (sortBy == "Name" ? a[sortBy].toLowerCase() : a[sortBy]);
            y = (sortBy == "Name" ? b[sortBy].toLowerCase() : b[sortBy]);
            if (x < y) {
                return -1;
            }
            if (x > y) {
                return 1;
            }
            return 0;
        });
    }
}
export function adminContactErrorMessage(value, idpType, translate) {
    if (value) {
        value = value.trim();
    }
    if ((idpType == 1 && (!value || value.length > 200))) {
        // Email Id or User name
        return translate('EnterValidContact');
    }
    else if (idpType == 2 && (!value || (!/^\+?(\d[\d-. ]+)?(\([\d-. ]+\))?[\d-. ]+\d$/.test(value)))) {
        // Phone number           
        return translate('EnterValidPhoneNumber');
    } else if (idpType == 4 && (!value || value.indexOf('@') < 0 || value.length > 200)) {
        // Azure AD
        return translate('EnterValidEmailId');
    } else {
        return "";
    }
}
export function setSampleCSV() {
    let sampleCsvPath = '';
    if (idpType == 6)
    {
        return sampleCsvPath = window.csvOffline;
    }
    if (idpType == 2 || idpType == 5) {
        return sampleCsvPath = window.csvPhone;
    }
    else if (idpType == 4) {
        return sampleCsvPath = window.csvEmail;
    }
    else if (idpType == 1) {
        return sampleCsvPath = window.csvContact;
    }
}

export function setGroupUserColumns(context, resource_Contact, resource_Name) {
    const { translate } = context.props;
    context.state.Columns = [
        {
            key: 'column1',
            name: translate('FileType'),
            headerClassName: 'DetailsListExample-header--FileIcon',
            className: 'DetailsListExample-cell--FileIcon',
            iconClassName: 'DetailsListExample-Header-FileTypeIcon',
            iconName: 'Accept',
            isIconOnly: true,
            fieldName: 'Name',
            minWidth: 5,
            maxWidth: 10,
            onRender: (item) => {
                return (
                    <img
                        src={item.iconName}
                        className={'img-circle-rounded'}
                        alt={item.name}
                    />
                );
            }
        },
        {
            key: 'name',
            name: resource_Name,
            fieldName: 'Name',
            minWidth: 50,
            maxWidth: 100,
            isResizable: true,
            data: 'string',
            onColumnClick: context._onColumnClick,
            ariaLabel: 'Operations for value',
            onRender: (item) => {
                return (
                    <div>{item.Name}</div>
                );
            }
        },
        {
            key: 'contact',
            name: resource_Contact,
            fieldName: 'ContactInfo',
            minWidth: 75,
            maxWidth: 100,
            isResizable: true,
            data: 'string',
            onColumnClick: context._onColumnClick,
            ariaLabel: 'Operations for value'
        },
        {
            key: 'delete',
            name: null,
            fieldName: 'delete',
            minWidth: 50,
            maxWidth: 50,
            isResizable: true,
            ariaLabel: 'Operations for value',
            onRender: (item) => {
                return (<div className="ms-textAlignCenter ms-hover-icon">
                    <IconButton iconProps={{ iconName: 'UserRemove' }} title={translate('RemoveUser')} ariaLabel={translate('RemoveUser')} onClick={() => context.Deleteuser(item)} /> </div>
                );
            }
        },
    ];
}

export function setGroupAdminColumns(context, resource_Contact, resource_Name, resource_RemoveAdmin) {

    context.state.AdminColumns = [
        {
            key: 'Name',
            name: resource_Name,
            fieldName: 'Name',
            minWidth: 75,
            maxWidth: 100,
            isResizable: true,
            isSorted: true,
            isSortedDescending: false,
            data: 'string',
            onColumnClick: context._onAdminGridColumnClick,
            ariaLabel: 'Operations for name'
        },
        {
            key: 'contact',
            name: resource_Contact,
            fieldName: 'ContactInfo',
            minWidth: 75,
            maxWidth: 100,
            isResizable: true,
            data: 'number',
            onColumnClick: context._onAdminGridColumnClick,
            ariaLabel: 'Operations for value'
        },
        {
            key: 'delete',
            name: null,
            fieldName: 'delete',
            minWidth: 50,
            maxWidth: 100,
            isResizable: true,
            ariaLabel: 'Operations for value',
            onRender: (item) => {
                const disableDeleteIcon = currentUserContact === item.ContactInfo;
                return (<div className="ms-textAlignCenter ms-hover-icon">
                    <IconButton disabled={disableDeleteIcon}  iconProps={{ iconName: 'UserRemove' }} title={disableDeleteIcon ? context.props.translate("SelfAdminRemoveInfo") : resource_RemoveAdmin} ariaLabel={resource_RemoveAdmin} onClick={() => context.DeleteAdminFromGroup(item)} />
                </div>

                );
            }
        },
    ];
}

export function GetWebpUrlForImage(url) {
    var webpUrl = "";
    if (url) {
        var extensionIndex = url.lastIndexOf('.');
        let tokenStartIndex = url.lastIndexOf('?');
        var webpExtension = "_webp.webp";
        webpUrl = url.substring(0, extensionIndex) + webpExtension;

        if(tokenStartIndex !== -1){
            webpUrl += url.substring(tokenStartIndex);
        }
    }
    return webpUrl;
}

export function formatElapsedTime(fromDate) {
    return fromDate ? window.formatElapsedTime(fromDate.replace('T', ' ')) : fromDate;
}

// It will return how many hours ago started the update scheduled job[i.e, start of the day] from current time.
export function getScheduledJobTimeLocale() {
    return moment.utc().startOf('Day').local().fromNow();
}

//To validate the maximum upload size of 100mb for word and powerpoint, 5MB for excel files
export function IsValidFileSize(self) {
    var fileRef = self.state.files[0];
    var fileExtension = fileRef.name.split('.').pop().toLowerCase();
    if (fileExtension == "ppt" || fileExtension == "pptx" || fileExtension == "doc" || fileExtension == "docx") {
        var fileSize = fileRef.size;
        return (fileSize > window.MaxFileSizeInBytes)

    } else if (fileExtension == "xls" || fileExtension == "xlsx") {
        var fileSize = fileRef.size;
        return (fileSize > window.MaxFileSizeExcelInBytes)
    }
    else
        return false;
}

export function DownloadReportsFromURL(url_generating_pdf, callback = noop, errorCallback = noop) {
    const reqHeaders = new Headers();
    reqHeaders.append("Accept", "text/csv; charset=utf-8");
    reqHeaders.append(window.AntiforgeryHeaderName, window.Antiforgerytoken);
    fetch(url_generating_pdf, {
        method: 'GET',
        headers: reqHeaders
    }).then(response => {
        if (!response.ok) {
            throw ex;
        }
        callback();
        var fileName = response.headers.get('content-disposition').split("filename*=UTF-8''")[0].split(';')[1].split('=')[1];
        if (response.headers.get('content-disposition').split("filename*=UTF-8''")[1]) {
            fileName = response.headers.get('content-disposition').split("filename*=UTF-8''")[1].split(';')[0];
        }
        const readableStream = response.body;
        const fileStream = streamSaver.createWriteStream(fileName);
        if (window.WritableStream && readableStream.pipeTo) {
            return readableStream.pipeTo(fileStream);
        }
        window.writer = fileStream.getWriter();
        const reader = response.body.getReader();
        const pump = () => reader.Reader()
            .then(response => response.Dones
                ? writer.close()
                : writer.write(res.value).then(pump))
        pump();
    }).catch(ex => {
        errorCallback();
    }
    );
}

export function downloadSelectedUsersList(
  payload,
  selectedOrgId,
  callback = noop,
  errorCallback = noop
) {
  const reqHeaders = new Headers();
  reqHeaders.append("Accept", "text/csv; charset=utf-8");
  reqHeaders.append("Content-Type", "application/json");
  reqHeaders.append(window.AntiforgeryHeaderName, window.Antiforgerytoken);
  fetch(apiConstants.downloadSelectedUsersList(selectedOrgId), {
    method: "POST",
    headers: reqHeaders,
    body: JSON.stringify(payload),
  })
    .then((response) => {
      if (!response.ok) {
        throw ex;
      }
      callback();
      var fileName = response.headers
        .get("content-disposition")
        .split("filename*=UTF-8''")[0]
        .split(";")[1]
        .split("=")[1];
      if (
        response.headers
          .get("content-disposition")
          .split("filename*=UTF-8''")[1]
      ) {
        fileName = response.headers
          .get("content-disposition")
          .split("filename*=UTF-8''")[1]
          .split(";")[0];
      }
      const readableStream = response.body;
      const fileStream = streamSaver.createWriteStream(fileName);
      if (window.WritableStream && readableStream.pipeTo) {
        return readableStream.pipeTo(fileStream);
      }
      window.writer = fileStream.getWriter();
      const reader = response.body.getReader();
      const pump = () =>
        reader
          .Reader()
          .then((response) =>
            response.Dones ? writer.close() : writer.write(res.value).then(pump)
          );
      pump();
    })
    .catch((ex) => {
      errorCallback();
    });
}

export function randomString(length) {
    var result = '';
    var characters = 'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
    var charactersLength = characters.length;
    for (var i = 0; i < length; i++) {
        result += characters.charAt(Math.floor(Math.random() * charactersLength));
    }
    return result;
}

export const getFormattedResource = (value, params) => {
    return value.replace(/{(\d+)}/g, (match, number) => {
        return typeof params[number] != 'undefined' ? params[number] : match;
    });
}

function getRadianAngle(degreeValue) {
    return (degreeValue * Math.PI) / 180;
}

const createImage = url =>
    new Promise((resolve, reject) => {
        const image = new Image();
        image.addEventListener('load', () => resolve(image));
        image.addEventListener('error', error => reject(error));
        image.src = url;
    });

export async function getCroppedImg(imageSrc, imageFileObject, pixelCrop, rotation = 0) {
    const image = await createImage(imageSrc);
    const canvas = document.createElement('canvas');
    const ctx = canvas.getContext('2d');

    const maxSize = Math.max(image.width, image.height);
    const safeArea = 2 * ((maxSize / 2) * Math.sqrt(2));

    // set each dimensions to double largest dimension to allow for a safe area for the
    // image to rotate in without being clipped by canvas context
    canvas.width = safeArea;
    canvas.height = safeArea;

    // translate canvas context to a central location on image to allow rotating around the center.
    ctx.translate(safeArea / 2, safeArea / 2);
    ctx.rotate(getRadianAngle(rotation));
    ctx.translate(-safeArea / 2, -safeArea / 2);

    // draw rotated image and store data.
    ctx.drawImage(
        image,
        safeArea / 2 - image.width * 0.5,
        safeArea / 2 - image.height * 0.5
    );
    const data = ctx.getImageData(0, 0, safeArea, safeArea);

    // set canvas width to final desired crop size - this will clear existing context
    canvas.width = pixelCrop.width;
    canvas.height = pixelCrop.height;

    // paste generated rotate image with correct offsets for x,y crop values.
    ctx.putImageData(
        data,
        Math.round(0 - safeArea / 2 + image.width * 0.5 - pixelCrop.x),
        Math.round(0 - safeArea / 2 + image.height * 0.5 - pixelCrop.y)
    );

    return new Promise(resolve => {
        canvas.toBlob(blob => {
            let file = new File([blob], imageFileObject.name, { type: imageFileObject.type });
            file.preview = URL.createObjectURL(file);
            resolve(file);
        }, imageFileObject.type)
    });
}

export function isNullorWhitespace(text) {

    if (text == null) {
        return true;
    }

    if (text.trim() == "") {
        return true;
    }

    return false;
}

export function SetLangInHtml(code) {
    document.getElementsByTagName('html')[0].setAttribute('lang', code);
}

export const processContact = (contact, translate) => {
    let trimmedVal = contact ? contact.trim() : '';
    if (window.idpType == AuthenticationIdentityType_Phone) {
        let contactNumber = getFormattedPhoneNumber(trimmedVal, translate);
        if (contactNumber == null) {
            return;
        }
        trimmedVal = contactNumber;
    }
    return trimmedVal;
}

export const getTextFieldErrorMessage = (value, errorMessage) => {
    if (!value || !value.trim()) {
        return errorMessage;
    }
    return '';
}

/**
 * 
 * @param {*} string 
 * @returns - Captialized string
 */
export const capitalizeString = (string) => string.charAt(0).toUpperCase() + string.slice(1);

export const canEditProfile = SuperAdministrator === 'True' || !disableProfileEditForNonSuperAdmin;

export const getProfileViewEditIconProps = () => {
    if (!canEditProfile) {
        return { icon: 'View', title: 'ViewProfile', ariaLabel: 'View profile' };
    }
    return { icon: 'Edit', title: 'EditProfile', ariaLabel: 'Edit profile' };
};

/**
 * 
 * @param {*} languagesSupported 
 * @returns - returns formatted languages supported
 */
export const FilterLanguages = (languagesSupported, languageCookie) => {
    const languagesEnabled = languagesSupported.split(';');
    return languagesEnabled.map((item) => ({ ...appLanguages[item], key: appLanguages[item].code, text: appLanguages[item].displayNativeName, disabled: appLanguages[item].code === languageCookie, ariaLabel: appLanguages[item].displayEnglishName }));
};

/**
 * 
 * @param {*} language 
 * @returns - translations for the language
 */
export const getTranslationData = (language) => {
    let translations = null;
    const englishLangCode = appLanguages[DefaultLanguage].code;
    try {
        translations = require(`../../localizedFiles/resource/GlobalResource${((language === DefaultLanguage) || (language === englishLangCode)) ? '' : `.${language}`}.json`);
    }
    catch (e) {
        translations = require('../../localizedFiles/resource/GlobalResource.json');
    }
    SetLangInHtml(language);
    return translations;
};

/**
 * 
 * @returns - language code from cookie
 */
export const getLanguageCookie = () => {
    const name = '_culture';
    let cookie = document.cookie;
    let result = '';
    cookie = document.cookie;
    const culture = cookie.split(';').filter(item => item.indexOf(name) > -1);
    if (culture[0]) {
        result = culture[0].split('=')[1];
        return result || '';
    }
    return result;
};

/**
 * 
 * @param {*} currentLang 
 * @param {*} days 
 * @param {*} path 
 */
export const setLanguageCookie = (currentLang, days, path = '/') => {
    var expires = '';
    if (days) {
        var date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        expires = "; expires=" + date.toUTCString();
    }
    document.cookie = '_culture=' + (currentLang || '') + expires + '; path=' + path;
};

export const getUpdatedItemsAndColumnsAfterSort = (items, columns, column) => {
    let newItems = items.slice();
    const newColumns = columns.slice();
    const currColumn = newColumns.filter((currCol) => {
        return column.key === currCol.key;
    })[0];
    newColumns.forEach((newCol) => {
        if (newCol === currColumn) {
            currColumn.isSortedDescending = !currColumn.isSortedDescending;
            currColumn.isSorted = true;
        } else {
            newCol.isSorted = false;
            newCol.isSortedDescending = true;
        }
    });

    newItems = _sortItems(newItems, currColumn.fieldName, currColumn.isSortedDescending);
    return [newItems, newColumns];
}

export const parseImageURL = (url) => {
    var sizes = Object.keys(window.profilePictureImageSizes);
    return sizes.reduce(function (acc, curr) {
        var extentionIndex = url.lastIndexOf('.');
        let tokenStartIndex = url.indexOf('?');
        var fileName = url.slice(0, extentionIndex);
        var extension = url.slice(extentionIndex + 1, url.length);
        if (curr === 'default') {
            acc[curr] = url;
        } else {
            fileName = fileName + '_' + curr;
            if (curr === 'webp') {
                extension = 'webp';
            }
            acc[curr] = fileName + '.' + extension;

            acc[curr] = decodeURI(acc[curr]);
            acc[curr] = encodeURI(acc[curr]);

            if (tokenStartIndex !== -1) {
                acc[curr] += url.substring(tokenStartIndex);
            }

        }
        return acc;
    }, {});
}

export const getMslearnTooltip = (translate) => <div>{translate("AnalyticsDisableText", { 0: <a href="https://docs.microsoft.com/" target="_blank">mslearn</a> })}</div>;

/**
 * returns true/false if value matches expression that accepts 
 * a minimum of 4 characters
 * */
export const isValidPassword = (value) => {
    const expr = new RegExp(/^.{4,}$/);
    return expr.test(value);
}

/**
 * To clean non UTF-8 values
 */
export const cleanString = (input = "") => {
    let output = "";
    for (let i=0; i<input.length; i++) {
        if (input.charCodeAt(i) <= 127) {
            output += input.charAt(i);
        }
    }
    return output;
}

/**
 * Format datetime format to more readable format 
 */
export const formatDateFromDateTime = (datetimestring) => {
    const date = new Date(datetimestring);
  
    const options = {
      year: "numeric",
      month: "short",
      day: "numeric",
      hour: "numeric",
      minute: "numeric",
      hour12: true,
      timeZone: Intl.DateTimeFormat().resolvedOptions().timeZone,
    };
  
    const formattedDate = date.toLocaleString(undefined, options);
  
    return formattedDate;
  }
  