import React, { useState, useEffect, useMemo, useRef } from 'react';
import {
  Panel, PanelType, PrimaryButton, Dropdown, TextField, Text, ActionButton,
} from '@fluentui/react';
import Alert from 'react-s-alert';
import { DefaultLanguageWrapper, PanelBoby, languagePanelStyles } from './styles';
import { trackEvent, IEventNames, IEventPages, IEventTypes } from '../../utilities/AppInsighthelper';

let refreshContent = false;

const MultiLanguagePanel = ({
  toggleLanguagesPanel, multiLanguageData, defaultDataIndex, defaultData, submitFieldTranslations, supportedLanguages = [], headingSubText, translate,
}) => {
  const [languageData, setLanguageData] = useState([]);
  const labelTranslationInputRefs = useRef([]);
  const labelTranslationDropdownRefs = useRef([]);

  useEffect(() => {
    setLanguageData(multiLanguageData || []);

    return () => {
      refreshContent = false;
      setLanguageData([]);
    };
  }, []);

  const languageOptions = useMemo(() => supportedLanguages.map(lang => languageData.some(name => (name.LanguageCode === lang.code)) ? { ...lang, disabled: true } : { ...lang }), [languageData, supportedLanguages]);

  const errorIndex = useMemo(() => languageData.findIndex(item => (supportedLanguages.some(lang => lang.code === item.LanguageCode) && !item?.Value?.trim()) || !item.LanguageCode), [languageData, supportedLanguages]);

  const focusOnErrorField = (index) => {
    if (!languageData[index].Value) {
      labelTranslationInputRefs.current[index].focus();
    }
    if (!languageData[index].LanguageCode) {
      labelTranslationDropdownRefs.current[index].focus();
    }
  };

  const submitLanguageData = () => {
    if (errorIndex > -1) {
      focusOnErrorField(errorIndex);
      Alert.error(translate('FillAllFields'));
    } else {
      submitFieldTranslations(languageData, refreshContent);
    }
  };

  const panelFooter = () => (
    <div className="ms-textAlignRight btn-custom-bgcolor">
      <PrimaryButton className="ms-button-yellow" onClick={submitLanguageData} ariaLabel="Done" data-automation-id="translation-done-btn">
        {translate('CEDone')}
      </PrimaryButton>
    </div>
  );

  const panelHeader = () => (
    <div className="panel-header ms-fontColor-white">
      <h2 className="ms-fontSize-xl ms-fontWeight-semibold">{translate('EditFields')}</h2>
      <h3 className="ms-fontSize-l ms-fontWeight-regular sub-heading-text">{translate('AddInMultipleLanguages', { 0: headingSubText })}</h3>
    </div>
  );

  const addNewTranslation = () => {
    if (errorIndex > -1) {
      focusOnErrorField(errorIndex);
    } else {
      refreshContent = true;
      setLanguageData([...languageData, { ...defaultData }]);
    }
  };

  const updateFieldLanguage = (item, index) => {
    const updatedData = languageData.map((data, i) => (i === index) ? { ...data, LanguageCode: item.code } : { ...data });
    refreshContent = true;
    setLanguageData(updatedData);
  };

  const updateFieldTranslation = (value, index) => {
    const updatedData = languageData.map((data, i) => (i === index) ? { ...data, Value: value } : { ...data });
    refreshContent = true;
    setLanguageData(updatedData);
  };

  const removeTranslation = (index) => {
    const updatedData = languageData.filter((data, i) => (i !== index));
    trackEvent({
      name: IEventNames.removeTranslationClick,
      eventType: IEventTypes.click,
      pageName: IEventPages.extendedProfileSettings,
      metadata: { removedIndex: index },
    });
    refreshContent = true;
    setLanguageData(updatedData);
  };

  return (
    <Panel
      className="custom-panel"
      closeButtonAriaLabel="Close validation panel"
      isFooterAtBottom={true}
      isLightDismiss={true}
      onRenderHeader={panelHeader}
      onRenderFooterContent={panelFooter}
      isOpen={true}
      onDismiss={() => toggleLanguagesPanel(false)}
      type={PanelType.medium}
    >
      <PanelBoby>
        <DefaultLanguageWrapper>
          <Text variant="mediumPlus">{languageData[defaultDataIndex]?.Value}</Text>
          <Text variant="small">{`(${translate('DefaultLanguage')}: ${languageData[defaultDataIndex]?.LanguageCode})`}</Text>
        </DefaultLanguageWrapper>
        <div className="container">
          {
            languageData.map((field, index) => {
              const isSupportedField = (field.LanguageCode === '') ? true : (supportedLanguages.findIndex(i => i.code === field.LanguageCode) > -1);
              if (!field.IsDefault && isSupportedField) {
                const selectedLanguage = supportedLanguages.find(item => item.code === field.LanguageCode)?.key || '';
                return (
                  <div className="field-group flex-fields" key={index}>
                    <TextField
                      componentRef={(ref) => labelTranslationInputRefs.current[index] = ref}
                      ariaLabel={field.Value}
                      onChange={(e, value) => updateFieldTranslation(value, index)}
                      placeholder={field.Value}
                      label={translate('Translation')}
                      data-automation-id={`translation-label-${index}`}
                      onRenderLabel={(props, defaultRender) => (
                        <Text className="input-label" as="div" block nowrap>
                          {defaultRender(props)}
                          <Text as="button" onClick={() => removeTranslation(index)} aria-label="Delete translation" className="delete-button" variant="small">
                            {translate('DeleteLabel')}
                          </Text>
                        </Text>
                      )}
                      value={field.Value}
                      styles={languagePanelStyles.textField}
                    />
                    <Dropdown
                      componentRef={(ref) => labelTranslationDropdownRefs.current[index] = ref}
                      onChange={(e, item) => updateFieldLanguage(item, index)}
                      placeholder={translate('CertificateLanguagePlaceholder')}
                      options={languageOptions}
                      styles={languagePanelStyles.dropdown}
                      selectedKey={selectedLanguage}
                      data-automation-id={`translation-dropdown-${index}`}
                      ariaLabel='Select language'
                    />
                  </div>
                );
              }
            })
          }
          <div className="field-group">
            <ActionButton styles={languagePanelStyles.addButton} iconProps={{ iconName: 'Add' }} ariaLabel="Add in another language" onClick={addNewTranslation} disabled={languageOptions.every(item => !!item.disabled)} data-automation-id="add-in-other-language-btn">
              {translate('AddAnotheLanguage')}
            </ActionButton>
          </div>
        </div>
      </PanelBoby>
    </Panel >
  );
};

export default MultiLanguagePanel;
