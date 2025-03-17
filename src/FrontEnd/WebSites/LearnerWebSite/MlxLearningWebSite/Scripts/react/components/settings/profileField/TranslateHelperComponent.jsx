import React, { useMemo, useState } from 'react';
import Alert from 'react-s-alert';
import AddMoreLanguagesComponent from './AddMoreLanguagesComponent';
import MultiLanguagePanel from './MultiLanguagePanel';

const TranslateHelperComponent = ({
  panelData, defaultErrorFiledIndex, supportedLanguages, submitTranslationsData, translate, objectKey, defaultLanguageErrorData, inputRef,
}) => {
  const [languagesPanel, setLanguagesPanel] = useState(false);

  const translationData = useMemo(() => (panelData?.ErrorMessage?.map(i => ({ LanguageCode: i.LanguageCode, Value: i[objectKey] })) || []), [panelData]);

  const toggleLanguagesPanel = (value) => {
    setLanguagesPanel(value);
  };

  const checkErrorFieldTranslations = (languageData, refreshContent) => {
    const hasErrors = languageData.some(item => (supportedLanguages.some(lang => lang.code === item.LanguageCode) && !item?.Value?.trim()) || !item.LanguageCode);
    if (hasErrors) {
      Alert.error(translate('FillAllFields'));
    } else {
      submitTranslationsData(languageData, refreshContent);
      toggleLanguagesPanel(false);
    }
  };

  const addMoreLanguages = () => {
    if (!panelData?.ErrorMessage?.[defaultErrorFiledIndex]?.[objectKey]?.trim()) {
      inputRef.current.focus();
    } else {
      toggleLanguagesPanel(true);
    }
  };

  return (
    <>
      <AddMoreLanguagesComponent
        addMoreLanguages={addMoreLanguages}
        translate={translate}
      />
      {languagesPanel && (
        <MultiLanguagePanel
          toggleLanguagesPanel={toggleLanguagesPanel}
          multiLanguageData={translationData.map((item, index) => (defaultErrorFiledIndex === index) ? { ...item, IsDefault: true } : { ...item })}
          defaultDataIndex={defaultErrorFiledIndex}
          defaultData={defaultLanguageErrorData}
          submitFieldTranslations={checkErrorFieldTranslations}
          supportedLanguages={supportedLanguages}
          headingSubText={translate('Description')}
          translate={translate}
        />
      )}
    </>
  );
};

export default TranslateHelperComponent;
