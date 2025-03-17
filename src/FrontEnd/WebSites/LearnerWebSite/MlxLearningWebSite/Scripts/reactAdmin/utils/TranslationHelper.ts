import i18n, { TFunction } from 'i18next';
import { initReactI18next } from 'react-i18next';

interface GetLangData {
  [key: string]: {
      [key: string]: string;
  };
};

const englishLangCode: string = 'en-US';
const defaultLanguage: string = englishLangCode;

// default namespace for translations
const defaultNameSpace: string = 'translation';
// used namespace for accessibility [i.e, aria-lables]
const accessibilityNameSpace: string = 'accessibility';
const translateNameSpaces: string[] = [defaultNameSpace, accessibilityNameSpace];

/** add english as fallback language if it is not default language */
const fallbackLanguages: string[] = (defaultLanguage === englishLangCode) ? [defaultLanguage] : [defaultLanguage, englishLangCode];

/**
 * 
 * The default of the i18next module is an i18next instance ready to be initialized by calling init.
 * You can create additional instances using the createInstance function.
 *
 */
async function initializeLocalizedPackage(language: string = defaultLanguage): Promise<TFunction<"translation", undefined>> {
  const engLangData = getTranslationData(englishLangCode);
  return await i18n
    .use(initReactI18next)
    .init({
      fallbackLng: fallbackLanguages,
      debug: process.env.NODE_ENV === "development",
      lng: language,
      interpolation: {
        escapeValue: false,
      },
      react: {
        useSuspense: false
      },
      resources: {
        en: {
          [defaultNameSpace]: engLangData,
          [accessibilityNameSpace]: engLangData
        },
        ...((fallbackLanguages.length > 1) ? {
          [fallbackLanguages[0]]: {
            [defaultNameSpace]: getTranslationData(fallbackLanguages[0])
          }
        } : {})
      }
    });
}

function getCurrentLanguage(): string {
  return i18n.language;
}

async function changeLanguage(language: string): Promise<TFunction<"translation", undefined>> {
  return await i18n.changeLanguage(language);
}

function onLanguageChanged(callback: (language: string) => void): void {
  return i18n.on('languageChanged', callback);
}

function getLanguageData(language: string): GetLangData | undefined {
  return i18n.getDataByLanguage(language);
}

function addTranslations(language: string = defaultLanguage): typeof i18n {
  return i18n.addResourceBundle(language, defaultNameSpace, getTranslationData(language));
}

function getTranslationData(language: string): {} {
  let data = {};
  try {
    data = require(`../localizedFiles/GenericResources${language === englishLangCode ? `` : `.${language}`}.json`);
  }
  catch (e) {
    data = require(`../localizedFiles/GenericResources.json`);
  }
  return data;
}

// translate option for aria-label's in english
const engTranslateOption = { ns: accessibilityNameSpace };

export {
  initializeLocalizedPackage,
  getCurrentLanguage,
  changeLanguage,
  onLanguageChanged,
  getLanguageData,
  getTranslationData,
  addTranslations,
  translateNameSpaces,
  engTranslateOption,
};
