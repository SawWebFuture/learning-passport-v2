import styled from "styled-components";
import { getTheme } from "office-ui-fabric-react/lib/Styling";

const { fonts, palette } = getTheme();

export const ProfileFieldItem = styled.div`
  display: flex;
  padding: 8px 16px;
  width: ${({ isBlockItem }) => isBlockItem ? '100%' : '50%'};
  @media screen and (min-width: 426px) {
    flex-direction: column;
  }
  @media screen and (max-width: 425px) {
    flex-direction: row;
    object-position: center;
  }
`;

export const OptionPanelItem = styled.div`
  padding: 8px 20px;
  width: 100%;

  &.search-input {
    position: sticky;
    top: 0px;
    background-color: inherit;
    z-index: 2;
  }

  &.list-container {
    margin-top: 5px;
  }
`;

export const PanelContainer = styled.div`
  position: relative;
  flex-direction: column;
  flex: 1;
  justify-content: center;
  background-color: #F5F5F5;
`;

export const FormWrapper = styled.form`
  width: 100%;
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  flex-wrap: wrap;
  flex: 1;
`;

export const OptionalLabel = styled.label`
  font-size: ${fonts.medium.fontSize};
  font-weight: 600;
  color: ${palette.neutralPrimary};
  box-sizing: border-box;
  box-shadow: none;
  display: block;
  padding-top: 5px;
  padding-bottom: 5px;
  overflow-wrap: break-word;
  margin: 0;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
  }
`;

export const OptionalLabelSpan = styled.span`
  color: ${palette.neutralSecondary};
  font-size: ${fonts.smallPlus.fontSize};
`;

export const ReadOnlyField = styled.div`
  width: 100%;
`;

export const ReadOnlyFieldName = styled.div`
  font-size: 11px;
  color: #919191;
  margin-top: 10px;
`;

export const ReadOnlyFieldValue = styled.div`
  font-size: 16px;
  font-weight: 600;
  color: #666;
  border-bottom: 1px solid #ECECEC;
  padding: 2px 0px 10px 0px;
`;

export const ChoiceFieldWrapper = styled.div`
  font-size: 14px;
  font-weight: 400;
  display: flex;
  align-items: center;
  box-sizing: border-box;
  color: rgb(50, 49, 48);
  min-height: 20px;
  position: relative;
  padding: 8px;

  &:hover {
    box-shadow: 0px 0px 1px #676767;
  }

  &.checked {
    background-color: #EAEAEA;
  }

  & input {
    position: absolute;
    opacity: 0;
    top: 0px;
    right: 0px;
    width: 100%;
    height: 100%;
    margin: 0px;
    cursor: pointer;
  }

  & .ms-ChoiceField-field {
    display: inline-flex;
    cursor: pointer;
    margin: 0px;
    position: relative;
    align-items: center;
    min-height: 20px;
    user-select: none;

    & .ms-Label {
      display: inline-block;
      padding-left: 26px;
    }

    &.is-checked:before {
      border-color: rgb(0, 120, 212);
    }

    &.is-checked:after {
      width: 10px;
      height: 10px;
      left: 5px;
      border: 5px solid rgb(0, 120, 212);
      background: rgb(0, 120, 212);
      top: 5px;
    }

    &:before {
      content: "";
      display: inline-block;
      background-color: #FFF;
      border-width: 1px;
      border-style: solid;
      border-color: rgb(50, 49, 48);
      width: 20px;
      height: 20px;
      font-weight: normal;
      position: absolute;
      top: 0px;
      left: 0px;
      box-sizing: border-box;
      transition-property: border-color;
      transition-duration: 200ms;
      transition-timing-function: cubic-bezier(0.4, 0, 0.23, 1);
      border-radius: 50%;
    }

    &:after {
      content: "";
      width: 0px;
      height: 0px;
      border-radius: 50%;
      position: absolute;
      left: 10px;
      right: 0px;
      transition-property: border-width;
      transition-duration: 200ms;
      transition-timing-function: cubic-bezier(0.4, 0, 0.23, 1);
      box-sizing: border-box;
    }
  }
`;

export const CheckBoxStyles = ({ checked }) => {
  return {
    root: {
      padding: 8,
      background: checked ? '#EAEAEA' : 'transparent',
      ':hover': {
        boxShadow: '0px 0px 1px #676767',
      }
    },
    label: {
      margin: 0,
      width: '100%',
    }
  };
};

export const DropdownBtnStyles = {
  root: {
    height: '30px',
    width: '100%',
    border: '1px solid rgb(96, 94, 92)',
    padding: '0 8px',

    '&.mandatory-field': {
      borderColor: palette.redDark,
    },

    '&.is-disabled': {
      borderColor: '#F3F2F1',
      backgroundColor: '#F3F2F1',
    }
  },
  flexContainer: {
    '> span': {
      flex: 1,
      textAlign: 'start',
    }
  }
};

export const ErrorWrapper = styled.div`
  & .error-message {
    color: #A4262C;
    padding-top: 5px;
    margin: 0;
    animation-name: css-0, css-13;
    animation-duration: 0.367s;
    animation-timing-function: cubic-bezier(0.1, 0.9, 0.2, 1);
    animation-fill-mode: both;
  }
`;
