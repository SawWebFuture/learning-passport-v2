import styled, { StyledProps } from '../../config/styled-components';
import { IOverflowSetStyles } from 'office-ui-fabric-react/lib/OverflowSet';
import { ISearchBoxStyles } from 'office-ui-fabric-react/lib/SearchBox';
import { IButtonStyles } from 'office-ui-fabric-react/lib/Button';
import { GetThemeObject } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';
const palette = GetThemeObject(AppConfig.colorTheme);

type NavWrapperProps = StyledProps<{ expanded: boolean,showBorderBox?: boolean, disable: boolean, showOpticity?: boolean, isCustom: boolean }>;
type NavRowProps = StyledProps<{ shouldJustifyEnd: boolean, currentPageName: string | undefined }>;
type IsCustomProps = StyledProps<{ isCustom: boolean }>;
type NotificationCompletedProps = StyledProps<{ enableCustomNavbar: boolean }>

export const NavWrapper = styled<{ expanded: boolean,showOpticity?: boolean,showBorderBox?: boolean, disable: boolean, isCustom: boolean }, 'header'>('header')`
  display: -webkit-flex;
  display: flex;
  padding: 0 48px;
  flex-direction: column;
  min-height: ${(props: NavWrapperProps) => props.isCustom ? props.theme.customNavbarHeight : props.theme.navBarHeight};
  background: ${(props: NavWrapperProps) => props.isCustom ? props.theme.customNavbarBackground : props.theme.themePrimary};
  box-shadow: ${(props: NavWrapperProps) => props.isCustom ? 'none' : '0 0 6px 2px rgba(0,0,0,.12)'};
  pointer-events: ${(props: NavWrapperProps) => props.disable ? 'none' : 'auto'};
  color: ${(props: NavWrapperProps) => props.isCustom ? props.theme.customNavbarColor : 'inherit'};
  font-size: ${(props: NavWrapperProps) => props.isCustom ? '12px' : 'inherit'};
  
  @media (max-width: 480px){
    opacity: ${(props: NavWrapperProps) => props.showOpticity ? '0.9' : '1'};
    box-shadow: ${(props: NavWrapperProps) => props.showBorderBox ? '0 0 6px 2px rgba(0,0,0,.12)' : 'none'};
    margin-bottom: ${(props: NavWrapperProps) => props.showBorderBox ? 0 : '-1px'};
    padding: 0 15px;
    height: ${(props: NavWrapperProps) => 
      props.isCustom ? props.expanded ? '65px' : props.theme.customNavbarMobileHeight : props.expanded ? props.theme.mobileExpandedNavBar : props.theme.navBarHeight};
    -webkit-transition: height 400ms ease;
    transition: height 400ms ease;
    z-index: 2;
  }

  @media screen and (min-device-width: 1024px) 
      and (calc(((${window.outerWidth/4})* 1px) - 20px) <= width <= calc((${window.outerWidth/4})* 1px)) {
    position : static;
  }

  @media (min-width:480px) and (max-width: 700px) {
  padding: 0 10px;
  }
`;

export const NavRow = styled<{ shouldJustifyEnd: boolean, currentPageName: string | undefined }, 'div'>('div')`
  display: -webkit-flex;
  display: flex;
  flex: 1;
  flex-direction: row;
  justify-content: ${(props: NavRowProps) => props.shouldJustifyEnd ? 'flex-end' : 'space-between'};
  align-items: center;
  @media (max-width: 480px) {
    display: ${(props: NavRowProps) => props.currentPageName === 'Search' ? 'none' : 'flex'};
    justify-content: space-between;
  }
`;

export const MobileRow = styled.div`
  display: none;
  flex: 1;
  flex-direction: row;
  justify-content: space-between;
  align-items: center;

  @media (max-width: 480px) {
    display: -webkit-flex;
    display: flex;
    }
`;
export const backIconStyles = (enableCustomNavbar=false) : IButtonStyles =>{
  return{
    root: {
      margin: '0.5rem 1rem 0.5rem 0.5rem',
      fontSize: 20,
      color: enableCustomNavbar ? palette.black  : palette.white 
    }
  }
}

