import { getTheme, ICheckboxStyles, ICheckboxStyleProps, IStyleFunctionOrObject, IPanelStyleProps, IPanelStyles, IButtonStyles, IStackItemStyles } from '@fluentui/react';
import { NeutralColors } from '@uifabric/fluent-theme/lib/fluent/FluentColors';
import { AppConfig } from '../../config/appConfig';
import styled from '../../config/styled-components';
import { GetThemeObject } from '../../config/theme';
const paletteTheme = GetThemeObject(AppConfig.colorTheme);

const { fonts, palette } = getTheme();
const { enableCustomNavbar } = AppConfig;

export const ProfileFieldItem = styled.div`
  display: -webkit-flex;
  display: flex;
  padding: 8px 16px;
  flex: 0;
  flex-direction: column;
  @media screen and (min-width: 426px) {
    min-width: calc(50% - 32px);
    &.custom-input {
      min-width: calc(100% - 32px);
    }
  }
  @media screen and (max-width: 425px) {
    object-position: center;
    min-width: calc(100% - 32px);
  }
`;

export const OptionsPanelBackButton: IButtonStyles = {
  root: {
    fontSize: fonts.xLarge.fontSize,
    fontWeight: fonts.smallPlus.fontWeight,
    color: 'white !important',
    alignSelf: 'flex-start',
  },
  flexContainer: {
    height: 'auto'
  }
};

export const FormWrapper = styled.form`
  width:100%;
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  flex-wrap: wrap;
  flex: 1;
`;

export const FooterWrapperDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  align-items: center;
  justify-content: flex-end;

  & > * {
    margin-right: 8px;
  }
`;

export const PanelContainer = styled.div`
  position: relative;
  background-color: #F5F5F5;
`;

export const OptionalLabel = styled.label`
  font-size: ${fonts.medium.fontSize};
  font-weight: 400;
  color: ${palette.neutralPrimary};
  box-sizing: border-box;
  box-shadow: none;
  display: block;
  padding-top: 5px;
  padding-bottom: 5px;
  overflow-wrap: break-word;
`;

export const OptionalLabelSpan = styled.span`
  color: ${palette.neutralSecondary};
  font-size: ${fonts.small.fontSize};
`;

export const DropdownBtnStyles = {
  root: {
    height: '30px',
    width: '100%',
    border: '1px solid rgb(96, 94, 92)',
    padding: '0 8px',

    '&.is-disabled': {
      backgroundColor: NeutralColors.gray20,
      color: palette.neutralSecondary,
    },

    '&.mandatory-field': {
      borderColor: palette.redDark,
    },
  },
  flexContainer: {
    '> span': {
      flex: 1,
      textAlign: 'start',
    }
  }
};

export const CheckBoxStyles = ({ checked }: ICheckboxStyleProps): ICheckboxStyles => {
  return {
    root: {
      padding: 8,
      backgroundColor: checked ? '#EAEAEA' : 'transparent',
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

export const OptionPanelItem = styled.div`
  padding: 8px 0px 8px 0px;

  &.search-input {
    position: sticky;
    top: 0px;
    background-color: #F5F5F5;
    z-index: 2;
  }

  &.list-container {
    margin: 15px 8px 8px;
  }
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
    margin-top: 0px;
    position: relative;
    align-items: center;
    min-height: 20px;
    user-select: none;

    & .ms-Label {
      display: inline-block;
      padding-left: 26px;

      html[dir="rtl"] & {
        padding-left: unset;
        padding-right: 26px;
      }
    }

    &.is-checked:before {
      border-color: ${(props) => props.theme.themePrimary};
    }

    &.is-checked:after {
      width: 10px;
      height: 10px;
      left: 5px;
      border: 5px solid ${(props) => props.theme.themePrimary};
      background: ${(props) => props.theme.themePrimary};
      top: 5px;

      html[dir="rtl"] & {
        right: 5px;
        left: 0px;
      }
    }

    &:before {
      content: "";
      display: inline-block;
      background-color: ${palette.white};
      border: 1px solid rgb(50, 49, 48);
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

      html[dir="rtl"] & {
        right: 0px;
        left: unset;
      }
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

      html[dir="rtl"] & {
        right: 10px;
        left: 0px;
      }
    }
  }
`;

export const ErrorWrapper = styled.div`
  & .error-message {
    padding-top: 5px;
    margin: 0;
    color: ${palette.redDark};
  }
`;

export const ProfilePicImgMobileView = styled.img`
  position: absolute;
  left: 50%;
  top: 50%;
  height: 100%;
  width: 100%;
  object-fit: cover;
  transform: translate(-50%, -50%);
  object-position: center;
  border: 1px solid #dedede;
  cursor: pointer;
`;

export const PhotoContainerDivMobileView = styled.div`
  height: 300px;
  width: 300px;
  display: -webkit-flex;
  display: flex;
  position: relative;
  margin: 10px;

  &:hover > .tint,
  &:focus > .tint,
  &:focus-within > .tint {
    background: ${palette.themePrimary};
    opacity: 0.7;
  }
`;

export const ProfilePicUploadMobileViewBtn = styled.input`
visibility: hidden;
`;

export const OptionsPanelProfilePictureMobileStyle: IStyleFunctionOrObject<IPanelStyleProps, IPanelStyles> = {
  root: {
    selectors: {
      '@media screen and (min-device-width: 1280px)': {
        marginTop: enableCustomNavbar ? paletteTheme.customNavbarHeight : paletteTheme.navBarHeight
      },
      [`@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))`] :{
        position: 'static' 
      }
    }
  },
  main: {
    height: 'auto',
    background: 'black',
  },
  content: {
    padding: 0
  },
  scrollableContent: {
    height: 'calc(var(--vh, 1vh) * 100)'
  },
  footerInner: {
    selectors: {
      '@media screen and (max-device-width: 425px)': {
        padding: 0
      },
      '@media screen and (min-width: 1366px)': {
        padding: '8px 16px',
      }
    }
  }
};

export const IconButtonProfileImageMobileViewChromeClose: IButtonStyles = {
  icon: {
    fontSize: fonts.xLarge.fontSize,
    fontWeight: fonts.large.fontWeight,
    color: 'white',
    alignSelf: 'flex-start'
  },
  flexContainer: {
    height: 'auto'
  }
};

export const PanelCaptionProfilePhoto = styled.h2`
font-size: 16px;
font-weight: ${fonts.xLarge.fontWeight};
`;
export const PanelHeaderProfilePhotoText = styled.div`
font-size: ${fonts.large.fontSize};
font-weight: ${fonts.large.fontWeight};
display: flex;
flex: 1;
align-items: center;
&  > button {
  margin-right: 10px;
}
color: white;
`;
export const StackItemCenteredProfilePhoto: IStackItemStyles = {
  root: {
    alignItems: 'center',
    display: 'flex',
    justifyContent: 'center',
    color: 'white'
  },
};