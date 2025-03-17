  // Your use of the content in the files referenced here is subject to the terms of the license at https://aka.ms/fabric-assets-license

// tslint:disable:max-line-length

import {
  IIconOptions,
  IIconSubset,
  registerIcons
} from '@uifabric/styling';

export function initializeIcons(
  baseUrl: string = '',
  options?: IIconOptions
): void {
  const subset: IIconSubset = {
    style: {
      MozOsxFontSmoothing: 'grayscale',
      WebkitFontSmoothing: 'antialiased',
      fontStyle: 'normal',
      fontWeight: 'normal',
      speak: 'none'
    },
    fontFace: {
      fontFamily: `"FabricMDL2Icons"`,
      src: `url('${baseUrl}fabricmdl2icons-4.46.woff') format("woff")`
    },
    icons: {
      'Accept': '\uE8FB',
      'Add': '\uE710',
      'ArrowUpRight': '\uF069',
      'Back': '\uE72B',
      'CalculatorAddition': '\uE948',
      'CalculatorSubtract': '\uE949',
      'CaretDownSolid8': '\uEDDC',
      'CheckMark': '\uE73E',
      'ChevronDown': '\uE70D',
      'ChevronLeft': '\uE76B',
      'ChevronLeftMed': '\uE973',
      'ChevronRight': '\uE76C',
      'ChevronRightMed': '\uE974',
      'ChevronUp': '\uE70E',
      'ChromeClose': '\uE8BB',
      'Clear': '\uE894',
      'Contact': '\uF3B1',
      'Download': '\uE896',
      'Edit': '\uE70F',
      'EditContact': '\uEFD3',
      'Feedback': '\uED15',
      'Forward': '\uE72A',
      'Hide': '\uED1A',
      'LocalAdmin': '\uF1FB',
      'LocaleLanguage': '\uF2B7',
      'Lock': '\uE72E',
      'LockSolid': '\uE9A2',
      'MailReminder': '\uF418',
      'MessageFill': '\uEC70',
      'SkypeMessage':'\uEF83',
      'NavigateExternalInline': '\uF35F',
      'RedEye': '\uE7B3',
      'Ringer': '\uEA8F',
      'Rotate': '\uE7AD',
      'Search': '\uE721',
      'Send': '\uE724',
      'SendMirrored': '\uEA63',
      'SignOut': '\uF3B1',
      'Switch': '\uE8AB',
      'UnlockSolid': '\uF304',
      'FullScreen': '\uE740',
      'BackToWindow': '\uE73F',
      'Save': '\uE74E',
      'Delete': '\uE74D',
      'Error': '\uE783',
      'Alert': '\uF7D7',
      'Redirect': '\uF08E',
      'Message': '\uE8BD',
      'Home': '\uE80F',
      'HomeSolid': '\uEA8A',
      'CollapseMenu': '\uEF66',
      'Library': '\uE8F1',
      'DictionaryDownload': '\uF549',
      'lessonDownloaded': '\u2705',
      'DocumentApproval': '\uF28B'
    }
  };

  registerIcons(subset, options);
}
