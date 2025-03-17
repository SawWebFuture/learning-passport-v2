import React, { useMemo, useState, useEffect } from 'react';
import { Dropdown, ResponsiveMode, Label } from '@fluentui/react';

const initialLanguageData = {
    selectedOption: null,
    languageOptions: []
}

/** Component for language selection */
const LanguageSelectDropdown = ({
    onChange,
    label,
    className = 'language-select-course',
    currentLanguage,
    checkValidation,
    courseLanguageOptions,
    caseModifiedLanguages,
    translate,
    disabled
}) => {
    const [languageData, setLanguageData] = useState({ ...initialLanguageData });


    useEffect(() => {
        const getDefaultSelectedLanguage = async () => {
            const options = courseLanguageOptions.map((item) => ({
                ...item,
                disabled: item.key === currentLanguage || item.disabled,
            }));
            setLanguageData({
                selectedOption: {
                    key: currentLanguage,
                    text: caseModifiedLanguages[currentLanguage],
                    disabled: true,
                },
                languageOptions: [...options]
            });
        };
        getDefaultSelectedLanguage();
    }, []);

    const getlanguageOptions = useMemo(() => {
        const currentLanguageCode = languageData.selectedOption && languageData.selectedOption.key;
        return languageData.languageOptions.filter((item) => !item.disabled || item.key === currentLanguageCode);
    }, [languageData]);

    const onLanguageSelect = (e, option) => {
        // Will remove this once backend handled the block letters fix
        const currentOption = {
            ...option,
            key: option.key.toUpperCase(),
        };
        const options = languageData.languageOptions.map((item) => ({
            ...item,
            disabled: item.key === languageData.selectedOption.key ? false : (item.key === option.key || item.disabled),
        }));
        setLanguageData({
            selectedOption: { ...option },
            languageOptions: [...options]
        })
        onChange && onChange(currentOption);
    };
    const fetchStyles = useMemo(() => {
        const isInvalid = !(languageData.selectedOption && languageData.selectedOption.key) && checkValidation;
        return ({
            root: {
                width: '100%',
                paddingBottom: isInvalid ? 0 : 10,
                ...(isInvalid && {
                    '&.language-select-course .ms-Dropdown-title': {
                        borderColor: 'rgb(164, 38, 44)',
                    }
                }),
                ...(isInvalid && {
                    '&.language-select-course .ms-Dropdown:hover .ms-Dropdown-title': {
                        borderColor: 'rgb(164, 38, 44)',
                    },
                }),
                ...(isInvalid && {
                    '&.language-select-course .ms-Dropdown::after': {
                        borderColor: 'rgb(164, 38, 44)',
                    },
                }),
            }
        });
    }, [languageData.selectedOption, checkValidation])
    return (
        <React.Fragment>
            <Dropdown
                id={`${className}-id`}
                data-automation-id= {`${className}-list`}
                calloutProps={{ className: `${className}-list` }}
                className={className}
                placeholder={translate('SelectCourseLanguage')}
                label={label}
                responsiveMode={ResponsiveMode.large}
                options={getlanguageOptions}
                onChange={onLanguageSelect}
                styles={fetchStyles}
                ariaLabel='DropdownLanguageOptions'
                selectedKey={(languageData.selectedOption && languageData.selectedOption.key) || currentLanguage}
                disabled={disabled}
                onRenderOption = {(props, defaultRender)=> (
                    <span data-automation-id={`course-lang-${props.key}`} 
                        className={defaultRender(props)?.props?.className}>{props.text}</span>
                )}
            />
            {checkValidation && languageData.selectedOption && !languageData.selectedOption.key &&
            <Label
                style={{
                    fontSize: 12,
                    fontWeight: 400,
                    color: 'rgb(164, 38, 44)',
                    marginBottom: 5
                }}
                role="alert"
                aria-label='Course Language Required'
            >{translate('RequiredField')}</Label>}
        </React.Fragment>
    );
};

export default LanguageSelectDropdown;