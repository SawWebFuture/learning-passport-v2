import styled, {StyledProps} from '../../config/styled-components';
import { IStyleFunctionOrObject } from 'office-ui-fabric-react/lib/Utilities';
import { IPanelStyleProps, IPanelStyles } from 'office-ui-fabric-react/lib/Panel';
import { ILinkStyleProps, ILinkStyles } from 'office-ui-fabric-react/lib/Link';
import { GetThemeObject, IsMobileView } from '../../config/theme';
import { AppConfig } from '../../config/appConfig';
import { getTheme } from 'office-ui-fabric-react/lib/Styling';

const { fonts, palette } = getTheme();
const styledCCTheme = GetThemeObject(AppConfig.colorTheme);
const { enableCustomNavbar } = AppConfig;
const isMobileWindow = IsMobileView();

export const PanelContainer = styled.div`
  /* display: -webkit-flex;
  display: flex; */
  flex-direction: column;
  flex: 1;
  padding-top: 12px;
  padding-left: 8px;
  padding-right: 8px;
  padding-bottom: 16px;
  justify-content: center;
  @media (max-width: 480px) {
    padding-top: 0px;
    padding-left: 0px;
    padding-right: 0px;
  }

  & .notification-empty{
    vertical-align: middle;
    font-weight: 900;
    padding-bottom: 8px;
    opacity: 0.8;
  };

  & .notification-message{
    align-content: center;
  };

  &.notification-panel-container {
    @media (max-width: 480px) {
      padding: 0;
    }
  }
`;

export const UserInfoDiv = styled.div`
  display: -webkit-flex;
  flex-direction: row;
  align-items: center;
  margin-left: 16px;
`;
export const LanguageSelectContainer = styled.div`
  height: 85px;
  background-color: #E5E5E5;
  padding-left: 32px;
  padding-top: 5px;
  display: none;
  @media (max-width: 480px) {
    display: block;
  }
`;

export const ProfilePicImg = styled.img`
  height: 48px;
  width: 48px;
  border-radius: 50%;
  object-fit: cover;
`;

export const UserTextDiv = styled.div`
  display: block;
  margin-left: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
  cursor: default;
  html[dir="rtl"] & {
    margin-left: 0px;
    margin-right: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
  }
`;

export const UserNameText = styled.h1`
  font-size: ${fonts.mediumPlus.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  max-width: 200px;
  white-space: nowrap;
  overflow: hidden;
  text-overflow: ellipsis;
  line-height: 20px;
  flex: 1;
  margin-bottom: 4px;
  color: rgb(255,255,255)
`;

export const UserEmailAddressText = styled.div`
  font-size: ${fonts.medium.fontSize};
  font-weight: ${fonts.medium.fontWeight};
  color: rgb(255,255,255);
  max-width: 200px;
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  line-height: 1rem;

  html[dir="rtl"] & {
    unicode-bidi: plaintext;
    text-align: right;
  }
`;

export const MenuItemDiv = styled.a`
  display: -webkit-flex;
  display: flex;
  flex-direction: row;
  align-items: center;
  height: 32px;
  padding: 0 16px;

  &:hover {
    background: #fafafa;
    cursor: pointer;
  }
`;

export const MenuText = styled.div`
  font-size: ${fonts.mediumPlus.fontSize};
  font-weight: ${fonts.mediumPlus.fontWeight};
  margin-left: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;

  html[dir="rtl"] & {
    margin-left: 0px;
    margin-right: ${(props: StyledProps<{}>) => props.theme.mediumPadding}px;
  }
`;

export const AppMenuStyle: IStyleFunctionOrObject<IPanelStyleProps, IPanelStyles> = {
  root: {
    marginTop: isMobileWindow?'0px':(enableCustomNavbar ? styledCCTheme.customNavbarHeight :  styledCCTheme.navBarHeight),
    selectors:{
      '@media (max-width: 480px)': {
        width: '90%',
      }
    }
  },
  content: {
    padding: 0
  }
};

export const PanelHeader = styled.div`
display: -webkit-flex;
display: flex;
flex-direction: row;
padding: 14px 8px;
align-items: center;
justify-content: space-between;
height: 40px;
border-bottom: 1px solid #dedede;
background:  ${(props: StyledProps<{}>) => props.theme.themePrimary};
`;

export const PanelLinkStyle: IStyleFunctionOrObject<ILinkStyleProps, ILinkStyles> = {
  root: {
    ...fonts.smallPlus
  },
};

export const fetchLanguageDropdownStyles = (isRTL: boolean) => ({
  root: {
    display: 'none',
    selectors: {
      '@media (max-width: 480px)': {
        display: 'flex',
        flexDirection: 'column',
        width: '100%'
      }
    }
  },
  dropdown: {
    width: 'calc(100% - 65px)',
  },
  title: {
    height: 32,
    fontSize: 16,
    color: '#333',
    selectors: {
      ':hover': {
        background: '#FFF',
      },
      ':hover .childElement': {
        color: '#FFF'
      }
    }

  },
  caretDownWrapper: {
    lineHeight: 30,
    color: '#000',
    fontSize: 16,
    width: 21
  },
  caretDown: {
    fontSize: 16,
    width: 21,
    color: '#000'
  },
  label: {
    color: '#333',
    paddingBottom: 10,
  }
});
