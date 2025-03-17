import {
  IconButton,
  IPanelProps,
  IRenderFunction,
  List,
  Panel,
  PanelType,
  setRTL,
} from "@fluentui/react";
import React, { useState, useCallback, useEffect } from "react";
import { connect } from "react-redux";
import { AppConfig } from "../../config/appConfig";
import { IAppState } from "../../redux/models";
import { HideSelectLanguage } from "../../redux/ui/actions";
import { UpdateActiveLanguage } from "../../redux/user/actions";
import {
  getActiveLanguage,
  translateNameSpaces,
  updateLanguage,
} from "../../utils/TranslationsHelper";
import { PanelContainer } from "../AppMenuPanel/styles";
import { SearchBox } from "@fluentui/react/lib/SearchBox";
import { OptionsPanelStyle, PanelCaption } from "../ProfilePanel/styles";
import { OptionsPanelBackButton, PanelHeader, PanelHeaderText, SearchBoxPanel } from "./styles";
import { Translation } from "react-i18next";
import { ChoiceFieldWrapper, OptionPanelItem } from "../ProfileForm/styles";

const { Languages, LanguagesSupported } = AppConfig;
let initialLanguagesOptions: IChoiceLanguageOptions[];

interface IChoiceLanguageOptions {
  key: string;
  text: string;
  isChecked: boolean;
}

const GetResponsiveWidth = () => {
  const isLargeScreen = window.matchMedia("(min-width: 520px)");
  if (isLargeScreen.matches) {
    return "520px";
  } else {
    return "100%";
  }
};

const fetchAvailableLanguages = () => {
  const languagesEnabled = LanguagesSupported.split(";");
  return languagesEnabled.map((item: string) => item
  );
};

const SelectLanguage = (props: any) => {
  const [langaugeOptions, setLangaugeOptions] = useState([
    { key: "", text: "", isChecked: false },
  ]);
  const [searchedLanguage, setSearchedLanguage] = useState("");
  const [selectedLanguage, setSelectedLanguage] = useState("");

  useEffect(() => {
    let languageOptions = languagesSupported();
    const currentLang = Languages[getActiveLanguage()];
    initialLanguagesOptions = setEnableDisableLanguageOptions(
      languageOptions,
      currentLang.code
    );
    setLangaugeOptions(initialLanguagesOptions);
  }, []);

  useEffect(() => {
    const getDefaultSelectedLanguage = () => {
      const currentLanguageDetails = Languages[getActiveLanguage()];
      setSelectedLanguage(currentLanguageDetails.code);
    };
    getDefaultSelectedLanguage();
  }, [props.currentLanguage]);

  useEffect(() => {
    if (!searchedLanguage.length) {
      setLangaugeOptions(initialLanguagesOptions);
    }
  }, [searchedLanguage]);

  const setEnableDisableLanguageOptions = (
    languageOptions: any,
    selectedLanguageCode: string
  ) => {
    const languages = languageOptions.map(
      (language: IChoiceLanguageOptions) => {
        language["isChecked"] =
          selectedLanguageCode === language.key ? true : false;
        return language;
      }
    );
    return languages;
  };

  const onDismissPanel = () => {
    props.dispatch(HideSelectLanguage.create({}));
  };

  const languagesSupported = useCallback(() => {
    const languagesEnabled = fetchAvailableLanguages();
    return languagesEnabled.map((item: string) => {
      const currentLanguageDetails = Languages[item];
      return {
        key: currentLanguageDetails?.code,
        text: currentLanguageDetails?.displayNativeName,
      };
    });
  }, []);

  const onLanguageSelect = (e: any,option: string) => {
    e.preventDefault()
    const code: string = option;
    if (code) {
      const languages = setEnableDisableLanguageOptions(langaugeOptions, code);
      setLangaugeOptions(languages);
      updateLanguage(code);
      const getCurrentLanguage = Languages[code];
      getCurrentLanguage && setRTL(getCurrentLanguage?.enableRTL);
      props.dispatch(
        UpdateActiveLanguage.create({
          languageCode: getCurrentLanguage.code,
        })
      );
    }
  };
  const OnSearchLanguage = (newValue: string) => {
    const searchedKey = newValue.toLocaleLowerCase();
    let filteredLanguages;
    filteredLanguages = initialLanguagesOptions.filter((language) => {
      if (
        language.key.toLocaleLowerCase().includes(searchedKey) ||
        language.text.toLocaleLowerCase().includes(searchedKey)
      ) {
        return language;
      }
    });
    setLangaugeOptions(filteredLanguages);
    const languages = setEnableDisableLanguageOptions(
      filteredLanguages,
      selectedLanguage
    );
    setLangaugeOptions(languages);
    setSearchedLanguage(newValue);
  };
  const searchOnChange = (event: any, newValue: any) => {
    setSearchedLanguage(newValue);
    OnSearchLanguage(newValue);
  };
  const RenderPanelHeader = (): IRenderFunction<IPanelProps> => () =>
    (
      <Translation ns={translateNameSpaces}>
        {(translate) => (
          <PanelHeader>
            <PanelHeaderText id="panel-heading">
              <IconButton
                styles={OptionsPanelBackButton}
                iconProps={{ iconName: "Back" }}
                ariaLabel={"Back"}
                onClick={() => onDismissPanel()}
                data-automation-id="options-panel-back-btn"
              />
              <PanelCaption id="panel-heading">
                {translate("ChangeLanguage") as string}
              </PanelCaption>
            </PanelHeaderText>
          </PanelHeader>
        )}
      </Translation>
    );

  const onRenderCell = (
    item?: IChoiceLanguageOptions,
    index?: number,
  ): JSX.Element => {
    if (!item) {
      return <></>;
    }
    return (
      <div data-is-focusable={true} data-automation-id={`option-${index}`}>
        <ChoiceFieldWrapper
          className={item.isChecked ? "checked" : ""}
          onClick={(e) => onLanguageSelect(e, item.key)}
        >
             <span className="ms-Label">{item.text}</span>
        </ChoiceFieldWrapper>
      </div>
    );
  };

  return (
    <Panel
      role="tabpanel"
      type={PanelType.custom}
      isOpen={props.showPanel}
      styles={OptionsPanelStyle}
      onRenderNavigation={RenderPanelHeader()}
      customWidth={GetResponsiveWidth()}
    >
      <PanelContainer>
        <SearchBox
          styles={SearchBoxPanel}
          placeholder="Search"
          onChange={searchOnChange}
          style={{ fontSize: "16px" }}
        />
        <OptionPanelItem className="list-container">
          <List items={langaugeOptions} onRenderCell={onRenderCell} />
        </OptionPanelItem>
      </PanelContainer>
    </Panel>
  );
};
const mapStateToProps = (state: IAppState) => ({
  currentLanguage: state.user.currentLanguage,
});

export default connect(mapStateToProps)(SelectLanguage);
