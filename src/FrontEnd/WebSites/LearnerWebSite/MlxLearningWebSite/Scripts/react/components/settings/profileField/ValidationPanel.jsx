import React, { useCallback, useEffect, useMemo, useState, useRef } from 'react';
import {
  Panel, PanelType, PrimaryButton, DefaultButton, TextField, Text,
} from '@fluentui/react';
import {
  OptionsWrapper, ValidationOptions, PanelBoby, ValidationPanelStyles,
} from './styles';
import TranslateHelperComponent from './TranslateHelperComponent';
import { GetValidationFormat, getProfileFieldTranslationIndex } from '../../utilities/settingshelper';
import ConfirmationComponent from './ConfirmationComponent';
import { defaultLanguageErrorData, defaultValidationData } from '../../utilities/constants';

let refreshContent = false;
const validationConstants = ["Yes", "No", "Cancel"];
const validationOptions = ["Date", "Numerals", "RegularExpression"];
const validationsRegex = ["^(0[1-9]|[12][0-9]|3[01])(\\/)(((0)[1-9])|((1)[0-2]))(\\/)\\d{4}$", "^[0-9]+$"];
const ValueKey = Object.keys(defaultLanguageErrorData)[2];
const DescriptionKey = Object.keys(defaultLanguageErrorData)[1];

const ValidationOption = ({ text, selectedOption, updateSelectedOption, translate }) => {
  const isActive = useMemo(() => (selectedOption == text), [text, selectedOption]);

  return (
    <DefaultButton className={`option ${isActive ? 'active' : ''}`} disabled={isActive} ariaLabel={text} onClick={() => updateSelectedOption(text)} data-automation-id={`${text}-validation-item`}>
      {translate(text)}
    </DefaultButton>
  );
};

