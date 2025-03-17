import * as React from 'react';
import { withTranslation, WithTranslation } from 'react-i18next';
import { AppConfig } from '../../config/appConfig';
import { TopNavWrapper, LanguageItem } from './styles';
import { IAppState } from '../../redux/models';
import { connect } from 'react-redux';
import { setRTL } from 'office-ui-fabric-react/lib/Utilities';
import { filteredLanguages, ILang } from '../../utils/FilterLanguages';
import { getActiveLanguage, updateLanguage } from '../../utils/TranslationsHelper';

interface IProps extends WithTranslation {
}
const { Languages } = AppConfig;

const LanguageSelectorBar: React.SFC<IProps> = (props: IProps) => {
  const activeLang = getActiveLanguage();
  return filteredLanguages.length > 1 ? (
    <TopNavWrapper >
      {filteredLanguages.map((lang: ILang) =>
        <LanguageItem key={lang.code} active={activeLang === lang.code} onClick={_ToggleLanguage.bind(null, lang.code)}>
          {lang.displayNativeName}
        </LanguageItem>
      )}
    </TopNavWrapper>
  ) : null;
};

const _ToggleLanguage = (code: string) => {
  if (code) {
    updateLanguage(code);
    const getCurrentLanguage = Languages[code];
    getCurrentLanguage && setRTL(getCurrentLanguage!.enableRTL);
  }
};

const mapStateToProps = (state: IAppState) => ({
  isAuthenticated: state.user.userDetails.isAuthenticated,
});

export default withTranslation()(connect(mapStateToProps)(LanguageSelectorBar));
