import Alert from 'react-s-alert';
import { trackException } from './AppInsighthelper';
import { uploadFile } from '../utilities/commonContentHelper'
import { toastHelper, toastType } from './toastHelper';
import { ProfileFieldTypes, userActions } from '../utilities/constants';
import { apiConstants } from './ApiPathConstants';
import { addTrackingIdForUserAction } from './AsyncWebJobHelper.js';

const Entities = require('html-entities').XmlEntities;
const entities = new Entities();

const { LanguagesSupported, isMultiOrgDeployment } = window;

export function GeneralUpdatePrivacyTerms(self, privURL,whiteList, restrictedGroup, languagesEnabled, organizationId,showToaster=true) {
  var uploadFiles = new FormData();
 
  var OrganizationSetting  = {
      OrganizationId: self.state.OrgData.OrganizationId,
      Idp: self.state.OrgData.Idp,
      OrganizationCode: self.state.OrgData.OrganizationCode,
      OrganizationSetting: {
        ...self.state.OrgData.OrganizationSetting,
        AppTitle: self.txtPortalNameRef.current.props.value,
        PrivacyTerms: privURL,
        LanguagesEnabled: languagesEnabled,
        Whitelist:whiteList,
        RestrictedGroup:restrictedGroup
      },

  };
  uploadFiles.append("orgData", JSON.stringify(OrganizationSetting));
  $.ajax({
    type: "PUT",
    async: false,
    url: "/api/v1/organization/" + (isMultiOrgDeployment?organizationId: window.defaultOrganizationId) + "/config",
    processData: false,
    contentType: false,
    data: uploadFiles,
    headers: window.AntiforgeryHeader,
    success: function (data) {
      self.setState({ refreshcontent: true, disabled: true, bannerTitle: '', footerText: '', logo: [], banner: [], mobileBannerTitle: '', mobileAppName: '' });
      if(showToaster)
      Alert.success(self.props.translate('SettingsUpdatedSuccessfully'));
    },
    error: function (jqXHR, textStatus, errorThrown) {
      trackException(errorThrown, 'GeneralUpdatePrivacyTerms');
      if(showToaster)
      Alert.error(self.props.translate('SettingsUpdateError'));
    }
  });
}

export function UpdateOrganizationConfig(logo, banner, mobileLogo, self, organizationId,payload) {
  var uploadFiles = new FormData();
  if (logo != null)
    uploadFiles.append("logoImg", logo);
  if (banner != null)
    uploadFiles.append("bannerBkImg", banner);
  if (mobileLogo != null)
    uploadFiles.append("mobileLogoImg", mobileLogo);
  uploadFiles.append("orgData", JSON.stringify(payload));
  $.ajax({
    type: "PUT",
    async: false,
    url: `/api/v1/organization/${isMultiOrgDeployment?organizationId: window.defaultOrganizationId}/config`,
    processData: false,
    contentType: false,
    data: uploadFiles,
    headers: window.AntiforgeryHeader,
    success: function (data) {
      self.setState({ refreshcontent: true, disabled: true, bannerTitle: '', footerText: '', logo: [], banner: [], showBuildInstruction: true });
      Alert.success(self.props.translate('SettingsUpdatedSuccessfully'));
    },
    error: function (jqXHR, textStatus, errorThrown) {
      trackException(errorThrown, 'UpdateOrganizationConfig');
      Alert.error(self.props.translate('SettingsUpdateError'));
    }
  });
}

export const getGlobalDefaultSettings = (translate, callback) => {
  const requestHeaders = {
    method: "GET",
    headers: window.AntiforgeryHeader,
  };
  fetch(`/api/v1/globalSettings `, requestHeaders)
    .then((res) => {
      if (!res.ok) {
        return res.json().then((error) => {
          throw error;
        });
      }
      return res.status !== 204 ? res.json() : {};
    })
    .then((response) => {
      callback(response);
    })
    .catch((error) => {
      toastHelper(translate("SettingsLoadError"), toastType.error);
    });
};

