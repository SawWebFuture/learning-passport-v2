import langList from '../../src/components/Common/langList.js';
import { MediaStreamingConstants } from '../config/Constants';
import { TextTrack } from "../redux/lesson/models";

interface Lang {
  [key: string]: { name: string, nativeName: string }
}

/**
 * Returns the manifest type based on the video URL.
 *
 * @param {string} videoUrl - The URL of the video.
 * @return {string} The manifest type, either 'application/dash+xml', 'application/vnd.apple.mpegurl', or 'video/mp4'.
 */
export const getManifestType = (videoUrl: string): string => {
  if (videoUrl.indexOf(MediaStreamingConstants.hlsManifestExtension) > -1) {
    return MediaStreamingConstants.hlsManifestMimeType;
  } else if (videoUrl.indexOf(MediaStreamingConstants.mp4Extension) > -1) {
    // this will resort back to the html5 tech
    return MediaStreamingConstants.mp4MimeType;
  }

  return MediaStreamingConstants.dashManifestMimeType;
}

/**
* Returns the key of a language from the langList object based on the provided name.
*
* @param {string} name - The name of the language to search for.
* @return {string | null} The key of the matching language, or null if no match is found.
*/
const typedLangList: Lang = langList;
export const getLanguageKey = (name: string) => {
  for (const key in langList as Lang) {
    if (langList.hasOwnProperty(key)) {
      const language = typedLangList[key];
      if (language.name.toLowerCase() === name.toLowerCase()) {
        return key;
      }
    }
  }

  return null; // Return null if no match is found
};

/**
* Returns the language key from the given text track's label.
*
* @param {TextTrack} textTrack - The text track object.
* @return {string | null} The language key if found, or null if not found.
*/
export const getLanguageKeyFromTextTrack = (textTrack: TextTrack): string | null => {
  return getLanguageKey(textTrack.label)
}

export const getMaxStreamingWidth = (screenWidth: number): number => {
  const streamingWidths = MediaStreamingConstants.streamingWidths;

  let start = 0;
  let end = streamingWidths.length - 1;
  let maxWidthIndex = -1;

  // use binary search to get next greatest
  while (start <= end) {
    let pivot = Math.floor((start + end) / 2)
    if (streamingWidths[pivot] <= screenWidth) {
      start = pivot + 1;
    } else {
      maxWidthIndex = pivot
      end = pivot - 1;
    }
  }

  // if screen width greater than highest available streaming width
  // or next greatest streaming width is same as highest available streaming width
  // return highest available streaming width
  if (maxWidthIndex === -1 || maxWidthIndex === streamingWidths.length - 1) {
    return streamingWidths[streamingWidths.length - 1];
  }

  // else return next to next greater streaming width
  // for e.g if width is 430, maxWidth from binary search would be 480
  // in that case return 640 (next to next greatest value)
  return streamingWidths[maxWidthIndex + 1];
}