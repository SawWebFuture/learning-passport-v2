import React from "react";
import { Text } from "office-ui-fabric-react";
import { getCountryCallingCode } from "react-phone-number-input";

const { BlockedCountriesList } = window;
const blockedCountries=BlockedCountriesList?.split(",") || [];

const CoutrySelect = (props) => {
  const countriesList = React.useMemo(() => props.options?.filter(i => (i.value && !blockedCountries.includes(i.value))), [props.options]);
  return (
    <div className="PhoneInputCountry">
      <div className="PhoneInputCountryIcon">
        {props.value && <Text>+{getCountryCallingCode(props.value)}</Text>}
      </div>
      <div className="PhoneInputCountrySelectArrow"></div>
      <select
        title="Select Countries"
        value={props.value}
        onChange={(event) => props.onChange(event.target.value)}
        className="PhoneInputCountrySelect"
        aria-label="Select Countries"
      >
        {countriesList?.map(
          (country) =>
            country?.value && (
              <option key={country.value} value={country.value}>
                {country.label} (+{getCountryCallingCode(country.value || "")})
              </option>
            )
        )}
      </select>
    </div>
  );
};
export default CoutrySelect;
