import styled from '../../config/styled-components';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import { IPanelStyleProps, IPanelStyles } from 'office-ui-fabric-react/lib/Panel';
import { IIconStyleProps, IIconStyles } from 'office-ui-fabric-react/lib/Icon';
import { IButtonStyles } from 'office-ui-fabric-react/lib/components/Button';
import { AppConfig } from '../../config/appConfig';
import { GetThemeObject } from '../../config/theme';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';
import { IStackItemStyles, IStackStyles } from '@fluentui/react';
const paletteTheme = GetThemeObject(AppConfig.colorTheme);

const { palette, fonts } = getTheme();
const { enableCustomNavbar } = AppConfig;

export const ProfilePanelStyle: IStyleFunctionOrObject<IPanelStyleProps, IPanelStyles> = {
  root: {
    selectors: {
      '@media screen and (min-device-width: 1280px)': {
        marginTop: enableCustomNavbar ? paletteTheme.customNavbarHeight : paletteTheme.navBarHeight
      },
      [`@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))`]:{
        position: 'static' 
      }
    }
  },
  main: {
    height: 'auto'
  },
  content: {
    paddingLeft: 24,
    paddingRight: 24,
    selectors: {
      '@media screen and (max-width: 480px)': {
        paddingLeft: 0,
        paddingRight: 0
      },
      '@media screen and (min-width: 1366px)': {
        paddingLeft: 24,
        paddingRight: 24
      },
      '@media screen and (min-width: 768px)': {
        paddingLeft: 16,
        paddingRight: 16
      }
    }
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

export const ProfilePrimaryButton: IButtonStyles = {
  root: {
    selectors: {
      '@media screen and (max-width: 425px)': {
        width: '100%',
        height: 40,
        position: 'sticky'
      }
    }
  }
};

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

export const CroppingSlider = {
  root: {
    width: "100%",
    color: paletteTheme.themePrimary
  },
  container: {
    width: '100%',
  },
  slideBox: {
    width: '100%',
  },
  lineContainer: {
    width: '100%'
  },
  line: {
    width: '100%',
  },
  thumb: {
    height: 15,
    width: 15,
    border: "2px solid currentColor",
  },
  activeSection: {
    backgroundColor: paletteTheme.themePrimary
  },
  inactiveSection: {
    backgroundColor: paletteTheme.themeLighter
  }
};

export const PanelCaption = styled.h1`
  font-size: 16px;
  font-weight: ${fonts.xLarge.fontWeight};
  color:rgb(255,255,255);
`;

export const PhotoContainerDiv = styled.div`
  height: 86px;
  width: 86px;
  display: -webkit-flex;
  display: flex;
  position: relative;
  margin: 10px;
  @media (max-width: 480px) {
    margin: 15px;
    height: 161px;
    width: 161px;
  }

  &:hover > .tint,
  &:focus > .tint,
  &:focus-within > .tint {
    background: ${palette.themePrimary};
    opacity: 0.7;
  }
`;

export const ProfilePicImg = styled.img`
  position: absolute;
  left: 50%;
  top: 50%;
  height: 100%;
  width: 100%;
  border-radius: 50%;
  object-fit: cover;
  transform: translate(-50%, -50%);
  object-position: center;
  border: 1px solid #dedede;
  cursor: pointer;
`;

export const ProfilePicHiddenInput = styled.input`
  visibility: hidden;
`;

export const PhotoTintDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  justify-content: center;
  position: absolute;
  left: 50%;
  top: 50%;
  height: 100%;
  width: 100%;
  opacity: 0;
  border-radius: 50%;
  transform: translate(-50%, -50%);
  -webkit-transition: all 200ms ease;
  transition: all 200ms ease;
  cursor: pointer;
`;

export const PhotoIconStyle: IStyleFunctionOrObject<IIconStyleProps, IIconStyles> = {
  root: {
    fontSize: 25,
    color: palette.white
  }
};

export const FormWrapperDiv = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: column;
  align-items: center;
`;

export const ProfileForm = styled.form`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  flex-wrap: wrap;
  flex: 1;
`;

export const TermsAndConditions = styled.p`
    display: flex;
    display: -webkit-flex;
    flex: 1;
    font-size: ${fonts.small.fontSize};

    @media (max-width: 480px) {
      margin: 8px 8px;
    }
`;

export const FooterWrapperDiv = styled.div`
  @media screen and (max-width: 425px) {
    display: block;
  }
  @media screen and (min-width: 425px) {
    display: -webkit-flex;
    display: flex;
    flex-direction: row;
    align-items: center;
    justify-content: flex-end;
  }
`;

export const HorizontalStackStyles: IStackStyles = {
  root: {
    width: '100%'
  }
};

export const HorizontalStackContainerStyles: IStackStyles = {
  root: {
    width: '100%',
    marginTop: '20px',
    marginBottom: '30px',
  }
};

export const StackItemStyles: IStackItemStyles = {
  root: {
    alignItems: 'center',
    display: 'flex',
    justifyContent: 'center',
    width: 'calc(50% - 32px)',
    margin: '0px 16px'
  }
};

export const FullWidthStackItemStyles: IStackItemStyles = {
  root: {
    alignItems: 'center',
    display: 'flex',
    justifyContent: 'center',
    width: '100%',
    margin: '16px 0px'
  },
};

export const StackItemCentered: IStackItemStyles = {
  root: {
    alignItems: 'center',
    display: 'flex',
    justifyContent: 'center'
  },
};

export const CropContainer = styled.div`
  position: relative;
  display: flex;
  background-color: #000;
  height: 250px;
  width: 100%;
  left: 0;
  align-items: center;
`;

export const PanelHeaderText = styled.div`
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

export const OptionsPanelStyle: IStyleFunctionOrObject<IPanelStyleProps, IPanelStyles> = {
  root: {
    selectors: {
      '@media screen and (min-device-width: 1280px)': {
        marginTop: enableCustomNavbar ? paletteTheme.customNavbarHeight : paletteTheme.navBarHeight
      },
      [`@media screen and (min-device-width: 1024px) and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px))`]: {
        position: 'static' 
      }
    }
  },
  main: {
    height: 'auto'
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
