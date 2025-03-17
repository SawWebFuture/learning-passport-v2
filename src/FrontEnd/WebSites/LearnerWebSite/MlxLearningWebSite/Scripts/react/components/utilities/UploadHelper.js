import { uploadToBlobUrl } from '../utilities/ApiPathConstants';
import Alert from 'react-s-alert';

/**
 * @description Generic Function to upload files
 * @param {File} file - the file data
 * @param {string} uploadType - upload type
 * @param {Function} callback - callback function
 */
export default (file, uploadType, callback) => {
  let data = new FormData();
  data.append("file", file);
  data.append("uploadType", uploadType);
  return fetch(
    uploadToBlobUrl,
    {
      method: 'POST',
      headers: window.AntiforgeryHeader,
      body: data
    }    
  )
    .then(res => {
      if (!res.ok) {
        return res.json().then(error => { throw error });
      }
      
      return res.json();
    })
    .then(response => callback(response))
    .catch(error => {
      Alert.error(error);
    })
} 