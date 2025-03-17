import Alert from 'react-s-alert';
import { apiConstants } from './ApiPathConstants';
import { trackException } from './AppInsighthelper';
import { GetL2sAndL3sForAdmin } from './categoryhelper';

export const fetchExternalProviders = () => {
  const url = apiConstants.externalProvidersUrl;
  let JsonDOM;
  $.ajax({
    type: "GET",
    async: false,
    url: url,
    dataType: "json",
    headers: AntiforgeryHeader,
    success: function (data) {
      JsonDOM = data;
    },
    error: function (errorThrown) {
      trackException(errorThrown, 'fetchExternalProviders');
      Alert.error('error ' + errorThrown);
    }
  });

  return {
    getJsonDOM: () => {
      if (JsonDOM) return JsonDOM;
    }
  }
}

export const fetchExternalProviderContent = (providerId, pagesize, skip, search) => {
  const url = !!search ? apiConstants.getExternalProviderSearchContentUrl(providerId, pagesize, skip, search) : apiConstants.getExternalProviderContentUrl(providerId, pagesize, skip);
  let JsonDOM;
  $.ajax({
    type: "GET",
    async: false,
    url: url,
    dataType: "json",
    headers: AntiforgeryHeader,
    success: function (data) {
      JsonDOM = data;
    },
    error: function (errorThrown) {
      trackException(errorThrown, 'fetchExternalProviders');
      Alert.error('error ' + errorThrown);
    }
  });

  return {
    getJsonDOM: () => {
      if (JsonDOM) return JsonDOM;
    }
  }
};

export const ImportCourseFromMarketPlace = (category, dataObject, self) => {
  const url = apiConstants.getMarketPlaceImportCourseUrl(category.key);
  const { translate } = self.props;
  $.ajax({
    url,
    type: 'POST',
    contentType: 'application/json',
    data: JSON.stringify(dataObject),
    headers: window.AntiforgeryHeader,
    success: function () {
      Alert.success(translate("CourseImportSuccess", { 0: category.text }));
      GetL2sAndL3sForAdmin(self, category.key);
    },
    error: function (errorThrown) {
      trackException(errorThrown, 'ImportCourseFromMarketPlace');
      Alert.error(translate("CourseImportFailure"));
    }
  });
};