import { AppConfig } from './../config/appConfig';

export interface ILang {
  code: string;
  displayNativeName: string;
  enableRTL: boolean;
}
export interface ILanguageHash {
  [key: string] : ILang;
} 
export const FilterLanguages = (languages: ILanguageHash): ILang[] => {
  const { LanguagesSupported } = AppConfig;
  const languagesEnabled = LanguagesSupported.split(';');
  return (languagesEnabled.map((item: string) => languages[item] ));
};

const { Languages } = AppConfig;
export const filteredLanguages = FilterLanguages(Languages);
