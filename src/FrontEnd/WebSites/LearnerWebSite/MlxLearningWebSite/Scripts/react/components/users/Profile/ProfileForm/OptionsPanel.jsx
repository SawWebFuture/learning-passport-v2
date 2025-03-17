import React, { useCallback, useEffect, useMemo, useState } from "react";
import {
  Panel, PanelType, PrimaryButton, IconButton, SearchBox, List, Checkbox,
} from "@fluentui/react";
import { ProfilePanelStyle } from "../ProfilePanel/styles";
import { FieldTypes } from '../ProfilePanel/ProfileModels';
import { PanelContainer, OptionPanelItem, CheckBoxStyles, ChoiceFieldWrapper } from './styles';
import { getProfileFieldOptions, getProfileFieldSearchOptions } from '../../../utilities/ProfileHelper';

const renderCount = 20;
const initialPageLink = `?skipToken=0&pageSize=${renderCount}`;
const initialResponse = { value: [], nextPageLink: '' };
let searchInputTimeout = null;

const getResponsiveWidth = () => {
  const isLargeScreen = window.matchMedia("(min-width: 520px)");
  if (isLargeScreen.matches) {
    return "520px";
  }
  return "100%";
};

const formatResponseList = (list, selectedValue, isMultiSelect) => list.map(i => {
  const checked = isMultiSelect ? selectedValue?.includes(i) : (selectedValue === i);
  return ({ text: i, isChecked: checked });
});

const OptionsPanel = ({
  updateSelectedOptions, toggleOptionsPanel, field, label, profileData, fieldKey, translate, associationValue,
}) => {
  const [list, setList] = useState([]);
  const [nextPage, setNextPage] = useState(initialPageLink);
  const [optionsResponse, setOptionsResponse] = useState(initialResponse);

  const isMultiSelect = useMemo(() => (field.Type !== FieldTypes.dropdown), [field]);
  const defaultSelectedValue = isMultiSelect ? [] : '';
  const [selectedValues, setSelectedValues] = useState(defaultSelectedValue);

  useEffect(() => {
    setListdata(initialPageLink);
    return () => {
      setOptionsResponse(initialResponse);
    };
  }, []);

  useEffect(() => {
    setSelectedValues(profileData[fieldKey] || defaultSelectedValue);
  }, [fieldKey, profileData]);

  useEffect(() => {
    const updatedList = [...list, ...formatResponseList(optionsResponse.value, selectedValues, isMultiSelect)];
    setList(updatedList);
    setNextPage(optionsResponse.nextPageLink);
  }, [optionsResponse, isMultiSelect]);

  const setListdata = useCallback(async (link) => {
    const queryParam = associationValue ? `${link}&associationValue=${associationValue}` : link;
    const responseData = await getProfileFieldOptions(queryParam, field.MappingId);
    responseData && setOptionsResponse(responseData);
  }, [nextPage, field]);

  const handleSearch = useCallback((searchVal) => {
    const searchTerm = searchVal.trim();
    if (searchInputTimeout) {
      clearTimeout(searchInputTimeout);
    }
    searchInputTimeout = setTimeout(async () => {
      setList([]);
      setNextPage('');
      if (searchTerm) {
        const searchOptions = await getProfileFieldSearchOptions(searchVal.trim(), field.MappingId, renderCount, associationValue);
        setOptionsResponse({ value: searchOptions, nextPageLink: '' });
      } else {
        setListdata(initialPageLink);
      }
    }, 400);
  }, []);

  const submitOptions = useCallback(() => {
    updateSelectedOptions(selectedValues);
  }, [selectedValues]);

  const panelFooter = () => (
    <div className="ms-textAlignRight btn-custom-bgcolor">
      <PrimaryButton className="ms-button-yellow" onClick={() => submitOptions()} ariaLabel="Confirm">
        {translate('Confirm')}
      </PrimaryButton>
    </div>
  );

  const panelHeader = () => (
    <div className="panel-header ms-fontColor-white flex-item">
      <IconButton iconProps={{ iconName: 'Back' }} ariaLabel="Back" onClick={() => toggleOptionsPanel(false)} />
      <h3 className="ms-fontSize-l ms-fontWeight-semilight mar-hor-sm">{label}</h3>
    </div>
  );

  const updateSelectedValues = (value, checked = true) => {
    let updatedList;
    if (!isMultiSelect) {
      updatedList = list.map(i => (i.text == value) ? ({ ...i, isChecked: true }) : ({ ...i, isChecked: false }));
    } else {
      updatedList = list.map(i => (i.text == value) ? ({ ...i, isChecked: checked }) : ({ ...i }));
    }
    setSelectedValues(!isMultiSelect ? value : (selectedValues.includes(value) ? [...selectedValues].filter(item => item !== value) : [...selectedValues, value]));
    setList(updatedList);
    // setOptionsResponse({ value: updatedList, nextPageLink: nextPage });
  };

  const onRenderCell = (item, index, isScrolling) => (
    <div data-is-focusable={true}>
      {!isMultiSelect ? (
        <ChoiceFieldWrapper className={(item.isChecked) ? "checked" : ''} onClick={() => updateSelectedValues(item.text)}>
          <input id={`field-option-${item.text}`} className="ms-ChoiceField-input" type="radio" name="field-option" defaultChecked={(item.isChecked)} value={item.text} />
          <label htmlFor={`field-option-${item.text}`} className={`ms-ChoiceField-field ${(item.isChecked) ? 'is-checked' : ''}`}>
            <span className="ms-Label">{item.text}</span>
          </label>
        </ChoiceFieldWrapper>
      ) : (
        <Checkbox styles={CheckBoxStyles} label={item.text} onChange={(e, isChecked) => updateSelectedValues(item.text, isChecked)} checked={item.isChecked} value={item.text} />
      )}
    </div>
  );

  return (
    <Panel
      className="custom-panel custom-panel-pad-zero"
      closeButtonAriaLabel="Close options panel"
      styles={ProfilePanelStyle}
      type={PanelType.custom}
      isFooterAtBottom={true}
      isOpen={true}
      onDismiss={() => toggleOptionsPanel(false)}
      isLightDismiss={true}
      customWidth={getResponsiveWidth()}
      onRenderHeader={panelHeader}
      onRenderFooterContent={panelFooter}
    >
      <PanelContainer>
        <OptionPanelItem className="search-input">
          <SearchBox
            placeholder={translate('SearchBoxPlaceholder')}
            onChange={(ev, searchVal) => handleSearch(searchVal)}
            ariaLabel="Options Search"
          />
        </OptionPanelItem>
        <OptionPanelItem className="list-container">
          <List
            items={list}
            getItemCountForPage={() => renderCount}
            usePageCache={true}
            onRenderCell={onRenderCell}
            onPageAdded={({ startIndex, itemCount }) => {
              if (((startIndex + itemCount) >= list.length) && optionsResponse?.nextPageLink) {
                setListdata(optionsResponse.nextPageLink);
              }
            }}
          />
        </OptionPanelItem>
      </PanelContainer>
    </Panel>
  );
};

export default OptionsPanel;