export const updateGlobalDefaultSettings = (configData,translate,showToaster=true) => {
  $.ajax({
    url: "/api/v1/globalSettings",
    type: "PUT",
    data: JSON.stringify(configData),
    contentType: "application/json",
    headers: {
      ...window.AntiforgeryHeader,
      "Content-Type": "application/json",
    },
    success: function (data, textStatus, jqXHR) {
      if (jqXHR.status == 200) {
        const traceId = jqXHR.getResponseHeader('x-trace-id');
        traceId ? addTrackingIdForUserAction(traceId, translate(userActions.UpdatingSetting)) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
        if (showToaster)
          toastHelper(
            translate("SettingsUpdatedSuccessfully"),
            toastType.success
          );
      }
    },
    error: function (errorThrown) {
      trackException(errorThrown, "SettingsUpdateError");
      if (showToaster)
        toastHelper(translate("SettingsUpdateError"), toastType.error);
    },
  });
}

export function GetOrganizationConfig(self,organizationId) {
  $.ajax({
    url: isMultiOrgDeployment? apiConstants.getOrganizationConfig(organizationId): apiConstants.getOrganizationConfig(window.defaultOrganizationId),
    type: 'GET',
    dataType: 'json',
    headers: window.AntiforgeryHeader,
    success: function (data) {
      let allLanguages = []
      let selectedLanguages = []
      let unSelectedLanguages = []
      let LanguagesEnabled = data.OrganizationSetting.LanguagesEnabled.split(';');
      LanguagesEnabled.map((item, index) => {
        if (item in LanguagesSupported) {
          if (index === 0) {
            selectedLanguages.push({ key: item, value: LanguagesSupported[item], checked: true, defaultLanguage: true })
          } else {
            selectedLanguages.push({ key: item, value: LanguagesSupported[item], checked: true, defaultLanguage: false })
          }
        }
      })
      Object.keys(LanguagesSupported).map((item) => {
        if (!LanguagesEnabled.includes(item)) {
          unSelectedLanguages.push({ key: item, value: LanguagesSupported[item], checked: false });
        }
      })
      allLanguages = selectedLanguages.concat(unSelectedLanguages)
      allLanguages.sort((a, b) => (a.value > b.value) ? 1 : -1)

      data["OrganizationSetting"]["BannerTitle"] = entities.decode(data["OrganizationSetting"]["BannerTitle"]);
      data["OrganizationSetting"]["FooterText"] = entities.decode(data["OrganizationSetting"]["FooterText"]);
      data["OrganizationSetting"]["FooterTitle"] = entities.decode(data["OrganizationSetting"]["FooterTitle"]);
      data["OrganizationSetting"]["MobileAppShortName"] = entities.decode(data["OrganizationSetting"]["MobileAppShortName"]);
      data["OrganizationSetting"]["MobileAppName"] = entities.decode(data["OrganizationSetting"]["MobileAppName"]);
      self.setState({
        primaryColourTheme: data.OrganizationSetting.PrimaryColourTheme ? data.OrganizationSetting.PrimaryColourTheme : '#49366c',
        mobileColourTheme: data.OrganizationSetting.MobileBackgroundColour ? data.OrganizationSetting.MobileBackgroundColour : '#fff',
        appTitle:'',
        OrgData: data,
        refreshcontent: false,
        checkedValue: (data && data.OrganizationSetting && data.OrganizationSetting.PrivacyTerms && data.OrganizationSetting.PrivacyTerms != null) ? true : false,
        privacyTerms: data.OrganizationSetting.PrivacyTerms,
        allLanguages: allLanguages,
        isApplyChangesDisabled: true,
      });
      if (self.state.privacyTerms != "") {
        self.setState({ checkedValue: true });
      }
      else {
        self.setState({ checkedValue: false });
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      trackException(errorThrown, 'GetOrganizationConfig');
      Alert.error(self.props.translate('SettingsLoadError'));
    }
  });
}

export const GetCustomProfileFields = async (self) => {
  const orgId = window.currentOrganizationId;
  try {
    const res = await fetch(
      `/api/v2/Organizations/${orgId}/CustomProfileFields?optionsLimit=10`,
      {
        method: 'GET',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        },
      }
    );

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    let profilefields = await res.json();
    const basicfieldslength = profilefields.filter(function (object) { return object.MappingId < 0 }).length;
    profilefields = profilefields.filter(function (object) { return object.MappingId > 0 });
    profilefields = profilefields.map((field) => {
      let dependentOptions = [];
      let dependentDropdownOptions = [];
      if (field.TopLevelMappingId) {
        const associationValues = profilefields.find(i => i.MappingId === field.TopLevelMappingId)?.PossibleValues || [];
        dependentOptions = (field.Type !== ProfileFieldTypes.string) ? associationValues.map(i => ({ ...i, dependentValues: field.PossibleValues.filter(j => j.associationValue === i.value) })) : [ ...associationValues ];
        dependentDropdownOptions = dependentOptions.map(i => ({ key: i?.value, text: i?.value, disabled: (i?.dependentValues?.length > 0) }));
      }
      return { ...field, Expand: false, newField: false, dependentOptions, dependentDropdownOptions };
    });
    SortProfileFields(profilefields);
    self.setState({
      existingdata: [...profilefields],
      profilefields: profilefields,
      basicfieldslength: (basicfieldslength > 0) ? basicfieldslength: self.state.basicfieldslength,
      hideDialog: true,
      ShowZeroStateHelpText: (profilefields.length > 0 ? false : true),
      isLoading: false,
    });
  } catch (error) {
    self.setState({ isLoading: false });
    trackException(error, "GetCustomProfileFields");
    Alert.error(`GetCustomProfileFields ${error.Reason}`);
  }
};

