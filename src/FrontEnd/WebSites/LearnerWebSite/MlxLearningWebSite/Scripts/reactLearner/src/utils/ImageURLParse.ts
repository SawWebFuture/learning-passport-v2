import { AppConfig } from '../config/appConfig';

export interface ICourseImageSizes {
  [key: string]: number;
}

export interface ICourseImageUrls {
  [key: string]: string;
}

export default function (url: string): ICourseImageUrls {
  const sizes = Object.keys(AppConfig.defaultCourseImagesize);

  return sizes.reduce((acc: ICourseImageUrls, curr: string) => {
    const extentionIndex = url.lastIndexOf('.');
    let tokenStartIndex = url.indexOf('?');
    let fileName = url.slice(0, extentionIndex);
    let extension = url.slice(extentionIndex + 1, url.length);
    if (curr === 'default') {
      acc[curr] = url;
    } else {
      fileName = `${fileName}_${curr}`;
      if (curr === 'webp') {
        extension = 'webp';
      }

      acc[curr] = `${fileName}.${extension}`;
      acc[curr] = decodeURI(acc[curr]);
      acc[curr] = encodeURI(acc[curr]);

      if (tokenStartIndex !== -1) {
        acc[curr] += url.substring(tokenStartIndex);
      }
    }
    return acc;
  }, {});
}