export const NavLogoPicture = styled<{ isCustom: boolean }, 'picture'>('picture')`
  height: ${(props: IsCustomProps) => props.isCustom ? '30px' : '45px'};
`;

export const NavLogoImg =  styled<{ isCustom: boolean }, 'img'>('img')`
  height: ${(props: IsCustomProps) => props.isCustom ? '30px' : '45px'};
  @media (min-width:480px) and (max-width: 700px) {
  width: 60px; 
  }
  @media (max-width:480px){
  width: 75px; 
  }
`;


export const NavActionStyles:IOverflowSetStyles = {
  root: {
    alignItems: 'center'
  }
};

export const searchStyles: ISearchBoxStyles = {
  root:{
    display: 'flex',
    width: '100%',
    marginRight: '20px'
  }
};

export const SearchContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  min-width: 420px;
`;

export const NavActionContainer = styled.div`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  align-items: center; 
`;

export const CancelLink = styled.button`
  padding: 2px;
  color: ${palette.white};
  background-color: ${palette.themePrimary};
  margin-left: 5px;
  border: 0px;
`;

export const GetMobileSearchStyles = (isCustom: boolean): ISearchBoxStyles => {
  return {
    root: {
      background: isCustom ? palette.customNavbarBackground : palette.white,
      border: isCustom ? `1px solid ${palette.customNavbarColor}`: 'none',
      flex: 1,
      maxWidth: 420,
      '.ms-SearchBox-iconContainer': {
        display: 'none'
      },
      selectors: {
        '::after': {
          border: isCustom ? `2px solid ${palette.customNavbarColor}` : undefined,
        }
      }
    },
    field: {
      color: isCustom ? palette.customNavbarColor : palette.themePrimary,
      selectors: {
        '::placeholder': {
          color: isCustom ? palette.customNavbarColor : palette.themePrimary,
          textAlign: 'center'
        },
        ':-ms-input-placeholder': {
          color: isCustom ? palette.customNavbarColor : palette.themePrimary,
          textAlign: 'center'
        },
        '::-ms-input-placeholder': {
          color: isCustom ? palette.customNavbarColor : palette.themePrimary,
          textAlign: 'center'
        }
      }
    },
    clearButton: {
      selectors: {
        '& .ms-Button': {
          color: isCustom ? palette.customNavbarColor : palette.white
        }
      }
    },
    icon: {
      color: isCustom ? palette.customNavbarColor : palette.white,
    }
  };
};

export const GetSearchBarStyle = (isCustom: boolean): ISearchBoxStyles => {
  return {
    root: {
      background: isCustom ? palette.customNavbarBackground : palette.themeDarkAlt,
      border: isCustom ? `1px solid ${palette.customNavbarColor}`: 'none',
      flex: 1,
      marginRight: 8,
      maxWidth: 420,
      height: isCustom ? 30 : undefined,
      position: isCustom ? 'absolute' : undefined,
      width: isCustom ? '35%' : undefined,
      left: isCustom ? '30%' : undefined,
      '@media (min-width:480px) and (max-width: 700px)': {
        width:'25%'
        },
      selectors: {
        '@media (min-width: 480px) and (max-width: 1024px)': {
          maxWidth: 320
        },
        '@media (max-width: 480px)': {
          display: 'none'
        }
      },
      '::after': {
          border: isCustom ? `2px solid ${palette.customNavbarColor}` : undefined,
      }
    },
    field: {
      color: isCustom ? palette.customNavbarColor : palette.white,
      selectors: {
        '::placeholder': {
          color: isCustom ? palette.customNavbarColor : palette.white,
          textAlign: 'center'
        },
        ':-ms-input-placeholder': {
          color: isCustom ? palette.customNavbarColor : palette.white,
          textAlign: 'center'
        },
        '::-ms-input-placeholder': {
          color: isCustom ? palette.customNavbarColor : palette.white,
          textAlign: 'center'
        },
        'html[dir="rtl"] & ':{
          unicodeBidi: 'plaintext'
        }
      }
    },
    clearButton: {
      selectors: {
        '& .ms-Button-icon': {
          color: isCustom ? palette.customNavbarColor : palette.white
        }
      }
    },
    icon: {
      color: isCustom ? palette.customNavbarColor : palette.white,
    }
  };
};

export const CancelStyle: IButtonStyles = {
  root:{
    position: 'absolute',
    right: 0,
    top: 0
  },
  icon:{
    color: '#000000'
  }
};

export const SearchIconStyles: IButtonStyles = {
  icon: {
    color: palette.themePrimary,
    selectors: {
      '@media (min-width: 767px)': {
        display: 'none'
      }
    }
  }
};

export const GetNavIconButtonStyle = (isCustom: boolean): IButtonStyles => {
  return {
    root: {
      height: isCustom ? 30 : 56,
      width: isCustom ? 40 : 56,
      '&.Notification-Icon': {
        selectors: {
          ':hover': {
            background: isCustom ? palette.white : palette.themeSecondary
          }
        }
      }
    },
    icon: {
      color: isCustom ? palette.customNavbarColor : palette.white,
      fontSize: isCustom ? 18 : 22,
      'line-height': '1.5em',
      marginBottom: 12
    }
  };
};

export const GetNavSearchIconButtonStyle = (isCustom: boolean): IButtonStyles => {
  return {
    root: {
      height: isCustom ? 30 : 56,
      width: 56,
      display: 'none',
      selectors: {
        '&:hover': {
          background: `${isCustom ? palette.customNavbarBackground : palette.themeSecondary} !important`
        },
        '@media (max-width: 480px)': {
          display: 'inline-block',
          flex: 1
        }
      }
    },
    icon: {
      color: isCustom ? palette.customNavbarColor : palette.white,
      fontSize: isCustom ? 18 : 22
    }
  };
};

export const GetProfileMenuIconButtonStyle = (enableCustomNavbar:boolean) => {
  return {
    root: {
      display: 'none',
      '.ms-Button-icon': {
        color: enableCustomNavbar ? '#000' : '#FFF'
      },
      selectors: {
        '@media (max-width: 480px)': {
          display: 'inline-block',
          flex: 1
        }
      }
    }
  };
};

export const Badge = styled.span`
  width: 12px;
  height: 12px;
  border-radius: 50%;
  background-color: #F2994A;
  display: inline-block;
  position: absolute;
  right: 5px;
  top: 3px;
  z-index: 9;
  pointer-events: none;