export const UpdateCustomProfileFields = async (self) => {
  self.setState({ isLoading: true });
  const orgId = window.currentOrganizationId;
  const updatedFields = self.state.profilefields.map(item => {
    let field = { ...item };
    if (item?.TopLevelMappingId && item.dependentOptions.length > 0 && item.Type !== ProfileFieldTypes.string) {
      let dependentOpts = [];
      for(var i of field.dependentOptions) {
        dependentOpts = [ ...dependentOpts, ...i.dependentValues ];
      }
      field = { ...field, PossibleValues: dependentOpts };
    }
    return field;
  });
  try {
    const res = await fetch(
      `/api/v2/Organizations/${orgId}/CustomProfileFields`,
      {
        method: 'POST',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        },
        body: JSON.stringify(updatedFields)
      }
    );

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }
    GetCustomProfileFields(self);
    Alert.success(self.props.translate('ProfileFieldsUpdatedSuccessfully'));
  } catch (error) {
    self.setState({ isLoading: false });
    trackException(error, "UpdateCustomProfileFields");
    Alert.error(`UpdateCustomProfileFields ${error?.error?.message}`);
  }
};

export const GetValidationFormat = async (type = "Date") => {
  try {
    const res = await fetch(
      `/api/v2/TextfieldDataType/${type}/StandardFormat`,
      {
        method: 'GET',
        headers: {
          ...window.AntiforgeryHeader,
          'Content-type': 'application/json',
        }
      }
    );

    if (!res.ok) {
      const error = await res.json();
      throw error;
    }

    const validations = await res.json();
    return validations;
  } catch (error) {
    trackException(error, "GetValidationFormat");
    Alert.error(`GetValidationFormat ${error.Reason}`);
  }
};

export function ValidateCustomProfileFields() {
  var fieldlist = $(".fieldlist .txtfieldname").find('input[type=text]');

  for (var field = 0; field < fieldlist.length; field++) {
    if ($(fieldlist[field]).val().trim() == "" || $(fieldlist[field]).val().trim().includes(".") || $(fieldlist[field]).val().trim().includes(",")) {
      $(fieldlist[field]).focus();
      return false;
    }
    if ($(fieldlist[field]).parents(".fieldlist").find(".field-options").length > 0) {
      var options = $(fieldlist[field]).parents(".fieldlist").find(".field-options").find("input[type=text]");
      if (options.length == 0) {
        return false;
      }
      for (var option = 0; option < options.length; option++) {
        if ($(options[option]).val().trim() == "") {
          $(options[option]).focus();
          return false;
        }
      }
    }
  }
  return true;
}

export function SortProfileFields(profilefields) {
  profilefields.sort(function (a, b) { return (a.DisplayOrder > b.DisplayOrder) ? 1 : ((b.DisplayOrder > a.DisplayOrder) ? -1 : 0); });
}

