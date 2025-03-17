import i18n from 'i18next';
import { initReactI18next } from 'react-i18next';
import { filteredLanguages } from './FilterLanguages';
import { SetLangInHtml } from './SetLangInHtml';
import { AppConfig } from '../config/appConfig';

const englishLangCode = AppConfig.defaultLanguage;
// default namespace for translations
const defaultNameSpace = 'translation';
// used namespace for accessibility [i.e, aria -labels]
const accessibilityNameSpace = 'accessibility';
const translateNameSpaces = [defaultNameSpace, accessibilityNameSpace];
const defaultLanguage = filteredLanguages.length > 0 ? filteredLanguages[0].code : englishLangCode;
/** add english as fallback language if it is not default language */
const fallbackLanguages = (defaultLanguage === englishLangCode) ? [defaultLanguage] : [defaultLanguage, englishLangCode];

/**
 * 
 * The default of the i18next module is an i18next instance ready to be initialized by calling init.
 * You can create additional instances using the createInstance function.
 *
 */
function initializeLocalizedPackage() {
  const engLangData = getTranslationData(englishLangCode);
  return i18n
    .use(initReactI18next)
    .init({
      fallbackLng: fallbackLanguages,
      debug: process.env.NODE_ENV === "development",
      lng: defaultLanguage,
      interpolation: {
        escapeValue: false,
      },
      react: {
        useSuspense: false
      },
      resources: {
        [englishLangCode]: {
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

/** Returns current selected language */
function getActiveLanguage(): string {
  return i18n.language;
}

/**
 * Changes the language.
 */
function changeLanguage(language: string) {
  return i18n.changeLanguage(language);
}

function onLanguageChanged(callback: (language: string) => void) {
  return i18n.on('languageChanged', callback);
}

/**
 * Returns a resource data by language.
 */
function getLanguageData(language: string = englishLangCode) {
  return i18n.getDataByLanguage(language);
}

/**
 * Adds a complete bundle.
 * Setting overwrite to true it will overwrite existing translations in that file.
 */
function addTranslations(language: string) {
  const data = getTranslationData(language);
  return i18n.addResourceBundle(language, defaultNameSpace, data);
}

/** Returns translation data of the given input language */
function getTranslationData(language: string) {
  let data: any = {};
  try {
    data = require(`../../localizedFiles/resource/GenericResource${language === englishLangCode ? `` : `.${language}`}.json`);
  }
  catch (e) {
    data = require(`../../localizedFiles/resource/GenericResource.json`);
  }
  return data;
}

/**
 * Update translation data with new language & sets cookie
 * @param language - to udpate with this language
 */
function updateLanguage(language: string) {
  if (getActiveLanguage() !== language) {
    // Load new language translation strings
    addTranslations(language);
    // Update selected language
    changeLanguage(language);
  }
  // set language cookie
  document.cookie = '_culture=' + language;
  SetLangInHtml(language);
}

// translate option for aria-label's in english
const engTranslateOption = { ns: accessibilityNameSpace };
function translate(key: string, options: { ns?: string } = {}) {
  const { ns, ...restOptions } = options;
  const namespaces = ns ? [ns, ...translateNameSpaces] : translateNameSpaces;
  return i18n.t(key, { ns: namespaces, ...restOptions });
}

export {
  initializeLocalizedPackage,
  getActiveLanguage,
  changeLanguage,
  onLanguageChanged,
  getLanguageData,
  getTranslationData,
  addTranslations,
  updateLanguage,
  translateNameSpaces,
  engTranslateOption,
  englishLangCode,
  translate
};
