import React, { useState, useEffect, useCallback, useMemo } from 'react';
import {
  Panel, PanelType, Spinner, SpinnerSize, IconButton, PrimaryButton, IRenderFunction, IPanelProps, SearchBox, List, Checkbox,
} from '@fluentui/react';
import { useSelector, useDispatch } from 'react-redux';
import { WrappedFieldInputProps } from 'redux-form';
import { WithTranslation } from 'react-i18next';
import { debounce } from 'lodash';
import {
  OptionsPanelStyle, PanelHeaderText, FooterWrapperDiv, ProfilePrimaryButton, OptionsPanelBackButton,PanelCaption
} from '../ProfilePanel/styles';
import { ShimmerWrapper, IconButtonChromeClose, SpinnerStyles, PanelHeader } from '../../styles';
import { OptionPanelItem, ChoiceFieldWrapper, CheckBoxStyles, PanelContainer } from './styles';
import { FieldTypes, IProfileField, ListProp, IGetProfileDetailsParam, ISearchOptionsParam } from '../../redux/profile/models';
import {
  GetProfileOptionsRequest, GetProfileOptionsSearchRequest, GetProfileOptionsSearchRecieve, UpdateProfileOptionsRecieve,
} from '../../redux/profile/actions';
import { IAppState } from '../../redux/models';
import { IUser } from '../../redux/user/models';
import { engTranslateOption } from '../../utils/TranslationsHelper';

interface IProps {
  field: IProfileField;
  label: string;
  associationValue?: string;
  toggleOptionsPanel: (item: boolean) => void;
  updateSelectedOptions: (item: string | string[]) => void;
  userDetails: IUser;
  input: WrappedFieldInputProps;
  translate: WithTranslation["t"];
}

const renderCount = 20;
const initialPageLink = `?skipToken=0&pageSize=${renderCount}`;

const GetResponsiveWidth = (): string => {
  const isLargeScreen = window.matchMedia('(min-width: 520px)');
  if (isLargeScreen.matches) {
    return '520px';
  } else {
    return '100%';
  }
};

const formatResponseList = (list: ListProp[], selectedValue: string | string[], isMultiSelect: boolean): ListProp[] => list.map((i: ListProp) => {
  const checked = i.isChecked || (isMultiSelect ? selectedValue?.includes(i.text) : (selectedValue === i.text));
  return ({ text: i.text, isChecked: checked });
});

