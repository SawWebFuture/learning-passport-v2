import styled from "styled-components";
import { getTheme } from '@fluentui/react';

const { palette } = getTheme();

export const PageHeader = styled.header`
  background-color: #49366c;
  border: none;
  height: 75px;
  margin: 0;
  padding: 8px 30px;
  position: fixed;
  top: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
  z-index: 999;

  & .logo-section {
    text-decoration: none;
  }

  & .app-img {
    height: 48px;
  }
`;

export const ActionContainer =  styled.div`
  display: flex;
  align-items: center;

  & .profile-img {
    height: 48px;
    border-radius: 50%;
  }

  & .profile-icon {
    font-size: 30px;
    color: #fff;
  }
  & .notif-img {
    position: absolute;
    width: 2.67%;
    height: 2.67%;
    left: 70.84%;
    top: 3.95%;
  
    font-style: normal;
    font-weight: 400;
    font-size: 2.67%;
    line-height: 2.67%;  
  
    color: #FFFFFF;
  }  
`;

export const ProfileButtonStyles = {
  root: {
    border: 'none',
    backgroundColor: 'transparent',
    height: '100%'
  },
  rootHovered: {
    backgroundColor: 'transparent'
  },
  rootFocused: {
    backgroundColor: 'transparent',
    '&::after': {
      outline: '#fff solid 1px !important'
    }
  },
  rootPressed: {
    backgroundColor: 'transparent'
  },
  rootExpanded: {
    backgroundColor: 'transparent'
  },
  menuIcon: {
    display: 'none'
  }
};

export const SpinnerStyles = {
  root: {
    position: 'fixed',
    width: '100%',
    height: '100%',
    zIndex: 99999,
    top: 0,
    right: 0,
  },
  circle: {
    borderWidth: 3
  }
};

export const LanguageDropdownStyles = (isRTL) => ({
  root: {
    width: 140,
    padding: '0 10px',
    '&.language-dropdown .ms-Dropdown': {
      '.ms-Dropdown-title': {
        flex: 1,
        backgroundColor: 'transparent',
        color: palette.white,
        border: 'none'
      },
      '.ms-Dropdown-caretDown': {
        color: palette.white
      },
      selectors: {
        ':hover': {
          background: palette.white,
          '.ms-Dropdown-caretDown': {
            background: palette.white,
            color: '#49366c'
          },
          '.ms-Dropdown-title': {
            background: palette.white,
            color: '#49366c'
          },
        },
      }
    },
    '&.language-dropdown .is-open': {
      background: palette.white,
      '.ms-Dropdown-title': {
        background: palette.white,
        color: '#49366c'
      },
      '.ms-Dropdown-caretDown': {
        background: palette.white,
        color: '#49366c'
      }
    }
  },
  dropdown: {
    width: '100%',
    minHeight: 48,
    display: 'flex',
    alignItems: 'center',
    '&:focus::after': {
      border: '1px solid #fff'
    }
  },
  callout: {
    '&.language-dropdown-list': {
      '.ms-Dropdown-item': {
        backgroundColor: '#F4F4F4',
        color: '#444',
        height: 48,
        selectors: {
          ':hover': {
            backgroundColor: palette.white,
            color: '#49366c'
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
    lineHeight: 48,
    top: 0
  },
});

export const NotificationButtonStyles = {
  root: {
    border: 'none',
    backgroundColor: 'transparent',
    height: '100%',
    position: 'relative'
  },
  rootHovered: {
    backgroundColor: 'transparent'
  },
  rootFocused: {
    backgroundColor: 'transparent',
    '&::after': {
      outline: '#fff solid 1px !important'
    }
  },
  rootPressed: {
    backgroundColor: 'transparent'
  },
  rootExpanded: {
    backgroundColor: 'transparent'
  },
  menuIcon: {
    display: 'none'
  },
  notificationIcon: {
    position: 'absolute',
    top: 0,
    left: 0
  }
};

export const NotificationMenuStyles = {
  root: {
    position: 'absolute',
    width: '50%',
    height: '70vh',
    left: '50%',
    transform: 'translateX(-50%)',
    top: '5%',
    background: '#FFFFFF',
    boxShadow: '0px 4px 4px rgba(0, 0, 0, 0.25)',
    borderRadius: '2px',
    transform: 'matrix(-1, 0, 0, 1, 0, 0)',
  }
};