export function decodeString(val) {
  let node = document.createElement("div");
  node.innerHTML = val;
  return node.textContent;
}

export const getProfileFieldTranslationIndex = (data = [], language) => {
  const profileFieldNameIndex = data.findIndex(field => (language !== undefined) ? (field.LanguageCode === language) : field.IsDefault);
  return profileFieldNameIndex;
};

export const getDependentParentName=(parentDependencyField={},profilefields=[])=>{
  if(!parentDependencyField?.TopLevelMappingId){
    return parentDependencyField.Name[0].Value;
  }else{
    const parent=profilefields.find(i => i.MappingId === parentDependencyField?.TopLevelMappingId) 
    return parent?.Name[0].Value;
  }

}

export const uploadOptionsFile = (fileRef, translate, fileType = 'csv') => {
  let url = "";
  if (fileRef) {
    url = uploadFile(fileRef, 'CustomProfileFields', "Options");
    if (url == "") {
      Alert.error(translate("BulkUploadFail"));
      return "";
    } else {
      return url;
    }
  } else {
    Alert.error(translate('BulkUploadFileType', { 0: fileType }));
    return "";
  }
};
export const getDownloadCsvUrl = (mappingId) => (`/api/v2/Organizations/${window.currentOrganizationId}/CustomProfileFields/${mappingId}/OptionsFile`);

export const getDependentFields = (profilefield, profilefields, dependentfields = []) => {
  const dependentField =  profilefields.find(i => i?.TopLevelMappingId === profilefield.MappingId);
  dependentfields = [ ...dependentfields, dependentField.MappingId ];
  if (hasDependentFields(dependentField, profilefields)) {
    return getDependentFields(dependentField, profilefields, dependentfields);
  } else {
    return dependentfields;
  }
};

export const hasDependentFields = (profilefield, profilefields) => profilefields.some(i => i?.TopLevelMappingId === profilefield.MappingId);

export const UserAuthMigration = async (fileRef, translate) => {
  if(fileRef != null) {
    var uploadFile = new FormData();

    //This condition is to avoid crashing the browser by uploading large files.
    if (parseInt(fileRef.size) / 1024 / 1024 > 50) {
      Alert.error(translate('UserFileSizeCheck'));
      return false;
    }

    let isSuccess;
    uploadFile.append("CsvDoc", fileRef);
    try {
      await $.ajax({
        url: "/api/v1/users/migrateContacts",
        contentType: false,
        processData: false,
        data: uploadFile,
        type: 'POST',
        headers: window.AntiforgeryHeader,
        success: function (data, textStatus, jqXHR) {
          if (jqXHR.status == 204) {
            const traceId = jqXHR.getResponseHeader('x-trace-id');
            traceId ? addTrackingIdForUserAction(traceId, userActions.BulkMigration) : trackException('x-trace-id header not found in AJAX response.', "TraceIdHeaderNotFound");
            isSuccess = true;
          } else {
            toastHelper(translate('MigrationFailed'),toastType.error);
            isSuccess = false;
          }
        }
      });
    } catch(error) {
      toastHelper(translate("MigrationFailed"), toastType.error);
      isSuccess = false;
    }
    return isSuccess;
  }
};

export const getMigrationLinks = async (callback) => {
  try {
    const result = await new Promise((resolve, reject) => {
      $.ajax({
        url: '/api/v1/manifest/container/usercontactmigration',
        type: 'GET',
        headers: window.AntiforgeryHeader,
        success: function(links, textStatus, jqXHR) {
          if (jqXHR.status === 200) {          
            const processedLinks = links.map(url => {
              const urlWithoutSAS = url.split('?')[0];
              const title = decodeURIComponent(urlWithoutSAS.split('/').pop());
              return {
                url: url, 
                title: title
              };
            });
            resolve(processedLinks);
          } else {
            resolve([]);
          }
        },
        error: function(jqXHR, textStatus, errorThrown) {
          reject(errorThrown);
        }
      });
    });

    callback(result);
    return result;
  } catch (error) {
    trackException(error, 'getMigrationLinks');
    callback([]);
    return [];
  }
};