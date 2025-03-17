import * as React from "react";
import { PhInputContainer, PhNumberError } from "./styles";
import "react-phone-number-input/style.css";
import PhoneInput, {
  getCountries,
  formatPhoneNumberIntl,
} from "react-phone-number-input";
import { Translation } from "react-i18next";

interface IProps {
  invalidErrorMsg: string;
  onValidPhoneNumber: (phoneNumber: string) => void;
}

const getCountryOptions = () => {
  return getCountries();
};

const PhoneNumberInput: React.SFC<IProps> = (props: IProps) => {
  const [phoneNumber, setPhoneNumber] = React.useState("");

  const getFormattedPhNumber = (number: string) => {
    const phoneNumberArr = formatPhoneNumberIntl(number).split(" ");
    const countryCode = phoneNumberArr.shift();
    const phoneNumber = phoneNumberArr.join("");
    return countryCode + " " + phoneNumber;
  };

  const handleOnChange = (number: string) => {
    setPhoneNumber(number);
    props.onValidPhoneNumber(getFormattedPhNumber(number));
  };

  return (
    <Translation>
      {(translate)=> (
        <PhInputContainer>
          <PhoneInput
            aria-label={"PhoneInputPrompt"}
            id={"phoneInput"}
            defaultCountry={"IN"}
            autoComplete=""
            maxLength={15}
            value={phoneNumber}
            onChange={handleOnChange}
            data-automation-id="auth-migration-phone-input"
            placeholder={translate("NumberPlaceholder")}
            addInternationalOption={false}
            countries={getCountryOptions()}
          />
          {props.invalidErrorMsg && (
            <PhNumberError>{props.invalidErrorMsg}</PhNumberError>
          )}
        </PhInputContainer>
      )}
    </Translation>
  );
};

export default PhoneNumberInput;
