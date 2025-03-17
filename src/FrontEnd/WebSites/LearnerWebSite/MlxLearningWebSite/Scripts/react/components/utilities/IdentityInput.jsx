import React from 'react';
import { Translate } from 'react-localize-redux';
import { TextField } from 'office-ui-fabric-react/lib/TextField';
import PhoneInputComponent from 'react-phone-number-input';
import * as constants from './constants.jsx';
import CoutrySelect from '../common/CountrySelect.jsx';

var defaultCountry = window.DefaultCountry;

export const IdentityInput = (props) => {
    if (window.idpType != constants.AuthenticationIdentityType_Phone) {
        const isRequired = props.required ? props.required : false;
        return (
            <TextField
                label={props.label}
                required={isRequired}
                validateOnFocusOut={true}
                validateOnFocusIn={true}
                validateOnLoad={false}
                value={props.contact}
                onChange={(e, value) => props.updateTextField(value)}
                onGetErrorMessage={props.errorMessage}
                data-automation-id="identity-text-input"
            />
        );
    } else {
        return (
            <div className={props.className}>
                <Translate>
                    {({ translate }) => (
                        <PhoneInputComponent
                            aria-label={translate('PhoneInputPrompt')}
                            defaultCountry={defaultCountry}
                            maxLength={15}
                            value={props.contact}
                            onChange={props.updateTextField}
                            placeholder={translate('PhoneInputPrompt')}
                            data-automation-id="identity-phone-input"
                            countrySelectComponent={(props)=> <CoutrySelect value={props.value} onChange={props.onChange} options={props.options} />
                            }
                        />
                    )}
                </Translate>
            </div>
        );
    }
};