`;

export const NotificationStyle = styled.span`
  position: absolute;
  top: 2px;
  right: 170px;
  padding: 4px 8px;
  border-radius: 50%;
  background: ${palette.white};
  color: ${palette.themePrimary};
`;

export const NaviIconBubble = styled.span`
  display: -webkit-flex;
  display: flex;
  align-items: center;
  justify-content: center;
  position: relative;
  right: 13px;
  bottom: -10px;
  font-size: 10px;
  font-weight: 600;
  height: 20px;
  width: 20px;
  border-radius: 50%;
  background: ${palette.white};
  color: ${palette.themePrimary};
  line-height: 1.5em;

  html[dir="rtl"] & {
    right: -13px;
    bottom: -10px;
  }
`;

export const NotificationContainer = styled<{}, 'div'>('div')`
  display: flex;
  align-items: center;
  border-left:none;
  color: #444444;
  padding: 20px 25px 10px 2%;
  cursor: pointer;
  @media (max-width: 480px){
    margin-left: 10px;
    padding-right:10px;
  }
`;

export const NotificationCompletedContainer = styled.span` 
  display: flex;
  width: 25px;
`;
export const NotificationCompleted =  styled<{enableCustomNavbar:boolean}, 'img'>('img')`
  padding-right: 10px;
  filter : ${(props: NotificationCompletedProps) => props.enableCustomNavbar ? 'brightness(0.4)' : 'brightness(1)'};
`;
export const NavIconWrapper = styled.div`
  position: relative;
`;

export const NavMenuIconWrapper = styled.div`
  position: relative;
  @media (min-width: 481px) {
    display: none;
  }
`;

export const ButtonMain = styled.span`
  position: relative;
`;

export const LoginButton = styled.div`
  position: relative;
  display: inline-block;
