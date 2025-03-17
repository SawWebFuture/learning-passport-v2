import React, { useCallback, useEffect } from 'react';
import {
    Dropdown, IDropdownOption, IDropdownStyleProps, IDropdownStyles, IIconProps, Icon, ResponsiveMode, TooltipHost,
} from '@fluentui/react';
import { DeepPartial } from '@uifabric/merge-styles';
import { setRTL, IStyleFunction } from '@fluentui/react/lib/Utilities';
import { Translation, WithTranslation, withTranslation } from 'react-i18next';
import { connect } from 'react-redux';
import { Dispatch } from 'redux';
import { AppConfig } from '../config/appConfig';
import { UpdateActiveLanguage } from '../redux/user/actions';
import { IAppState } from '../redux/models';
import { 
    trackEvent, 
    ITrackEventNames, 
    IEventType 
} from "./AppInsightHelper";
import { updateLanguage, getActiveLanguage, translateNameSpaces, engTranslateOption } from './TranslationsHelper';

const { Languages, LanguagesSupported } = AppConfig;

interface IProps extends WithTranslation {
    dropdownStyles: IStyleFunction<IDropdownStyleProps, IDropdownStyles> | DeepPartial<IDropdownStyles> | undefined;
    onChange?: Function;
    label?: string;
    className?: string;
    dispatch: Dispatch;
    currentLanguage: any;
    customIconProps?: IIconProps;
}

const fetchAvailableLanguages = () => {
    return LanguagesSupported.split(';') || [];
};

/** Component for language selection */
const LanguageSelectDropdown = (props: IProps): any => {
    const [selectedOption, setSelectedOption] = React.useState<IDropdownOption | undefined>(undefined);
    useEffect(() => {
        const getDefaultSelectedLanguage = () => {
            const currentLanguageDetails = Languages[getActiveLanguage()];
            setSelectedOption({
                key: currentLanguageDetails.code,
                text: currentLanguageDetails.displayNativeName,
                disabled: true,
                ariaLabel: currentLanguageDetails.displayEnglishName
            });
        };
        getDefaultSelectedLanguage();
    }, [props.currentLanguage]);

    const languagesSupported = useCallback(() => {
        const currentLanguageCode = (selectedOption && selectedOption.key) || props.currentLanguage;
        const languagesEnabled = fetchAvailableLanguages();
        return (languagesEnabled.map((item: string) => {
            const currentLanguageDetails = Languages[item];
            return {
                key: currentLanguageDetails.code,
                text: currentLanguageDetails.displayNativeName,
                disabled: currentLanguageDetails.code === currentLanguageCode,
                ariaLabel: currentLanguageDetails.displayEnglishName
            };
        }));
    }, [selectedOption]);

    const onLanguageSelect = (item: IDropdownOption | undefined): void => {
        setSelectedOption(item);
        props.onChange && props.onChange(item);
        const code: any = item && item.key;
        if (code) {
            updateLanguage(code);
            const getCurrentLanguage = Languages[code];
            getCurrentLanguage && setRTL(getCurrentLanguage!.enableRTL);
            props.dispatch(UpdateActiveLanguage.create({
                languageCode: getCurrentLanguage.code,
            }));
        }
        trackEvent(ITrackEventNames.learnerLanguageSelectClick, {
            type: IEventType.click,
            selectedLanguageCode: code,
        });
    };

    const onRenderCustomIcon = (): JSX.Element => {
        return <Icon {...props.customIconProps} />;
    };

    return (
        <Translation ns={translateNameSpaces}>
            {(translate) =>
                <TooltipHost
                    content={(selectedOption && selectedOption.text) || Languages[getActiveLanguage()].displayNativeName}
                    calloutProps={{ gapSpace: 0 }}
                >
                    <Dropdown
                        calloutProps={{ className: `${props.className}-list`, directionalHintFixed: true }}
                        className={props.className}
                        placeholder={translate('ChangeLanguage') as string}
                        label={props.label}
                        responsiveMode={ResponsiveMode.large}
                        options={languagesSupported()}
                        onChange={(event, item) => onLanguageSelect(item)}
                        styles={props.dropdownStyles}
                        ariaLabel={translate('DropdownLanguageOptions', engTranslateOption)}
                        selectedKey={(selectedOption && selectedOption.key) || props.currentLanguage}
                        onRenderCaretDown={props.customIconProps ? onRenderCustomIcon : undefined}
                        data-automation-id="learner-lang-dropdown"
                        onRenderOption = {(props : any, defaultRender : any)=> (
                            <span data-automation-id={`lang-${props.key}`} className={defaultRender(props)?.props?.className}>{props.text}</span>
                        )}
                    />
                </TooltipHost>
            }
        </Translation>
    );
};

const mapStateToProps = (state: IAppState) => ({
    currentLanguage: state.user.currentLanguage
});

export default withTranslation()(connect(mapStateToProps)(LanguageSelectDropdown));
