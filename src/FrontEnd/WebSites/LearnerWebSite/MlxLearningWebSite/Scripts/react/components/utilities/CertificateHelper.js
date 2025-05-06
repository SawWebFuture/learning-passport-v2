import { apiConstants } from './ApiPathConstants';
import Alert from 'react-s-alert';
import { toastHelper, toastType } from './toastHelper.jsx';

export const fetchAllTemplates = (callback) => {
  return fetch(
    apiConstants.getAllTemplates,
    {
      method: 'GET',
      headers: window.AntiforgeryHeader
    }
  )
    .then(res => {
      // API response body has the error code and message
      // To Catch the error in Promise we need to throw the error
      if (!res.ok) {
        return res.json().then(error => { throw error });
      }

      // If API response sends 204, response body is empty
      // Calling res.json() in this case would lead to 'Unexpected end of JSON input' error
      // Hence handle scenario using status code check
      return res.status !== 204 ? res.json() : [];
    })
    .then(response => {
      callback(response);
    })
    .catch(error => {
      // The error object has the error message in the Reason field
      // Show Error Alert with the same
      Alert.error(error.Reason);
    });
};

export const fetchPreviewCertificateUrl = (templateData, callback) => {
  return fetch(
    apiConstants.getPreviewCertificate,
    {
      method: 'POST',
      headers: {
        ...window.AntiforgeryHeader,
        'Content-Type': 'application/json'
      },
      body : JSON.stringify(templateData)
    }
  )
    .then(res => {
      // API response body has the error code and message
      // To Catch the error in Promise we need to throw the error
      if (!res.ok) {
        return res.json().then(error => { throw error });
      }

      return res.json();
    })
    .then(response => {
      callback(response);
    })
    .catch(error => {
      // The error object has the error message in the Reason field
      // Show Error Alert with the same
      toastHelper(error.Reason,toastType.error)
    })
};

export const updateCertificateTemplate = (templateId, templateData, translate, callback) => {
  return fetch(
    apiConstants.updateTemplate(templateId),
    {
      method: 'PUT',
      headers: {
        ...window.AntiforgeryHeader,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(templateData),
    }
  )
    .then(response => {
      // API response body has the error code and message
      // To Catch the error in Promise we need to throw the error
      if (!response.ok) {
        return response.json().then(error => {
          throw error;
        });
      }
      // If reponse is OK (200 - 299) create success alert and invoke callback
      Alert.success(translate('UpdateTemplateSuccess'));
      callback({ templateId, ...templateData });
    })
    .catch(error => {
      // The error object has the error message in the Reason field
      // Show Error Alert with the same
      const errorMessage = error?.error?.message || error?.Reason || 'An unexpected error occurred.';
      toastHelper(errorMessage, toastType.error);
    });
}

export const addCertificateTemplate = (templateData, translate, callback) => {
  return fetch(
    apiConstants.addTemplate,
    {
      method: 'POST',
      headers: {
        ...window.AntiforgeryHeader,
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(templateData)
    }
  )
    .then(res => {
      // API response body has the error code and message
      // To Catch the error in Promise we need to throw the error
      if (!res.ok) {
        return res.json().then(error => { throw error })
      }

      return res.json();
    })
    .then(response => {
      Alert.success(translate('CreateTemplateSuccess'));
      callback({ ...templateData, templateId: response });
    })
    .catch(error => {
      const errorMessage = error?.error?.message || error?.Reason || 'An unexpected error occurred.';
      toastHelper(errorMessage, toastType.error);
    });
}

export const deleteCertificateTemplate = (templateId, translate, callback) => {
  return fetch(
    apiConstants.deleteTemplate(templateId),
    {
      method: 'DELETE',
      headers: window.AntiforgeryHeader
    }
  )
    .then(res => {
      // API response body has the error code and message
      // To Catch the error in Promise we need to throw the error
      if (!res.ok) {
        return res.json().then(error => { throw error })
      }

      Alert.success(translate('DeleteTemplateSuccess'));
      callback(templateId);
    })
    .catch(error => {
      // The error object has the error message in the Reason field
      // Show Error Alert with the same
      Alert.error(error.Reason);
    });
}

export const getFileNameFromUrl = (url) => {
  const [fileName] = url.split('/').slice(-1);
  return `${fileName.substr(0, fileName.lastIndexOf('_'))}.pdf`;
}