const ValidationPanel = ({
  profilefield, selectedValidationOption, profileFieldName, supportedLanguages, toggleValidationPanel, defaultLanguage, submitValidationData, translate,
}) => {
  const [selectedOption, setSelectedOption] = useState(null);
  const [showValidationConfirmation, setShowValidationConfirmation] = useState(null);
  const [panelData, setPanelData] = useState({ ...defaultValidationData });
  const descriptionInputRef = useRef(null);
  const errorInputRef = useRef(null);

  const validationData = useMemo(() => (profilefield?.TopLevelMappingId) ? profilefield.ValidationLogic.find(i => i.AssociationValue === selectedValidationOption) : profilefield.ValidationLogic[0], [profilefield?.ValidationLogic]);
  const defaultErrorFiledIndex = useMemo(() => getProfileFieldTranslationIndex(panelData?.ErrorMessage, defaultLanguage), [panelData, defaultLanguage]);

  useEffect(() => {
    let option = selectedOption;
    if (validationData?.Regex === validationsRegex[0]) {
      setSelectedOption(validationOptions[0]);
      option = validationOptions[0];
    } else if (validationData?.Regex === validationsRegex[1]) {
      setSelectedOption(validationOptions[1]);
      option = validationOptions[1];
    } else {
      setSelectedOption(validationOptions[2]);
      option = validationOptions[2];
    }
    getValidations(option, validationData);
  }, [validationData]);

  const getValidations = useCallback(async (option, data) => {
    if (option && (option !== validationOptions[2])) {
      const validations = await GetValidationFormat(option);
      setPanelData({ ...defaultValidationData, ...data, format: validations[0]?.format, Regex: validations[0].validationRegex });
    } else {
      setPanelData({ ...defaultValidationData, ...data, format: '' });
    }
  }, []);

  const panelFooter = () => (
    <div className="ms-textAlignRight btn-custom-bgcolor">
      <PrimaryButton className="ms-button-yellow" onClick={() => submitValidationData(panelData, refreshContent)} ariaLabel="Done" data-automation-id="validations-done-btn">
        {translate('CEDone')}
      </PrimaryButton>
    </div>
  );

  const panelHeader = () => (
    <div className="panel-header ms-fontColor-white">
      <h2 className="ms-fontSize-xl ms-fontWeight-semibold">{`${translate('SetValidationsFor')} ${profileFieldName}`}</h2>
      <h3 className="ms-fontSize-l ms-fontWeight-regular sub-heading-text">{translate('ValidationPanelHeadingHelperText')}</h3>
    </div>
  );

  const updateSelectedOption = useCallback((option) => {
    setShowValidationConfirmation(option);
  }, []);

  const updateRegex = (e, value) => {
    refreshContent = true;
    setPanelData({ ...panelData, Regex: value });
  };

  const updateDescriptionMessage = (e, value) => {
    let updatedData = panelData.ErrorMessage || [];
    if (defaultErrorFiledIndex < 0) {
      updatedData = [{ ...defaultLanguageErrorData, LanguageCode: defaultLanguage, Description: value }];
    } else {
      updatedData = updatedData.map((data, index) => {
        return (index === defaultErrorFiledIndex) ? ({ ...data, Description: value, LanguageCode: defaultLanguage }) : ({ ...data });
      });
    }
    refreshContent = true;
    setPanelData({ ...panelData, ErrorMessage: [...updatedData] });
  };

  const updateErrorMessage = (e, value) => {
    let updatedData = panelData.ErrorMessage || [];
    if (defaultErrorFiledIndex < 0) {
      updatedData = [{ ...defaultLanguageErrorData, LanguageCode: defaultLanguage, Value: value }];
    } else {
      updatedData = updatedData.map((data, index) => {
        return (index === defaultErrorFiledIndex) ? ({ ...data, Value: value, LanguageCode: defaultLanguage }) : ({ ...data });
      });
    }
    refreshContent = true;
    setPanelData({ ...panelData, ErrorMessage: [...updatedData] });
  };

  const updateTranslations = (data, isRefreshContent, key) => {
    const updatedData = data.map(i => {
      const index = panelData.ErrorMessage.findIndex(err => err.LanguageCode === i.LanguageCode);
      return (index > -1) ? ({ ...panelData.ErrorMessage[index], [key]: i.Value }) : ({ ...defaultLanguageErrorData, [key]: i.Value, LanguageCode: i.LanguageCode });
    });
    refreshContent = refreshContent ? refreshContent : isRefreshContent;
    setPanelData({ ...panelData, ErrorMessage: [...updatedData] });
  };

  const handleValidationUpdate = async (key) => {
    if (key !== validationConstants[2]) {
      let updatedPanelData = { ...defaultValidationData };
      if (key === validationConstants[0]) {
        updatedPanelData = { ...panelData };
      }
      await getValidations(showValidationConfirmation, updatedPanelData);
      setSelectedOption(showValidationConfirmation);
    }
    setShowValidationConfirmation(null);
    refreshContent = true;
  };

  if (!panelData) {
    return null;
  }

  return (
    <Panel
      className="custom-panel"
      closeButtonAriaLabel="Close validation panel"
      isFooterAtBottom={true}
      isLightDismiss={true}
      onRenderHeader={panelHeader}
      onRenderFooterContent={panelFooter}
      isOpen={true}
      onDismiss={() => toggleValidationPanel(false)}
      type={PanelType.medium}
      styles={ValidationPanelStyles}
    >
      <PanelBoby>
        <OptionsWrapper>
          <h6>{translate('SetValidationCriteria')}</h6>
          <ValidationOptions>
            {validationOptions.map(item => (
              <ValidationOption
                key={item}
                text={item}
                selectedOption={selectedOption}
                updateSelectedOption={updateSelectedOption}
                translate={translate}
              />
            ))}
          </ValidationOptions>
        </OptionsWrapper>
        <div className="container">
          {(selectedOption === validationOptions[0]) && (
            <div className="field-group">
              <Text className="field-label" variant="medium" block>{`${translate('Date')} (${panelData.format})`}</Text>
            </div>
          )}
          {(selectedOption === validationOptions[1]) && (
            <div className="field-group">
              <Text className="field-label" variant="medium" block>{translate('NumeralsFormat')}</Text>
            </div>
          )}
          {(selectedOption === validationOptions[2]) && (
            <div className="field-group text-field-group">
              <TextField
                ariaLabel="Create regular expression"
                onChange={updateRegex}
                value={panelData.Regex}
                placeholder={translate('RegularExpressionInputPlaceholder')}
                label={translate('CreateRegularExpression')}
                data-automation-id="reg-exp-input"
              />
            </div>
          )}
          <div className="field-group text-field-group">
            <TextField
              componentRef={descriptionInputRef}
              ariaLabel="Description"
              onChange={updateDescriptionMessage}
              value={panelData?.ErrorMessage?.[defaultErrorFiledIndex]?.Description || ''}
              placeholder={translate('Description')}
              label={translate('Description')}
              data-automation-id="description-input"
              onRenderLabel={(props, defaultRender) => (
                <Text>
                  {defaultRender(props)}
                  <Text className="label-helper" variant="small" block>
                    {translate('DescriptionHelperText')}
                  </Text>
                </Text>
              )}
              onRenderDescription={() => (
                <TranslateHelperComponent
                  panelData={panelData}
                  translate={translate}
                  supportedLanguages={supportedLanguages}
                  submitTranslationsData={(data, isRefreshContent) => updateTranslations(data, isRefreshContent, DescriptionKey)}
                  defaultErrorFiledIndex={defaultErrorFiledIndex}
                  objectKey={DescriptionKey}
                  defaultLanguageErrorData={defaultLanguageErrorData}
                  inputRef={descriptionInputRef}
                />
              )}
            />
          </div>
          <div className="field-group text-field-group">
            <TextField
              componentRef={errorInputRef}
              ariaLabel="Error message"
              onChange={updateErrorMessage}
              placeholder={translate('EnterErrorMessage')}
              data-automation-id="error-message-input"
              onRenderLabel={(props, defaultRender) => (
                <Text>
                  {defaultRender(props)}
                  <Text className="label-helper" variant="small" block>
                    {translate('ErrorMessageInputHelperText')}
                  </Text>
                </Text>
              )}
              label={translate('ErrorMessageLabel')}
              value={panelData?.ErrorMessage?.[defaultErrorFiledIndex]?.Value || ''}
              multiline
              resizable={false}
              onRenderDescription={() => (
                <TranslateHelperComponent
                  panelData={panelData}
                  translate={translate}
                  supportedLanguages={supportedLanguages}
                  submitTranslationsData={(data, isRefreshContent) => updateTranslations(data, isRefreshContent, ValueKey)}
                  defaultErrorFiledIndex={defaultErrorFiledIndex}
                  objectKey={ValueKey}
                  defaultLanguageErrorData={defaultLanguageErrorData}
                  inputRef={errorInputRef}
                />
              )}
            />
          </div>
        </div>
        {!!showValidationConfirmation && (
          <ConfirmationComponent
            handleYes={() => handleValidationUpdate(validationConstants[0])}
            handleNo={() => handleValidationUpdate(validationConstants[1])}
            handleCancel={() => handleValidationUpdate(validationConstants[2])}
            translate={translate}
          />
        )}
      </PanelBoby>
    </Panel >
  );
};

export default ValidationPanel;