`;

export const LoginButtonLink = styled.a`
  width: 120px;
  border-radius: 31px;
  font-weight: bold;
  text-align: center;
  color: ${palette.white};
  margin: 20px 0;
`;
export const fetchLanguageDropdownStyles = (isRTL: boolean) => ({
  root: {
    width: 125,
    padding: '0 10px',
    '@media (min-width:480px) and (max-width: 700px)':{
      width: 115,
    },
    '&.language-select .ms-Dropdown': {
      '.ms-Dropdown-title': {
        flex: 1,
        backgroundColor: 'transparent',
        color: palette.white,
        border: 'none',
        paddingTop: 8,
        'line-height': '1.5em'
      },
      '.ms-Dropdown-caretDown': {
        color: palette.white
      },
      selectors: {
        ':hover': {
          background: palette.white,
          '.ms-Dropdown-caretDown': {
            background: palette.white,
            color: palette.themePrimary
          },
          '.ms-Dropdown-title': {
            background: palette.white,
            color: palette.themePrimary
          },
        },
      }
    },
    '&.language-select .is-open': {
      background: palette.white,
      '.ms-Dropdown-title': {
        background: palette.white,
        color: palette.themePrimary
      },
      '.ms-Dropdown-caretDown': {
        background: palette.white,
        color: palette.themePrimary
      }
    },
  },
  dropdown: {
    width: '100%',
    height: palette.navBarHeight,
    display: 'flex',
    alignItems: 'center',
    '&:focus::after': {
      border: '1px solid #fff'
    }
  },  
  callout: {
    '&.language-select-list': {
      '.ms-Dropdown-item': {
        backgroundColor: '#F4F4F4',
        color: '#444',
        height: palette.navBarHeight,
        selectors: {
          ':hover': {
            backgroundColor: palette.white,
            color: palette.themePrimary
          }
        }
      },
      '.is-disabled.ms-Dropdown-item': {
        color: '#C2C2C2',
        backgroundColor: '#F4F4F4'
      },
    },
  },
  caretDownWrapper: {
    lineHeight: '1.5em',
    top: 20
  },
});

export const fetchCustomDropdownStyles = (isRTL: boolean, callOutwidth = '') => ({
  root: {
    '&.custom-select .ms-Dropdown': {
      width: '100%',
      '.ms-Dropdown-title': {
        backgroundColor: 'transparent',
        color: palette.customNavbarColor,
        width: '100%',
        height: palette.customNavbarHeight,
        border: 'none',
        lineHeight: palette.customNavbarHeight,
        fontSize: 12,
        fontStyle: 'normal',
      },
      ':focus::after': {
        border: `2px solid ${palette.customNavbarColor}`,
      },
      '.ms-Dropdown-caretDown': {
        color: palette.customNavbarColor
      },
      selectors: {
        ':hover': {
          background: palette.white,
          '.ms-Dropdown-caretDown': {
            background: palette.customNavbarBackground,
            color: palette.customNavbarColor
          },
          '.ms-Dropdown-title': {
            background: palette.white,
            color: palette.customNavbarColor
          },
        },
      }
    },
    '&.custom-select .is-open': {
      background: palette.white,
      '.ms-Dropdown-title': {
        background: palette.customNavbarBackground,
        color: palette.customNavbarColor
      },
      '.ms-Dropdown-caretDown': {
        background: palette.customNavbarBackground,
        color: palette.customNavbarColor
      }
    },
  },
  callout: {
    '&.custom-select-list': {
      width: callOutwidth,
      '.ms-Dropdown-item': {
        backgroundColor: '#F4F4F4',
        color: '#444',
        height: 30,
        selectors: {
          ':hover': {
            backgroundColor: palette.white,
            color: palette.customNavbarColor
          }
        }
      },
      '.is-disabled.ms-Dropdown-item': {
        color: '#C2C2C2',
        backgroundColor: '#F4F4F4',
      },
    },
  },
  caretDownWrapper: {
    lineHeight: palette.customNavbarHeight
  },
});

export const CustomNavBarIconStyles = () => ({
  root: {
    fontSize: 11, 
  }
});