const OptionsPanel = ({ field, label, toggleOptionsPanel, updateSelectedOptions, userDetails, associationValue, translate, input }: IProps) => {
  const [list, setList] = useState<ListProp[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedValue, setSelectedValue] = useState<string | string[]>('');
  const [nextPage, setNextPage] = useState(initialPageLink);
  const isMobileView = GetResponsiveWidth() ==='520px'?false:true;

  const profileDetails = useSelector((state: IAppState) => state.profile);
  const dispatch = useDispatch();

  const isMultiSelect = useMemo(() => (field.Type !== FieldTypes.dropdown), [field]);

  useEffect(() => {
    updateListData(nextPage);
    setSelectedValue(input.value);
    return () => {
      dispatch(GetProfileOptionsSearchRecieve.create({ options: [] }));
    };
  }, []);

  useEffect(() => {
    if (profileDetails?.profileFieldOptions?.value) {
      const updatedList = [...formatResponseList(profileDetails.profileFieldOptions?.value, selectedValue, isMultiSelect)];
      setList(updatedList);
      setNextPage(profileDetails.profileFieldOptions?.nextPageLink);
      setLoading(false);
    } else {
      setList([]);
      setNextPage('');
    }
  }, [profileDetails.profileFieldOptions]);

  const updateListData = useCallback((nextPage: string) => {
    const queryParam = associationValue ? `${nextPage}&associationValue=${associationValue}` : nextPage;
    dispatch(GetProfileOptionsRequest.create({ nextPage: queryParam, mappingId: field.MappingId }, { OrganizationId: userDetails.OrganizationId, Id: userDetails.Id } as IGetProfileDetailsParam));
  }, [nextPage, associationValue]);

  const OnDismissPanel = () => {
    toggleOptionsPanel(false);
  };

  const handleSearch = useCallback(async (searchVal) => {
    const searchTerm = searchVal.trim();
    setList([]);
    setNextPage('');
    dispatch(GetProfileOptionsSearchRecieve.create({ options: [] }));
    if (searchTerm) {
      dispatch(GetProfileOptionsSearchRequest.create({ searchTerm: searchTerm, mappingId: field.MappingId, resultCount: renderCount, associationValue: associationValue || '' } as ISearchOptionsParam, { OrganizationId: userDetails.OrganizationId, Id: userDetails.Id } as IGetProfileDetailsParam));
    } else {
      updateListData(initialPageLink);
    }
  }, [updateListData]);

  const debounceSearch = useCallback(debounce(handleSearch, 400), []);

  const submitOptions = useCallback(() => {
    updateSelectedOptions(selectedValue);
  }, [selectedValue]);

  const RenderPanelHeader = (): IRenderFunction<IPanelProps> => () => (
    <PanelHeader>
       <PanelHeaderText id="panel-heading">
              <IconButton
                styles={OptionsPanelBackButton}
                iconProps={{ iconName: "Back" }}
                ariaLabel={translate('Back', engTranslateOption)} 
                onClick={() => OnDismissPanel()} 
                data-automation-id="test"
              />
              <PanelCaption id="panel-heading">
                {translate(label) as string}
              </PanelCaption>
            </PanelHeaderText>
      {/* <PanelHeaderText id="panel-heading">
        
        <IconButton iconProps={{ iconName: 'Back' }} ariaLabel={translate('Back', engTranslateOption)} onClick={() => OnDismissPanel()} data-automation-id="options-panel-back-btn" />
        {label}
      </PanelHeaderText> */}
      {isMobileView && <IconButton
        styles={IconButtonChromeClose}
        iconProps={{ iconName: 'Accept' }}
        onClick={() => submitOptions()}
        ariaLabel={translate('Close', engTranslateOption)}
        data-automation-id="profile-options-done-button"
      />}
      {!isMobileView && <IconButton
        styles={IconButtonChromeClose}
        iconProps={{ iconName: 'ChromeClose' }}
        onClick={() => OnDismissPanel()}
        ariaLabel={translate('Close', engTranslateOption)}
      />}
    </PanelHeader>
  );

  const RenderPanelFooter = (): IRenderFunction<IPanelProps> => () => (
    <FooterWrapperDiv>
      <PrimaryButton
        styles={ProfilePrimaryButton}
        text={translate('Confirm') as string}
        onClick={() => submitOptions()}
        data-automation-id="profile-options-done-button"
      />
    </FooterWrapperDiv>
  );

  const updateSelectedValues = (value: string, checked = true) => {
    let updatedList;
    if (!isMultiSelect) {
      updatedList = list.map(i => (i.text == value) ? ({ ...i, isChecked: true }) : ({ ...i, isChecked: false }));
    } else {
      updatedList = list.map(i => (i.text == value) ? ({ ...i, isChecked: checked }) : ({ ...i }));
    }
    setSelectedValue(!isMultiSelect ? value : (selectedValue.includes(value) ? [...selectedValue].filter(item => item !== value) : [...selectedValue, value]));
    dispatch(UpdateProfileOptionsRecieve.create({ options: { value: updatedList, nextPageLink: nextPage } }));
  };

  const onRenderCell = (item?: ListProp, index?: number, isScrolling?: boolean): JSX.Element => {
    if (!item) {
      return <></>;
    }
    return (
      <div data-is-focusable={true} data-automation-id={`option-${index}`}>
        {field.Type === FieldTypes.dropdown ? (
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
  };

  return (
    <Panel
      role="tabpanel"
      styles={OptionsPanelStyle}
      type={PanelType.custom}
      isFooterAtBottom={true}
      customWidth={GetResponsiveWidth()}
      isOpen={true}
      onRenderNavigation={RenderPanelHeader()}
      onRenderFooterContent={isMobileView?undefined:RenderPanelFooter()}
      onDismiss={() => OnDismissPanel()}
      popupProps={{
        ariaLabelledBy: 'options panel heading',
        tabIndex: -1
      }}
    >
      <PanelContainer>
        {loading ? (
          <Spinner
            size={SpinnerSize.large}
            styles={SpinnerStyles}
          />
        ) : (
          <ShimmerWrapper>
            <OptionPanelItem className="search-input">
              <SearchBox
                placeholder={translate('SearchBoxPlaceholder') as string}
                style={{fontSize:"16px"}}
                onChange={(ev, searchVal) => debounceSearch(searchVal)}
                ariaLabel={translate('SearchBoxPlaceholder', engTranslateOption)}
                data-automation-id="options-search-input"
              />
            </OptionPanelItem>
            <OptionPanelItem className="list-container">
              <List
                items={list}
                getItemCountForPage={() => renderCount}
                usePageCache={true}
                onRenderCell={onRenderCell}
                onPageAdded={({ startIndex, itemCount }) => {
                  if (((startIndex + itemCount) >= list.length) && (!!profileDetails.profileFieldOptions?.nextPageLink)) {
                    updateListData(profileDetails.profileFieldOptions.nextPageLink);
                  }
                }}
              />
            </OptionPanelItem>
          </ShimmerWrapper>
        )}
      </PanelContainer>
    </Panel>
  );
};

export default OptionsPanel;
